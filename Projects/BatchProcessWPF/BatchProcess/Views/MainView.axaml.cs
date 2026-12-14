using System.Collections.Generic;
using System.Linq;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.VisualTree;
using BatchProcess.ViewModels;

namespace BatchProcess.Views;

internal partial class MainView : Window {
    public MainView() {
        InitializeComponent();
    }

    private void SidebarMenuImage_OnClick(object? sender, PointerPressedEventArgs e) {
        const int doubleClick = 2;

        if (e.ClickCount != doubleClick) return;

        if (DataContext is not MainViewModel mainViewModel) return;

        mainViewModel.SidebarMenuResizeCommand.Execute(null);

        const string labelClassName = "sidebar-menu-content";

        IEnumerable<Label> labels = this.GetVisualDescendants().OfType<Label>()
            .Where(label => label.Classes.Contains(labelClassName));

        foreach (Label label in labels) {
            if (mainViewModel.IsSidebarMenuExpanded) {
                label.Classes.Remove("collapsed");
            } else {
                label.Classes.Add("collapsed");
            }
        }

        if (sender is not Image image) return;

        image.Width = mainViewModel.IsSidebarMenuExpanded ? 200 : 40;
    }
}