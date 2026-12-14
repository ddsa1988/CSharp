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
        const string labelClassName = "sidebar-menu-content";
        const string classNameCollapsed = "collapsed";
        const int doubleClick = 2;
        const int imageWidthExpanded = 200;
        const int imageWidthCollapsed = 40;

        if (e.ClickCount != doubleClick) return;

        if (DataContext is not MainViewModel mainViewModel) return;

        mainViewModel.SidebarMenuResizeCommand.Execute(null);

        IEnumerable<Label> labels = SidebarMenu.GetVisualDescendants().OfType<Label>()
            .Where(label => label.Classes.Contains(labelClassName));

        foreach (Label label in labels) {
            if (mainViewModel.IsSidebarMenuExpanded) {
                label.Classes.Remove(classNameCollapsed);
            } else {
                label.Classes.Add(classNameCollapsed);
            }
        }

        if (sender is not Image image) return;

        image.Width = mainViewModel.IsSidebarMenuExpanded ? imageWidthExpanded : imageWidthCollapsed;
    }
}