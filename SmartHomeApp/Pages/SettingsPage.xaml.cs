using Microsoft.Maui.Controls;
using System;

namespace SmartHomeApp;

public partial class SettingsPage : ContentPage
{
    public SettingsPage()
    {
        InitializeComponent();
        InitializeSettings();
    }

    private void InitializeSettings()
    {
        // Configurar valores por defecto
        TemperatureUnitPicker.SelectedIndex = 0; // Celsius
        ThemePicker.SelectedIndex = 0; // Claro
        LanguagePicker.SelectedIndex = 0; // Español
    }

    // Perfil de Usuario
    private async void OnEditProfileClicked(object sender, EventArgs e)
    {
        string newName = await DisplayPromptAsync("Editar Perfil", 
            "Ingrese su nombre:", "OK", "Cancelar", "Juan Pérez");
            
        if (!string.IsNullOrEmpty(newName))
        {
            UserNameLabel.Text = newName;
            await DisplayAlert("Perfil", "Perfil actualizado correctamente", "OK");
        }
    }

    // Configuración General
    private async void OnEditHouseNameClicked(object sender, EventArgs e)
    {
        string newName = await DisplayPromptAsync("Nombre de la Casa", 
            "Ingrese el nombre de su casa:", "OK", "Cancelar", "Mi Casa Inteligente");
            
        if (!string.IsNullOrEmpty(newName))
        {
            HouseNameLabel.Text = newName;
            await DisplayAlert("Configuración", "Nombre de la casa actualizado", "OK");
        }
    }

    private async void OnEditLocationClicked(object sender, EventArgs e)
    {
        string newLocation = await DisplayPromptAsync("Ubicación", 
            "Ingrese su ubicación:", "OK", "Cancelar", "Bogotá, Colombia");
            
        if (!string.IsNullOrEmpty(newLocation))
        {
            LocationLabel.Text = newLocation;
            await DisplayAlert("Ubicación", "Ubicación actualizada correctamente", "OK");
        }
    }

    private async void OnEditTimezoneClicked(object sender, EventArgs e)
    {
        await DisplayAlert("Zona Horaria", 
            "Zona horaria configurada automáticamente según su ubicación", "OK");
    }

    // Notificaciones
    private async void OnConfigureNotificationTimesClicked(object sender, EventArgs e)
    {
        await DisplayAlert("Horarios de Notificación", 
            "Configuración de horarios:\n• Reportes diarios: 08:00\n• Alertas: Inmediatas\n• Mantenimiento: Domingos 10:00", 
            "OK");
    }

    // Dispositivos
    private async void OnScanDevicesClicked(object sender, EventArgs e)
    {
        await DisplayAlert("Buscando Dispositivos", "Escaneando red local...", "OK");
        
        // Simular búsqueda
        await Task.Delay(2000);
        
        await DisplayAlert("Escaneo Completo", 
            "Dispositivos encontrados:\n• 2 nuevos sensores\n• 1 switch inteligente\n\n¿Desea agregar estos dispositivos?", 
            "Agregar", "Cancelar");
    }

    // Red y Conexión
    private async void OnWiFiSettingsClicked(object sender, EventArgs e)
    {
        await DisplayAlert("Configuración WiFi", 
            "Red actual: MiCasa_5G\n• Señal: Excelente (95%)\n• Velocidad: 100 Mbps\n• Latencia: 5ms", 
            "OK");
    }

    // Seguridad y Privacidad
    private async void OnChangePinClicked(object sender, EventArgs e)
    {
        string currentPin = await DisplayPromptAsync("PIN Actual", 
            "Ingrese su PIN actual:", "OK", "Cancelar", "", 4, Keyboard.Numeric, "");
            
        if (!string.IsNullOrEmpty(currentPin))
        {
            string newPin = await DisplayPromptAsync("Nuevo PIN", 
                "Ingrese su nuevo PIN (4 dígitos):", "OK", "Cancelar", "", 4, Keyboard.Numeric, "");
                
            if (!string.IsNullOrEmpty(newPin) && newPin.Length == 4)
            {
                await DisplayAlert("PIN Actualizado", "Su PIN de seguridad ha sido cambiado correctamente", "OK");
            }
        }
    }

    private async void OnManageUsersClicked(object sender, EventArgs e)
    {
        await DisplayAlert("Gestión de Usuarios", 
            "Usuarios autorizados:\n\n👤 Juan Pérez (Administrador)\n👤 María García (Usuario)\n👤 Carlos López (Invitado)\n\n¿Desea modificar permisos?", 
            "Modificar", "Cancelar");
    }

    private async void OnPrivacyPolicyClicked(object sender, EventArgs e)
    {
        await DisplayAlert("Política de Privacidad", 
            "SmartHome App v2.1.3\n\nEsta aplicación respeta su privacidad:\n• Los datos se procesan localmente\n• No se comparte información personal\n• Conexión cifrada end-to-end", 
            "OK");
    }

    private async void OnBiometricAuthClicked(object sender, EventArgs e)
    {
        await DisplayAlert("Autenticación Biométrica", 
            "Configurar autenticación con:\n• Huella dactilar\n• Reconocimiento facial\n• Reconocimiento de voz\n\n¿Desea activar alguna de estas opciones?", 
            "Configurar", "Cancelar");
    }

    // Mantenimiento y Soporte
    private async void OnUpdateSystemClicked(object sender, EventArgs e)
    {
        bool confirm = await DisplayAlert("Actualización Disponible", 
            "Nueva versión disponible: v2.2.0\n\nMejoras:\n• Mayor estabilidad\n• Nuevos dispositivos compatibles\n• Interfaz mejorada\n\n¿Desea actualizar ahora?", 
            "Actualizar", "Más tarde");
            
        if (confirm)
        {
            await DisplayAlert("Actualizando", "Descargando actualización... Por favor espere.", "OK");
        }
    }

    private async void OnRunDiagnosticsClicked(object sender, EventArgs e)
    {
        await DisplayAlert("Ejecutando Diagnóstico", "Analizando sistema...", "OK");
        
        // Simular diagnóstico
        await Task.Delay(2000);
        
        await DisplayAlert("Diagnóstico Completado", 
            "Estado del Sistema: ✅ ÓPTIMO\n\n" +
            "• Conectividad: Excelente\n" +
            "• Dispositivos: 23/23 funcionando\n" +
            "• Memoria: 78% disponible\n" +
            "• Almacenamiento: 65% disponible\n" +
            "• Última actualización: Hace 3 días", 
            "OK");
    }

    private async void OnViewLogsClicked(object sender, EventArgs e)
    {
        await DisplayAlert("Logs del Sistema", 
            "Últimas entradas:\n\n" +
            "[14:32] Sensor movimiento: activado\n" +
            "[14:30] Sistema seguridad: activado\n" +
            "[14:25] Puerta principal: abierta\n" +
            "[14:20] Usuario conectado: Juan\n" +
            "[14:15] Temperatura ajustada: 22°C", 
            "OK");
    }

    private async void OnContactSupportClicked(object sender, EventArgs e)
    {
        string option = await DisplayActionSheet("Soporte Técnico", "Cancelar", null, 
            "📞 Llamar Soporte", "📧 Enviar Email", "💬 Chat en Vivo", "📖 Manual de Usuario");
            
        switch (option)
        {
            case "📞 Llamar Soporte":
                await DisplayAlert("Soporte", "Llamando a +57 (1) 234-5678...", "OK");
                break;
            case "📧 Enviar Email":
                await DisplayAlert("Email", "Abriendo cliente de email...\nsoporte@smarthome.com", "OK");
                break;
            case "💬 Chat en Vivo":
                await DisplayAlert("Chat", "Conectando con agente de soporte...", "OK");
                break;
            case "📖 Manual de Usuario":
                await DisplayAlert("Manual", "Descargando manual de usuario...", "OK");
                break;
        }
    }

    private async void OnRestartSystemClicked(object sender, EventArgs e)
    {
        bool confirm = await DisplayAlert("⚠️ Reiniciar Sistema", 
            "ADVERTENCIA: Esto reiniciará todo el sistema de casa inteligente.\n\n" +
            "• Todos los dispositivos se desconectarán temporalmente\n" +
            "• El proceso tomará aproximadamente 2 minutos\n" +
            "• Se perderán datos temporales no guardados\n\n" +
            "¿Está seguro de continuar?", 
            "SÍ, REINICIAR", "Cancelar");
            
        if (confirm)
        {
            await DisplayAlert("Reiniciando Sistema", 
                "Reiniciando sistema...\n\nPor favor espere y no cierre la aplicación.", "OK");
        }
    }
}