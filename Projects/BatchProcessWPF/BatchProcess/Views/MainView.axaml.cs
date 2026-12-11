using System.Collections.Generic;
using System.Linq;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.VisualTree;

namespace BatchProcess.Views;

internal partial class MainView : Window {
    public MainView() {
        InitializeComponent();
    }

    private void Expand(object? sender, RoutedEventArgs e) {
        SetSidebarCollapsed(false);
    }

    private void Collapse(object? sender, RoutedEventArgs e) {
        SetSidebarCollapsed(true);
    }

    private void SetSidebarCollapsed(bool collapsed) {
        IEnumerable<Label> labels = this.GetVisualDescendants().OfType<Label>()
            .Where(label => label.Classes.Contains("sidebar-menu-content"));

        foreach (Label label in labels) {
            if (collapsed) {
                label.Classes.Add("collapsed");
            } else {
                label.Classes.Remove("collapsed");
            }
        }
    }
}