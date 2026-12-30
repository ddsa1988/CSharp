using System.Collections.Generic;
using BatchProcess.Enums;
using BatchProcess.Models;

namespace BatchProcess.Factories;

internal static class ButtonFactory {
    public static IEnumerable<SidebarButton> GetSidebarButtons() {
        return [
            new SidebarButton()
                { Title = nameof(PageNames.Home), Icon = "\ue2c2", Page = PageNames.Home, IsSelected = false },
            new SidebarButton()
                { Title = nameof(PageNames.Process), Icon = "\ue346", Page = PageNames.Process, IsSelected = false },
            new SidebarButton()
                { Title = nameof(PageNames.Actions), Icon = "\ue7f2", Page = PageNames.Actions, IsSelected = false },
            new SidebarButton()
                { Title = nameof(PageNames.Macros), Icon = "\ue3ee", Page = PageNames.Macros, IsSelected = false },
            new SidebarButton()
                { Title = nameof(PageNames.Report), Icon = "\ueb7a", Page = PageNames.Report, IsSelected = false },
            new SidebarButton()
                { Title = nameof(PageNames.History), Icon = "\ue03a", Page = PageNames.History, IsSelected = false }
        ];
    }
}