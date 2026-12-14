using Avalonia.Svg.Skia;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SvgImage = Avalonia.Svg.Skia.SvgImage;

namespace BatchProcess.ViewModels;

internal partial class MainViewModel : ViewModelBase {
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(SidebarMenuImage))]
    public partial bool IsSidebarMenuExpanded { get; private set; } = true;

    public SvgImage SidebarMenuImage => new SvgImage() {
        Source = SvgSource.Load(
            $"avares://{nameof(BatchProcess)}/Assets/Images/{(IsSidebarMenuExpanded ? "logo" : "icon")}.svg"),
    };

    [RelayCommand]
    private void SidebarMenuResize() {
        IsSidebarMenuExpanded = !IsSidebarMenuExpanded;
    }
}