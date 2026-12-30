using System.Security.Cryptography;
using System.Text;

namespace DeCloud.Shared.Utils;

/// <summary>
/// Locks the key of a VM's copies for one receiver, who opens it with a private key: the
/// orchestrator, or the VM's owner (whose private key comes from a signature of the wallet,
/// see copyKey.ts of the website, which must stay in step with this).
///
/// ECDH on P-256 with a key pair made for this lock only, HKDF-SHA256, AES-256-GCM. The VM's id
/// goes into it, so a lock says which VM it is for: a node can't have the key of a VM opened
/// that it doesn't run by passing its lock off as one of its own.
///
/// Layout: public point (65 bytes, 04 X Y) | locked key (32) | tag (16)
/// </summary>
public static class CopyKeyLock
{
    public const int KeyBytes = 32;
    public const int LockBytes = PointBytes + KeyBytes + TagBytes;
    private const int PointBytes = 65;
    private const int TagBytes = 16;

    /// <summary>Which key it is, without giving it away. Whoever opens a lock can check the result.</summary>
    public static byte[] IdOf(ReadOnlySpan<byte> key)
    {
        var id = new byte[16];
        HKDF.DeriveKey(HashAlgorithmName.SHA256, key, id, default, "decloud copy key id v1"u8);
        return id;
    }

    /// <param name="publicKey">The receiver's public point.</param>
    public static byte[] Lock(ReadOnlySpan<byte> key, ReadOnlySpan<byte> publicKey, string vmId)
    {
        if (key.Length != KeyBytes) throw new ArgumentException("A copy key has 32 bytes.", nameof(key));
        using var receiver = FromPoint(publicKey);
        using var once = ECDiffieHellman.Create(ECCurve.NamedCurves.nistP256);
        var result = new byte[LockBytes];
        PointOf(once).CopyTo(result, 0);
        using var aes = new AesGcm(WrapKey(once, receiver, result.AsSpan(0, PointBytes), vmId), TagBytes);
        // The key is used this one time, so the nonce can always be the same.
        aes.Encrypt(new byte[12], key, result.AsSpan(PointBytes, KeyBytes), result.AsSpan(PointBytes + KeyBytes));
        return result;
    }

    /// <summary>Throws <see cref="CryptographicException"/> if it is for another receiver or VM.</summary>
    public static byte[] Open(ReadOnlySpan<byte> locked, ECDiffieHellman privateKey, string vmId)
    {
        if (locked.Length != LockBytes) throw new CryptographicException("Not the lock of a copy key.");
        using var once = FromPoint(locked[..PointBytes]);
        var key = new byte[KeyBytes];
        using var aes = new AesGcm(WrapKey(privateKey, once, locked[..PointBytes], vmId), TagBytes);
        aes.Decrypt(new byte[12], locked.Slice(PointBytes, KeyBytes), locked[(PointBytes + KeyBytes)..], key);
        return key;
    }

    public static byte[] PointOf(ECDiffieHellman key)
    {
        var q = key.ExportParameters(false).Q;
        return [4, .. q.X!, .. q.Y!];
    }

    /// <summary>Throws <see cref="CryptographicException"/> if it is no point of the curve.</summary>
    public static ECDiffieHellman FromPoint(ReadOnlySpan<byte> point)
    {
        if (point.Length != PointBytes || point[0] != 4) throw new CryptographicException("Not a public key.");
        return ECDiffieHellman.Create(new ECParameters
        {
            Curve = ECCurve.NamedCurves.nistP256,
            Q = new ECPoint { X = point[1..33].ToArray(), Y = point[33..].ToArray() },
        });
    }

    private static byte[] WrapKey(ECDiffieHellman mine, ECDiffieHellman theirs, ReadOnlySpan<byte> oncePoint, string vmId)
    {
        var wrap = new byte[32];
        HKDF.DeriveKey(HashAlgorithmName.SHA256, mine.DeriveRawSecretAgreement(theirs.PublicKey), wrap,
            salt: oncePoint, info: Encoding.UTF8.GetBytes("decloud copy key v1|" + vmId));
        return wrap;
    }
}
