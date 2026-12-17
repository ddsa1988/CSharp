using System;
using Avalonia.Controls;
using Avalonia.Controls.Templates;
using BatchProcess.ViewModels;

namespace BatchProcess;

internal class ViewLocator : IDataTemplate {
    public Control? Build(object? data) {
        if (data == null) return new TextBlock() { Text = "No data" };

        string? name = data.GetType().FullName?.Replace("ViewModels", "Views.Pages").Replace("ViewModel", "View");

        if (name == null) return new TextBlock() { Text = $"View name not found: {name}" };

        var type = Type.GetType(name);

        if (type == null) return new TextBlock() { Text = $"View type not found: {type}" };

        if (Activator.CreateInstance(type) is not Control control)
            return new TextBlock() { Text = $"View not found: {name}" };

        // control.DataContext = data;

        return control;
    }

    public bool Match(object? data) {
        return data is ViewModelBase;
    }
}