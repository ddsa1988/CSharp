using System.Collections.Generic;
using Avalonia.Svg.Skia;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using HangmanGame.Enums;
using HangmanGame.Factories;
using HangmanGame.Models;

namespace HangmanGame.ViewModels;

internal partial class MainViewModel : ViewModelBase {
    private readonly PageFactory _pageFactory = new();

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(SidebarMenuImage))]
    public partial bool IsSidebarMenuExpanded { get; private set; } = true;

    [ObservableProperty] public partial PageViewModel CurrentPage { get; private set; }

    public SvgImage SidebarMenuImage => new() {
        Source = SvgSource.Load(
            $"avares://{nameof(HangmanGame)}/Assets/Images/{(IsSidebarMenuExpanded ? "logo" : "icon")}.svg")
    };

    public IEnumerable<SidebarButton> SidebarButtons { get; } = [
        new() { Title = nameof(PageNames.Home), Icon = "\ue2c2", Page = PageNames.Home, IsSelected = false },
        new() { Title = nameof(PageNames.Game), Icon = "\ue26e", Page = PageNames.Game, IsSelected = false },
    ];

    public MainViewModel() {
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