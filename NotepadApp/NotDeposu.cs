using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml;
using System.Xml.Serialization;

namespace NotepadApp
{
    public class NotDeposu
    {
        private readonly XmlSerializer serilestirici =
            new XmlSerializer(typeof(List<Not>));

        public string DosyaYolu { get; }

        public NotDeposu(string dosyaYolu)
        {
            DosyaYolu = Path.GetFullPath(dosyaYolu);
        }

        public List<Not> Yukle()
        {
            using (FileStream dosya = File.OpenRead(DosyaYolu))
            {
                List<Not> notlar =
                    serilestirici.Deserialize(dosya) as List<Not>;

                if (notlar == null || notlar.Any(not =>
                    not == null || string.IsNullOrWhiteSpace(not.Baslik) ||
                    not.OlusturmaTarihi == default(DateTime) ||
                    not.DuzenlemeTarihi == default(DateTime)))
                {
                    throw new InvalidDataException(
                        "Dosyadaki not bilgileri geçerli değil.");
                }

                foreach (Not not in notlar)
                {
                    not.Icerik = not.Icerik ?? string.Empty;
                }

                return notlar;
            }
        }

        public void Kaydet(List<Not> notlar)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(DosyaYolu));
            string geciciYol = DosyaYolu + "." + Guid.NewGuid() + ".tmp";

            try
            {
                using (FileStream dosya = File.Create(geciciYol))
                {
                    XmlWriterSettings ayarlar = new XmlWriterSettings
                    {
                        Indent = true,
                        NewLineHandling = NewLineHandling.Entitize,
                        CheckCharacters = true
                    };

                    using (XmlWriter yazici = XmlWriter.Create(dosya, ayarlar))
                    {
                        serilestirici.Serialize(yazici, notlar);
                    }

                    dosya.Flush(true);
                }

                if (File.Exists(DosyaYolu))
                {
                    File.Replace(geciciYol, DosyaYolu, null);
                }
                else
                {
                    File.Move(geciciYol, DosyaYolu);
                }
            }
            finally
            {
                if (File.Exists(geciciYol))
                {
                    File.Delete(geciciYol);
                }
            }
        }
    }
}