using CommunityToolkit.Mvvm.ComponentModel;

namespace BatchProcess.ViewModels;

internal partial class MainViewModel : ViewModelBase {
    [ObservableProperty] public partial string Test { get; set; } = "Hello";
}