using Microsoft.Maui.Controls;
using System;
using System.Threading.Tasks;

namespace SmartHomeApp;

public partial class MainPage : ContentPage
{
    private System.Timers.Timer _timer;
    private SmartHomeData _homeData;

    public MainPage()
    {
        InitializeComponent();
        _homeData = new SmartHomeData();
        InitializeData();
        StartTimer();
    }

    private void InitializeData()
    {
        UpdateStatusDisplay();
    }

    private void StartTimer()
    {
        _timer = new System.Timers.Timer(1000); // Actualizar cada segundo
        _timer.Elapsed += (s, e) => 
        {
            MainThread.BeginInvokeOnMainThread(() =>
            {
                DateTimeLabel.Text = DateTime.Now.ToString("dddd, dd MMMM yyyy - HH:mm:ss");
            });
        };
        _timer.Start();
    }

    private void UpdateStatusDisplay()
    {
        TemperatureLabel.Text = $"{_homeData.CurrentTemperature}°C";
        LightsLabel.Text = $"{_homeData.LightsOn} encendidas";
        SecurityLabel.Text = _homeData.SecurityActive ? "Activada" : "Desactivada";
        EnergyLabel.Text = $"{_homeData.EnergyConsumption} kW";
    }

    // Event Handlers para navegación
    private async void OnLightingClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new LightingPage());
    }

    private async void OnClimateClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new ClimatePage());
    }

    private async void OnSecurityClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new SecurityPage());
    }

    private async void OnEntertainmentClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new EntertainmentPage());
    }

    private async void OnAppliancesClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new AppliancesPage());
    }

    private async void OnSettingsClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new SettingsPage());
    }

    // Accesos rápidos
    private async void OnNightModeClicked(object sender, EventArgs e)
    {
        await DisplayAlert("Modo Nocturno", "Activando modo nocturno...", "OK");
        // Simular activación de modo nocturno
        _homeData.SetNightMode(true);
        UpdateStatusDisplay();
    }

    private async void OnArrivalModeClicked(object sender, EventArgs e)
    {
        await DisplayAlert("Llegada a Casa", "Configurando casa para llegada...", "OK");
        // Simular modo llegada
        _homeData.SetArrivalMode();
        UpdateStatusDisplay();
    }

    private async void OnAwayModeClicked(object sender, EventArgs e)
    {
        await DisplayAlert("Modo Ausente", "Configurando casa para ausencia...", "OK");
        // Simular modo ausencia
        _homeData.SetAwayMode();
        UpdateStatusDisplay();
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();
        _timer?.Stop();
    }
}

// Clase para simular datos de la casa inteligente
public class SmartHomeData
{
    public int CurrentTemperature { get; set; } = 22;
    public int LightsOn { get; set; } = 5;
    public bool SecurityActive { get; set; } = true;
    public double EnergyConsumption { get; set; } = 2.3;
    public bool NightModeActive { get; private set; } = false;

    public void SetNightMode(bool active)
    {
        NightModeActive = active;
        if (active)
        {
            LightsOn = 2; // Menos luces en modo nocturno
            CurrentTemperature = 20; // Temperatura más baja
            EnergyConsumption = 1.8; // Menor consumo
        }
    }

    public void SetArrivalMode()
    {
        LightsOn = 8; // Más luces encendidas
        CurrentTemperature = 23; // Temperatura confortable
        SecurityActive = false; // Desactivar alarma
        EnergyConsumption = 3.1;
    }

    public void SetAwayMode()
    {
        LightsOn = 1; // Solo luces esenciales
        CurrentTemperature = 18; // Ahorrar energía
        SecurityActive = true; // Activar seguridad
        EnergyConsumption = 0.8;
    }
}