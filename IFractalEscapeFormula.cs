namespace FractalsDesktopMultiOS;

/// <summary>
/// Defines an escape-time fractal iteration contract for evaluating complex-plane coordinates.
/// </summary>
public interface IFractalEscapeFormula
{
    /// <summary>
    /// Gets the human-readable name of the escape-time fractal formula.
    /// </summary>
    string Name { get; }

    /// <summary>
    /// Gets the squared escape radius threshold used to detect divergence.
    /// </summary>
    double EscapeRadiusSquared { get; }

    /// <summary>
    /// Computes the number of iterations before the point diverges, or <paramref name="maxIterations"/> if bounded.
    /// </summary>
    /// <param name="real">The real-axis coordinate on the complex plane.</param>
    /// <param name="imaginary">The imaginary-axis coordinate on the complex plane.</param>
    /// <param name="maxIterations">The upper iteration limit.</param>
    /// <returns>The iteration count in the range [0, <paramref name="maxIterations"/>].</returns>
    int ComputeIterations(double real, double imaginary, int maxIterations);
}
