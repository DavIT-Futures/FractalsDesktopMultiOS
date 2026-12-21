namespace FractalsDesktopMultiOS;

/// <summary>
/// Defines a contract describing the valid primary parameter range and stepping configuration for a fractal method.
/// </summary>
public interface IFractalParameterBounds
{
    /// <summary>
    /// Gets the human-readable label for the primary parameter control (for example, recursion depth or max iterations).
    /// </summary>
    string ParameterLabel { get; }

    /// <summary>
    /// Gets the inclusive minimum allowed value for the primary parameter.
    /// </summary>
    double Minimum { get; }

    /// <summary>
    /// Gets the inclusive maximum allowed value for the primary parameter.
    /// </summary>
    double Maximum { get; }

    /// <summary>
    /// Gets the recommended default value applied when the current value is out of range.
    /// </summary>
    double DefaultValue { get; }

    /// <summary>
    /// Gets the step increment used when adjusting the primary parameter.
    /// </summary>
    double TickFrequency { get; }

    /// <summary>
    /// Gets a value indicating whether input values should snap to multiples of <see cref="TickFrequency"/>.
    /// </summary>
    bool SnapToTicks { get; }
}
