using CommunityToolkit.Mvvm.ComponentModel;

namespace SeriesEnCurso.Models;

public partial class Serie : ObservableObject
{
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Progreso))]
    private string? titulo = string.Empty;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Progreso))]
    private int temporadaActual;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Progreso))]
    private int totalTemporadas;

    // Ya no usamos imagen, pero dejo la propiedad por si luego quieres reactivarla
    [ObservableProperty]
    private string? imagenUrl = string.Empty;

    [ObservableProperty]
    private int episodioActual;

    public double Progreso =>
        TotalTemporadas == 0 ? 0 : (double)TemporadaActual / TotalTemporadas;
}
