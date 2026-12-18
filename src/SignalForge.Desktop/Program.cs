using System.Windows;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using SignalForge.Desktop.Hosting;
using SignalForge.Desktop.Services;
using SignalForge.Desktop.Views;

namespace SignalForge.Desktop;

/// <summary>
/// Application entry point and lifetime coordinator.
/// </summary>
/// <remarks>
/// <para>Startup and shutdown sequence:</para>
/// <list type="number">
/// <item>Build the generic host (configuration, logging, DI container).</item>
/// <item>Start the host: validate options and run hosted services. Failure aborts before any window exists.</item>
/// <item>Create the WPF <see cref="System.Windows.Application"/>, install global exception handlers, and run the
/// dispatcher loop with the DI-constructed main window.</item>
/// <item>After the window closes, stop the host (cancelling background work) and dispose the container.</item>
/// </list>
/// </remarks>
internal static partial class Program
{
    /// <summary>Upper bound on how long hosted services may take to stop gracefully.</summary>
    private static readonly TimeSpan s_shutdownTimeout = TimeSpan.FromSeconds(5);

    /// <summary>
    /// WPF requires the UI thread to be a single-threaded apartment (STA) because many of its
    /// components (clipboard, drag-and-drop, COM-based dialogs) are apartment-threaded COM objects.
    /// </summary>
    [STAThread]
    private static int Main(string[] args)
    {
        using IHost host = AppHost.Build(args);
        ILogger logger = host.Services.GetRequiredService<ILoggerFactory>().CreateLogger(typeof(Program).FullName!);

        try
        {
            // No SynchronizationContext is installed yet, so blocking here cannot deadlock.
            host.Start();
        }
        catch (Exception ex)
        {
            LogStartupFailed(logger, ex);
            MessageBox.Show(
                $"SignalForge could not start.\n\n{ex.Message}\n\nSee the application log for details.",
                "SignalForge — Startup Error",
                MessageBoxButton.OK,
                MessageBoxImage.Error);
            return 1;
        }

        var app = new App();
        app.InitializeComponent();
        host.Services.GetRequiredService<GlobalExceptionHandler>().Register(app);

        int exitCode = app.Run(host.Services.GetRequiredService<MainWindow>());

        // This thread still carries WPF's DispatcherSynchronizationContext, but its dispatcher
        // loop has ended. Awaiting StopAsync here could post a continuation to a dispatcher that
        // will never run it (deadlock). Task.Run moves the wait to a thread-pool thread with no
        // synchronization context.
        Task.Run(() => host.StopAsync(s_shutdownTimeout)).GetAwaiter().GetResult();
        LogShutdownComplete(logger, exitCode);
        return exitCode;
    }

    [LoggerMessage(EventId = 1001, Level = LogLevel.Critical, Message = "Application startup failed")]
    private static partial void LogStartupFailed(ILogger logger, Exception exception);

    [LoggerMessage(EventId = 1002, Level = LogLevel.Information, Message = "Application shut down with exit code {ExitCode}")]
    private static partial void LogShutdownComplete(ILogger logger, int exitCode);
}
