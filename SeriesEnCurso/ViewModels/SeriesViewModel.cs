using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;           // ✅ necesario
using SeriesEnCurso.Models;
using SeriesEnCurso.Services;
using SeriesEnCurso.Messages;                    // ✅ necesario

namespace SeriesEnCurso.ViewModels;

public partial class SeriesViewModel : ObservableObject
{
    private readonly SeriesService _seriesService;

    [ObservableProperty] private ObservableCollection<Serie> series = new();

    [ObservableProperty] 
    private string? nuevoTitulo = string.Empty;

    [ObservableProperty] 
    private string? nuevaTemporadaActualText = string.Empty;
    
    [ObservableProperty] 
    private string? nuevoTotalTemporadasText = string.Empty;
    
    [ObservableProperty] 
    private string? nuevoEpisodioText = string.Empty;

    [ObservableProperty] 
    private string? mensajeError = string.Empty;

    public SeriesViewModel()
    {
        _seriesService = new SeriesService();
        Series = new ObservableCollection<Serie>(_seriesService.ObtenerSeries());
    }

    [RelayCommand]
    private void AgregarSerie()
    {
        MensajeError = string.Empty;

        if (string.IsNullOrWhiteSpace(NuevoTitulo))
        {
            MensajeError = "Escribe el título de la serie.";
            return;
        }

        if (!int.TryParse(NuevoTotalTemporadasText, out var total) || total <= 0)
        {
            MensajeError = "Ingresa el total de temporadas como número (> 0).";
            return;
        }

        var temporada = 1;
        if (int.TryParse(NuevaTemporadaActualText, out var t) && t > 0)
            temporada = Math.Min(t, total);

        var episodio = 1;
        if (int.TryParse(NuevoEpisodioText, out var e) && e > 0)
            episodio = e;

        // ✅ Crear el objeto ANTES de agregarlo
        var nuevaSerie = new Serie
        {
            Titulo = NuevoTitulo,
            TemporadaActual = temporada,
            TotalTemporadas = total,
            EpisodioActual = episodio
        };

        Series.Add(nuevaSerie);

        // ✅ Enviar mensaje usando WeakReferenceMessenger
        WeakReferenceMessenger.Default.Send(new SerieAgregadaMessage(nuevaSerie));

        // limpiar
        NuevoTitulo = string.Empty;
        NuevaTemporadaActualText = string.Empty;
        NuevoTotalTemporadasText = string.Empty;
        NuevoEpisodioText = string.Empty;
    }

    [RelayCommand]
    private void AvanzarTemporada(Serie? s)
    {
        if (s is null) return;
        if (s.TemporadaActual < s.TotalTemporadas)
            s.TemporadaActual++;
    }

    [RelayCommand]
    private void RetrocederTemporada(Serie? s)
    {
        if (s is null) return;
        if (s.TemporadaActual > 1)
            s.TemporadaActual--;
    }

    [RelayCommand]
    private void AvanzarEpisodio(Serie? s)
    {
        if (s is null) return;
        s.EpisodioActual++;
    }

    [RelayCommand]
    private void RetrocederEpisodio(Serie? s)
    {
        if (s is null) return;
        if (s.EpisodioActual > 0)
            s.EpisodioActual--;
    }

    [RelayCommand]
    private void EliminarSerie(Serie? s)
    {
        if (s is null) return;
        if (Series.Contains(s))
            Series.Remove(s);
    }
}
