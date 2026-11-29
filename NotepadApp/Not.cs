using System;

namespace NotepadApp
{
    public class Not
    {
        public string Baslik { get; set; } = string.Empty;
        public string Icerik { get; set; } = string.Empty;
        public DateTime OlusturmaTarihi { get; set; }
        public DateTime DuzenlemeTarihi { get; set; }

        public override string ToString()
        {
            return Baslik;
        }
    }
}