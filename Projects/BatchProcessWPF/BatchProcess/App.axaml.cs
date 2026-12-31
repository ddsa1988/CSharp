using System;
using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using BatchProcess.Enums;
using BatchProcess.Factories;
using BatchProcess.ViewModels;
using BatchProcess.Views;
using Microsoft.Extensions.DependencyInjection;

namespace BatchProcess;

internal partial class App : Application {
    public override void Initialize() {
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted() {
        // Dependency injection
        var serviceCollection = new ServiceCollection();

        serviceCollection.AddSingleton<MainViewModel>();
        serviceCollection.AddTransient<HomePageViewModel>();
        serviceCollection.AddTransient<ProcessPageViewModel>();
        serviceCollection.AddTransient<ActionsPageViewModel>();
        serviceCollection.AddTransient<MacrosPageViewModel>();
        serviceCollection.AddTransient<ReportPageViewModel>();
        serviceCollection.AddTransient<HistoryPageViewModel>();
        serviceCollection.AddTransient<SettingsPageViewModel>();

        serviceCollection.AddSingleton<Func<PageNames, PageViewModel>>(provider => pageNames => pageNames switch {
            PageNames.Home => provider.GetRequiredService<HomePageViewModel>(),
            PageNames.Process => provider.GetRequiredService<ProcessPageViewModel>(),
            PageNames.Actions => provider.GetRequiredService<ActionsPageViewModel>(),
            PageNames.Macros => provider.GetRequiredService<MacrosPageViewModel>(),
            PageNames.Report => provider.GetRequiredService<ReportPageViewModel>(),
            PageNames.History => provider.GetRequiredService<HistoryPageViewModel>(),
            PageNames.Settings => provider.GetRequiredService<SettingsPageViewModel>(),
            _ => throw new ArgumentOutOfRangeException(nameof(pageNames)),
        });

        serviceCollection.AddSingleton<PageFactory>();

        ServiceProvider serviceProvider = serviceCollection.BuildServiceProvider();

        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop) {
            desktop.MainWindow = new MainView() {
                DataContext = serviceProvider.GetRequiredService<MainViewModel>(),
            };
        }

        base.OnFrameworkInitializationCompleted();
    }
}