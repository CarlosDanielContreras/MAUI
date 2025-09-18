namespace SmartHomeApp;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();
        
        // Registrar rutas para navegación
        Routing.RegisterRoute("lighting", typeof(LightingPage));
        Routing.RegisterRoute("climate", typeof(ClimatePage));
        Routing.RegisterRoute("security", typeof(SecurityPage));
        Routing.RegisterRoute("entertainment", typeof(EntertainmentPage));
        Routing.RegisterRoute("appliances", typeof(AppliancesPage));
        Routing.RegisterRoute("settings", typeof(SettingsPage));
    }
}