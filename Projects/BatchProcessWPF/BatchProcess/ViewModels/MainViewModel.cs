using System.Collections.Generic;
using Avalonia.Svg.Skia;
using BatchProcess.Enums;
using BatchProcess.Factories;
using BatchProcess.Models;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SvgImage = Avalonia.Svg.Skia.SvgImage;

namespace BatchProcess.ViewModels;

internal partial class MainViewModel : ViewModelBase {
    private readonly PageFactory _pageFactory;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(SidebarMenuImage))]
    public partial bool IsSidebarMenuExpanded { get; private set; } = true;

    [ObservableProperty] public partial PageViewModel? CurrentPage { get; private set; }

    public SvgImage SidebarMenuImage => new() {
        Source = SvgSource.Load(
            $"avares://{nameof(BatchProcess)}/Assets/Images/{(IsSidebarMenuExpanded ? "logo" : "icon")}.svg"),
    };

    public IEnumerable<SidebarButton> SidebarButtons { get; } = ButtonFactory.GetSidebarButtons();

    public MainViewModel(PageFactory pageFactory) {
        _pageFactory = pageFactory;

        GoToPage(PageNames.Home);
    }

    [RelayCommand]
    private void SidebarMenuResize() {
        IsSidebarMenuExpanded = !IsSidebarMenuExpanded;
    }

    [RelayCommand]
    private void GoToPage(PageNames pageName) {
        CurrentPage = _pageFactory.GetPageViewModel(pageName);

        foreach (SidebarButton button in SidebarButtons) {
            button.IsSelected = button.Page == CurrentPage.PageName;
        }
    }
}