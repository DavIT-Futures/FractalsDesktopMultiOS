using System.Collections.Generic;

namespace FractalsDesktopMultiOS;

/// <summary>
/// Defines a contract for supplying named complex-plane viewport presets for a fractal family.
/// </summary>
public interface IFractalPresetProvider
{
    /// <summary>
    /// Gets the name of the fractal family associated with the presets (for example, <c>Mandelbrot</c> or <c>Julia</c>).
    /// </summary>
    string FractalName { get; }

    /// <summary>
    /// Returns the ordered collection of preset names available for this fractal family.
    /// </summary>
    IReadOnlyList<string> GetPresetNames();

    /// <summary>
    /// Attempts to retrieve the complex-plane parameters (<c>CenterX</c>, <c>CenterY</c>, <c>Width</c>) for a named preset.
    /// </summary>
    /// <param name="presetName">Display name of the preset to look up.</param>
    /// <param name="centerX">Real-axis center coordinate or Julia real constant.</param>
    /// <param name="centerY">Imaginary-axis center coordinate or Julia imaginary constant.</param>
    /// <param name="width">Horizontal span across the complex plane.</param>
    /// <returns><see langword="true"/> if the preset exists; otherwise <see langword="false"/>.</returns>
    bool TryGetPreset(string presetName, out double centerX, out double centerY, out double width);
}
