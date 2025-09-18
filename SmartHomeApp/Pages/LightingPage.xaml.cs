using Microsoft.Maui.Controls;
using System;
using System.Collections.Generic;

namespace SmartHomeApp;

public partial class LightingPage : ContentPage
{
    private Dictionary<Switch, Label> _switchLabelPairs;
    private int _lightsOnCount = 5;
    private int _totalLights = 12;

    public LightingPage()
    {
        InitializeComponent();
        InitializeSwitchLabelPairs();
    }

    private void InitializeSwitchLabelPairs()
    {
        _switchLabelPairs = new Dictionary<Switch, Label>
        {
            { LivingMainSwitch, LivingMainLabel },
            { LivingLampSwitch, LivingLampLabel },
            { KitchenMainSwitch, KitchenMainLabel },
            { KitchenCounterSwitch, KitchenCounterLabel },
            { BedroomMainSwitch, BedroomMainLabel },
            { BedroomNightSwitch, BedroomNightLabel },
            { BathroomMainSwitch, BathroomMainLabel },
            { BathroomMirrorSwitch, BathroomMirrorLabel }
        };
    }

    private void OnLightToggled(object sender, ToggledEventArgs e)
    {
        var switch_ = sender as Switch;
        if (switch_ != null && _switchLabelPairs.ContainsKey(switch_))
        {
            var label = _switchLabelPairs[switch_];
            
            if (e.Value)
            {
                label.Text = "ON";
                label.TextColor = Color.FromArgb("#4CAF50");
                _lightsOnCount++;
            }
            else
            {
                label.Text = "OFF";
                label.TextColor = Color.FromArgb("#F44336");
                _lightsOnCount--;
            }
            
            UpdateStatusLabel();
        }
    }

    private void OnBrightnessChanged(object sender, ValueChangedEventArgs e)
    {
        var brightness = (int)e.NewValue;
        LivingBrightnessLabel.Text = $"{brightness}%";
    }

    private async void OnAllLightsOn(object sender, EventArgs e)
    {
        foreach (var switchControl in _switchLabelPairs.Keys)
        {
            switchControl.IsToggled = true;
        }
        
        _lightsOnCount = _totalLights;
        UpdateStatusLabel();
        
        await DisplayAlert("Iluminación", "Todas las luces han sido encendidas", "OK");
    }

    private async void OnAllLightsOff(object sender, EventArgs e)
    {
        foreach (var switchControl in _switchLabelPairs.Keys)
        {
            switchControl.IsToggled = false;
        }
        
        _lightsOnCount = 0;
        UpdateStatusLabel();
        
        await DisplayAlert("Iluminación", "Todas las luces han sido apagadas", "OK");
    }

    private void UpdateStatusLabel()
    {
        StatusLabel.Text = $"{_lightsOnCount} de {_totalLights} luces encendidas";
    }
}