using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.Messaging.Messages;
using SeriesEnCurso.Models;

namespace SeriesEnCurso.Messages
{
    public class SerieAgregadaMessage : ValueChangedMessage<Serie>
    {
        public SerieAgregadaMessage(Serie value) : base(value) { }
    }
}
