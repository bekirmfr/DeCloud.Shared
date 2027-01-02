using System.Buffers.Binary;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;

namespace DeCloud.Shared;

/// <summary>
/// The calculation of the processor test. The orchestrator gives out random starts, in
/// proportion to the cores that a node claims, and holds the clock; the node returns the numbers after each piece of the work,
/// and the orchestrator repeats a few pieces. Both sides must calculate exactly the same, so it is here.
///
/// Why it can't be cut short: every step needs the result of the one before. The step's number
/// goes in too, and each round counts from a number that nobody can foresee. So the results never
/// run in a circle, and those of another round, or prepared ones, are wrong in every piece.
///
/// Four independent rows of steps run side by side because that is what it takes to keep one core busy: with one row, a changed program could pass one core off as four.
/// </summary>
public static class ProcessorWork
{
    /// <summary>Size of a start and of what a piece ends with: four numbers.</summary>
    public const int StateBytes = 4 * sizeof(ulong);
    private const ulong Prime = (1UL << 61) - 1;

    /// <summary>All pieces of the work of one start: what each of them ends with, one after the other.</summary>
    public static byte[] Run(byte[] start, int pieces, int stepsPerPiece, CancellationToken ct = default, long firstStep = 0)
    {
        var states = new byte[pieces * StateBytes];
        ReadOnlySpan<byte> before = start;
        for (var i = 0; i < pieces; i++)
        {
            ct.ThrowIfCancellationRequested();
            var after = states.AsSpan(i * StateBytes, StateBytes);
            RunPiece(before, after, i, stepsPerPiece, firstStep);
            before = after;
        }
        return states;
    }

    /// <summary>
    /// Stands for these answers: sent first, it stops the clock, and the answers themselves can then
    /// take their time on a slow line. Nobody can change an answer afterwards.
    /// </summary>
    public static byte[] Fingerprint(IEnumerable<byte[]> states)
    {
        using var hash = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        foreach (var state in states) hash.AppendData(state);
        return hash.GetHashAndReset();
    }

    [MethodImpl(MethodImplOptions.AggressiveOptimization)]
    public static void RunPiece(ReadOnlySpan<byte> before, Span<byte> after, int piece, int steps, long firstStep = 0)
    {
        ulong a = Read(before, 0), b = Read(before, 1), c = Read(before, 2), d = Read(before, 3);
        var step = (ulong)firstStep + (ulong)piece * (ulong)steps;
        for (var end = step + (ulong)steps; step < end; step++)
        {
            a = Next(a, step);
            b = Next(b, step);
            c = Next(c, step);
            d = Next(d, step);
        }
        Write(after, 0, a);
        Write(after, 1, b);
        Write(after, 2, c);
        Write(after, 3, d);
    }

    /// <summary>x * x + step, modulo 2^61 - 1. Multiplying is what most programs' speed depends on; dividing is not.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static ulong Next(ulong x, ulong step)
    {
        var high = Math.BigMul(x, x, out var low);
        var sum = (low & Prime) + ((high << 3) | (low >> 61)) + step;
        return (sum & Prime) + (sum >> 61);
    }

    private static ulong Read(ReadOnlySpan<byte> state, int row) =>
        BinaryPrimitives.ReadUInt64LittleEndian(state[(row * sizeof(ulong))..]) & Prime;

    private static void Write(Span<byte> state, int row, ulong value) =>
        BinaryPrimitives.WriteUInt64LittleEndian(state[(row * sizeof(ulong))..], value);
}
