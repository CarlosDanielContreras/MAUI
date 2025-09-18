using Microsoft.Maui.Controls;
using System;

namespace SmartHomeApp;

public partial class SecurityPage : ContentPage
{
    private bool _systemActive = true;
    private string _currentMode = "Casa";
    private bool _doorLocked = true;
    private bool _garageLocked = true;

    public SecurityPage()
    {
        InitializeComponent();
        UpdateDisplay();
        UpdateModeButtons();
    }

    private void UpdateDisplay()
    {
        if (_systemActive)
        {
            SecurityStatusLabel.Text = "Sistema ACTIVADO - Todo seguro";
            AlarmStatusLabel.Text = "Sistema Activado";
            AlarmStatusLabel.TextColor = Color.FromArgb("#4CAF50");
        }
        else
        {
            SecurityStatusLabel.Text = "Sistema DESACTIVADO";
            AlarmStatusLabel.Text = "Sistema Desactivado";
            AlarmStatusLabel.TextColor = Color.FromArgb("#F44336");
        }

        // Actualizar estado de cerraduras
        DoorLockLabel.Text = _doorLocked ? "Cerrada" : "Abierta";
        DoorLockLabel.TextColor = _doorLocked ? Color.FromArgb("#4CAF50") : Color.FromArgb("#F44336");
        DoorLockButton.Text = _doorLocked ? "🔓" : "🔒";

        GarageLockLabel.Text = _garageLocked ? "Cerrada" : "Abierta";
        GarageLockLabel.TextColor = _garageLocked ? Color.FromArgb("#4CAF50") : Color.FromArgb("#F44336");
        GarageLockButton.Text = _garageLocked ? "🔓" : "🔒";
    }

    private void OnMainAlarmToggled(object sender, ToggledEventArgs e)
    {
        _systemActive = e.Value;
        UpdateDisplay();
        
        string message = _systemActive ? "Sistema de seguridad activado" : "Sistema de seguridad desactivado";
        DisplayAlert("Seguridad", message, "OK");
    }

    // Métodos para modos de seguridad
    private void OnHomeModeClicked(object sender, EventArgs e)
    {
        _currentMode = "Casa";
        UpdateModeButtons();
        DisplayAlert("Modo Casa", "Sensores de perímetro activados. Detectores internos desactivados.", "OK");
    }

    private void OnAwayModeClicked(object sender, EventArgs e)
    {
        _currentMode = "Ausente";
        UpdateModeButtons();
        DisplayAlert("Modo Ausente", "Todos los sensores activados. Máxima seguridad.", "OK");
    }

    private void OnNightModeClicked(object sender, EventArgs e)
    {
        _currentMode = "Noche";
        UpdateModeButtons();
        DisplayAlert("Modo Noche", "Sensores de puertas y ventanas activados.", "OK");
    }

    private void UpdateModeButtons()
    {
        // Resetear colores
        HomeMode.BackgroundColor = Color.FromArgb("#9E9E9E");
        AwayMode.BackgroundColor = Color.FromArgb("#9E9E9E");
        NightMode.BackgroundColor = Color.FromArgb("#9E9E9E");

        // Destacar modo activo
        switch (_currentMode)
        {
            case "Casa":
                HomeMode.BackgroundColor = Color.FromArgb("#4CAF50");
                break;
            case "Ausente":
                AwayMode.BackgroundColor = Color.FromArgb("#4CAF50");
                break;
            case "Noche":
                NightMode.BackgroundColor = Color.FromArgb("#4CAF50");
                break;
        }
    }

    // Métodos para cámaras
    private async void OnViewCameraClicked(object sender, EventArgs e)
    {
        await DisplayAlert("Cámara", "Abriendo vista de cámara en tiempo real...", "OK");
    }

    private async void OnViewAllCamerasClicked(object sender, EventArgs e)
    {
        await DisplayAlert("Todas las Cámaras", "Abriendo vista múltiple de todas las cámaras...", "OK");
    }

    // Métodos para control de acceso
    private async void OnDoorLockToggle(object sender, EventArgs e)
    {
        _doorLocked = !_doorLocked;
        UpdateDisplay();
        
        string action = _doorLocked ? "cerrada" : "abierta";
        await DisplayAlert("Puerta Principal", $"Puerta principal {action}", "OK");
    }

    private async void OnGarageLockToggle(object sender, EventArgs e)
    {
        _garageLocked = !_garageLocked;
        UpdateDisplay();
        
        string action = _garageLocked ? "cerrada" : "abierta";
        await DisplayAlert("Puerta Garaje", $"Puerta del garaje {action}", "OK");
    }

    private async void OnGenerateTempCodeClicked(object sender, EventArgs e)
    {
        Random random = new Random();
        int tempCode = random.Next(1000, 9999);
        
        await DisplayAlert("Código Temporal", 
            $"Código temporal generado: {tempCode}\n\nVálido por 24 horas", "OK");
    }

    // Métodos de emergencia
    private async void OnPanicButtonClicked(object sender, EventArgs e)
    {
        bool confirm = await DisplayAlert("⚠️ ALERTA DE PÁNICO", 
            "¿Confirma que desea activar la alerta de pánico?\n\nEsto notificará a las autoridades.", 
            "SÍ, ACTIVAR", "Cancelar");
            
        if (confirm)
        {
            await DisplayAlert("🚨 PÁNICO ACTIVADO", 
                "Alerta de pánico activada.\nAutoridades notificadas.\nAyuda en camino.", "OK");
        }
    }

    private async void OnFireButtonClicked(object sender, EventArgs e)
    {
        bool confirm = await DisplayAlert("🚒 ALERTA DE INCENDIO", 
            "¿Confirma emergencia de incendio?\n\nEsto contactará a los bomberos.", 
            "SÍ, EMERGENCIA", "Cancelar");
            
        if (confirm)
        {
            await DisplayAlert("🚒 BOMBEROS CONTACTADOS", 
                "Emergencia de incendio reportada.\nBomberos en camino.\nEvacúe el edificio.", "OK");
        }
    }

    private async void OnViewFullHistoryClicked(object sender, EventArgs e)
    {
        await DisplayAlert("Historial Completo", "Abriendo historial detallado de eventos...", "OK");
    }
}