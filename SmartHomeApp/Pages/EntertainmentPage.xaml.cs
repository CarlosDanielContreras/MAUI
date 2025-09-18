using Microsoft.Maui.Controls;
using System;

namespace SmartHomeApp;

public partial class EntertainmentPage : ContentPage
{
    private bool _tvOn = true;
    private bool _audioOn = true;
    private bool _isPlaying = true;
    private int _volume = 45;
    private bool _isMuted = false;
    private string _currentApp = "Netflix";
    private string _currentSong = "The Weeknd - Blinding Lights";

    public EntertainmentPage()
    {
        InitializeComponent();
        UpdateDisplay();
    }

    private void UpdateDisplay()
    {
        // Actualizar estado de TV
        if (_tvOn)
        {
            TVStatusLabel.Text = $"Encendida - {_currentApp}";
            TVStatusLabel.TextColor = Color.FromArgb("#4CAF50");
        }
        else
        {
            TVStatusLabel.Text = "Apagada";
            TVStatusLabel.TextColor = Color.FromArgb("#F44336");
        }

        // Actualizar estado de audio
        if (_audioOn)
        {
            AudioStatusLabel.Text = _isPlaying ? "Reproduciendo" : "Pausado";
            AudioStatusLabel.TextColor = Color.FromArgb("#4CAF50");
            CurrentSongLabel.Text = $"♪ {_currentSong}";
        }
        else
        {
            AudioStatusLabel.Text = "Apagado";
            AudioStatusLabel.TextColor = Color.FromArgb("#F44336");
            CurrentSongLabel.Text = "Sin reproducción";
        }

        // Actualizar botón play/pause
        PlayPauseButton.Text = _isPlaying ? "⏸️" : "▶️";

        // Actualizar volumen
        VolumeLabel.Text = _isMuted ? "🔇" : $"{_volume}%";
        VolumeSlider.Value = _volume;
    }

    // Controles de TV
    private void OnMainTVToggled(object sender, ToggledEventArgs e)
    {
        _tvOn = e.Value;
        UpdateDisplay();
        
        string message = _tvOn ? "TV principal encendida" : "TV principal apagada";
        DisplayAlert("TV", message, "OK");
    }

    // Controles de Audio
    private void OnAudioToggled(object sender, ToggledEventArgs e)
    {
        _audioOn = e.Value;
        UpdateDisplay();
        
        string message = _audioOn ? "Sistema de audio encendido" : "Sistema de audio apagado";
        DisplayAlert("Audio", message, "OK");
    }

    private void OnVolumeChanged(object sender, ValueChangedEventArgs e)
    {
        _volume = (int)e.NewValue;
        _isMuted = false;
        UpdateDisplay();
    }

    private void OnMuteClicked(object sender, EventArgs e)
    {
        _isMuted = !_isMuted;
        UpdateDisplay();
    }

    // Controles de reproducción
    private void OnPlayPauseClicked(object sender, EventArgs e)
    {
        _isPlaying = !_isPlaying;
        UpdateDisplay();
    }

    private async void OnPreviousClicked(object sender, EventArgs e)
    {
        _currentSong = "Ed Sheeran - Shape of You";
        UpdateDisplay();
        await DisplayAlert("Audio", "Canción anterior", "OK");
    }

    private async void OnNextClicked(object sender, EventArgs e)
    {
        _currentSong = "Dua Lipa - Levitating";
        UpdateDisplay();
        await DisplayAlert("Audio", "Siguiente canción", "OK");
    }

    // Apps de Streaming
    private async void OnNetflixClicked(object sender, EventArgs e)
    {
        _currentApp = "Netflix";
        UpdateDisplay();
        await DisplayAlert("Netflix", "Abriendo Netflix...", "OK");
    }

    private async void OnPrimeClicked(object sender, EventArgs e)
    {
        _currentApp = "Prime Video";
        UpdateDisplay();
        await DisplayAlert("Prime Video", "Abriendo Prime Video...", "OK");
    }

    private async void OnDisneyClicked(object sender, EventArgs e)
    {
        _currentApp = "Disney+";
        UpdateDisplay();
        await DisplayAlert("Disney+", "Abriendo Disney+...", "OK");
    }

    private async void OnYouTubeClicked(object sender, EventArgs e)
    {
        _currentApp = "YouTube";
        UpdateDisplay();
        await DisplayAlert("YouTube", "Abriendo YouTube...", "OK");
    }

    // Servicios de música
    private async void OnSpotifyClicked(object sender, EventArgs e)
    {
        _currentSong = "Bad Bunny - Tití Me Preguntó";
        UpdateDisplay();
        await DisplayAlert("Spotify", "Conectando con Spotify...", "OK");
    }

    private async void OnAppleMusicClicked(object sender, EventArgs e)
    {
        _currentSong = "Taylor Swift - Anti-Hero";
        UpdateDisplay();
        await DisplayAlert("Apple Music", "Conectando con Apple Music...", "OK");
    }

    private async void OnRadioClicked(object sender, EventArgs e)
    {
        _currentSong = "Radio Los 40 - Éxitos del momento";
        UpdateDisplay();
        await DisplayAlert("Radio", "Sintonizando radio...", "OK");
    }

    // Gaming
    private async void OnGamingSessionClicked(object sender, EventArgs e)
    {
        await DisplayAlert("Gaming Session", 
            "Iniciando sesión gaming:\n• TV en modo juego\n• Audio optimizado\n• Luces gaming RGB", "OK");
    }

    // Iluminación LED
    private void OnLEDToggled(object sender, ToggledEventArgs e)
    {
        string message = e.Value ? "Luces LED encendidas" : "Luces LED apagadas";
        DisplayAlert("LED", message, "OK");
    }

    private async void OnColorClicked(object sender, EventArgs e)
    {
        var button = sender as Button;
        string color = button.Text switch
        {
            "🔴" => "Rojo",
            "🟢" => "Verde",
            "🔵" => "Azul",
            "🟡" => "Amarillo",
            "🟣" => "Morado",
            _ => "Color personalizado"
        };
        
        await DisplayAlert("LED RGB", $"Color cambiado a: {color}", "OK");
    }

    // Modos especiales
    private async void OnCinemaModeClicked(object sender, EventArgs e)
    {
        await DisplayAlert("Modo Cine", "Luces tenues activadas", "OK");
    }

    private async void OnPartyModeClicked(object sender, EventArgs e)
    {
        await DisplayAlert("Modo Fiesta", "¡Luces de fiesta activadas! 🎉", "OK");
    }

    private async void OnRelaxModeClicked(object sender, EventArgs e)
    {
        await DisplayAlert("Modo Relajante", "Ambiente relajante activado", "OK");
    }

    // Rutinas automatizadas
    private async void OnActivateCinemaClicked(object sender, EventArgs e)
    {
        await DisplayAlert("Rutina Cine", 
            "Activando modo cine:\n• Luces al 20%\n• Audio surround ON\n• TV modo cine", "OK");
    }

    private async void OnActivatePartyClicked(object sender, EventArgs e)
    {
        await DisplayAlert("Rutina Fiesta", 
            "¡Modo fiesta activado!\n• Luces RGB dinámicas\n• Música alta\n• Todos los speakers", "OK");
    }

    private async void OnActivateRelaxClicked(object sender, EventArgs e)
    {
        await DisplayAlert("Rutina Relajación", 
            "Modo relajación:\n• Música suave\n• Luces cálidas\n• Volumen bajo", "OK");
    }

    private async void OnTurnOffAllClicked(object sender, EventArgs e)
    {
        bool confirm = await DisplayAlert("Apagar Todo", 
            "¿Desea apagar todos los dispositivos de entretenimiento?", "Sí", "No");
            
        if (confirm)
        {
            _tvOn = false;
            _audioOn = false;
            _isPlaying = false;
            
            MainTVSwitch.IsToggled = false;
            AudioSwitch.IsToggled = false;
            LivingTVSwitch.IsToggled = false;
            BedroomTVSwitch.IsToggled = false;
            KitchenSpeakerSwitch.IsToggled = false;
            BathroomSpeakerSwitch.IsToggled = false;
            PS5Switch.IsToggled = false;
            XboxSwitch.IsToggled = false;
            NintendoSwitch.IsToggled = false;
            LEDSwitch.IsToggled = false;
            
            UpdateDisplay();
            await DisplayAlert("Entretenimiento", "Todos los dispositivos apagados", "OK");
        }
    }
}