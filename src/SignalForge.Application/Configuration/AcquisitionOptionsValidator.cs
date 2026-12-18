using System.Globalization;
using Microsoft.Extensions.Options;
using SignalForge.Core.Signals;

namespace SignalForge.Application.Configuration;

/// <summary>
/// Validates <see cref="AcquisitionOptions"/>, reporting every violation at once so a user
/// editing configuration sees all problems rather than fixing them one at a time.
/// </summary>
public sealed class AcquisitionOptionsValidator : IValidateOptions<AcquisitionOptions>
{
    /// <inheritdoc/>
    public ValidateOptionsResult Validate(string? name, AcquisitionOptions options)
    {
        ArgumentNullException.ThrowIfNull(options);

        List<string> failures = [];
        const string Section = AcquisitionOptions.SectionName;

        if (!double.IsFinite(options.SampleRateHz)
            || options.SampleRateHz <= 0.0
            || options.SampleRateHz > AcquisitionOptions.MaximumSampleRateHz)
        {
            failures.Add(Format(
                $"{Section}:{nameof(options.SampleRateHz)} must be greater than 0 and at most {AcquisitionOptions.MaximumSampleRateHz} Hz (was {options.SampleRateHz})."));
        }

        if (options.BufferSize is < AcquisitionOptions.MinimumBufferSize or > AcquisitionOptions.MaximumBufferSize)
        {
            failures.Add(Format(
                $"{Section}:{nameof(options.BufferSize)} must be between {AcquisitionOptions.MinimumBufferSize} and {AcquisitionOptions.MaximumBufferSize} samples (was {options.BufferSize})."));
        }

        if (!FftSize.IsSupported(options.FftSize))
        {
            failures.Add(Format(
                $"{Section}:{nameof(options.FftSize)} must be one of {string.Join(", ", FftSize.SupportedLengths)} (was {options.FftSize})."));
        }

        if (options.TargetFrameRate is < AcquisitionOptions.MinimumFrameRate or > AcquisitionOptions.MaximumFrameRate)
        {
            failures.Add(Format(
                $"{Section}:{nameof(options.TargetFrameRate)} must be between {AcquisitionOptions.MinimumFrameRate} and {AcquisitionOptions.MaximumFrameRate} FPS (was {options.TargetFrameRate})."));
        }

        return failures.Count == 0 ? ValidateOptionsResult.Success : ValidateOptionsResult.Fail(failures);
    }

    private static string Format(FormattableString message) => message.ToString(CultureInfo.InvariantCulture);
}
