using Avalonia.Controls;
using Avalonia.Controls.Templates;
using HangmanGame.ViewModels;

namespace HangmanGame;

internal class ViewLocator : IDataTemplate {
    public Control? Build(object? param) {
        throw new System.NotImplementedException();
    }

    public bool Match(object? data) {
        return data is ViewModelBase;
    }
}