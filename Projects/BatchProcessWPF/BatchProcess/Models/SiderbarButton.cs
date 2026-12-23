using BatchProcess.Enums;
using CommunityToolkit.Mvvm.ComponentModel;

namespace BatchProcess.Models;

internal partial class SidebarButton : ObservableObject {
    public required string Title { get; set; }

    public required string Icon { get; set; }

    public PageNames Page { get; set; }

    [ObservableProperty] public partial bool IsSelected { get; set; }
}