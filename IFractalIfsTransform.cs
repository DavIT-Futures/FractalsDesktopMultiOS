namespace FractalsDesktopMultiOS;

/// <summary>
/// Defines a contract for an affine Iterated Function System (IFS) transformation step used by point-cloud fractals
/// such as Barnsley Fern and Chaos Game attractors.
/// </summary>
public interface IFractalIfsTransform
{
    /// <summary>
    /// Gets the selection probability weight in the range (0, 1] for this affine transformation.
    /// </summary>
    double Probability { get; }

    /// <summary>
    /// Applies the affine transformation to the supplied 2D point and returns the transformed coordinates.
    /// </summary>
    /// <param name="point">Input point in fractal coordinate space.</param>
    /// <returns>The transformed 2D point.</returns>
    PointD Apply(PointD point);
}
