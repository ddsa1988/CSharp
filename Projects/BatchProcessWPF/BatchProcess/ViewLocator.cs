using Avalonia.Controls;
using Avalonia.Controls.Templates;
using BatchProcess.ViewModels;
using BatchProcess.Views.Pages;

namespace BatchProcess;

internal class ViewLocator : IDataTemplate {
    public Control? Build(object? param) {
        return new ProcessPageView();
    }

    public bool Match(object? data) {
        return data is ViewModelBase;
    }
}