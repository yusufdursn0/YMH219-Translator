namespace Translator
{
    /// <summary>
    /// ComboBox'larda gosterilen dil. Kod API'ye gonderilir (ornek: "tr", "en").
    /// </summary>
    public class Dil
    {
        public string Kod { get; private set; }
        public string Ad { get; private set; }

        public Dil(string kod, string ad)
        {
            Kod = kod;
            Ad = ad;
        }

        public override string ToString()
        {
            return Ad + " (" + Kod + ")";
        }

        // Hazir dil listesi
        public static List<Dil> TumDiller()
        {
            return new List<Dil>
            {
                new Dil("tr", "Turkce"),
                new Dil("en", "Ingilizce"),
                new Dil("de", "Almanca"),
                new Dil("fr", "Fransizca"),
                new Dil("es", "Ispanyolca"),
                new Dil("it", "Italyanca"),
                new Dil("ru", "Rusca"),
                new Dil("ar", "Arapca"),
                new Dil("ja", "Japonca"),
                new Dil("zh-CN", "Cince")
            };
        }
    }
}
