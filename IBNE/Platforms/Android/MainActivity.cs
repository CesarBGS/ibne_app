
using Android.App;
using Android.Content.PM;
using Android.OS;
using Android.Views;

namespace IBNE;

[Activity(
    Theme = "@style/Maui.SplashTheme",
    MainLauncher = true,
    LaunchMode = LaunchMode.SingleTop,
    ConfigurationChanges = ConfigChanges.ScreenSize |
                           ConfigChanges.Orientation |
                           ConfigChanges.UiMode |
                           ConfigChanges.ScreenLayout |
                           ConfigChanges.SmallestScreenSize |
                           ConfigChanges.Density)]
public class MainActivity : MauiAppCompatActivity
{
    protected override void OnCreate(Bundle? savedInstanceState)
    {
        base.OnCreate(savedInstanceState);

        // Android 5 até 14: define a barra azul.
        // Android 15 e 16: a barra será transparente.
        if (!OperatingSystem.IsAndroidVersionAtLeast(35))
        {
#pragma warning disable CS0618
            Window?.SetStatusBarColor(
                Android.Graphics.Color.ParseColor("#0B3048"));
#pragma warning restore CS0618
        }

        // Mantém os ícones da barra em branco.
        if (OperatingSystem.IsAndroidVersionAtLeast(23))
        {
            if (OperatingSystem.IsAndroidVersionAtLeast(30))
            {
                Window?.InsetsController?.SetSystemBarsAppearance(
                    0,
                    (int)WindowInsetsControllerAppearance.LightStatusBars);
            }
            else
            {
#pragma warning disable CS0618
                Window!.DecorView!.SystemUiFlags &=
                    ~SystemUiFlags.LightStatusBar;
#pragma warning restore CS0618
            }
        }
    }
}
