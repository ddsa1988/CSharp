using BatchProcess.Enums;

namespace BatchProcess.Models;

internal record SidebarButton {
    public required string Title { get; set; }
    public required string Icon { get; set; }
    public PageNames Page { get; set; }
}