namespace FractalsDesktopMultiOS;

/// <summary>
/// Defines a contract for subdividing and rasterizing a Sierpinski triangle fractal onto a 2D pixel canvas.
/// </summary>
public interface IFractalTriangleSubdivider
{
    /// <summary>
    /// Renders a Sierpinski triangle defined by three vertices onto the supplied pixel canvas.
    /// </summary>
    /// <param name="canvas">Target 2D RGBA pixel canvas.</param>
    /// <param name="top">Top triangle vertex in canvas pixel coordinates.</param>
    /// <param name="left">Bottom-left triangle vertex in canvas pixel coordinates.</param>
    /// <param name="right">Bottom-right triangle vertex in canvas pixel coordinates.</param>
    /// <param name="depth">Maximum recursion depth for triangle subdivision.</param>
    /// <param name="paletteIndex">Zero-based color palette index used to shade generated triangles.</param>
    /// <returns>The total number of leaf triangles or elements drawn.</returns>
    int RenderTriangle(IFractalPixelCanvas canvas, PointD top, PointD left, PointD right, int depth, int paletteIndex);
}
