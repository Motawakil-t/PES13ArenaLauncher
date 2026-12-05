using System.Windows;
using System.Windows.Threading;
using PES13Arena.Launcher.Models;
using PES13Arena.Launcher.Services;
using PES13Arena.Launcher.ViewModels;

namespace PES13Arena.Launcher;

public partial class App : Application
{
    private SettingsService? _settingsService;

    private void Application_Startup(object sender, StartupEventArgs e)
    {
        _settingsService = new SettingsService();
        var settings = _settingsService.Load();

        ThemeManager.Apply(settings.Theme);
        LocalizationManager.Apply(settings.Language);

        var viewModel = new MainViewModel(settings, _settingsService);
        var window = new MainWindow { DataContext = viewModel };
        MainWindow = window;
        window.Show();

        _ = viewModel.InitializeAsync();
    }

    private void Application_DispatcherUnhandledException(object sender, DispatcherUnhandledExceptionEventArgs e)
    {
        LoggingService.Log(e.Exception, "DispatcherUnhandledException");
        e.Handled = true;
        MessageBox.Show(
            ResourceText.Get("LaunchErrorBody"),
            ResourceText.Get("LaunchErrorTitle"),
            MessageBoxButton.OK,
            MessageBoxImage.Error);
    }

    protected override void OnStartup(StartupEventArgs e)
    {
        AppDomain.CurrentDomain.UnhandledException += (_, args) =>
        {
            if (args.ExceptionObject is Exception exception)
                LoggingService.Log(exception, "AppDomain.UnhandledException");
        };

        TaskScheduler.UnobservedTaskException += (_, args) =>
        {
            LoggingService.Log(args.Exception, "TaskScheduler.UnobservedTaskException");
            args.SetObserved();
        };

        base.OnStartup(e);
    }
}
