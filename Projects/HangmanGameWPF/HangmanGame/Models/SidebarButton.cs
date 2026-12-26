using CommunityToolkit.Mvvm.ComponentModel;
using HangmanGame.Enums;

namespace HangmanGame.Models;

internal partial class SidebarButton : ObservableObject {
    public string? Title { get; set; }
    public string? Icon { get; set; }
    public PageNames Page { get; set; }
    [ObservableProperty] public partial bool IsSelected { get; set; }
}