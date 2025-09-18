using Microsoft.Maui.Controls;
using System;

namespace SmartHomeApp;

public partial class AppliancesPage : ContentPage
{
    private bool _ovenOn = false;
    private bool _dryerOn = false;
    private bool _ironOn = true;
    private bool _airPurifierOn = true;
    private bool _waterHeaterOn = true;
    private bool _waterPumpOn = true;
    
    private double _currentPower = 3.2;
    private double _todayPower = 28.5;
    private double _monthPower = 485;

    public AppliancesPage()
    {
        InitializeComponent();
        UpdatePowerDisplay();
    }

    private void UpdatePowerDisplay()
    {
        CurrentPowerLabel.Text = $"{_currentPower:F1} kW";
        TodayPowerLabel.Text = $"{_todayPower:F1} kWh";
        MonthPowerLabel.Text = $"{_monthPower:F0} kWh";
    }

    // Electrodomésticos de Cocina
    private async void OnFridgeSettingsClicked(object sender, EventArgs e)
    {
        await DisplayAlert("Refrigeradora", 
            "Configuración:\n• Temperatura: 4°C\n• Modo: Eco\n• Estado: Normal\n• Filtro: OK", "OK");
    }

    private void OnOvenToggled(object sender, ToggledEventArgs e)
    {
        _ovenOn = e.Value;
        OvenStatusLabel.Text = _ovenOn ? "Precalentando - 180°C" : "Apagado";
        
        if (_ovenOn)
        {
            _currentPower += 2.5;
            DisplayAlert("Horno", "Horno encendido - Precalentando", "OK");
        }
        else
        {
            _currentPower -= 2.5;
            DisplayAlert("Horno", "Horno apagado", "OK");
        }
        UpdatePowerDisplay();
    }

    private async void OnOvenSettingsClicked(object sender, EventArgs e)
    {
        await DisplayAlert("Horno Eléctrico", 
            "Configuración:\n• Temperatura: 180°C\n• Modo: Convección\n• Timer: No programado", "OK");
    }

    private async void OnMicrowaveStartClicked(object sender, EventArgs e)
    {
        MicrowaveStatusLabel.Text = "Funcionando - 2:00 min";
        await DisplayAlert("Microondas", "Iniciando cocción por 2 minutos", "OK");
        
        // Simular que termina después de unos segundos
        await Task.Delay(3000);
        MicrowaveStatusLabel.Text = "Listo para usar";
    }

    private async void OnMicrowaveSettingsClicked(object sender, EventArgs e)
    {
        await DisplayAlert("Microondas", 
            "Configuración:\n• Potencia: 800W\n• Tiempo: 2:00 min\n• Función: Calentar", "OK");
    }

    private async void OnDishwasherStartClicked(object sender, EventArgs e)
    {
        DishwasherStatusLabel.Text = "Lavando - 45 min restantes";
        _currentPower += 1.8;
        UpdatePowerDisplay();
        await DisplayAlert("Lavavajillas", "Iniciando ciclo de lavado normal", "OK");
    }

    private async void OnDishwasherSettingsClicked(object sender, EventArgs e)
    {
        await DisplayAlert("Lavavajillas", 
            "Configuración:\n• Programa: Normal\n• Temperatura: 60°C\n• Duración: 45 min", "OK");
    }

    private async void OnCoffeeMakerStartClicked(object sender, EventArgs e)
    {
        CoffeeMakerStatusLabel.Text = "Preparando café...";
        await DisplayAlert("Cafetera", "Preparando café expreso", "OK");
        
        await Task.Delay(2000);
        CoffeeMakerStatusLabel.Text = "Café listo ☕";
    }

    private async void OnCoffeeMakerSettingsClicked(object sender, EventArgs e)
    {
        await DisplayAlert("Cafetera Smart", 
            "Configuración:\n• Tipo: Expreso\n• Intensidad: Media\n• Programación: 07:00", "OK");
    }

    // Electrodomésticos de Lavandería
    private async void OnWasherSettingsClicked(object sender, EventArgs e)
    {
        await DisplayAlert("Lavadora", 
            "Estado actual:\n• Programa: Algodón\n• Temperatura: 40°C\n• Tiempo restante: 25 min", "OK");
    }

    private void OnDryerToggled(object sender, ToggledEventArgs e)
    {
        _dryerOn = e.Value;
        DryerStatusLabel.Text = _dryerOn ? "Secando - 60 min" : "Apagada";
        
        if (_dryerOn)
        {
            _currentPower += 2.2;
            DisplayAlert("Secadora", "Secadora iniciada", "OK");
        }
        else
        {
            _currentPower -= 2.2;
        }
        UpdatePowerDisplay();
    }

    private async void OnDryerSettingsClicked(object sender, EventArgs e)
    {
        await DisplayAlert("Secadora", 
            "Configuración:\n• Programa: Sintéticos\n• Temperatura: Media\n• Anti-arrugas: ON", "OK");
    }

    private void OnIronToggled(object sender, ToggledEventArgs e)
    {
        _ironOn = e.Value;
        IronStatusLabel.Text = _ironOn ? "Caliente - 180°C" : "Apagada";
        
        string message = _ironOn ? "Plancha calentándose" : "Plancha apagada";
        DisplayAlert("Plancha", message, "OK");
    }

    private async void OnIronSettingsClicked(object sender, EventArgs e)
    {
        await DisplayAlert("Plancha Smart", 
            "Configuración:\n• Temperatura: 180°C\n• Material: Algodón\n• Vapor: Activado", "OK");
    }

    // Electrodomésticos de Limpieza
    private async void OnVacuumReturnClicked(object sender, EventArgs e)
    {
        VacuumStatusLabel.Text = "Regresando a base";
        await DisplayAlert("Robot Aspiradora", "Robot regresando a la base de carga", "OK");
        
        await Task.Delay(2000);
        VacuumStatusLabel.Text = "En base - Batería 85%";
    }

    private async void OnVacuumSettingsClicked(object sender, EventArgs e)
    {
        await DisplayAlert("Robot Aspiradora", 
            "Estado:\n• Batería: 65%\n• Área limpiada: 45m²\n• Filtro: Limpio\n• Programación: Diaria 10:00", "OK");
    }

    private async void OnMopStartClicked(object sender, EventArgs e)
    {
        MopStatusLabel.Text = "Limpiando cocina";
        await DisplayAlert("Robot Trapeador", "Iniciando limpieza húmeda", "OK");
    }

    private async void OnMopSettingsClicked(object sender, EventArgs e)
    {
        await DisplayAlert("Robot Trapeador", 
            "Configuración:\n• Intensidad: Media\n• Detergente: Activado\n• Áreas: Cocina, Baño", "OK");
    }

    private void OnAirPurifierToggled(object sender, ToggledEventArgs e)
    {
        _airPurifierOn = e.Value;
        AirPurifierStatusLabel.Text = _airPurifierOn ? "Activo - Calidad: Buena" : "Apagado";
        
        string message = _airPurifierOn ? "Purificador activado" : "Purificador desactivado";
        DisplayAlert("Purificador", message, "OK");
    }

    private async void OnAirPurifierSettingsClicked(object sender, EventArgs e)
    {
        await DisplayAlert("Purificador de Aire", 
            "Estado:\n• Calidad del aire: Buena\n• Filtro HEPA: 75%\n• Modo: Automático\n• Velocidad: Media", "OK");
    }

    // Agua y Calefacción
    private void OnWaterHeaterToggled(object sender, ToggledEventArgs e)
    {
        _waterHeaterOn = e.Value;
        WaterHeaterStatusLabel.Text = _waterHeaterOn ? "Activo - 65°C" : "Apagado";
        
        if (_waterHeaterOn)
        {
            _currentPower += 1.2;
        }
        else
        {
            _currentPower -= 1.2;
        }
        UpdatePowerDisplay();
    }

    private async void OnWaterHeaterSettingsClicked(object sender, EventArgs e)
    {
        await DisplayAlert("Calentador de Agua", 
            "Configuración:\n• Temperatura: 65°C\n• Modo: Eco\n• Programación: 06:00-23:00", "OK");
    }

    private void OnWaterPumpToggled(object sender, ToggledEventArgs e)
    {
        _waterPumpOn = e.Value;
        WaterPumpStatusLabel.Text = _waterPumpOn ? "Automático - Presión normal" : "Manual";
        
        string message = _waterPumpOn ? "Bomba en modo automático" : "Bomba en modo manual";
        DisplayAlert("Bomba de Agua", message, "OK");
    }

    private async void OnWaterPumpSettingsClicked(object sender, EventArgs e)
    {
        await DisplayAlert("Bomba de Agua", 
            "Estado:\n• Presión: 2.5 bar\n• Flujo: Normal\n• Modo: Automático\n• Filtros: OK", "OK");
    }

    private async void OnIrrigationStartClicked(object sender, EventArgs e)
    {
        IrrigationStatusLabel.Text = "Regando jardín - 15 min";
        await DisplayAlert("Sistema de Riego", "Iniciando riego manual del jardín", "OK");
        
        await Task.Delay(3000);
        IrrigationStatusLabel.Text = "Próximo riego: Mañana 06:00";
    }

    private async void OnIrrigationSettingsClicked(object sender, EventArgs e)
    {
        await DisplayAlert("Sistema de Riego", 
            "Programación:\n• Horario: 06:00 y 18:00\n• Duración: 15 min\n• Zonas: Jardín frontal y trasero", "OK");
    }

    // Rutinas y Acciones Rápidas
    private async void OnExecuteRoutineClicked(object sender, EventArgs e)
    {
        await DisplayAlert("Ejecutar Rutina", "¿Qué rutina desea ejecutar?", "OK");
    }

    private async void OnConfigureRoutinesClicked(object sender, EventArgs e)
    {
        await DisplayAlert("Configurar Rutinas", "Abriendo configuración de rutinas automáticas...", "OK");
    }

    private async void OnTurnOffAllClicked(object sender, EventArgs e)
    {
        bool confirm = await DisplayAlert("Apagar Todo", 
            "¿Desea apagar todos los electrodomésticos no esenciales?", "Sí", "No");
            
        if (confirm)
        {
            OvenSwitch.IsToggled = false;
            DryerSwitch.IsToggled = false;
            IronSwitch.IsToggled = false;
            
            _currentPower = 1.5; // Solo esenciales
            UpdatePowerDisplay();
            
            await DisplayAlert("Electrodomésticos", "Dispositivos no esenciales apagados", "OK");
        }
    }

    private async void OnEcoModeClicked(object sender, EventArgs e)
    {
        _currentPower *= 0.7; // Reducir 30% consumo
        UpdatePowerDisplay();
        await DisplayAlert("Modo Eco", "Modo de ahorro energético activado", "OK");
    }

    private async void OnHomeRoutineClicked(object sender, EventArgs e)
    {
        await DisplayAlert("Rutina Casa", 
            "Activando rutina 'En Casa':\n• Calentador ON\n• Purificador ON\n• Cafetera programada", "OK");
    }

    private async void OnDiagnosticsClicked(object sender, EventArgs e)
    {
        await DisplayAlert("Diagnóstico del Sistema", 
            "Estado general: ✅ Óptimo\n• 12 dispositivos conectados\n• 2 requieren mantenimiento\n• Consumo: Normal", "OK");
    }
}