using SeriesEnCurso.Models;

namespace SeriesEnCurso.Services;

public class SeriesService
{
    public List<Serie> ObtenerSeries()
    {
        return new()
        {
            new Serie { Titulo = "Stranger Things", TemporadaActual = 3, TotalTemporadas = 5, EpisodioActual = 1 },
            new Serie { Titulo = "The Witcher",     TemporadaActual = 2, TotalTemporadas = 3, EpisodioActual = 1 },
            new Serie { Titulo = "Breaking Bad",    TemporadaActual = 5, TotalTemporadas = 5, EpisodioActual = 1 }
        };
    }
}
