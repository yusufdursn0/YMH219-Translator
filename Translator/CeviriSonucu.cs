namespace Translator
{
    /// <summary>
    /// Bir ceviri isleminin sonucu. Gecmis listesinde de bu nesneler tutulur.
    /// </summary>
    public class CeviriSonucu
    {
        public Dil KaynakDil { get; set; }
        public Dil HedefDil { get; set; }
        public string KaynakMetin { get; set; }
        public string CevrilmisMetin { get; set; }
        public double Benzerlik { get; set; }   // API'nin "match" degeri (0-1 arasi)
        public DateTime Tarih { get; set; }

        // Gecmis listesinde gorunen metin
        public override string ToString()
        {
            return "[" + Tarih.ToString("HH:mm:ss") + "] " + KaynakDil.Kod + " -> " + HedefDil.Kod + " : " +
                   Kisalt(KaynakMetin) + "  =>  " + Kisalt(CevrilmisMetin);
        }

        private static string Kisalt(string metin)
        {
            metin = metin.Replace("\r", " ").Replace("\n", " ");
            return metin.Length > 40 ? metin.Substring(0, 40) + "..." : metin;
        }
    }
}
