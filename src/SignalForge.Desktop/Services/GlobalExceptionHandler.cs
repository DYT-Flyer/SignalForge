using System.Windows;
using System.Windows.Threading;
using Microsoft.Extensions.Logging;
using SignalForge.Core.Exceptions;

namespace SignalForge.Desktop.Services;

/// <summary>
/// Last-chance handling for exceptions that escape normal error handling.
/// </summary>
/// <remarks>
/// Three distinct mechanisms surface unhandled exceptions in a WPF application:
/// <list type="bullet">
/// <item><see cref="System.Windows.Application.DispatcherUnhandledException"/>: thrown on the UI thread. Can be
/// marked handled to keep the application alive.</item>
/// <item><see cref="TaskScheduler.UnobservedTaskException"/>: a faulted <see cref="Task"/> was
/// garbage-collected without its exception ever being observed.</item>
/// <item><see cref="AppDomain.UnhandledException"/>: thrown on any other thread. The process
/// terminates after the event; it can only be logged.</item>
/// </list>
/// Every path logs full diagnostics; the user sees a short, non-technical message.
/// </remarks>
internal sealed partial class GlobalExceptionHandler
{
    private readonly ILogger<GlobalExceptionHandler> _logger;

    /// <summary>Initializes a new instance of the <see cref="GlobalExceptionHandler"/> class.</summary>
    /// <param name="logger">The logger.</param>
    public GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger)
    {
        _logger = logger;
    }

    /// <summary>Subscribes to the global exception events.</summary>
    /// <param name="application">The WPF application instance.</param>
    public void Register(System.Windows.Application application)
    {
        ArgumentNullException.ThrowIfNull(application);
        application.DispatcherUnhandledException += OnDispatcherUnhandledException;
        TaskScheduler.UnobservedTaskException += OnUnobservedTaskException;
        AppDomain.CurrentDomain.UnhandledException += OnAppDomainUnhandledException;
    }

    private void OnDispatcherUnhandledException(object sender, DispatcherUnhandledExceptionEventArgs e)
    {
        LogUiThreadException(e.Exception);

        // Domain exceptions carry messages written for users; anything else is a defect,
        // so the user gets a generic message and the details go to the log.
        string message = e.Exception is SignalForgeException
            ? e.Exception.Message
            : "An unexpected error occurred. The details have been written to the application log.";

        MessageBox.Show(message, "SignalForge", MessageBoxButton.OK, MessageBoxImage.Error);

        // Keep running: the failed operation is abandoned, but the user can save work or retry.
        e.Handled = true;
    }

    private void OnUnobservedTaskException(object? sender, UnobservedTaskExceptionEventArgs e)
    {
        LogUnobservedTaskException(e.Exception);
        e.SetObserved();
    }

    private void OnAppDomainUnhandledException(object sender, UnhandledExceptionEventArgs e)
    {
        if (e.ExceptionObject is Exception exception)
        {
            LogFatalException(exception, e.IsTerminating);
        }
    }

    [LoggerMessage(EventId = 1101, Level = LogLevel.Error, Message = "Unhandled exception on the UI thread")]
    private partial void LogUiThreadException(Exception exception);

    [LoggerMessage(EventId = 1102, Level = LogLevel.Error, Message = "Unobserved task exception")]
    private partial void LogUnobservedTaskException(Exception exception);

    [LoggerMessage(EventId = 1103, Level = LogLevel.Critical, Message = "Unhandled exception on a background thread (terminating: {IsTerminating})")]
    private partial void LogFatalException(Exception exception, bool isTerminating);
}
