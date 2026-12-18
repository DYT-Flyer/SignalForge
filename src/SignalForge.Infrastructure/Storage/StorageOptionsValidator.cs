using Microsoft.Extensions.Options;

namespace SignalForge.Infrastructure.Storage;

/// <summary>
/// Validates <see cref="StorageOptions"/>.
/// </summary>
public sealed class StorageOptionsValidator : IValidateOptions<StorageOptions>
{
    /// <inheritdoc/>
    public ValidateOptionsResult Validate(string? name, StorageOptions options)
    {
        ArgumentNullException.ThrowIfNull(options);

        if (string.IsNullOrWhiteSpace(options.DataDirectory))
        {
            return ValidateOptionsResult.Success;
        }

        // A relative path would resolve against the process working directory, which differs
        // between launching from Explorer, a shortcut, or a terminal. Require an absolute path.
        if (options.DataDirectory.AsSpan().IndexOfAny(Path.GetInvalidPathChars()) >= 0
            || !Path.IsPathFullyQualified(options.DataDirectory))
        {
            return ValidateOptionsResult.Fail(
                $"{StorageOptions.SectionName}:{nameof(StorageOptions.DataDirectory)} must be an absolute directory path (was '{options.DataDirectory}').");
        }

        return ValidateOptionsResult.Success;
    }
}
