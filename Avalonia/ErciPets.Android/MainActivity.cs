using Android.App;
using Android.Content.PM;
using Avalonia;
using Avalonia.Android;

namespace ErciPets.Android;

[Activity(
    Label = "ErciPets.Android",
    Theme = "@style/MyTheme.NoActionBar",
    Icon = "@drawable/icon",
    MainLauncher = true,
    ConfigurationChanges = ConfigChanges.Orientation | ConfigChanges.ScreenSize | ConfigChanges.UiMode)]
public class MainActivity : AvaloniaMainActivity
{
}