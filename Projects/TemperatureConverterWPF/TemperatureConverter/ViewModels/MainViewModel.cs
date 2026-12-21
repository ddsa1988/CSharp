using System.Globalization;
using CommunityToolkit.Mvvm.ComponentModel;

namespace TemperatureConverter.ViewModels;

internal partial class MainViewModel : ViewModelBase {
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Fahrenheit))]
    public partial string Celsius { get; set; } = string.Empty;

    public string Fahrenheit {
        get {
            if (string.IsNullOrWhiteSpace(Celsius)) return "";

            bool isTempCelsiusValid = float.TryParse(Celsius, CultureInfo.InvariantCulture, out float celsius);

            return !isTempCelsiusValid ? "" : (celsius * (9 / 5f) + 32).ToString(CultureInfo.InvariantCulture);
        }
    }
}