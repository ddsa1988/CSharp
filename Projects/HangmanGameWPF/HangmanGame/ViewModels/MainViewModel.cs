using Avalonia.Svg.Skia;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace HangmanGame.ViewModels;

internal partial class MainViewModel : ViewModelBase {
    [ObservableProperty] private bool _isSidebarMenuExpanded = true;

    public SvgImage SidebarMenuImage => new SvgImage() {
        Source = SvgSource.Load($"avares://{nameof(HangmanGame)}/Assets/Images/logo.svg")
    };

    [RelayCommand]
    private void SidebarMenuResize() {
        IsSidebarMenuExpanded = !IsSidebarMenuExpanded;
    }
}