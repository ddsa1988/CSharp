using Avalonia.Svg.Skia;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SvgImage = Avalonia.Svg.Skia.SvgImage;

namespace BatchProcess.ViewModels;

internal partial class MainViewModel : ViewModelBase {
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(SidebarMenuImage))]
    public partial bool IsSidebarMenuExpanded { get; private set; } = true;

    [ObservableProperty] public partial ViewModelBase? CurrentPage { get; private set; }

    private readonly HomePageViewModel _homePage = new();
    private readonly ProcessPageViewModel _processPage = new();

    public SvgImage SidebarMenuImage => new SvgImage() {
        Source = SvgSource.Load(
            $"avares://{nameof(BatchProcess)}/Assets/Images/{(IsSidebarMenuExpanded ? "logo" : "icon")}.svg"),
    };

    public MainViewModel() {
        CurrentPage = _homePage;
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
    private void GoToProcessPage() {
        CurrentPage = _processPage;
    }
}