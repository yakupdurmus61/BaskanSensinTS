using UnityEngine;

public enum KartTuru
{
    Normal,
    Derbi,
    Avrupa,
    Transfer,
    Zincir,
    BasinToplantisi
}

public enum SahaKosulu
{
    HerIkisi,
    SadeceEvSahibi,
    SadeceDeplasman
}

[CreateAssetMenu(fileName = "YeniKart", menuName = "Trabzonspor/Kart Verisi")]
public class KartVerisi : ScriptableObject
{
    [Header("Kart Türü ve Saha Koşulu")]
    public KartTuru kartTuru = KartTuru.Normal;
    public SahaKosulu sahaKosulu = SahaKosulu.HerIkisi;

    [Header("Karakter Bilgileri")]
    public string karakterAdi;
    public Sprite karakterGorseli;

    [Header("Olay ve Seçenekler")]
    [TextArea(3, 6)]
    public string soruMetni;
    public string solCevap;
    public string sagCevap;

    [Header("Sola Kaydırma Etkileri")]
    public int solTaraftar;
    public int solKasa;
    public int solMoral;
    public int solYonetim;
    public int solKadroGucu;

    [Header("Sağa Kaydırma Etkileri")]
    public int sagTaraftar;
    public int sagKasa;
    public int sagMoral;
    public int sagYonetim;
    public int sagKadroGucu;

    [Header("Zincirleme Olaylar (Hikaye Arkı)")]
    public KartVerisi sagSonrakiKart;
    public int sagGecikmeHafta;
    public KartVerisi solSonrakiKart;
    public int solGecikmeHafta;

    public bool SahaKosulunaUygunMu(bool evSahibiMi)
    {
        switch (sahaKosulu)
        {
            case SahaKosulu.SadeceEvSahibi:
                return evSahibiMi;
            case SahaKosulu.SadeceDeplasman:
                return !evSahibiMi;
            default:
                return true;
        }
    }
}
