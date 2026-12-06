namespace ToolsCore.Forms.Problems;

/// <summary>
/// Akcia nad problemom z panela Problemy (Prejst na miesto, Opravit).
/// </summary>
/// <param name="row">vybrany problem</param>
public sealed class ProblemEventArgs(IProblemRow row) : EventArgs
{
    /// <summary>
    /// Vybrany problem.
    /// </summary>
    public IProblemRow Row { get; } = row;
}
