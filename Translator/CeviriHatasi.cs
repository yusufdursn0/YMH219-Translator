namespace Translator
{
    /// <summary>
    /// Ceviri sirasinda olusan ve kullaniciya gosterilecek hatalar icin.
    /// Mesaji direkt MessageBox'ta gosterilebilecek sekilde yazilir.
    /// </summary>
    public class CeviriHatasi : Exception
    {
        public CeviriHatasi(string mesaj) : base(mesaj)
        {
        }

        public CeviriHatasi(string mesaj, Exception ic) : base(mesaj, ic)
        {
        }
    }
}
