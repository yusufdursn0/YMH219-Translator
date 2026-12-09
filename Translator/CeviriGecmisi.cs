using System.Text;

namespace Translator
{
    /// <summary>
    /// Yapilan cevirileri bellekte tutar ve istenirse .txt dosyasina kaydeder.
    /// </summary>
    public class CeviriGecmisi
    {
        private readonly List<CeviriSonucu> kayitlar = new List<CeviriSonucu>();

        public IReadOnlyList<CeviriSonucu> Kayitlar
        {
            get { return kayitlar; }
        }

        public void Ekle(CeviriSonucu sonuc)
        {
            kayitlar.Insert(0, sonuc);   // en yeni en ustte
        }

        public void Temizle()
        {
            kayitlar.Clear();
        }

        public void DosyayaKaydet(string yol)
        {
            using (StreamWriter yazici = new StreamWriter(yol, false, Encoding.UTF8))
            {
                yazici.WriteLine("Ceviri Gecmisi - " + DateTime.Now.ToString("dd.MM.yyyy HH:mm"));
                yazici.WriteLine(new string('=', 40));

                // dosyada eskiden yeniye sirali olsun
                for (int i = kayitlar.Count - 1; i >= 0; i--)
                {
                    CeviriSonucu s = kayitlar[i];
                    yazici.WriteLine();
                    yazici.WriteLine("[" + s.Tarih.ToString("dd.MM.yyyy HH:mm:ss") + "] " + s.KaynakDil.Ad + " -> " + s.HedefDil.Ad);
                    yazici.WriteLine("Metin : " + s.KaynakMetin);
                    yazici.WriteLine("Ceviri: " + s.CevrilmisMetin);
                }
            }
        }
    }
}
