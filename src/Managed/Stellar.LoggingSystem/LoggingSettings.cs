using Stellar.Kernel.FileSystem;
using Stellar.Kernel.LoggingSystem;
using Stellar.Kernel.Settings;

namespace Stellar.LoggingSystem;

/// <summary>
/// The settings of logging: the <c>Runtime</c> section of <c>Stellar.LoggingSystem.stellar.project</c>, baked into the
/// module, or what the game gives this module (<c>--stellar:Stellar.LoggingSystem:Path=logs/game.log</c>). Every
/// setting may be missing.
/// </summary>
/// <remarks>A value that cannot be read is told in <see cref="OptionSet.Problems"/> and left at its default: a typing
/// error in the settings of logging never stops an engine.</remarks>
public sealed class LoggingSettings
    : OptionSet
{
    /// <summary>
    /// Gets the least serious level the console shows.
    /// </summary>
    [Option(Description = "The least serious level the console shows")]
    public LogLevel Level { get; } = LogLevel.Debug;

    /// <summary>
    /// Gets the least serious level the file keeps.
    /// </summary>
    [Option(Description = "The least serious level the file keeps")]
    public LogLevel FileLevel { get; } = LogLevel.Info;

    /// <summary>
    /// Gets the file of the log as it was given: <c>domain://path</c> in the file system of the engine, or a path on
    /// the disk, relative to the application; none by default.
    /// </summary>
    [Option(Description = "The file of the log: domain://path, or a path on the disk relative to the application")]
    public string? Path { get; } = null;

    /// <summary>
    /// Gets the file of the log in the file system of the engine, if <see cref="Path"/> is <c>domain://path</c>.
    /// </summary>
    public FilePath? EnginePath { get; private set; }

    /// <summary>
    /// Gets the full path of the file of the log on the disk, if <see cref="Path"/> is a path of the disk.
    /// </summary>
    public string? DiskPath { get; private set; }

    /// <inheritdoc />
    protected override void OnRead()
    {
        if (Path is not { } text)
        {
            return;
        }

        if (text.Contains(FilePath.DomainSeparator, StringComparison.Ordinal))
        {
            if (FilePath.TryParse(text, out FilePath path) && !path.IsRoot)
            {
                EnginePath = path;
            }
            else
            {
                AddProblem($"{nameof(Path)}: '{text}' is not the path of a file, expected domain://path");
            }

            return;
        }

        try
        {
            string full = System.IO.Path.GetFullPath(text, AppContext.BaseDirectory);
            if (System.IO.Path.GetFileName(full).Length > 0)
            {
                DiskPath = full;
            }
            else
            {
                AddProblem($"{nameof(Path)}: '{text}' is a folder, expected a file");
            }
        }
        catch (Exception exception)
            when (exception is ArgumentException
                      or NotSupportedException
                      or PathTooLongException)
        {
            AddProblem($"{nameof(Path)}: '{text}' is not a path: {exception.Message}");
        }
    }
}
