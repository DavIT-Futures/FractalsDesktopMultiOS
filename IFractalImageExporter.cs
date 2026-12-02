using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace FractalsDesktopMultiOS;

/// <summary>
/// Defines an asynchronous contract for exporting a rendered 32-bit BGRA fractal buffer to an image stream.
/// </summary>
public interface IFractalImageExporter
{
    /// <summary>
    /// Gets the default file extension produced by this exporter (for example, <c>.png</c>).
    /// </summary>
    string FileExtension { get; }

    /// <summary>
    /// Encodes and writes a 32-bit BGRA pixel buffer to the specified destination stream.
    /// </summary>
    /// <param name="pixels">Source 32-bit BGRA pixel buffer of length <c>width * height * 4</c>.</param>
    /// <param name="width">Image width in pixels.</param>
    /// <param name="height">Image height in pixels.</param>
    /// <param name="destination">Writable output stream receiving the encoded image bytes.</param>
    /// <param name="cancellationToken">Optional token used to cancel the export operation.</param>
    Task ExportAsync(byte[] pixels, int width, int height, Stream destination, CancellationToken cancellationToken = default);
}
