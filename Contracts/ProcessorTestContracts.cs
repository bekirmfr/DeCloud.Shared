using DeCloud.Shared.Models;

namespace DeCloud.Shared.Contracts;

/// <summary>Starts a processor test: how many cores the node says it has.</summary>
public record ProcessorTestRequest(int Cores);

/// <summary>
/// What the node has to calculate next with <see cref="ProcessorWork"/>, as many starts at the same
/// time as it has cores. FirstStep is this round's own: the number of the first step of the first piece.
/// Result is set when the test is over.
/// </summary>
public record ProcessorTestStep(
    string TestId, List<byte[]> Starts, int Pieces, int StepsPerPiece, ProcessorSpeed? Result = null, long FirstStep = 0);

/// <summary>The round's work is done: <see cref="ProcessorWork.Fingerprint"/> of the answers, which follow.</summary>
public record ProcessorTestDone(byte[] Fingerprint);

/// <summary>What <see cref="ProcessorWork.Run"/> returned for each start, in the same order.</summary>
public record ProcessorTestAnswer(List<byte[]> States);
