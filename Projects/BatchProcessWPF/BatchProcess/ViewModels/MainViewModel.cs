using CommunityToolkit.Mvvm.ComponentModel;

namespace BatchProcess.ViewModels;

public partial class MainViewModel : ViewModelBase {
    [ObservableProperty] private string _test = "Hello";
}