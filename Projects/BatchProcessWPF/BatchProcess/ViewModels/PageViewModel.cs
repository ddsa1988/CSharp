using BatchProcess.Enums;

namespace BatchProcess.ViewModels;

internal class PageViewModel : ViewModelBase {
    public PageNames PageName { get; protected init; }
}