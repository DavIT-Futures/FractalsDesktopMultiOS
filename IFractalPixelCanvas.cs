using Avalonia.Media;

namespace FractalsDesktopMultiOS;

/// <summary>
/// Defines a contract for an addressable 2D RGBA pixel canvas used by fractal rendering algorithms.
/// </summary>
public interface IFractalPixelCanvas
{
    /// <summary>
    /// Gets the canvas width in pixels.
    /// </summary>
    int Width { get; }

    /// <summary>
    /// Gets the canvas height in pixels.
    /// </summary>
    int Height { get; }

    /// <summary>
    /// Fills the entire canvas with the specified background color.
    /// </summary>
    /// <param name="color">The fill color.</param>
    void Fill(Color color);

    /// <summary>
    /// Sets the pixel at the specified integer coordinates if it lies within canvas bounds.
    /// </summary>
    /// <param name="x">Zero-based horizontal pixel coordinate.</param>
    /// <param name="y">Zero-based vertical pixel coordinate.</param>
    /// <param name="color">The pixel color to write.</param>
    void SetPixel(int x, int y, Color color);
}
