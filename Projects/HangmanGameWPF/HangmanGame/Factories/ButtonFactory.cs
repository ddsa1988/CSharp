using System.Collections.Generic;
using HangmanGame.Enums;
using HangmanGame.Models;

namespace HangmanGame.Factories;

internal static class ButtonFactory {
    public static IEnumerable<SidebarButton> GetSidebarButtons() {
        return [
            new SidebarButton()
                { Title = nameof(PageNames.Home), Icon = "\ue2c2", Page = PageNames.Home, IsSelected = false },
            new SidebarButton()
                { Title = nameof(PageNames.Game), Icon = "\ue26e", Page = PageNames.Game, IsSelected = false },
        ];
    }
}