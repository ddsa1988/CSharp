using HangmanGame.Enums;

namespace HangmanGame.ViewModels;

internal class PageViewModel : ViewModelBase {
    public PageNames PageName { get; protected init; }
}