using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using Microsoft.Win32;
using PES13Arena.Launcher.Commands;
using PES13Arena.Launcher.Models;
using PES13Arena.Launcher.Services;

namespace PES13Arena.Launcher.ViewModels;

public sealed class MainViewModel : INotifyPropertyChanged
{
    private readonly AppSettings _settings;
    private readonly SettingsService _settingsService;
    private readonly GameDiscoveryService _gameDiscovery = new();
    private readonly HostsDiagnosticService _hostsDiagnostic = new();
    private GameValidationResult? _gameResult;
    private string _currentPage = "Dashboard";
    private string _activityMessageKey = "HostsDiagnosticIdle";
    private int _hostsMatchCount;
    private bool _isCheckingGame;
    private string _lastCheckedText = ResourceText.Get("NeverChecked");
    private FlowDirection _flowDirection;

    public MainViewModel(AppSettings settings, SettingsService settingsService)
    {
        _settings = settings;
        _settingsService = settingsService;
        _flowDirection = IsDari ? FlowDirection.RightToLeft : FlowDirection.LeftToRight;

        NavigateDashboardCommand = new RelayCommand(() => Navigate("Dashboard"));
        NavigateOnlineCommand = new RelayCommand(() => Navigate("Online"));
        NavigatePatchCommand = new RelayCommand(() => Navigate("Patch"));
        NavigateSettingsCommand = new RelayCommand(() => Navigate("Settings"));
        ToggleThemeCommand = new RelayCommand(ToggleTheme);
        ToggleLanguageCommand = new RelayCommand(ToggleLanguage);
        SelectGameFileCommand = new RelayCommand(SelectGameFile);
        RefreshGameCommand = new AsyncRelayCommand(RefreshGameStateAsync);
        LaunchGameCommand = new RelayCommand(LaunchGame, () => CanLaunch);
        CheckHostsCommand = new AsyncRelayCommand(CheckHostsAsync);
        ShowPatchInfoCommand = new RelayCommand(() => MessageBox.Show(ResourceText.Get("PatchUnavailableMessage"), ResourceText.Get("PatchCardTitle"), MessageBoxButton.OK, MessageBoxImage.Information));
        CheckLauncherUpdateCommand = new RelayCommand(() => MessageBox.Show(ResourceText.Get("LauncherUpdateUnavailableMessage"), ResourceText.Get("LauncherUpdateTitle"), MessageBoxButton.OK, MessageBoxImage.Information));
        ToggleReducedEffectsCommand = new RelayCommand(ToggleReducedEffects);
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    public ICommand NavigateDashboardCommand { get; }
    public ICommand NavigateOnlineCommand { get; }
    public ICommand NavigatePatchCommand { get; }
    public ICommand NavigateSettingsCommand { get; }
    public ICommand ToggleThemeCommand { get; }
    public ICommand ToggleLanguageCommand { get; }
    public ICommand SelectGameFileCommand { get; }
    public ICommand RefreshGameCommand { get; }
    public ICommand LaunchGameCommand { get; }
    public ICommand CheckHostsCommand { get; }
    public ICommand ShowPatchInfoCommand { get; }
    public ICommand CheckLauncherUpdateCommand { get; }
    public ICommand ToggleReducedEffectsCommand { get; }

    public string CurrentPage
    {
        get => _currentPage;
        private set
        {
            if (!SetProperty(ref _currentPage, value)) return;
            OnPropertyChanged(nameof(IsDashboard));
            OnPropertyChanged(nameof(IsOnline));
            OnPropertyChanged(nameof(IsPatch));
            OnPropertyChanged(nameof(IsSettings));
        }
    }

    public bool IsDashboard => CurrentPage == "Dashboard";
    public bool IsOnline => CurrentPage == "Online";
    public bool IsPatch => CurrentPage == "Patch";
    public bool IsSettings => CurrentPage == "Settings";

    public FlowDirection AppFlowDirection
    {
        get => _flowDirection;
        private set => SetProperty(ref _flowDirection, value);
    }

    public bool IsDari => string.Equals(_settings.Language, "Dari", StringComparison.OrdinalIgnoreCase);
    public bool IsDarkTheme => string.Equals(_settings.Theme, "Dark", StringComparison.OrdinalIgnoreCase);
    public bool ReduceEffects => _settings.ReduceEffects;
    public bool CanLaunch => _gameResult?.IsValid == true;
    public bool IsCheckingGame
    {
        get => _isCheckingGame;
        private set
        {
            if (SetProperty(ref _isCheckingGame, value))
            {
                OnPropertyChanged(nameof(GameStatusText));
                OnPropertyChanged(nameof(GameStatusBrush));
            }
        }
    }
    public bool CanUpdatePatch => false;
    public bool IsOfficialWebsiteConfigured => false;
    public double HeroWatermarkOpacity => ReduceEffects ? 0.12 : 0.42;
    public Brush HeroBackgroundBrush => (Brush)Application.Current.FindResource(ReduceEffects ? "SurfaceBrush" : "HeroGlassBrush");

    public string GamePathDisplay => string.IsNullOrWhiteSpace(_settings.GamePath) ? ResourceText.Get("PathNotSet") : _settings.GamePath!;
    public string GameStatusText => ResourceText.Get(IsCheckingGame ? "CheckingGame" : _gameResult?.StatusKey ?? "GameNotSelected");
    public Brush GameStatusBrush => (Brush)Application.Current.FindResource(
        IsCheckingGame ? "MutedTextBrush" : CanLaunch ? "SuccessBrush" : "WarningBrush");
    public string PatchStatusText => ResourceText.Get("PatchUnknown");
    public string ServerStatusText => ResourceText.Get("ServerUnverified");
    public string ServerMessage => ResourceText.Get("ServerUnverifiedBody");
    public string ActivityMessage => _activityMessageKey == "HostsMatchesFound"
        ? $"{ResourceText.Get(_activityMessageKey)} ({_hostsMatchCount})"
        : ResourceText.Get(_activityMessageKey);
    public string LastCheckedText
    {
        get => _lastCheckedText;
        private set => SetProperty(ref _lastCheckedText, value);
    }
    public string ExecutableDisplay => _gameResult?.ExecutablePath is { } path && File.Exists(path) ? "pes2013.exe" : "N/A";
    public string ExecutableVersionDisplay => _gameResult?.ExecutableVersion is { Length: > 0 } version ? version : "N/A";
    public string ThemeButtonText => ResourceText.Get(IsDarkTheme ? "LightTheme" : "DarkTheme");
    public string LanguageButtonText => IsDari ? "EN" : "دری";

    public async Task InitializeAsync()
    {
        try
        {
            if (string.IsNullOrWhiteSpace(_settings.GamePath))
            {
                var discoveredPath = await Task.Run(_gameDiscovery.Discover);
                if (!string.IsNullOrWhiteSpace(discoveredPath))
                {
                    _settings.GamePath = discoveredPath;
                    _settingsService.Save(_settings);
                    OnPropertyChanged(nameof(GamePathDisplay));
                }
            }
        }
        catch (Exception ex)
        {
            LoggingService.Log(ex, "MainViewModel.InitializeAsync");
        }

        await RefreshGameStateAsync();
    }

    private async Task RefreshGameStateAsync()
    {
        IsCheckingGame = true;
        try
        {
            var configuredPath = _settings.GamePath;
            var result = await Task.Run(() => _gameDiscovery.Validate(configuredPath));
            _gameResult = result;
        }
        catch (Exception ex)
        {
            LoggingService.Log(ex, "MainViewModel.RefreshGameStateAsync");
            _gameResult = new GameValidationResult(false, _settings.GamePath, null, "GameCheckError", null, ex.Message);
        }
        finally
        {
            LastCheckedText = DateTime.Now.ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture);
            IsCheckingGame = false;
            OnPropertyChanged(nameof(ExecutableDisplay));
            OnPropertyChanged(nameof(ExecutableVersionDisplay));
            OnPropertyChanged(nameof(CanLaunch));
            (LaunchGameCommand as RelayCommand)?.NotifyCanExecuteChanged();
        }
    }

    private void SelectGameFile()
    {
        var dialog = new OpenFileDialog
        {
            Title = IsDari ? "فایل اصلی PES 2013 را انتخاب کن" : "Select the PES 2013 executable",
            Filter = "PES 2013 executable (pes2013.exe)|pes2013.exe|Executable files (*.exe)|*.exe",
            CheckFileExists = true,
            Multiselect = false,
            FileName = "pes2013.exe"
        };

        if (!string.IsNullOrWhiteSpace(_settings.GamePath) && Directory.Exists(_settings.GamePath))
            dialog.InitialDirectory = _settings.GamePath;

        if (dialog.ShowDialog() != true) return;

        _settings.GamePath = Path.GetDirectoryName(dialog.FileName);
        _settingsService.Save(_settings);
        OnPropertyChanged(nameof(GamePathDisplay));
        _ = RefreshGameStateAsync();
    }

    private void LaunchGame()
    {
        if (!CanLaunch || string.IsNullOrWhiteSpace(_gameResult?.ExecutablePath)) return;

        try
        {
            Process.Start(new ProcessStartInfo
            {
                FileName = _gameResult.ExecutablePath,
                WorkingDirectory = _gameResult.InstallPath ?? Environment.CurrentDirectory,
                UseShellExecute = true
            });
        }
        catch (Exception ex)
        {
            LoggingService.Log(ex, "MainViewModel.LaunchGame");
            MessageBox.Show(ResourceText.Get("LaunchErrorBody"), ResourceText.Get("LaunchErrorTitle"), MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private async Task CheckHostsAsync()
    {
        var result = await Task.Run(_hostsDiagnostic.InspectReadOnly);
        if (!result.Succeeded)
        {
            _activityMessageKey = "HostsUnavailable";
            _hostsMatchCount = 0;
        }
        else if (result.MatchingEntries == 0)
        {
            _activityMessageKey = "HostsNoMatches";
            _hostsMatchCount = 0;
        }
        else
        {
            _activityMessageKey = "HostsMatchesFound";
            _hostsMatchCount = result.MatchingEntries;
        }
        OnPropertyChanged(nameof(ActivityMessage));
    }

    private void ToggleTheme()
    {
        _settings.Theme = IsDarkTheme ? "Light" : "Dark";
        ThemeManager.Apply(_settings.Theme);
        _settingsService.Save(_settings);
        OnPropertyChanged(nameof(IsDarkTheme));
        OnPropertyChanged(nameof(ThemeButtonText));
        OnPropertyChanged(nameof(HeroBackgroundBrush));
        OnPropertyChanged(nameof(GameStatusBrush));
    }

    private void ToggleLanguage()
    {
        _settings.Language = IsDari ? "English" : "Dari";
        LocalizationManager.Apply(_settings.Language);
        AppFlowDirection = IsDari ? FlowDirection.RightToLeft : FlowDirection.LeftToRight;
        _settingsService.Save(_settings);
        OnPropertyChanged(nameof(IsDari));
        OnPropertyChanged(nameof(LanguageButtonText));
        OnPropertyChanged(nameof(GamePathDisplay));
        OnPropertyChanged(nameof(GameStatusText));
        OnPropertyChanged(nameof(PatchStatusText));
        OnPropertyChanged(nameof(ServerStatusText));
        OnPropertyChanged(nameof(ServerMessage));
        OnPropertyChanged(nameof(ThemeButtonText));
        OnPropertyChanged(nameof(ActivityMessage));
    }

    private void ToggleReducedEffects()
    {
        _settings.ReduceEffects = !_settings.ReduceEffects;
        _settingsService.Save(_settings);
        OnPropertyChanged(nameof(ReduceEffects));
        OnPropertyChanged(nameof(HeroWatermarkOpacity));
        OnPropertyChanged(nameof(HeroBackgroundBrush));
    }

    private void Navigate(string page) => CurrentPage = page;

    private bool SetProperty<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
    {
        if (EqualityComparer<T>.Default.Equals(field, value)) return false;
        field = value;
        OnPropertyChanged(propertyName);
        return true;
    }

    private void OnPropertyChanged([CallerMemberName] string? propertyName = null) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}
