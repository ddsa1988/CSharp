using System;
using BatchProcess.Enums;
using BatchProcess.ViewModels;

namespace BatchProcess.Factories;

internal class PageFactory {
    private readonly HomePageViewModel _homePage = new();
    private readonly ProcessPageViewModel _processPage = new();
    private readonly ActionsPageViewModel _actionsPage = new();
    private readonly MacrosPageViewModel _macrosPage = new();
    private readonly ReportPageViewModel _reportPage = new();
    private readonly HistoryPageViewModel _historyPage = new();
    private readonly SettingsPageViewModel _settingsPage = new();

    public PageViewModel GetPageViewModel(PageNames pageName) {
        return pageName switch {
            PageNames.Home => _homePage,
            PageNames.Process => _processPage,
            PageNames.Actions => _actionsPage,
            PageNames.Macros => _macrosPage,
            PageNames.Report => _reportPage,
            PageNames.History => _historyPage,
            PageNames.Settings => _settingsPage,
            _ => throw new ArgumentOutOfRangeException(nameof(pageName)),
        };
    }
}