using System;
using HangmanGame.Enums;
using HangmanGame.ViewModels;

namespace HangmanGame.Factories;

internal class PageFactory {
    private readonly HomePageViewModel _homePage = new();
    private readonly GamePageViewModel _gamePage = new();
    private readonly SettingsPageViewModel _settingsPage = new();

    public PageViewModel GetPageViewModel(PageNames pageName) {
        return pageName switch {
            PageNames.Home => _homePage,
            PageNames.Game => _gamePage,
            PageNames.Settings => _settingsPage,
            _ => throw new ArgumentOutOfRangeException(nameof(pageName))
        };
    }
}