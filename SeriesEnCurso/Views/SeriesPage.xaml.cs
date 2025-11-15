using CommunityToolkit.Mvvm.Messaging;
using SeriesEnCurso.Messages;

namespace SeriesEnCurso.Views
{
    public partial class SeriesPage : ContentPage
    {
        public SeriesPage()
        {
            InitializeComponent();

            // Escuchar el mensaje del ViewModel
            WeakReferenceMessenger.Default.Register<SerieAgregadaMessage>(this, (r, m) =>
            {
                MainThread.BeginInvokeOnMainThread(async () =>
                {
                    await DisplayAlert("Nueva Serie",
                                       $"Se agregó: {m.Value.Titulo}",
                                       "OK");
                });
            });
        }
    }
}
