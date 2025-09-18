using Microsoft.Maui.Controls;
using System;

namespace SmartHomeApp;

public partial class ClimatePage : ContentPage
{
    private int _currentTemp = 22;
    private int _targetTemp = 24;
    private string _currentMode = "Auto";
    private string _fanSpeed = "Alta";

    public ClimatePage()
    {
        InitializeComponent();
        UpdateDisplay();
        UpdateModeButtons();
        UpdateFanSpeedButtons();
    }

    private void UpdateDisplay()
    {
        CurrentTempLabel.Text = $"{_currentTemp}°C";
        TargetTempLabel.Text = $"{_targetTemp}°C";
        TempDisplayLabel.Text = $"{_targetTemp}°C";
        TempSlider.Value = _targetTemp;
        ClimateStatusLabel.Text = $"Sistema activo - {_currentTemp}°C";
        CurrentModeLabel.Text = $"Modo actual: {_currentMode}";
    }

    private void OnTempIncrease(object sender, EventArgs e)
    {
        if (_targetTemp < 30)
        {
            _targetTemp++;
            UpdateDisplay();
            SimulateTemperatureChange();
        }
    }

    private void OnTempDecrease(object sender, EventArgs e)
    {
        if (_targetTemp > 16)
        {
            _targetTemp--;
            UpdateDisplay();
            SimulateTemperatureChange();
        }
    }

    private void OnTempSliderChanged(object sender, ValueChangedEventArgs e)
    {
        _targetTemp = (int)e.NewValue;
        TempDisplayLabel.Text = $"{_targetTemp}°C";
        TargetTempLabel.Text = $"{_targetTemp}°C";
        SimulateTemperatureChange();
    }

    private async void SimulateTemperatureChange()
    {
        // Simular cambio gradual de temperatura
        await Task.Delay(2000);
        
        if (_currentTemp < _targetTemp)
        {
            _currentTemp++;
        }
        else if (_currentTemp > _targetTemp)
        {
            _currentTemp--;
        }
        
        CurrentTempLabel.Text = $"{_currentTemp}°C";
        ClimateStatusLabel.Text = $"Sistema activo - {_currentTemp}°C";
    }

    // Métodos para modos de funcionamiento
    private void OnCoolModeClicked(object sender, EventArgs e)
    {
        _currentMode = "Frío";
        UpdateModeButtons();
        DisplayAlert("Modo Frío", "Sistema configurado en modo refrigeración", "OK");
    }

    private void OnHeatModeClicked(object sender, EventArgs e)
    {
        _currentMode = "Calor";
        UpdateModeButtons();
        DisplayAlert("Modo Calor", "Sistema configurado en modo calefacción", "OK");
    }

    private void OnAutoModeClicked(object sender, EventArgs e)
    {
        _currentMode = "Auto";
        UpdateModeButtons();
        DisplayAlert("Modo Automático", "Sistema configurado en modo automático", "OK");
    }

    private void OnFanModeClicked(object sender, EventArgs e)
    {
        _currentMode = "Ventilador";
        UpdateModeButtons();
        DisplayAlert("Modo Ventilador", "Sistema configurado solo como ventilador", "OK");
    }

    private void UpdateModeButtons()
    {
        // Resetear colores
        CoolModeBtn.BackgroundColor = Color.FromArgb("#9E9E9E");
        HeatModeBtn.BackgroundColor = Color.FromArgb("#9E9E9E");
        AutoModeBtn.BackgroundColor = Color.FromArgb("#9E9E9E");
        FanModeBtn.BackgroundColor = Color.FromArgb("#9E9E9E");

        // Destacar modo activo
        switch (_currentMode)
        {
            case "Frío":
                CoolModeBtn.BackgroundColor = Color.FromArgb("#2196F3");
                break;
            case "Calor":
                HeatModeBtn.BackgroundColor = Color.FromArgb("#FF5722");
                break;
            case "Auto":
                AutoModeBtn.BackgroundColor = Color.FromArgb("#4CAF50");
                break;
            case "Ventilador":
                FanModeBtn.BackgroundColor = Color.FromArgb("#FF9800");
                break;
        }

        CurrentModeLabel.Text = $"Modo actual: {_currentMode}";
    }

    // Métodos para velocidad del ventilador
    private void OnFanSpeedClicked(object sender, EventArgs e)
    {
        var button = sender as Button;
        _fanSpeed = button.Text;
        UpdateFanSpeedButtons();
        DisplayAlert("Velocidad Ventilador", $"Velocidad configurada: {_fanSpeed}", "OK");
    }

    private void UpdateFanSpeedButtons()
    {
        // Resetear colores
        FanLowBtn.BackgroundColor = Color.FromArgb("#9E9E9E");
        FanMedBtn.BackgroundColor = Color.FromArgb("#9E9E9E");
        FanHighBtn.BackgroundColor = Color.FromArgb("#9E9E9E");
        FanAutoBtn.BackgroundColor = Color.FromArgb("#9E9E9E");

        // Destacar velocidad activa
        switch (_fanSpeed)
        {
            case "Baja":
                FanLowBtn.BackgroundColor = Color.FromArgb("#2196F3");
                break;
            case "Media":
                FanMedBtn.BackgroundColor = Color.FromArgb("#2196F3");
                break;
            case "Alta":
                FanHighBtn.BackgroundColor = Color.FromArgb("#2196F3");
                break;
            case "Auto":
                FanAutoBtn.BackgroundColor = Color.FromArgb("#2196F3");
                break;
        }
    }

    // Métodos para programación
    private void OnDayTempChanged(object sender, ValueChangedEventArgs e)
    {
        DayTempLabel.Text = $"{(int)e.NewValue}°C";
    }

    private void OnNightTempChanged(object sender, ValueChangedEventArgs e)
    {
        NightTempLabel.Text = $"{(int)e.NewValue}°C";
    }
}