namespace FractalsDesktopMultiOS;

/// <summary>
/// Defines a fractal rendering contract that populates a 32-bit BGRA pixel buffer.
/// </summary>
public interface IFractalRenderer
{
    /// <summary>
    /// Gets the human-readable display name of the fractal renderer.
    /// </summary>
    string Name { get; }

    /// <summary>
    /// Renders the fractal into the provided BGRA8888 pixel buffer.
    /// </summary>
    /// <param name="pixels">Destination 32-bit BGRA pixel buffer of length <c>width * height * 4</c>.</param>
    /// <param name="width">Canvas width in pixels.</param>
    /// <param name="height">Canvas height in pixels.</param>
    /// <returns>The number of rendered elements or evaluated pixels.</returns>
    int Render(byte[] pixels, int width, int height);
}
