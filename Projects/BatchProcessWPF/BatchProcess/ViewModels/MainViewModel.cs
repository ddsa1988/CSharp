using System;
using System.Collections.Generic;
using Avalonia.Svg.Skia;
using BatchProcess.Enums;
using BatchProcess.Models;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SvgImage = Avalonia.Svg.Skia.SvgImage;

namespace BatchProcess.ViewModels;

internal partial class MainViewModel : ViewModelBase {
    private readonly HomePageViewModel _homePage = new();
    private readonly ProcessPageViewModel _processPage = new();
    private readonly ActionsPageViewModel _actionsPage = new();
    private readonly MacrosPageViewModel _macrosPage = new();
    private readonly ReportPageViewModel _reportPage = new();
    private readonly HistoryPageViewModel _historyPage = new();
    private readonly ConfigPageViewModel _configPage = new();

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(SidebarMenuImage))]
    public partial bool IsSidebarMenuExpanded { get; private set; } = true;

    [ObservableProperty] public partial ViewModelBase? CurrentPage { get; private set; }

    public PageNames SelectedPage { get; private set; }

    public SvgImage SidebarMenuImage => new() {
        Source = SvgSource.Load(
            $"avares://{nameof(BatchProcess)}/Assets/Images/{(IsSidebarMenuExpanded ? "logo" : "icon")}.svg"),
    };

    public IEnumerable<SidebarButton> SidebarButtons { get; } = [
        new() { Title = nameof(PageNames.Home), Icon = "\ue2c2", Page = PageNames.Home, IsSelected = false },
        new() { Title = nameof(PageNames.Process), Icon = "\ue346", Page = PageNames.Process, IsSelected = false },
        new() { Title = nameof(PageNames.Actions), Icon = "\ue7f2", Page = PageNames.Actions, IsSelected = false },
        new() { Title = nameof(PageNames.Macros), Icon = "\ue3ee", Page = PageNames.Macros, IsSelected = false },
        new() { Title = nameof(PageNames.Report), Icon = "\ueb7a", Page = PageNames.Report, IsSelected = false },
        new() { Title = nameof(PageNames.History), Icon = "\ue03a", Page = PageNames.History, IsSelected = false }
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
        SelectedPage = pageName;

        CurrentPage = SelectedPage switch {
            PageNames.Home => _homePage,
            PageNames.Process => _processPage,
            PageNames.Actions => _actionsPage,
            PageNames.Macros => _macrosPage,
            PageNames.Report => _reportPage,
            PageNames.History => _historyPage,
            PageNames.Configuration => _configPage,
            _ => throw new ArgumentOutOfRangeException(nameof(pageName)),
        };

        foreach (SidebarButton button in SidebarButtons) {
            button.IsSelected = button.Page == SelectedPage;
        }
    }
}