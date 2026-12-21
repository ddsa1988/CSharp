using Avalonia.Svg.Skia;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace HangmanGame.ViewModels;

internal partial class MainViewModel : ViewModelBase {
    private readonly HomePageViewModel _homePage = new();
    private readonly GamePageViewModel _gamePage = new();

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(SidebarMenuImage))]
    public partial bool IsSidebarMenuExpanded { get; private set; } = true;

    public SvgImage SidebarMenuImage => new SvgImage() {
        Source = SvgSource.Load(
            $"avares://{nameof(HangmanGame)}/Assets/Images/{(IsSidebarMenuExpanded ? "logo" : "icon")}.svg")
    };

    public bool IsHomeButtonActive => CurrentPage == _homePage;

    public bool IsGameButtonActive => CurrentPage == _gamePage;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsHomeButtonActive))]
    [NotifyPropertyChangedFor(nameof(IsGameButtonActive))]
    public partial ViewModelBase? CurrentPage { get; private set; }

    public MainViewModel() {
        GoToHomePage();
    }

    [RelayCommand]
    private void SidebarMenuResize() {
        IsSidebarMenuExpanded = !IsSidebarMenuExpanded;
    }

    [RelayCommand]
    private void GoToHomePage() {
        CurrentPage = _homePage;
    }

    [RelayCommand]
    private void GoToGamePage() {
        CurrentPage = _gamePage;
    }
}