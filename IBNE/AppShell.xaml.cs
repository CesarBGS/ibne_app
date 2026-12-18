using IBNE.Views;

namespace IBNE;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();

        Routing.RegisterRoute(nameof(IgrejaPage), typeof(IgrejaPage));
        Routing.RegisterRoute(nameof(CultosPage), typeof(CultosPage));
        Routing.RegisterRoute(nameof(BibliaPage), typeof(BibliaPage));
        Routing.RegisterRoute(nameof(ContribuaPage), typeof(ContribuaPage));
        Routing.RegisterRoute(nameof(HinarioPage), typeof(HinarioPage));
        Routing.RegisterRoute(nameof(EventosPage), typeof(EventosPage));
        Routing.RegisterRoute(nameof(MaisPage), typeof(MaisPage));
    }
}