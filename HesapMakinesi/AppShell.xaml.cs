using HesapMakinesi.Views;

namespace HesapMakinesi;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();

        Routing.RegisterRoute(nameof(StandardCalculatorPage), typeof(StandardCalculatorPage));
        Routing.RegisterRoute(nameof(ScientificCalculatorPage), typeof(ScientificCalculatorPage));
    }
}