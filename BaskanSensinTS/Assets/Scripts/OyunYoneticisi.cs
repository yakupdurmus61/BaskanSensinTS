using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public enum SponsorTuru
{
    Yok = 0,
    Garanti = 1,
    SampiyonlukPrimi = 2
}

[Serializable]
public class PlanliZincirKaydi
{
    public int hedefSezon;
    public int hedefHafta;
    public string kartAdi;
}

[Serializable]
public class KariyerKayitVerisi
{
    public int taraftar;
    public int kasa;
    public int moral;
    public int yonetim;
    public int kadroGucu;

    public int sezonNumarasi;
    public int sezonHedefSirasi;
    public string sezonHedefMetni;
    public int superLigKupasi;
    public int turkiyeKupasi;
    public int avrupaKupasi;

    public int teknikDirektor;
    public int altyapiHocaHaftaSayaci;

    public int sezonSponsoru;
    public bool sponsorSecildiMi;
    public int altyapiSeviye;
    public int stadyumSeviye;

    public int ustUsteGalibiyet;
    public int toplamKariyerPuani;
    public bool basarimDerbiFatihi;
    public bool basarim61Dakika;
    public bool basarimEkonomi;
    public bool basarimUcluTac;
    public bool basarimAltyapi;
    public bool basarimFirtina;

    public bool yazTransferiYapildi;
    public bool kisTransferiYapildi;
    public bool transferModuAktif;
    public bool aktifTransferYazMi;
    public int kalanTransferKarti;

    public bool taraftarUyariVerildi;
    public bool kasaUyariVerildi;
    public bool moralUyariVerildi;
    public bool yonetimUyariVerildi;

    public List<PlanliZincirKaydi> bekleyenZincirler = new List<PlanliZincirKaydi>();
    public LigKayitVerisi ligVerisi;
}

public class OyunYoneticisi : MonoBehaviour
{
    private const string KayitAnahtari = "BaskanSensin_KariyerKaydi_v4";
    private const int TransferPencereKartSayisi = 3;
    private const int MinKadroGucu = 55;
    private const int MaxKadroGucu = 100;
    private const int HocaTazminatBedeli = 15;
    private const int TesisYukseltmeBedeli = 15;
    private const int MaxTesisSeviyesi = 5;
    private const float CanliMacSuresi = 3.2f;

    private enum KrizSonrasiAksiyon
    {
        SonrakiHafta,
        MacOynat,
        TransfereDevam,
        HocaSec,
        HaftaDevam
    }

    private struct CanliMacOlayi
    {
        public int dakika;
        public string metin;
        public bool tsGol;
        public bool rakipGol;
        public bool altmisBirinciDakika;
    }

    [Header("Kart Havuzu ve Sistemler")]
    [SerializeField] private List<KartVerisi> kartListesi = new List<KartVerisi>();
    [SerializeField] private KartKaydirma kartKaydirma;
    [SerializeField] private LigYoneticisi ligYoneticisi;
    [SerializeField] private SesYoneticisi sesYoneticisi;
    [Range(0f, 1f)]
    [SerializeField] private float normalHaftaKartIhtimali = 0.45f;
    [Range(0f, 1f)]
    [SerializeField] private float basinToplantisiIhtimali = 0.50f;

    [Header("Ana Menü Paneli")]
    [SerializeField] private GameObject anaMenuPanel;
    [SerializeField] private Button devamEtButonu;
    [SerializeField] private TMP_Text devamEtButonMetni;
    [SerializeField] private Button yeniKariyerButonu;
    [SerializeField] private Button menuMuzeButonu;
    [SerializeField] private TMP_Text menuMuzeMetni;

    [Header("Teknik Direktör Seçim Paneli")]
    [SerializeField] private GameObject teknikDirektorPanel;
    [SerializeField] private TMP_Text hocaSecimBaslikMetni;
    [SerializeField] private Button hocaHucumcuButonu;
    [SerializeField] private Button hocaAltyapiciButonu;
    [SerializeField] private Button hocaEfsaneButonu;

    [Header("Forma Sponsoru ve Bilet Fiyatı Panelleri")]
    [SerializeField] private GameObject sponsorPanel;
    [SerializeField] private TMP_Text sponsorBaslikMetni;
    [SerializeField] private Button sponsorGarantiButonu;
    [SerializeField] private Button sponsorSampiyonlukButonu;

    [SerializeField] private GameObject biletPanel;
    [SerializeField] private TMP_Text biletMacBaslikMetni;
    [SerializeField] private Button biletUcuzButonu;
    [SerializeField] private Button biletNormalButonu;
    [SerializeField] private Button biletPahaliButonu;

    [Header("Tesisler ve Kulüp Yönetimi Paneli")]
    [SerializeField] private GameObject tesislerPanel;
    [SerializeField] private TMP_Text tesislerKasaBilgiMetni;
    [SerializeField] private TMP_Text altyapiSeviyeMetni;
    [SerializeField] private Button altyapiYukseltButonu;
    [SerializeField] private TMP_Text altyapiYukseltButonMetni;
    [SerializeField] private TMP_Text stadyumSeviyeMetni;
    [SerializeField] private Button stadyumYukseltButonu;
    [SerializeField] private TMP_Text stadyumYukseltButonMetni;
    [SerializeField] private Button tesislerKapatButonu;

    [Header("Müze / Başarımlar Paneli ve Bildirim")]
    [SerializeField] private GameObject muzePanel;
    [SerializeField] private TMP_Text muzeKupaOzetMetni;
    [SerializeField] private TMP_Text muzeUnvanMetni;
    [SerializeField] private Button muzeKapatButonu;
    [SerializeField] private Image[] basarimKartArkaPlanlari;
    [SerializeField] private TMP_Text[] basarimDurumMetinleri;

    [SerializeField] private GameObject basarimBildirimPanel;
    [SerializeField] private CanvasGroup basarimBildirimGrubu;
    [SerializeField] private TMP_Text basarimBildirimMetni;

    [Header("Üst Bilgi ve Denge Çubukları")]
    [SerializeField] private TMP_Text haftaMetni;
    [SerializeField] private Image taraftarBar;
    [SerializeField] private Image kasaBar;
    [SerializeField] private Image moralBar;
    [SerializeField] private Image yonetimBar;

    [SerializeField] private TMP_Text taraftarDegerMetni;
    [SerializeField] private TMP_Text kasaDegerMetni;
    [SerializeField] private TMP_Text moralDegerMetni;
    [SerializeField] private TMP_Text yonetimDegerMetni;

    [Header("Etki Önizleme Göstergeleri")]
    [SerializeField] private GameObject taraftarOnizlemeNoktasi;
    [SerializeField] private GameObject kasaOnizlemeNoktasi;
    [SerializeField] private GameObject moralOnizlemeNoktasi;
    [SerializeField] private GameObject yonetimOnizlemeNoktasi;

    [Header("Haftalık Hub Paneli")]
    [SerializeField] private GameObject haftalikHubPanel;
    [SerializeField] private Button hubAnaMenuButonu;
    [SerializeField] private Button hubSesButonu;
    [SerializeField] private TMP_Text hubSesButonMetni;
    [SerializeField] private Button hubMuzeButonu;
    [SerializeField] private TMP_Text hubMuzeMetni;
    [SerializeField] private TMP_Text hubSezonHedefiMetni;
    [SerializeField] private TMP_Text hubHocaBilgiMetni;
    [SerializeField] private Button hubHocayiKovButonu;
    [SerializeField] private Button hubTesislerButonu;
    [SerializeField] private TMP_Text hubTurnuvaMetni;
    [SerializeField] private Image hubTurnuvaRozeti;
    [SerializeField] private TMP_Text hubRakipMetni;
    [SerializeField] private TMP_Text hubSahaVeGucMetni;
    [SerializeField] private TMP_Text hubLigSirasiMetni;
    [SerializeField] private TMP_Text hubPuanMetni;
    [SerializeField] private TMP_Text hubKadroGucuMetni;
    [SerializeField] private TMP_Text hubAvrupaDurumMetni;
    [SerializeField] private Button haftayiIlerletButonu;
    [SerializeField] private TMP_Text haftayiIlerletButonMetni;

    [Header("Aktif Kart Paneli")]
    [SerializeField] private GameObject kartPanel;
    [SerializeField] private TMP_Text kartTuruMetni;
    [SerializeField] private Image kartTuruRozeti;
    [SerializeField] private TMP_Text kartEkBilgiMetni;
    [SerializeField] private TMP_Text karakterAdiMetni;
    [SerializeField] private TMP_Text soruMetni;
    [SerializeField] private Image karakterPortreCercevesi;
    [SerializeField] private Image karakterGorselImage;
    [SerializeField] private GameObject varsayilanArmaObjesi;

    [Header("Canlı Maç ve Maç Sonucu Popup Paneli")]
    [SerializeField] private GameObject macSonucuPanel;
    [SerializeField] private RectTransform macSonucuKartiRect;
    [SerializeField] private Image macEfektParlamaImg;
    [SerializeField] private TMP_Text macSonucuTurnuvaMetni;
    [SerializeField] private Image macDakikaRozetImg;
    [SerializeField] private TMP_Text macDakikaMetni;
    [SerializeField] private TMP_Text macSonucuBaslikMetni;
    [SerializeField] private TMP_Text macSonucuSkorMetni;
    [SerializeField] private TMP_Text macAnlatimMetni;
    [SerializeField] private GameObject golKutlamaBanner;
    [SerializeField] private CanvasGroup golKutlamaGrubu;
    [SerializeField] private TMP_Text golKutlamaMetni;
    [SerializeField] private GameObject altmisBirMesaleGrubu;
    [SerializeField] private CanvasGroup altmisBirMesaleCanvasGrubu;
    [SerializeField] private GameObject macHoronKutlamaObj;
    [SerializeField] private TMP_Text macHoronBaslikMetni;
    [SerializeField] private RectTransform[] macHoronZiplamaObjeleri;
    [SerializeField] private TMP_Text macSonucuPuanMetni;
    [SerializeField] private TMP_Text macSonucuEtkiMetni;
    [SerializeField] private Button macSonucuHizliGecButonu;
    [SerializeField] private Button macSonucuHoronButonu;
    [SerializeField] private Button macSonucuDevamButonu;

    [Header("Kritik Uyarı (Son Şans) Paneli")]
    [SerializeField] private GameObject kritikUyariPanel;
    [SerializeField] private TMP_Text kritikUyariBaslikMetni;
    [SerializeField] private TMP_Text kritikUyariMetni;
    [SerializeField] private Button kritikUyariDevamButonu;

    [Header("Puan Durumu ve Alt Bar")]
    [SerializeField] private Button puanDurumuAcButonu;
    [SerializeField] private GameObject puanDurumuPanel;
    [SerializeField] private Button puanDurumuKapatButonu;
    [SerializeField] private TMP_Text puanDurumuAvrupaOzetMetni;
    [SerializeField] private Image[] puanSatirArkaPlanlari;
    [SerializeField] private TMP_Text[] puanSatirSiraMetinleri;
    [SerializeField] private TMP_Text[] puanSatirTakimMetinleri;
    [SerializeField] private TMP_Text[] puanSatirOMetinleri;
    [SerializeField] private TMP_Text[] puanSatirAvMetinleri;
    [SerializeField] private TMP_Text[] puanSatirPMetinleri;

    [Header("Game Over Paneli")]
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private TMP_Text gameOverBaslikMetni;
    [SerializeField] private TMP_Text gameOverUnvanMetni;
    [SerializeField] private TMP_Text gameOverSebepMetni;
    [SerializeField] private TMP_Text gameOverSureMetni;
    [SerializeField] private Button yenidenBaslaButonu;
    [SerializeField] private Button gameOverAnaMenuButonu;

    [Header("Sezon Sonu Karnesi Paneli")]
    [SerializeField] private GameObject sezonSonuPanel;
    [SerializeField] private TMP_Text sezonSonuBaslikMetni;
    [SerializeField] private GameObject sezonSonuHoronObj;
    [SerializeField] private RectTransform[] sezonSonuHoronZiplamaObjeleri;
    [SerializeField] private Button sezonSonuHoronButonu;
    [SerializeField] private TMP_Text sezonSonuUnvanMetni;
    [SerializeField] private TMP_Text sezonSonuLigOzetMetni;
    [SerializeField] private TMP_Text sezonSonuAvrupaOzetMetni;
    [SerializeField] private TMP_Text sezonSonuHedefDurumMetni;
    [SerializeField] private TMP_Text sezonSonuStatOzetMetni;
    [SerializeField] private Button sezonSonuYeniSezonButonu;
    [SerializeField] private TMP_Text sezonSonuYeniSezonButonMetni;
    [SerializeField] private Button sezonSonuAnaMenuButonu;

    [Header("Bar Animasyon ve Renk Ayarları")]
    [SerializeField] private float barGecisHizi = 8f;
    [SerializeField] private Color taraftarNormalRenk = new Color(0.84f, 0.16f, 0.36f, 1f);
    [SerializeField] private Color kasaNormalRenk = new Color(0.95f, 0.74f, 0.22f, 1f);
    [SerializeField] private Color moralNormalRenk = new Color(0.22f, 0.74f, 0.94f, 1f);
    [SerializeField] private Color yonetimNormalRenk = new Color(0.56f, 0.67f, 0.96f, 1f);
    [SerializeField] private Color tehlikeRengi = new Color(0.96f, 0.27f, 0.22f, 1f);

    private const int BaslangicDegeri = 50;
    private const int MinDeger = 0;
    private const int MaxDeger = 100;
    private const int KrizKurtarmaDegeri = 10;

    private static readonly Color RozetNormalRenk = new Color(0.45f, 0.05f, 0.17f, 1f);
    private static readonly Color RozetDerbiRenk = new Color(0.72f, 0.10f, 0.20f, 1f);
    private static readonly Color RozetAvrupaRenk = new Color(0.11f, 0.44f, 0.74f, 1f);
    private static readonly Color RozetTurkiyeKupasiRenk = new Color(0.62f, 0.14f, 0.34f, 1f);
    private static readonly Color RozetTransferRenk = new Color(0.14f, 0.56f, 0.42f, 1f);
    private static readonly Color RozetZincirRenk = new Color(0.66f, 0.44f, 0.08f, 1f);
    private static readonly Color RozetBasinRenk = new Color(0.12f, 0.48f, 0.58f, 1f);

    private static readonly Color SonucGalibiyetRenk = new Color(0.32f, 0.86f, 0.56f, 1f);
    private static readonly Color SonucBeraberlikRenk = new Color(0.96f, 0.78f, 0.28f, 1f);
    private static readonly Color SonucMaglubiyetRenk = new Color(1f, 0.42f, 0.46f, 1f);
    private static readonly Color CanliMacRenk = new Color(0.46f, 0.85f, 1f, 1f);

    private static readonly Color BasarimAcikBg = new Color(0.12f, 0.28f, 0.20f, 0.95f);
    private static readonly Color BasarimKilitliBg = new Color(0.14f, 0.07f, 0.15f, 0.88f);

    private static readonly Color TabloSatirCift = new Color(0.14f, 0.06f, 0.14f, 0.85f);
    private static readonly Color TabloSatirTek = new Color(0.11f, 0.04f, 0.11f, 0.85f);
    private static readonly Color TabloTrabzonRenk = new Color(0.45f, 0.06f, 0.18f, 1f);
    private static readonly Color TabloDusmeRenk = new Color(0.24f, 0.05f, 0.09f, 0.90f);

    private int taraftar;
    private int kasa;
    private int moral;
    private int yonetim;
    private int kadroGucu = LigYoneticisi.VarsayilanKadroGucu;

    private int sezonNumarasi = 1;
    private int sezonHedefSirasi = 4;
    private string sezonHedefMetni = "Süper Lig'de İlk 4'e Gir";
    private int superLigKupasi;
    private int turkiyeKupasi;
    private int avrupaKupasi;
    private bool sonSezonHedefiTuttu;

    private TeknikDirektorTuru seciliHoca = TeknikDirektorTuru.Yok;
    private int altyapiHocaHaftaSayaci;
    private bool hocaDegisimiModu;

    // Sponsor, Bilet ve Tesis durumu
    private SponsorTuru sezonSponsoru = SponsorTuru.Yok;
    private bool sponsorSecildiMi;
    private bool biletFiyatiSecildiMi;
    private float geciciBiletEvBonusu;
    private int altyapiSeviye = 1;
    private int stadyumSeviye = 1;

    // Başarımlar ve Seri
    private int ustUsteGalibiyet;
    private int toplamKariyerPuani;
    private bool basarimDerbiFatihi;
    private bool basarim61Dakika;
    private bool basarimEkonomi;
    private bool basarimUcluTac;
    private bool basarimAltyapi;
    private bool basarimFirtina;

    private readonly Queue<string> basarimBildirimKuyrugu = new Queue<string>();
    private Coroutine basarimBildirimCoroutini;

    private bool yazTransferiYapildi;
    private bool kisTransferiYapildi;
    private bool transferModuAktif;
    private bool aktifTransferYazMi;
    private int kalanTransferKarti;

    private bool oyunBitti;
    private bool kariyerAktif;
    private bool sonMacBasinAdayi;
    private bool basinToplantisiAktif;

    private bool taraftarUyariVerildi;
    private bool kasaUyariVerildi;
    private bool moralUyariVerildi;
    private bool yonetimUyariVerildi;
    private KrizSonrasiAksiyon krizSonrasiAksiyon;

    // Canlı Maç Akışı ve Efekt durumu
    private Coroutine canliMacCoroutini;
    private Coroutine golEfektCoroutini;
    private Coroutine kartSarsintiCoroutini;
    private Coroutine parlamaCoroutini;
    private Coroutine altmisBirEfektCoroutini;
    private Coroutine horonAnimasyonCoroutini;
    private MacSimulasyonSonucu aktifMacSonucu;
    private List<CanliMacOlayi> aktifMacOlaylari = new List<CanliMacOlayi>();
    private bool canliMacOynuyor;
    private bool altmisBirTetiklendi;
    private int sonMac61TaraftarBonusu;
    private bool altyapiKadroArtisiOldu;
    private int sonMacStadyumKasaGeliri;
    private int golKutlamaSayaci;
    private Vector2[] macHoronBaslangicPozisyonlari;
    private Vector2[] sezonHoronBaslangicPozisyonlari;

    private KartVerisi aktifKart;
    private readonly List<PlanliZincirKaydi> bekleyenZincirler = new List<PlanliZincirKaydi>();
    private readonly List<KartVerisi> buPencereGosterilenTransferler = new List<KartVerisi>();
    private readonly Dictionary<KartTuru, List<KartVerisi>> kalanHavuzlar = new Dictionary<KartTuru, List<KartVerisi>>();
    private readonly Dictionary<KartTuru, KartVerisi> sonGosterilenKartlar = new Dictionary<KartTuru, KartVerisi>();

    private void Awake()
    {
        if (ligYoneticisi == null) ligYoneticisi = GetComponent<LigYoneticisi>();
        if (sesYoneticisi == null) sesYoneticisi = GetComponent<SesYoneticisi>();

        ButonDinleyicileriniBagla();
        SesButonunuGuncelle();
        HoronBaslangicPozisyonlariniKaydet();
        CanliEfektleriTemizle();
        PanelAyarla(basarimBildirimPanel, false);
    }

    private void Start()
    {
        taraftar = BaslangicDegeri;
        kasa = BaslangicDegeri;
        moral = BaslangicDegeri;
        yonetim = BaslangicDegeri;
        kadroGucu = LigYoneticisi.VarsayilanKadroGucu;
        BarlariAnindaGuncelle();
        AnaMenuyuAc();
    }

    private void Update()
    {
        BarlariYumusakGuncelle();
    }

    private void OnApplicationPause(bool pauseStatus)
    {
        if (pauseStatus && kariyerAktif && !oyunBitti) KariyeriKaydet();
    }

    private void OnApplicationQuit()
    {
        if (kariyerAktif && !oyunBitti) KariyeriKaydet();
    }

    public void AnaMenuyuAc()
    {
        if (sesYoneticisi != null) sesYoneticisi.HoronDurdur();
        CanliMacDurdur();

        if (kariyerAktif && !oyunBitti)
        {
            KariyeriKaydet();
        }

        OnizlemeGuncelle(0);

        PanelAyarla(anaMenuPanel, true);
        PanelAyarla(teknikDirektorPanel, false);
        PanelAyarla(sponsorPanel, false);
        PanelAyarla(biletPanel, false);
        PanelAyarla(tesislerPanel, false);
        PanelAyarla(muzePanel, false);
        PanelAyarla(haftalikHubPanel, false);
        PanelAyarla(kartPanel, false);
        PanelAyarla(macSonucuPanel, false);
        PanelAyarla(kritikUyariPanel, false);
        PanelAyarla(puanDurumuPanel, false);
        PanelAyarla(gameOverPanel, false);
        PanelAyarla(sezonSonuPanel, false);

        DevamEtButonunuGuncelle();
    }

    public void KariyereDevamEt()
    {
        bool bellekHazir = kariyerAktif && !oyunBitti && ligYoneticisi != null && !ligYoneticisi.SezonBittiMi;
        if (!bellekHazir && !KayitliKariyerYukle())
        {
            DevamEtButonunuGuncelle();
            return;
        }

        PanelAyarla(anaMenuPanel, false);
        PanelAyarla(teknikDirektorPanel, false);
        PanelAyarla(sponsorPanel, false);
        PanelAyarla(biletPanel, false);
        PanelAyarla(tesislerPanel, false);
        PanelAyarla(muzePanel, false);
        PanelAyarla(macSonucuPanel, false);
        PanelAyarla(kritikUyariPanel, false);
        PanelAyarla(puanDurumuPanel, false);
        PanelAyarla(gameOverPanel, false);
        PanelAyarla(sezonSonuPanel, false);

        OnizlemeGuncelle(0);
        BarlariAnindaGuncelle();
        PuanDurumunuGuncelle();

        if (seciliHoca == TeknikDirektorTuru.Yok)
        {
            HocaSecimPaneliniAc(false);
            return;
        }

        if (!sponsorSecildiMi)
        {
            SponsorPaneliniAc();
            return;
        }

        if (transferModuAktif && kalanTransferKarti > 0)
        {
            SiradakiTransferKartiniAc();
            return;
        }

        PanelAyarla(kartPanel, false);
        PanelAyarla(haftalikHubPanel, true);
        HaftalikHubiGuncelle();
    }

    public void YeniKariyerBaslat()
    {
        KaydiSil();
        OyunuSifirla();
    }

    public void OyunuSifirla()
    {
        CanliMacDurdur();
        KaydiSil();

        taraftar = BaslangicDegeri;
        kasa = BaslangicDegeri;
        moral = BaslangicDegeri;
        yonetim = BaslangicDegeri;
        kadroGucu = LigYoneticisi.VarsayilanKadroGucu;

        sezonNumarasi = 1;
        superLigKupasi = 0;
        turkiyeKupasi = 0;
        avrupaKupasi = 0;
        sonSezonHedefiTuttu = false;
        YeniSezonHedefiBelirle();

        seciliHoca = TeknikDirektorTuru.Yok;
        altyapiHocaHaftaSayaci = 0;
        hocaDegisimiModu = false;

        sezonSponsoru = SponsorTuru.Yok;
        sponsorSecildiMi = false;
        biletFiyatiSecildiMi = false;
        geciciBiletEvBonusu = 0f;
        altyapiSeviye = 1;
        stadyumSeviye = 1;

        ustUsteGalibiyet = 0;
        toplamKariyerPuani = 0;
        basarimDerbiFatihi = false;
        basarim61Dakika = false;
        basarimEkonomi = false;
        basarimUcluTac = false;
        basarimAltyapi = false;
        basarimFirtina = false;

        yazTransferiYapildi = false;
        kisTransferiYapildi = false;
        transferModuAktif = false;
        kalanTransferKarti = 0;

        oyunBitti = false;
        kariyerAktif = true;
        sonMacBasinAdayi = false;
        basinToplantisiAktif = false;
        aktifKart = null;

        taraftarUyariVerildi = false;
        kasaUyariVerildi = false;
        moralUyariVerildi = false;
        yonetimUyariVerildi = false;
        krizSonrasiAksiyon = KrizSonrasiAksiyon.SonrakiHafta;

        bekleyenZincirler.Clear();
        buPencereGosterilenTransferler.Clear();
        kalanHavuzlar.Clear();
        sonGosterilenKartlar.Clear();

        if (ligYoneticisi != null)
        {
            ligYoneticisi.YeniSezonBaslat(kadroGucu);
        }

        PanelAyarla(anaMenuPanel, false);
        PanelAyarla(sponsorPanel, false);
        PanelAyarla(biletPanel, false);
        PanelAyarla(tesislerPanel, false);
        PanelAyarla(muzePanel, false);
        PanelAyarla(haftalikHubPanel, false);
        PanelAyarla(kartPanel, false);
        PanelAyarla(macSonucuPanel, false);
        PanelAyarla(kritikUyariPanel, false);
        PanelAyarla(puanDurumuPanel, false);
        PanelAyarla(gameOverPanel, false);
        PanelAyarla(sezonSonuPanel, false);

        OnizlemeGuncelle(0);
        BarlariAnindaGuncelle();
        PuanDurumunuGuncelle();

        HocaSecimPaneliniAc(false);
    }

    public void TeknikDirektorSec(TeknikDirektorTuru hoca)
    {
        seciliHoca = hoca;
        altyapiHocaHaftaSayaci = 0;

        if (sesYoneticisi != null) sesYoneticisi.ButonSesiCal();

        PanelAyarla(teknikDirektorPanel, false);
        KariyeriKaydet();

        if (hocaDegisimiModu)
        {
            hocaDegisimiModu = false;
            PanelAyarla(haftalikHubPanel, true);
            HaftalikHubiGuncelle();
            return;
        }

        if (!sponsorSecildiMi)
        {
            SponsorPaneliniAc();
        }
        else if (!yazTransferiYapildi)
        {
            TransferDoneminiBaslat(true);
        }
        else
        {
            PanelAyarla(haftalikHubPanel, true);
            HaftalikHubiGuncelle();
        }
    }

    public void HocayiKov()
    {
        if (!kariyerAktif || oyunBitti) return;

        kasa = Mathf.Clamp(kasa - HocaTazminatBedeli, MinDeger, MaxDeger);
        DegerMetinleriniGuncelle();

        if (sesYoneticisi != null) sesYoneticisi.UyariSesiCal();

        hocaDegisimiModu = true;
        KariyeriKaydet();

        if (KrizVeyaGameOverIsle(KrizSonrasiAksiyon.HocaSec)) return;

        HocaSecimPaneliniAc(true);
    }

    private void HocaSecimPaneliniAc(bool kovmaSonrasi)
    {
        hocaDegisimiModu = kovmaSonrasi;

        if (hocaSecimBaslikMetni != null)
        {
            hocaSecimBaslikMetni.text = kovmaSonrasi
                ? "YENİ TEKNİK DİREKTÖR SEÇ"
                : "TEKNİK DİREKTÖRÜNÜ SEÇ";
        }

        PanelAyarla(haftalikHubPanel, false);
        PanelAyarla(kartPanel, false);
        PanelAyarla(puanDurumuPanel, false);
        PanelAyarla(tesislerPanel, false);
        PanelAyarla(teknikDirektorPanel, true);
    }

    private void SponsorPaneliniAc()
    {
        if (sponsorBaslikMetni != null)
        {
            sponsorBaslikMetni.text = "SEZON " + sezonNumarasi + " • FORMA SPONSORU SEÇ";
        }

        PanelAyarla(haftalikHubPanel, false);
        PanelAyarla(kartPanel, false);
        PanelAyarla(sponsorPanel, true);
    }

    public void SponsorSec(SponsorTuru tur)
    {
        sezonSponsoru = tur;
        sponsorSecildiMi = true;

        if (tur == SponsorTuru.Garanti)
        {
            kasa = Mathf.Clamp(kasa + 12, MinDeger, MaxDeger);
        }
        else if (tur == SponsorTuru.SampiyonlukPrimi)
        {
            kasa = Mathf.Clamp(kasa + 3, MinDeger, MaxDeger);
        }

        DegerMetinleriniGuncelle();
        BasarimlariKontrolEt();

        if (sesYoneticisi != null) sesYoneticisi.ButonSesiCal();

        PanelAyarla(sponsorPanel, false);
        KariyeriKaydet();

        if (!yazTransferiYapildi)
        {
            TransferDoneminiBaslat(true);
        }
        else
        {
            PanelAyarla(haftalikHubPanel, true);
            HaftalikHubiGuncelle();
        }
    }

    public void BiletFiyatiSec(int secim)
    {
        // 0 = Ucuz, 1 = Normal, 2 = Pahalı
        int dTaraftar = 0;
        int dKasa = 0;

        if (secim == 0)
        {
            dTaraftar = 6;
            dKasa = -3;
            geciciBiletEvBonusu = 4f;
        }
        else if (secim == 1)
        {
            dTaraftar = 1;
            dKasa = 2;
            geciciBiletEvBonusu = 0f;
        }
        else
        {
            dTaraftar = TaraftarDususunuHocaIleDuzenle(-6);
            dKasa = 8;
            geciciBiletEvBonusu = 0f;
        }

        taraftar = Mathf.Clamp(taraftar + dTaraftar, MinDeger, MaxDeger);
        kasa = Mathf.Clamp(kasa + dKasa, MinDeger, MaxDeger);
        biletFiyatiSecildiMi = true;

        DegerMetinleriniGuncelle();
        BasarimlariKontrolEt();
        if (sesYoneticisi != null) sesYoneticisi.ButonSesiCal();

        PanelAyarla(biletPanel, false);

        if (KrizVeyaGameOverIsle(KrizSonrasiAksiyon.HaftaDevam))
        {
            return;
        }

        HaftayiIlerlet();
    }

    public void TesislerPaneliniAc()
    {
        if (!kariyerAktif || oyunBitti) return;

        if (sesYoneticisi != null) sesYoneticisi.ButonSesiCal();
        TesislerArayuzunuGuncelle();
        PanelAyarla(puanDurumuPanel, false);
        PanelAyarla(muzePanel, false);
        PanelAyarla(tesislerPanel, true);
    }

    public void TesislerPaneliniKapat()
    {
        PanelAyarla(tesislerPanel, false);
        if (kariyerAktif && !oyunBitti)
        {
            HaftalikHubiGuncelle();
        }
    }

    public void AltyapiTesisiniYukselt()
    {
        if (altyapiSeviye >= MaxTesisSeviyesi || kasa < TesisYukseltmeBedeli) return;

        kasa = Mathf.Clamp(kasa - TesisYukseltmeBedeli, MinDeger, MaxDeger);
        altyapiSeviye++;
        DegerMetinleriniGuncelle();

        if (sesYoneticisi != null) sesYoneticisi.GalibiyetSesiCal();

        BasarimlariKontrolEt();
        TesislerArayuzunuGuncelle();
        KariyeriKaydet();
    }

    public void StadyumTesisiniYukselt()
    {
        if (stadyumSeviye >= MaxTesisSeviyesi || kasa < TesisYukseltmeBedeli) return;

        kasa = Mathf.Clamp(kasa - TesisYukseltmeBedeli, MinDeger, MaxDeger);
        stadyumSeviye++;
        DegerMetinleriniGuncelle();

        if (sesYoneticisi != null) sesYoneticisi.GalibiyetSesiCal();

        BasarimlariKontrolEt();
        TesislerArayuzunuGuncelle();
        KariyeriKaydet();
    }

    private void TesislerArayuzunuGuncelle()
    {
        if (tesislerKasaBilgiMetni != null)
        {
            tesislerKasaBilgiMetni.text = "Mevcut Kasa: " + kasa + "  •  Kadro Gücü: " + kadroGucu;
        }

        if (altyapiSeviyeMetni != null)
        {
            altyapiSeviyeMetni.text = "Seviye " + altyapiSeviye + " / " + MaxTesisSeviyesi
                + "\nHer yeni sezon başında Kadro Gücü'ne +" + altyapiSeviye + " bedava bonus ekler.";
        }

        if (altyapiYukseltButonu != null)
        {
            bool yukselir = altyapiSeviye < MaxTesisSeviyesi && kasa >= TesisYukseltmeBedeli;
            altyapiYukseltButonu.interactable = yukselir;
        }

        if (altyapiYukseltButonMetni != null)
        {
            if (altyapiSeviye >= MaxTesisSeviyesi) altyapiYukseltButonMetni.text = "MAKSİMUM (SV. 5)";
            else if (kasa < TesisYukseltmeBedeli) altyapiYukseltButonMetni.text = "YETERSİZ KASA (" + TesisYukseltmeBedeli + ")";
            else altyapiYukseltButonMetni.text = "YÜKSELT (-" + TesisYukseltmeBedeli + " KASA)";
        }

        if (stadyumSeviyeMetni != null)
        {
            int moralKoruma = stadyumSeviye - 1;
            stadyumSeviyeMetni.text = "Seviye " + stadyumSeviye + " / " + MaxTesisSeviyesi
                + "\nGalibiyette +" + stadyumSeviye + " Kasa geliri • Maç moral kaybı -" + moralKoruma + " azalır.";
        }

        if (stadyumYukseltButonu != null)
        {
            bool yukselir = stadyumSeviye < MaxTesisSeviyesi && kasa >= TesisYukseltmeBedeli;
            stadyumYukseltButonu.interactable = yukselir;
        }

        if (stadyumYukseltButonMetni != null)
        {
            if (stadyumSeviye >= MaxTesisSeviyesi) stadyumYukseltButonMetni.text = "MAKSİMUM (SV. 5)";
            else if (kasa < TesisYukseltmeBedeli) stadyumYukseltButonMetni.text = "YETERSİZ KASA (" + TesisYukseltmeBedeli + ")";
            else stadyumYukseltButonMetni.text = "YÜKSELT (-" + TesisYukseltmeBedeli + " KASA)";
        }
    }

    public void MuzePaneliniAc()
    {
        if (sesYoneticisi != null) sesYoneticisi.ButonSesiCal();
        MuzeArayuzunuGuncelle();
        PanelAyarla(tesislerPanel, false);
        PanelAyarla(puanDurumuPanel, false);
        PanelAyarla(muzePanel, true);
    }

    public void MuzePaneliniKapat()
    {
        PanelAyarla(muzePanel, false);
    }

    private void MuzeArayuzunuGuncelle()
    {
        int ligK = superLigKupasi;
        int trK = turkiyeKupasi;
        int avrK = avrupaKupasi;
        bool[] durumlar = { basarimDerbiFatihi, basarim61Dakika, basarimEkonomi, basarimUcluTac, basarimAltyapi, basarimFirtina };
        string unvan = BaskanlikUnvaniHesapla();

        // Ana menüdeyken henüz yüklenmemiş disk kaydı varsa önizle
        if (!kariyerAktif && KayitVerisiniOku(out KariyerKayitVerisi disk))
        {
            ligK = disk.superLigKupasi;
            trK = disk.turkiyeKupasi;
            avrK = disk.avrupaKupasi;
            durumlar = new[]
            {
                disk.basarimDerbiFatihi, disk.basarim61Dakika, disk.basarimEkonomi,
                disk.basarimUcluTac, disk.basarimAltyapi, disk.basarimFirtina
            };
            unvan = UnvanHesapla(ligK, trK, avrK, disk.sezonNumarasi, disk.toplamKariyerPuani, AcikSayisi(durumlar));
        }

        if (muzeKupaOzetMetni != null)
        {
            muzeKupaOzetMetni.text = "Süper Lig: " + ligK + "   •   Türkiye Kupası: " + trK + "   •   Avrupa: " + avrK;
        }

        if (muzeUnvanMetni != null)
        {
            muzeUnvanMetni.text = "Başkanlık Unvanı: " + unvan + "  (" + AcikSayisi(durumlar) + "/6 Başarım)";
        }

        if (basarimDurumMetinleri != null)
        {
            for (int i = 0; i < Mathf.Min(durumlar.Length, basarimDurumMetinleri.Length); i++)
            {
                if (basarimDurumMetinleri[i] != null)
                {
                    basarimDurumMetinleri[i].text = durumlar[i] ? "AÇILDI" : "KİLİTLİ";
                    basarimDurumMetinleri[i].color = durumlar[i] ? SonucGalibiyetRenk : new Color(0.65f, 0.65f, 0.72f, 1f);
                }

                if (basarimKartArkaPlanlari != null && i < basarimKartArkaPlanlari.Length && basarimKartArkaPlanlari[i] != null)
                {
                    basarimKartArkaPlanlari[i].color = durumlar[i] ? BasarimAcikBg : BasarimKilitliBg;
                }
            }
        }
    }

    private void BasarimlariKontrolEt(bool derbiKazanildi = false)
    {
        if (derbiKazanildi && !basarimDerbiFatihi)
        {
            basarimDerbiFatihi = true;
            BasarimBildirimiEkle("Derbi Fatihi");
        }

        if (taraftar >= 90 && !basarim61Dakika)
        {
            basarim61Dakika = true;
            BasarimBildirimiEkle("61. Dakika Efsanesi");
        }

        if (kasa >= 90 && !basarimEkonomi)
        {
            basarimEkonomi = true;
            BasarimBildirimiEkle("Ekonomi Profesörü");
        }

        if (superLigKupasi > 0 && turkiyeKupasi > 0 && avrupaKupasi > 0 && !basarimUcluTac)
        {
            basarimUcluTac = true;
            BasarimBildirimiEkle("Üçlü Taç");
        }

        if (altyapiSeviye >= 3 && !basarimAltyapi)
        {
            basarimAltyapi = true;
            BasarimBildirimiEkle("Altyapı Mimarı");
        }

        if (ustUsteGalibiyet >= 5 && !basarimFirtina)
        {
            basarimFirtina = true;
            BasarimBildirimiEkle("Fırtına Serisi");
        }
    }

    private void BasarimBildirimiEkle(string basarimAdi)
    {
        basarimBildirimKuyrugu.Enqueue(basarimAdi);
        if (basarimBildirimCoroutini == null && isActiveAndEnabled)
        {
            basarimBildirimCoroutini = StartCoroutine(BasarimBildirimCoroutini());
        }
    }

    private IEnumerator BasarimBildirimCoroutini()
    {
        while (basarimBildirimKuyrugu.Count > 0)
        {
            string ad = basarimBildirimKuyrugu.Dequeue();
            if (basarimBildirimMetni != null)
            {
                basarimBildirimMetni.text = "BAŞARIM AÇILDI: " + ad;
            }

            if (sesYoneticisi != null) sesYoneticisi.GalibiyetSesiCal();

            PanelAyarla(basarimBildirimPanel, true);

            if (basarimBildirimGrubu != null)
            {
                float t = 0f;
                while (t < 0.22f)
                {
                    t += Time.deltaTime;
                    basarimBildirimGrubu.alpha = Mathf.Clamp01(t / 0.22f);
                    yield return null;
                }
                basarimBildirimGrubu.alpha = 1f;
            }

            yield return new WaitForSeconds(2.0f);

            if (basarimBildirimGrubu != null)
            {
                float t = 0f;
                while (t < 0.28f)
                {
                    t += Time.deltaTime;
                    basarimBildirimGrubu.alpha = 1f - Mathf.Clamp01(t / 0.28f);
                    yield return null;
                }
                basarimBildirimGrubu.alpha = 0f;
            }

            PanelAyarla(basarimBildirimPanel, false);
        }

        basarimBildirimCoroutini = null;
    }

    private string BaskanlikUnvaniHesapla()
    {
        int mevcutPuan = ligYoneticisi != null ? ligYoneticisi.TrabzonsporBilgisiGetir().puan : 0;
        int toplamPuan = toplamKariyerPuani + mevcutPuan;
        int acikBasarim = AcikSayisi(new[]
        {
            basarimDerbiFatihi, basarim61Dakika, basarimEkonomi,
            basarimUcluTac, basarimAltyapi, basarimFirtina
        });

        return UnvanHesapla(superLigKupasi, turkiyeKupasi, avrupaKupasi, sezonNumarasi, toplamPuan, acikBasarim);
    }

    private static string UnvanHesapla(int ligK, int trK, int avrK, int sezon, int toplamPuan, int acikBasarim)
    {
        int toplamKupa = ligK + trK + avrK;

        if (toplamKupa >= 3 || (ligK >= 1 && avrK >= 1) || (sezon >= 3 && toplamKupa >= 2))
        {
            return "Efsane Başkan";
        }

        if (toplamKupa >= 1 || (sezon >= 2 && toplamPuan >= 90) || acikBasarim >= 4)
        {
            return "Fırtına Mimarı";
        }

        if (sezon >= 2 || toplamPuan >= 42 || acikBasarim >= 2)
        {
            return "Kriz Yöneticisi";
        }

        return "Çaylak Başkan";
    }

    private static int AcikSayisi(bool[] durumlar)
    {
        int sayac = 0;
        for (int i = 0; i < durumlar.Length; i++)
        {
            if (durumlar[i]) sayac++;
        }
        return sayac;
    }

    public void SezonSonuAnaAksiyon()
    {
        if (sesYoneticisi != null) sesYoneticisi.HoronDurdur();
        if (sonSezonHedefiTuttu) SonrakiSezonaGec();
        else YeniKariyerBaslat();
    }

    private void SonrakiSezonaGec()
    {
        CanliEfektleriTemizle();
        int gecenSezonPuani = ligYoneticisi != null ? ligYoneticisi.TrabzonsporBilgisiGetir().puan : 0;
        toplamKariyerPuani += gecenSezonPuani;

        sezonNumarasi++;
        oyunBitti = false;
        kariyerAktif = true;
        sonSezonHedefiTuttu = false;
        sonMacBasinAdayi = false;
        basinToplantisiAktif = false;

        // Altyapı Akademisi seviyesi kadar bedava Kadro Gücü bonusu!
        kadroGucu = Mathf.Clamp(kadroGucu + altyapiSeviye, MinKadroGucu, MaxKadroGucu);

        taraftar = Mathf.Clamp(Mathf.Max(taraftar, 45) + 5, MinDeger, MaxDeger);
        kasa = Mathf.Clamp(Mathf.Max(kasa, 45) + 8, MinDeger, MaxDeger);
        moral = Mathf.Clamp(Mathf.Max(moral, 45) + 5, MinDeger, MaxDeger);
        yonetim = Mathf.Clamp(Mathf.Max(yonetim, 45) + 8, MinDeger, MaxDeger);

        taraftarUyariVerildi = false;
        kasaUyariVerildi = false;
        moralUyariVerildi = false;
        yonetimUyariVerildi = false;

        sezonSponsoru = SponsorTuru.Yok;
        sponsorSecildiMi = false;
        biletFiyatiSecildiMi = false;
        geciciBiletEvBonusu = 0f;

        yazTransferiYapildi = false;
        kisTransferiYapildi = false;
        transferModuAktif = false;
        kalanTransferKarti = 0;

        YeniSezonHedefiBelirle();

        if (ligYoneticisi != null)
        {
            ligYoneticisi.YeniSezonBaslat(kadroGucu);
        }

        PanelAyarla(sezonSonuPanel, false);
        PanelAyarla(gameOverPanel, false);
        PanelAyarla(puanDurumuPanel, false);

        OnizlemeGuncelle(0);
        BarlariAnindaGuncelle();
        PuanDurumunuGuncelle();

        // Yeni sezonun Forma Sponsoru seçimi -> ardından Yaz Transfer Dönemi
        SponsorPaneliniAc();
    }

    public void HaftayiIlerlet()
    {
        if (!kariyerAktif || oyunBitti || ligYoneticisi == null) return;

        if (ligYoneticisi.SezonBittiMi)
        {
            SezonSonunuAc();
            return;
        }

        PanelAyarla(puanDurumuPanel, false);
        PanelAyarla(tesislerPanel, false);
        PanelAyarla(muzePanel, false);

        SiradakiMacBilgisi siradakiMac = ligYoneticisi.SiradakiMaciGetir();

        // Önemli Ev Sahibi maçları öncesi Bilet Fiyatı Belirle (Derbi veya Avrupa iç saha)
        if (siradakiMac.evSahibiMi && (siradakiMac.derbiMi || siradakiMac.avrupaMaciMi) && !biletFiyatiSecildiMi)
        {
            if (biletMacBaslikMetni != null)
            {
                biletMacBaslikMetni.text = "Papara Park • " + siradakiMac.rakipAdi + "\n(" + siradakiMac.turnuvaEtiketi + ")";
            }

            PanelAyarla(haftalikHubPanel, false);
            PanelAyarla(biletPanel, true);
            return;
        }

        // 1. Öncelik: Zamanı gelen Zincirleme Hikaye Kartı
        KartVerisi zincirKart = BekleyenZincirKartiCek();
        if (zincirKart != null)
        {
            OzelKartGoster(zincirKart, "HİKAYE OLAYI • ÖNCEKİ KARARIN SONUCU", RozetZincirRenk);
            return;
        }

        // 2. Öncelik: Maç türüne göre kart (Avrupa %100, Derbi %100, Normal %45)
        if (siradakiMac.avrupaMaciMi)
        {
            if (TureGoreKartGoster(KartTuru.Avrupa, siradakiMac.evSahibiMi)) return;
        }
        else if (siradakiMac.derbiMi)
        {
            if (TureGoreKartGoster(KartTuru.Derbi, siradakiMac.evSahibiMi)) return;
        }
        else if (UnityEngine.Random.value < normalHaftaKartIhtimali)
        {
            if (TureGoreKartGoster(KartTuru.Normal, siradakiMac.evSahibiMi)) return;
        }

        HaftaninMaciniOynat();
    }

    public void KararVer(bool sagaKaydirildi)
    {
        if (oyunBitti || aktifKart == null) return;

        int dTaraftar = sagaKaydirildi ? aktifKart.sagTaraftar : aktifKart.solTaraftar;
        int dKasa = sagaKaydirildi ? aktifKart.sagKasa : aktifKart.solKasa;
        int dMoral = sagaKaydirildi ? aktifKart.sagMoral : aktifKart.solMoral;
        int dYonetim = sagaKaydirildi ? aktifKart.sagYonetim : aktifKart.solYonetim;
        int kadroEtkisi = sagaKaydirildi ? aktifKart.sagKadroGucu : aktifKart.solKadroGucu;

        dTaraftar = TaraftarDususunuHocaIleDuzenle(dTaraftar);
        dKasa = KasaDususunuHocaIleDuzenle(dKasa);

        taraftar = Mathf.Clamp(taraftar + dTaraftar, MinDeger, MaxDeger);
        kasa = Mathf.Clamp(kasa + dKasa, MinDeger, MaxDeger);
        moral = Mathf.Clamp(moral + dMoral, MinDeger, MaxDeger);
        yonetim = Mathf.Clamp(yonetim + dYonetim, MinDeger, MaxDeger);

        if (kadroEtkisi != 0)
        {
            kadroGucu = Mathf.Clamp(kadroGucu + kadroEtkisi, MinKadroGucu, MaxKadroGucu);
            if (ligYoneticisi != null) ligYoneticisi.TrabzonKadroGucunuSenkronizeEt(kadroGucu);
        }

        BasarimlariKontrolEt();

        KartVerisi sonrakiZincir = sagaKaydirildi ? aktifKart.sagSonrakiKart : aktifKart.solSonrakiKart;
        int gecikmeHafta = sagaKaydirildi ? aktifKart.sagGecikmeHafta : aktifKart.solGecikmeHafta;
        ZincirOlayiPlanla(sonrakiZincir, gecikmeHafta);

        OnizlemeGuncelle(0);
        DegerMetinleriniGuncelle();
        PanelAyarla(kartPanel, false);

        if (basinToplantisiAktif)
        {
            basinToplantisiAktif = false;
            KariyeriKaydet();

            if (KrizVeyaGameOverIsle(KrizSonrasiAksiyon.SonrakiHafta)) return;
            SonrakiHaftayaGec();
            return;
        }

        if (transferModuAktif)
        {
            kalanTransferKarti = Mathf.Max(0, kalanTransferKarti - 1);
            KariyeriKaydet();

            if (KrizVeyaGameOverIsle(KrizSonrasiAksiyon.TransfereDevam)) return;
            TransferAkisinaDevamEt();
            return;
        }

        if (KrizVeyaGameOverIsle(KrizSonrasiAksiyon.MacOynat)) return;
        HaftaninMaciniOynat();
    }

    public void CanliMaciHizliGec()
    {
        if (!canliMacOynuyor) return;
        CanliMacDurdur();
        CanliMaciTamamla();
    }

    public void MacSonucundanDevamEt()
    {
        if (canliMacOynuyor) return;

        if (sesYoneticisi != null) sesYoneticisi.HoronDurdur();
        CanliEfektleriTemizle();
        PanelAyarla(macSonucuPanel, false);

        if (KrizVeyaGameOverIsle(KrizSonrasiAksiyon.SonrakiHafta))
        {
            sonMacBasinAdayi = false;
            return;
        }

        if (ligYoneticisi != null && ligYoneticisi.SezonBittiMi)
        {
            sonMacBasinAdayi = false;
            SezonSonunuAc();
            return;
        }

        if (sonMacBasinAdayi)
        {
            sonMacBasinAdayi = false;
            if (UnityEngine.Random.value < basinToplantisiIhtimali && BasinToplantisiAc())
            {
                return;
            }
        }

        SonrakiHaftayaGec();
    }

    public void SesAcKapat()
    {
        if (sesYoneticisi == null) return;
        sesYoneticisi.SesAcKapat();
        SesButonunuGuncelle();
    }

    public void KartKaydirmaSesiCal()
    {
        if (sesYoneticisi != null) sesYoneticisi.KartSesiCal();
    }

    private void SesButonunuGuncelle()
    {
        if (hubSesButonMetni == null) return;
        bool acik = sesYoneticisi == null || sesYoneticisi.SesAcikMi;
        hubSesButonMetni.text = acik ? "SES: AÇIK" : "SES: KAPALI";
    }

    private bool BasinToplantisiAc()
    {
        KartVerisi basinKart = HavuzdanKartCek(KartTuru.BasinToplantisi, true);
        if (basinKart == null) return false;

        basinToplantisiAktif = true;
        if (haftaMetni != null) haftaMetni.text = "BASIN";
        OzelKartGoster(basinKart, "MAÇ SONU BASIN TOPLANTISI", RozetBasinRenk);
        return true;
    }

    public void KritikUyaridanDevamEt()
    {
        PanelAyarla(kritikUyariPanel, false);

        KrizSonrasiAksiyon aksiyon = krizSonrasiAksiyon;
        krizSonrasiAksiyon = KrizSonrasiAksiyon.SonrakiHafta;

        if (aksiyon == KrizSonrasiAksiyon.HocaSec) HocaSecimPaneliniAc(true);
        else if (aksiyon == KrizSonrasiAksiyon.TransfereDevam) TransferAkisinaDevamEt();
        else if (aksiyon == KrizSonrasiAksiyon.MacOynat) HaftaninMaciniOynat();
        else if (aksiyon == KrizSonrasiAksiyon.HaftaDevam) HaftayiIlerlet();
        else SonrakiHaftayaGec();
    }

    private void SonrakiHaftayaGec()
    {
        if (ligYoneticisi != null && ligYoneticisi.SezonBittiMi)
        {
            SezonSonunuAc();
            return;
        }

        if (ligYoneticisi != null && !ligYoneticisi.OzelKupaMaciSiradaMi &&
            ligYoneticisi.MevcutLigHaftasi == 18 && !kisTransferiYapildi)
        {
            TransferDoneminiBaslat(false);
            return;
        }

        PanelAyarla(haftalikHubPanel, true);
        HaftalikHubiGuncelle();
        KariyeriKaydet();
    }

    private void TransferDoneminiBaslat(bool yazMi)
    {
        List<KartVerisi> transferHavuzu = TureGoreTumKartlariGetir(KartTuru.Transfer);
        if (transferHavuzu.Count == 0)
        {
            if (yazMi) yazTransferiYapildi = true;
            else kisTransferiYapildi = true;
            PanelAyarla(haftalikHubPanel, true);
            HaftalikHubiGuncelle();
            KariyeriKaydet();
            return;
        }

        transferModuAktif = true;
        aktifTransferYazMi = yazMi;
        kalanTransferKarti = Mathf.Min(TransferPencereKartSayisi, transferHavuzu.Count);
        buPencereGosterilenTransferler.Clear();

        PanelAyarla(haftalikHubPanel, false);
        PanelAyarla(puanDurumuPanel, false);
        KariyeriKaydet();
        SiradakiTransferKartiniAc();
    }

    private void TransferAkisinaDevamEt()
    {
        if (kalanTransferKarti > 0)
        {
            SiradakiTransferKartiniAc();
            return;
        }

        transferModuAktif = false;
        if (aktifTransferYazMi) yazTransferiYapildi = true;
        else kisTransferiYapildi = true;

        PanelAyarla(kartPanel, false);
        PanelAyarla(haftalikHubPanel, true);
        HaftalikHubiGuncelle();
        KariyeriKaydet();
    }

    private void SiradakiTransferKartiniAc()
    {
        List<KartVerisi> transferHavuzu = TureGoreTumKartlariGetir(KartTuru.Transfer);
        List<KartVerisi> adaylar = new List<KartVerisi>();

        for (int i = 0; i < transferHavuzu.Count; i++)
        {
            if (!buPencereGosterilenTransferler.Contains(transferHavuzu[i])) adaylar.Add(transferHavuzu[i]);
        }

        if (adaylar.Count == 0) adaylar.AddRange(transferHavuzu);
        if (adaylar.Count == 0)
        {
            kalanTransferKarti = 0;
            TransferAkisinaDevamEt();
            return;
        }

        KartVerisi secilen = adaylar[UnityEngine.Random.Range(0, adaylar.Count)];
        buPencereGosterilenTransferler.Add(secilen);

        int toplam = Mathf.Min(TransferPencereKartSayisi, transferHavuzu.Count);
        int siraNo = Mathf.Clamp(toplam - kalanTransferKarti + 1, 1, toplam);
        string baslik = (aktifTransferYazMi ? "YAZ TRANSFER DÖNEMİ" : "DEVRE ARASI TRANSFERİ")
            + "  •  " + siraNo + "/" + toplam;

        if (haftaMetni != null) haftaMetni.text = "TRANSFER";
        OzelKartGoster(secilen, baslik, RozetTransferRenk);
    }

    private void ZincirOlayiPlanla(KartVerisi sonrakiKart, int gecikmeHafta)
    {
        if (sonrakiKart == null) return;

        int mevcutHafta = ligYoneticisi != null ? ligYoneticisi.MevcutLigHaftasi : 1;
        int hedefHafta = mevcutHafta + Mathf.Max(1, gecikmeHafta);
        int hedefSezon = sezonNumarasi;

        while (hedefHafta > LigYoneticisi.ToplamLigHaftasi)
        {
            hedefHafta -= LigYoneticisi.ToplamLigHaftasi;
            hedefSezon++;
        }

        for (int i = 0; i < bekleyenZincirler.Count; i++)
        {
            if (bekleyenZincirler[i].kartAdi == sonrakiKart.name) return;
        }

        bekleyenZincirler.Add(new PlanliZincirKaydi
        {
            hedefSezon = hedefSezon,
            hedefHafta = hedefHafta,
            kartAdi = sonrakiKart.name
        });
    }

    private KartVerisi BekleyenZincirKartiCek()
    {
        if (bekleyenZincirler.Count == 0 || ligYoneticisi == null) return null;

        int mevcutHafta = ligYoneticisi.MevcutLigHaftasi;
        for (int i = 0; i < bekleyenZincirler.Count; i++)
        {
            PlanliZincirKaydi kayit = bekleyenZincirler[i];
            bool zamaniGeldi = (kayit.hedefSezon < sezonNumarasi)
                || (kayit.hedefSezon == sezonNumarasi && kayit.hedefHafta <= mevcutHafta);

            if (zamaniGeldi)
            {
                bekleyenZincirler.RemoveAt(i);
                KartVerisi bulunan = KartAdiylaBul(kayit.kartAdi);
                if (bulunan != null) return bulunan;
                i--;
            }
        }

        return null;
    }

    private KartVerisi KartAdiylaBul(string kartAdi)
    {
        if (string.IsNullOrEmpty(kartAdi) || kartListesi == null) return null;
        for (int i = 0; i < kartListesi.Count; i++)
        {
            if (kartListesi[i] != null && kartListesi[i].name == kartAdi) return kartListesi[i];
        }
        return null;
    }

    private List<KartVerisi> TureGoreTumKartlariGetir(KartTuru tur)
    {
        List<KartVerisi> sonuc = new List<KartVerisi>();
        if (kartListesi == null) return sonuc;
        for (int i = 0; i < kartListesi.Count; i++)
        {
            if (kartListesi[i] != null && kartListesi[i].kartTuru == tur) sonuc.Add(kartListesi[i]);
        }
        return sonuc;
    }

    private void YeniSezonHedefiBelirle()
    {
        if (sezonNumarasi == 1)
        {
            sezonHedefSirasi = 4;
            sezonHedefMetni = "Süper Lig'de İlk 4'e Gir";
        }
        else if (sezonNumarasi == 2 && kadroGucu < 81)
        {
            sezonHedefSirasi = 3;
            sezonHedefMetni = "Süper Lig'de İlk 3'e Gir";
        }
        else if (kadroGucu >= 81 || superLigKupasi > 0)
        {
            sezonHedefSirasi = 1;
            sezonHedefMetni = "Süper Lig Şampiyonu Ol!";
        }
        else
        {
            sezonHedefSirasi = 2;
            sezonHedefMetni = "Süper Lig'de İlk 2'ye Gir";
        }
    }

    private int TaraftarDususunuHocaIleDuzenle(int delta)
    {
        if (delta < 0 && seciliHoca == TeknikDirektorTuru.EfsaneHoca)
        {
            return Mathf.RoundToInt(delta * 0.8f);
        }
        return delta;
    }

    private int KasaDususunuHocaIleDuzenle(int delta)
    {
        if (delta < 0 && seciliHoca == TeknikDirektorTuru.AltyapiciHoca)
        {
            return Mathf.RoundToInt(delta * 0.8f);
        }
        return delta;
    }

    private static string HocaKisaBilgisiGetir(TeknikDirektorTuru hoca)
    {
        switch (hoca)
        {
            case TeknikDirektorTuru.HucumcuHoca:
                return "Hücumcu Hoca (Gol +%15 / Risk +%10)";
            case TeknikDirektorTuru.AltyapiciHoca:
                return "Altyapıcı Hoca (5H: +1 Güç, -%20 Kasa)";
            case TeknikDirektorTuru.EfsaneHoca:
                return "Efsane Hoca (Derbi +3, -%20 Trft)";
            default:
                return "Teknik Direktör Seçilmedi";
        }
    }

    public void PuanDurumuAcKapat()
    {
        if (!kariyerAktif || puanDurumuPanel == null) return;

        bool yeniDurum = !puanDurumuPanel.activeSelf;
        if (yeniDurum)
        {
            PanelAyarla(tesislerPanel, false);
            PanelAyarla(muzePanel, false);
            PuanDurumunuGuncelle();
        }

        puanDurumuPanel.SetActive(yeniDurum);
    }

    public void PuanDurumuKapat()
    {
        PanelAyarla(puanDurumuPanel, false);
    }

    public void OnizlemeGuncelle(int yon)
    {
        if (yon == 0 || aktifKart == null || oyunBitti)
        {
            OnizlemeNoktasiniAyarla(taraftarOnizlemeNoktasi, false);
            OnizlemeNoktasiniAyarla(kasaOnizlemeNoktasi, false);
            OnizlemeNoktasiniAyarla(moralOnizlemeNoktasi, false);
            OnizlemeNoktasiniAyarla(yonetimOnizlemeNoktasi, false);
            return;
        }

        bool saga = yon > 0;
        OnizlemeNoktasiniAyarla(taraftarOnizlemeNoktasi, (saga ? aktifKart.sagTaraftar : aktifKart.solTaraftar) != 0);
        OnizlemeNoktasiniAyarla(kasaOnizlemeNoktasi, (saga ? aktifKart.sagKasa : aktifKart.solKasa) != 0);
        OnizlemeNoktasiniAyarla(moralOnizlemeNoktasi, (saga ? aktifKart.sagMoral : aktifKart.solMoral) != 0);
        OnizlemeNoktasiniAyarla(yonetimOnizlemeNoktasi, (saga ? aktifKart.sagYonetim : aktifKart.solYonetim) != 0);
    }

    private void KariyeriKaydet()
    {
        if (!kariyerAktif || oyunBitti || ligYoneticisi == null || ligYoneticisi.SezonBittiMi) return;

        KariyerKayitVerisi kayit = new KariyerKayitVerisi
        {
            taraftar = taraftar,
            kasa = kasa,
            moral = moral,
            yonetim = yonetim,
            kadroGucu = kadroGucu,
            sezonNumarasi = sezonNumarasi,
            sezonHedefSirasi = sezonHedefSirasi,
            sezonHedefMetni = sezonHedefMetni,
            superLigKupasi = superLigKupasi,
            turkiyeKupasi = turkiyeKupasi,
            avrupaKupasi = avrupaKupasi,
            teknikDirektor = (int)seciliHoca,
            altyapiHocaHaftaSayaci = altyapiHocaHaftaSayaci,
            sezonSponsoru = (int)sezonSponsoru,
            sponsorSecildiMi = sponsorSecildiMi,
            altyapiSeviye = altyapiSeviye,
            stadyumSeviye = stadyumSeviye,
            ustUsteGalibiyet = ustUsteGalibiyet,
            toplamKariyerPuani = toplamKariyerPuani,
            basarimDerbiFatihi = basarimDerbiFatihi,
            basarim61Dakika = basarim61Dakika,
            basarimEkonomi = basarimEkonomi,
            basarimUcluTac = basarimUcluTac,
            basarimAltyapi = basarimAltyapi,
            basarimFirtina = basarimFirtina,
            yazTransferiYapildi = yazTransferiYapildi,
            kisTransferiYapildi = kisTransferiYapildi,
            transferModuAktif = transferModuAktif,
            aktifTransferYazMi = aktifTransferYazMi,
            kalanTransferKarti = kalanTransferKarti,
            taraftarUyariVerildi = taraftarUyariVerildi,
            kasaUyariVerildi = kasaUyariVerildi,
            moralUyariVerildi = moralUyariVerildi,
            yonetimUyariVerildi = yonetimUyariVerildi,
            ligVerisi = ligYoneticisi.KayitOlustur()
        };

        for (int i = 0; i < bekleyenZincirler.Count; i++)
        {
            kayit.bekleyenZincirler.Add(new PlanliZincirKaydi
            {
                hedefSezon = bekleyenZincirler[i].hedefSezon,
                hedefHafta = bekleyenZincirler[i].hedefHafta,
                kartAdi = bekleyenZincirler[i].kartAdi
            });
        }

        string json = JsonUtility.ToJson(kayit);
        PlayerPrefs.SetString(KayitAnahtari, json);
        PlayerPrefs.Save();
    }

    private bool KayitliKariyerYukle()
    {
        if (!KayitVerisiniOku(out KariyerKayitVerisi kayit)) return false;

        kadroGucu = kayit.kadroGucu > 0
            ? Mathf.Clamp(kayit.kadroGucu, MinKadroGucu, MaxKadroGucu)
            : LigYoneticisi.VarsayilanKadroGucu;

        if (ligYoneticisi == null || !ligYoneticisi.KayitYukle(kayit.ligVerisi, kadroGucu)) return false;

        taraftar = Mathf.Clamp(kayit.taraftar, MinDeger, MaxDeger);
        kasa = Mathf.Clamp(kayit.kasa, MinDeger, MaxDeger);
        moral = Mathf.Clamp(kayit.moral, MinDeger, MaxDeger);
        yonetim = Mathf.Clamp(kayit.yonetim, MinDeger, MaxDeger);

        sezonNumarasi = Mathf.Max(1, kayit.sezonNumarasi);
        sezonHedefSirasi = Mathf.Clamp(kayit.sezonHedefSirasi > 0 ? kayit.sezonHedefSirasi : 4, 1, 18);
        sezonHedefMetni = string.IsNullOrEmpty(kayit.sezonHedefMetni) ? "Süper Lig'de İlk 4'e Gir" : kayit.sezonHedefMetni;
        superLigKupasi = Mathf.Max(0, kayit.superLigKupasi);
        turkiyeKupasi = Mathf.Max(0, kayit.turkiyeKupasi);
        avrupaKupasi = Mathf.Max(0, kayit.avrupaKupasi);

        seciliHoca = Enum.IsDefined(typeof(TeknikDirektorTuru), kayit.teknikDirektor)
            ? (TeknikDirektorTuru)kayit.teknikDirektor
            : TeknikDirektorTuru.Yok;
        altyapiHocaHaftaSayaci = Mathf.Max(0, kayit.altyapiHocaHaftaSayaci);
        hocaDegisimiModu = false;

        sezonSponsoru = Enum.IsDefined(typeof(SponsorTuru), kayit.sezonSponsoru)
            ? (SponsorTuru)kayit.sezonSponsoru
            : SponsorTuru.Yok;
        sponsorSecildiMi = kayit.sponsorSecildiMi;
        biletFiyatiSecildiMi = false;
        geciciBiletEvBonusu = 0f;
        altyapiSeviye = Mathf.Clamp(kayit.altyapiSeviye > 0 ? kayit.altyapiSeviye : 1, 1, MaxTesisSeviyesi);
        stadyumSeviye = Mathf.Clamp(kayit.stadyumSeviye > 0 ? kayit.stadyumSeviye : 1, 1, MaxTesisSeviyesi);

        ustUsteGalibiyet = Mathf.Max(0, kayit.ustUsteGalibiyet);
        toplamKariyerPuani = Mathf.Max(0, kayit.toplamKariyerPuani);
        basarimDerbiFatihi = kayit.basarimDerbiFatihi;
        basarim61Dakika = kayit.basarim61Dakika;
        basarimEkonomi = kayit.basarimEkonomi;
        basarimUcluTac = kayit.basarimUcluTac;
        basarimAltyapi = kayit.basarimAltyapi;
        basarimFirtina = kayit.basarimFirtina;

        yazTransferiYapildi = kayit.yazTransferiYapildi;
        kisTransferiYapildi = kayit.kisTransferiYapildi;
        transferModuAktif = kayit.transferModuAktif;
        aktifTransferYazMi = kayit.aktifTransferYazMi;
        kalanTransferKarti = Mathf.Max(0, kayit.kalanTransferKarti);

        taraftarUyariVerildi = kayit.taraftarUyariVerildi;
        kasaUyariVerildi = kayit.kasaUyariVerildi;
        moralUyariVerildi = kayit.moralUyariVerildi;
        yonetimUyariVerildi = kayit.yonetimUyariVerildi;
        krizSonrasiAksiyon = KrizSonrasiAksiyon.SonrakiHafta;

        bekleyenZincirler.Clear();
        if (kayit.bekleyenZincirler != null)
        {
            for (int i = 0; i < kayit.bekleyenZincirler.Count; i++)
            {
                if (kayit.bekleyenZincirler[i] != null && !string.IsNullOrEmpty(kayit.bekleyenZincirler[i].kartAdi))
                {
                    bekleyenZincirler.Add(kayit.bekleyenZincirler[i]);
                }
            }
        }

        oyunBitti = false;
        kariyerAktif = true;
        sonMacBasinAdayi = false;
        basinToplantisiAktif = false;
        aktifKart = null;

        buPencereGosterilenTransferler.Clear();
        kalanHavuzlar.Clear();
        sonGosterilenKartlar.Clear();
        return true;
    }

    private bool KayitVerisiniOku(out KariyerKayitVerisi kayit)
    {
        kayit = null;
        if (!PlayerPrefs.HasKey(KayitAnahtari)) return false;

        string json = PlayerPrefs.GetString(KayitAnahtari, string.Empty);
        if (string.IsNullOrEmpty(json)) return false;

        try
        {
            kayit = JsonUtility.FromJson<KariyerKayitVerisi>(json);
            if (kayit == null || kayit.ligVerisi == null || kayit.ligVerisi.sezonBitti ||
                kayit.ligVerisi.takimlar == null || kayit.ligVerisi.takimlar.Count == 0)
            {
                kayit = null;
                return false;
            }
            return true;
        }
        catch
        {
            kayit = null;
            return false;
        }
    }

    private void KaydiSil()
    {
        if (PlayerPrefs.HasKey(KayitAnahtari))
        {
            PlayerPrefs.DeleteKey(KayitAnahtari);
            PlayerPrefs.Save();
        }
    }

    private void DevamEtButonunuGuncelle()
    {
        bool bellekKaydiVar = kariyerAktif && !oyunBitti && ligYoneticisi != null && !ligYoneticisi.SezonBittiMi;
        bool diskKaydiVar = KayitVerisiniOku(out KariyerKayitVerisi diskKayit);
        bool devamAktif = bellekKaydiVar || diskKaydiVar;

        if (devamEtButonu != null) devamEtButonu.interactable = devamAktif;

        int gosterilenSezon = 1;
        int gosterilenLigKupa = 0;
        int gosterilenTurkiyeKupa = 0;
        int gosterilenAvrupaKupa = 0;

        if (bellekKaydiVar)
        {
            gosterilenSezon = sezonNumarasi;
            gosterilenLigKupa = superLigKupasi;
            gosterilenTurkiyeKupa = turkiyeKupasi;
            gosterilenAvrupaKupa = avrupaKupasi;

            if (devamEtButonMetni != null)
            {
                int hafta = Mathf.Clamp(ligYoneticisi.MevcutLigHaftasi, 1, LigYoneticisi.ToplamLigHaftasi);
                int puan = ligYoneticisi.TrabzonsporBilgisiGetir().puan;
                devamEtButonMetni.text = "DEVAM ET  (S" + sezonNumarasi + " • H" + hafta + " • " + puan + " P)";
            }
        }
        else if (diskKaydiVar && diskKayit != null && diskKayit.ligVerisi != null)
        {
            gosterilenSezon = Mathf.Max(1, diskKayit.sezonNumarasi);
            gosterilenLigKupa = Mathf.Max(0, diskKayit.superLigKupasi);
            gosterilenTurkiyeKupa = Mathf.Max(0, diskKayit.turkiyeKupasi);
            gosterilenAvrupaKupa = Mathf.Max(0, diskKayit.avrupaKupasi);

            if (devamEtButonMetni != null)
            {
                int hafta = Mathf.Clamp(diskKayit.ligVerisi.mevcutLigHaftasi, 1, LigYoneticisi.ToplamLigHaftasi);
                int tsIdx = Mathf.Clamp(diskKayit.ligVerisi.trabzonIndeks, 0, diskKayit.ligVerisi.takimlar.Count - 1);
                int puan = diskKayit.ligVerisi.takimlar[tsIdx].puan;
                devamEtButonMetni.text = "DEVAM ET  (S" + gosterilenSezon + " • H" + hafta + " • " + puan + " P)";
            }
        }
        else if (devamEtButonMetni != null)
        {
            devamEtButonMetni.text = "DEVAM ET  (Kayıt Yok)";
        }

        if (menuMuzeMetni != null)
        {
            menuMuzeMetni.text = devamAktif
                ? "MÜZE & BAŞARIMLAR (S" + gosterilenSezon + ") • Lig:" + gosterilenLigKupa + " Kupa:" + gosterilenTurkiyeKupa + " Avr:" + gosterilenAvrupaKupa
                : "MÜZE & BAŞARIMLAR • Lig: 0 • Kupa: 0 • Avrupa: 0";
        }
    }

    private bool KrizVeyaGameOverIsle(KrizSonrasiAksiyon sonrakiAksiyon)
    {
        if (taraftar <= MinDeger && taraftarUyariVerildi)
        {
            BarlariAnindaGuncelle();
            GameOverAc("TRİBÜNLER İSTİFA İSTİYOR!", "Verilen son şansa rağmen Papara Park 'Yönetim İstifa!' tezahüratlarıyla inliyor. Taraftarın desteğini tamamen kaybettin ve görevden ayrıldın.");
            return true;
        }

        if (kasa <= MinDeger && kasaUyariVerildi)
        {
            BarlariAnindaGuncelle();
            GameOverAc("KULÜP İFLAS EŞİĞİNDE!", "Mali uyarıya rağmen kulüp kasası yeniden sıfırlandı! UEFA yaptırımları ve transfer yasağı sonrası olağanüstü mali kurul seni görevden aldı.");
            return true;
        }

        if (moral <= MinDeger && moralUyariVerildi)
        {
            BarlariAnindaGuncelle();
            GameOverAc("SOYUNMA ODASI KARIŞTI!", "Takım içi kriz toparlanamadı ve moral yeniden dibe vurdu. Futbolcular antrenmana çıkmayı reddedince yönetim seninle yolları ayırdı.");
            return true;
        }

        if (yonetim <= MinDeger && yonetimUyariVerildi)
        {
            BarlariAnindaGuncelle();
            GameOverAc("GÜVENOYUNU KAYBETTİN!", "Yönetim kurulunun verdiği son şansı da kaybettin. Olağanüstü genel kurul kararı alındı ve Trabzonspor başkanlık dönemin sona erdi.");
            return true;
        }

        List<string> uyarilanBarlar = new List<string>();

        if (taraftar <= MinDeger && !taraftarUyariVerildi) { taraftarUyariVerildi = true; taraftar = KrizKurtarmaDegeri; uyarilanBarlar.Add("Taraftar"); }
        if (kasa <= MinDeger && !kasaUyariVerildi) { kasaUyariVerildi = true; kasa = KrizKurtarmaDegeri; uyarilanBarlar.Add("Kasa"); }
        if (moral <= MinDeger && !moralUyariVerildi) { moralUyariVerildi = true; moral = KrizKurtarmaDegeri; uyarilanBarlar.Add("Moral"); }
        if (yonetim <= MinDeger && !yonetimUyariVerildi) { yonetimUyariVerildi = true; yonetim = KrizKurtarmaDegeri; uyarilanBarlar.Add("Yönetim"); }

        if (uyarilanBarlar.Count > 0)
        {
            BarlariAnindaGuncelle();
            KariyeriKaydet();
            krizSonrasiAksiyon = sonrakiAksiyon;

            if (sesYoneticisi != null)
            {
                sesYoneticisi.UyariSesiCal();
                sesYoneticisi.TitresimCal();
            }

            string barListesi = string.Join(", ", uyarilanBarlar);
            if (kritikUyariBaslikMetni != null) kritikUyariBaslikMetni.text = "KRİTİK UYARI!";
            if (kritikUyariMetni != null)
            {
                kritikUyariMetni.text = "KRİTİK UYARI!\n\n"
                    + barListesi + " dibe vurdu, toparlamazsan kovulacaksın!\n\n"
                    + "Camia sana son bir şans tanıdı (" + barListesi + " → 10).\n"
                    + "Aynı bar bu sezonda tekrar 0'a düşerse görevin sona erecek!";
            }

            PanelAyarla(haftalikHubPanel, false);
            PanelAyarla(kartPanel, false);
            PanelAyarla(macSonucuPanel, false);
            PanelAyarla(puanDurumuPanel, false);
            PanelAyarla(biletPanel, false);
            PanelAyarla(kritikUyariPanel, true);
            return true;
        }

        return false;
    }

    private void OzelKartGoster(KartVerisi kart, string rozetBasligi, Color rozetRengi)
    {
        aktifKart = kart;
        KartArayuzunuGuncelle(kart, rozetBasligi, rozetRengi);

        PanelAyarla(haftalikHubPanel, false);
        PanelAyarla(kartPanel, true);

        if (kartKaydirma != null)
        {
            kartKaydirma.EtkilesimiAyarla(true);
            kartKaydirma.KartAyarla(kart, true);
        }
    }

    private bool TureGoreKartGoster(KartTuru tur, bool evSahibiMi)
    {
        KartVerisi secilen = HavuzdanKartCek(tur, evSahibiMi);
        if (secilen == null && tur != KartTuru.Normal) secilen = HavuzdanKartCek(KartTuru.Normal, evSahibiMi);
        if (secilen == null) return false;

        string baslik;
        Color renk;
        switch (secilen.kartTuru)
        {
            case KartTuru.Derbi: baslik = "DERBİ ÖNCESİ KRİTİK KARAR"; renk = RozetDerbiRenk; break;
            case KartTuru.Avrupa: baslik = "AVRUPA GECESİ KARARI"; renk = RozetAvrupaRenk; break;
            default: baslik = "KULÜP GÜNDEMİ"; renk = RozetNormalRenk; break;
        }

        OzelKartGoster(secilen, baslik, renk);
        return true;
    }

    private KartVerisi HavuzdanKartCek(KartTuru tur, bool evSahibiMi)
    {
        if (kartListesi == null || kartListesi.Count == 0) return null;

        if (!kalanHavuzlar.TryGetValue(tur, out List<KartVerisi> havuz))
        {
            havuz = new List<KartVerisi>();
            kalanHavuzlar[tur] = havuz;
        }

        List<int> uygunIndeksler = UygunKartIndeksleriniTopla(havuz, evSahibiMi);

        if (uygunIndeksler.Count == 0)
        {
            havuz.Clear();
            for (int i = 0; i < kartListesi.Count; i++)
            {
                if (kartListesi[i] != null && kartListesi[i].kartTuru == tur) havuz.Add(kartListesi[i]);
            }
            uygunIndeksler = UygunKartIndeksleriniTopla(havuz, evSahibiMi);
        }

        if (uygunIndeksler.Count == 0) return null;

        sonGosterilenKartlar.TryGetValue(tur, out KartVerisi onceki);
        int rastgelePoz = UnityEngine.Random.Range(0, uygunIndeksler.Count);
        int secilenHavuzIndeksi = uygunIndeksler[rastgelePoz];

        if (uygunIndeksler.Count > 1 && havuz[secilenHavuzIndeksi] == onceki)
        {
            secilenHavuzIndeksi = uygunIndeksler[(rastgelePoz + 1) % uygunIndeksler.Count];
        }

        KartVerisi kart = havuz[secilenHavuzIndeksi];
        havuz.RemoveAt(secilenHavuzIndeksi);
        sonGosterilenKartlar[tur] = kart;
        return kart;
    }

    private static List<int> UygunKartIndeksleriniTopla(List<KartVerisi> havuz, bool evSahibiMi)
    {
        List<int> uygunlar = new List<int>();
        for (int i = 0; i < havuz.Count; i++)
        {
            if (havuz[i] != null && havuz[i].SahaKosulunaUygunMu(evSahibiMi)) uygunlar.Add(i);
        }
        return uygunlar;
    }

    private void HaftaninMaciniOynat()
    {
        if (ligYoneticisi == null) return;

        float biletBonusu = geciciBiletEvBonusu;
        biletFiyatiSecildiMi = false;
        geciciBiletEvBonusu = 0f;

        MacSimulasyonSonucu sonuc = ligYoneticisi.SiradakiMaciSimuleEt(
            kadroGucu, taraftar, kasa, moral, yonetim, seciliHoca, biletBonusu);
        sonMacBasinAdayi = sonuc.macBilgisi.derbiMi || sonuc.macBilgisi.avrupaMaciMi || sonuc.macBilgisi.turkiyeKupasiMi;

        // Efsane Hoca: Taraftar düşüşleri %20 azalır
        int netTaraftar = TaraftarDususunuHocaIleDuzenle(sonuc.taraftarEtkisi);
        sonuc.taraftarEtkisi = netTaraftar;

        // Antrenman & Stadyum Tesisi: Moral kaybını azaltır + Galibiyette ekstra Kasa geliri!
        int netMoral = sonuc.moralEtkisi;
        if (netMoral < 0 && stadyumSeviye > 1)
        {
            netMoral = Mathf.Min(-1, netMoral + (stadyumSeviye - 1));
            if (sonuc.beraberlik) netMoral = 0;
        }
        sonuc.moralEtkisi = netMoral;

        sonMacStadyumKasaGeliri = sonuc.galibiyet ? stadyumSeviye : 0;

        taraftar = Mathf.Clamp(taraftar + netTaraftar, MinDeger, MaxDeger);
        kasa = Mathf.Clamp(kasa + sonMacStadyumKasaGeliri, MinDeger, MaxDeger);
        moral = Mathf.Clamp(moral + netMoral, MinDeger, MaxDeger);
        yonetim = Mathf.Clamp(yonetim + sonuc.yonetimEtkisi, MinDeger, MaxDeger);

        // Galibiyet serisi & kupa takibi
        if (sonuc.galibiyet) ustUsteGalibiyet++;
        else ustUsteGalibiyet = 0;

        if (sonuc.turkiyeKupasiKazanildi) turkiyeKupasi++;

        // Altyapıcı Hoca: Her 5 lig haftasında Kadro Gücü +1
        altyapiKadroArtisiOldu = false;
        if (seciliHoca == TeknikDirektorTuru.AltyapiciHoca && !sonuc.macBilgisi.avrupaMaciMi && !sonuc.macBilgisi.turkiyeKupasiMi)
        {
            altyapiHocaHaftaSayaci++;
            if (altyapiHocaHaftaSayaci >= 5)
            {
                altyapiHocaHaftaSayaci = 0;
                if (kadroGucu < MaxKadroGucu)
                {
                    kadroGucu = Mathf.Clamp(kadroGucu + 1, MinKadroGucu, MaxKadroGucu);
                    ligYoneticisi.TrabzonKadroGucunuSenkronizeEt(kadroGucu);
                    altyapiKadroArtisiOldu = true;
                }
            }
        }

        BasarimlariKontrolEt(sonuc.galibiyet && sonuc.macBilgisi.derbiMi);
        DegerMetinleriniGuncelle();
        PuanDurumunuGuncelle();
        KariyeriKaydet();

        PanelAyarla(haftalikHubPanel, false);
        PanelAyarla(kartPanel, false);

        CanliMacBaslat(sonuc);
    }

    private void CanliMacBaslat(MacSimulasyonSonucu sonuc)
    {
        CanliMacDurdur();
        CanliEfektleriTemizle();

        aktifMacSonucu = sonuc;
        aktifMacOlaylari = CanliMacOlaylariUret(sonuc);
        canliMacOynuyor = true;
        altmisBirTetiklendi = false;
        sonMac61TaraftarBonusu = 0;

        PanelAyarla(macSonucuPanel, true);

        if (macSonucuTurnuvaMetni != null)
        {
            string mekan = sonuc.macBilgisi.evSahibiMi ? "Papara Park (Ev)" : "Deplasman";
            macSonucuTurnuvaMetni.text = "SEZON " + sezonNumarasi + "  •  " + sonuc.macBilgisi.turnuvaEtiketi + "  •  " + mekan;
        }

        if (macSonucuBaslikMetni != null)
        {
            macSonucuBaslikMetni.text = "MAÇ OYNANIYOR...";
            macSonucuBaslikMetni.color = CanliMacRenk;
        }

        if (macDakikaMetni != null) macDakikaMetni.text = "1'";
        if (macSonucuSkorMetni != null) macSonucuSkorMetni.text = CanliSkorMetni(sonuc.macBilgisi, 0, 0);
        if (macAnlatimMetni != null) macAnlatimMetni.text = "1' Hakem ilk düdüğü çaldı, mücadele başladı!";
        if (macSonucuPuanMetni != null) macSonucuPuanMetni.text = string.Empty;
        if (macSonucuEtkiMetni != null) macSonucuEtkiMetni.text = string.Empty;

        PanelAyarla(macHoronKutlamaObj, false);
        if (macSonucuHizliGecButonu != null) macSonucuHizliGecButonu.gameObject.SetActive(true);
        if (macSonucuHoronButonu != null) macSonucuHoronButonu.gameObject.SetActive(false);
        if (macSonucuDevamButonu != null) macSonucuDevamButonu.gameObject.SetActive(false);

        canliMacCoroutini = StartCoroutine(CanliMacAkisiCoroutini());
    }

    private IEnumerator CanliMacAkisiCoroutini()
    {
        float gecenSure = 0f;
        int olayIndeksi = 0;
        int anlikTsGol = 0;
        int anlikRakipGol = 0;

        List<string> gorunenSatirlar = new List<string> { "1' İlk düdük çaldı, mücadele başladı!" };

        while (gecenSure < CanliMacSuresi)
        {
            gecenSure += Time.deltaTime;
            float oran = Mathf.Clamp01(gecenSure / CanliMacSuresi);
            int dakika = Mathf.Clamp(Mathf.RoundToInt(Mathf.Lerp(1f, 90f, oran)), 1, 90);

            if (macDakikaMetni != null) macDakikaMetni.text = dakika + "'";

            bool satirEklendi = false;
            bool golDuraklat = false;
            bool altmisBirDuraklat = false;

            while (olayIndeksi < aktifMacOlaylari.Count && aktifMacOlaylari[olayIndeksi].dakika <= dakika)
            {
                CanliMacOlayi olay = aktifMacOlaylari[olayIndeksi];
                olayIndeksi++;

                if (olay.tsGol)
                {
                    anlikTsGol++;
                    golDuraklat = true;
                    GolKutlamasiTetikle();
                }

                if (olay.rakipGol) anlikRakipGol++;

                if (olay.altmisBirinciDakika)
                {
                    altmisBirTetiklendi = true;
                    altmisBirDuraklat = true;

                    if (macDakikaMetni != null) macDakikaMetni.text = "61'";

                    if (aktifMacSonucu.macBilgisi.evSahibiMi)
                    {
                        AltmisBirTaraftarBonusuUygula();
                        if (sesYoneticisi != null) sesYoneticisi.TribunCoskuSesiCal();
                    }

                    AltmisBirShowEfektiTetikle(aktifMacSonucu.macBilgisi.evSahibiMi);
                }

                gorunenSatirlar.Add(olay.metin);
                satirEklendi = true;
            }

            if (satirEklendi)
            {
                if (macSonucuSkorMetni != null)
                    macSonucuSkorMetni.text = CanliSkorMetni(aktifMacSonucu.macBilgisi, anlikTsGol, anlikRakipGol);
                if (macAnlatimMetni != null)
                    macAnlatimMetni.text = SonSatirlariBirlestir(gorunenSatirlar, 5);
            }

            // Her golde "GOOOOL!" banner'ı 2-3 sn net görünür kalsın; 61. dakikada 0.6 sn vurgulansın
            if (golDuraklat)
            {
                yield return new WaitForSeconds(2.2f);
            }
            else if (altmisBirDuraklat)
            {
                yield return new WaitForSeconds(0.6f);
            }
            else
            {
                yield return null;
            }
        }

        canliMacCoroutini = null;
        CanliMaciTamamla();
    }

    private void CanliMaciTamamla()
    {
        canliMacOynuyor = false;
        MacSimulasyonSonucu sonuc = aktifMacSonucu;

        // Hızlı Geç yapıldıysa ve ev sahibi maçta 61. dakika bonusu henüz verilmediyse uygula
        if (!altmisBirTetiklendi && sonuc.macBilgisi.evSahibiMi)
        {
            altmisBirTetiklendi = true;
            AltmisBirTaraftarBonusuUygula();
        }

        if (macDakikaRozetImg != null) macDakikaRozetImg.color = RozetNormalRenk;
        if (macDakikaMetni != null) macDakikaMetni.text = sonuc.penaltiOynandi ? "PEN" : "MS";
        if (macSonucuSkorMetni != null) macSonucuSkorMetni.text = sonuc.skorMetni;

        if (macAnlatimMetni != null)
        {
            List<string> ozetSatirlar = new List<string>();
            for (int i = 0; i < aktifMacOlaylari.Count; i++) ozetSatirlar.Add(aktifMacOlaylari[i].metin);
            ozetSatirlar.Add("90' Maç sona erdi!");
            macAnlatimMetni.text = SonSatirlariBirlestir(ozetSatirlar, 5);
        }

        bool horonlukGalibiyet = sonuc.galibiyet && (sonuc.macBilgisi.derbiMi || sonuc.macBilgisi.avrupaMaciMi || sonuc.macBilgisi.turkiyeKupasiMi);

        if (macSonucuBaslikMetni != null)
        {
            macSonucuBaslikMetni.text = horonlukGalibiyet ? "HORON ZAMANI! • " + sonuc.sonucBasligi : sonuc.sonucBasligi;
            macSonucuBaslikMetni.color = sonuc.galibiyet
                ? SonucGalibiyetRenk
                : (sonuc.beraberlik ? SonucBeraberlikRenk : SonucMaglubiyetRenk);
        }

        if (macSonucuPuanMetni != null) macSonucuPuanMetni.text = sonuc.puanOzeti;

        if (macSonucuEtkiMetni != null)
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("Taraftar ").Append(IsaretliMetin(sonuc.taraftarEtkisi));
            if (sonMac61TaraftarBonusu > 0) sb.Append(" (+").Append(sonMac61TaraftarBonusu).Append(" 61')");
            sb.Append(" • Moral ").Append(IsaretliMetin(sonuc.moralEtkisi));
            sb.Append(" • Yönetim ").Append(IsaretliMetin(sonuc.yonetimEtkisi));
            if (sonMacStadyumKasaGeliri > 0) sb.Append(" • Kasa +").Append(sonMacStadyumKasaGeliri);
            if (altyapiKadroArtisiOldu) sb.Append(" • Altyapı +1 Güç!");
            macSonucuEtkiMetni.text = sb.ToString();
        }

        if (macSonucuHizliGecButonu != null) macSonucuHizliGecButonu.gameObject.SetActive(false);
        if (macSonucuDevamButonu != null) macSonucuDevamButonu.gameObject.SetActive(true);
        if (macSonucuHoronButonu != null) macSonucuHoronButonu.gameObject.SetActive(sonuc.galibiyet);

        if (horonlukGalibiyet)
        {
            MacSonuHoronTetikle();
            if (sesYoneticisi != null) sesYoneticisi.TitresimCal();
        }
        else if (sesYoneticisi != null)
        {
            if (sonuc.galibiyet) sesYoneticisi.GalibiyetSesiCal();
            else if (!sonuc.beraberlik) sesYoneticisi.UyariSesiCal();
            else sesYoneticisi.ButonSesiCal();
        }
    }

    private void AltmisBirTaraftarBonusuUygula()
    {
        sonMac61TaraftarBonusu = 1;
        taraftar = Mathf.Clamp(taraftar + 1, MinDeger, MaxDeger);
        DegerMetinleriniGuncelle();
        BasarimlariKontrolEt();
        KariyeriKaydet();
    }

    private void GolKutlamasiTetikle()
    {
        if (sesYoneticisi != null) sesYoneticisi.GolSesiCal();

        if (golEfektCoroutini != null) StopCoroutine(golEfektCoroutini);
        golEfektCoroutini = StartCoroutine(GolBannerCoroutini());

        if (kartSarsintiCoroutini != null) StopCoroutine(kartSarsintiCoroutini);
        kartSarsintiCoroutini = StartCoroutine(KartSarsintiCoroutini(0.55f, 16f));

        if (parlamaCoroutini != null) StopCoroutine(parlamaCoroutini);
        parlamaCoroutini = StartCoroutine(BordoMaviParlamaCoroutini(2.50f, true));
    }

    private IEnumerator GolBannerCoroutini()
    {
        if (golKutlamaBanner == null) yield break;

        golKutlamaSayaci++;
        if (golKutlamaMetni != null)
        {
            golKutlamaMetni.text = (golKutlamaSayaci % 2 == 1) ? "GOOOOL!" : "FIRTINA ATTI!";
        }

        RectTransform rect = golKutlamaBanner.GetComponent<RectTransform>();
        golKutlamaBanner.SetActive(true);

        // Scale punch giriş (0.18s): 0.45 -> 1.18 -> 1.0
        float t = 0f;
        while (t < 0.18f)
        {
            t += Time.deltaTime;
            float p = Mathf.Clamp01(t / 0.18f);
            float olcek = Mathf.Lerp(0.45f, 1.18f, p);
            if (rect != null) rect.localScale = new Vector3(olcek, olcek, 1f);
            if (golKutlamaGrubu != null) golKutlamaGrubu.alpha = p;
            yield return null;
        }

        t = 0f;
        while (t < 0.10f)
        {
            t += Time.deltaTime;
            float olcek = Mathf.Lerp(1.18f, 1.0f, Mathf.Clamp01(t / 0.10f));
            if (rect != null) rect.localScale = new Vector3(olcek, olcek, 1f);
            if (golKutlamaGrubu != null) golKutlamaGrubu.alpha = 1f;
            yield return null;
        }

        // Ekranda belirgin kalma ve coşkulu kutlama nabzı (1.95s)
        t = 0f;
        while (t < 1.95f)
        {
            t += Time.deltaTime;
            float nabiz = 1.0f + Mathf.Sin(t * Mathf.PI * 4.5f) * 0.065f;
            float egim = Mathf.Sin(t * Mathf.PI * 3.5f) * 2.8f;
            if (rect != null)
            {
                rect.localScale = new Vector3(nabiz, nabiz, 1f);
                rect.localRotation = Quaternion.Euler(0f, 0f, egim);
            }
            yield return null;
        }

        // Yumuşak çıkış (0.27s) -> Toplam ~2.5 saniye
        t = 0f;
        while (t < 0.27f)
        {
            t += Time.deltaTime;
            float p = Mathf.Clamp01(t / 0.27f);
            float olcek = Mathf.Lerp(1.0f, 0.84f, p);
            if (rect != null)
            {
                rect.localScale = new Vector3(olcek, olcek, 1f);
                rect.localRotation = Quaternion.identity;
            }
            if (golKutlamaGrubu != null) golKutlamaGrubu.alpha = 1f - p;
            yield return null;
        }

        if (rect != null)
        {
            rect.localScale = Vector3.one;
            rect.localRotation = Quaternion.identity;
        }
        if (golKutlamaGrubu != null) golKutlamaGrubu.alpha = 0f;
        golKutlamaBanner.SetActive(false);
        golEfektCoroutini = null;
    }

    private IEnumerator KartSarsintiCoroutini(float sure, float siddet)
    {
        if (macSonucuKartiRect == null) yield break;

        float t = 0f;
        while (t < sure)
        {
            t += Time.deltaTime;
            float azalma = 1f - Mathf.Clamp01(t / sure);
            float x = UnityEngine.Random.Range(-1f, 1f) * siddet * azalma;
            float y = UnityEngine.Random.Range(-1f, 1f) * (siddet * 0.65f) * azalma;
            macSonucuKartiRect.anchoredPosition = new Vector2(x, y);
            yield return null;
        }

        macSonucuKartiRect.anchoredPosition = Vector2.zero;
        kartSarsintiCoroutini = null;
    }

    private IEnumerator BordoMaviParlamaCoroutini(float sure, bool hizliGecis)
    {
        if (macEfektParlamaImg == null) yield break;

        Color bordo = new Color(0.84f, 0.10f, 0.30f, 0.72f);
        Color mavi = new Color(0.24f, 0.76f, 0.98f, 0.72f);

        float t = 0f;
        float dalgaHizi = hizliGecis ? 5.0f : 2.6f;
        while (t < sure)
        {
            t += Time.deltaTime;
            float p = Mathf.Clamp01(t / sure);
            float dalga = Mathf.Sin(t * Mathf.PI * dalgaHizi) * 0.5f + 0.5f;
            Color c = Color.Lerp(bordo, mavi, dalga);
            float girisCikis = Mathf.Min(1f, t / 0.14f) * Mathf.Min(1f, (sure - t) / 0.30f);
            c.a = Mathf.Clamp01(girisCikis) * 0.78f;
            macEfektParlamaImg.color = c;
            yield return null;
        }

        macEfektParlamaImg.color = new Color(1f, 1f, 1f, 0f);
        parlamaCoroutini = null;
    }

    private void AltmisBirShowEfektiTetikle(bool evSahibiMi)
    {
        if (altmisBirEfektCoroutini != null) StopCoroutine(altmisBirEfektCoroutini);
        altmisBirEfektCoroutini = StartCoroutine(AltmisBirShowCoroutini(evSahibiMi));

        if (parlamaCoroutini != null) StopCoroutine(parlamaCoroutini);
        parlamaCoroutini = StartCoroutine(BordoMaviParlamaCoroutini(1.1f, false));
    }

    private IEnumerator AltmisBirShowCoroutini(bool evSahibiMi)
    {
        Color vurguRenk = evSahibiMi ? new Color(0.95f, 0.72f, 0.14f, 1f) : new Color(0.18f, 0.62f, 0.92f, 1f);
        if (macDakikaRozetImg != null) macDakikaRozetImg.color = vurguRenk;

        if (altmisBirMesaleGrubu != null)
        {
            altmisBirMesaleGrubu.SetActive(true);
            RectTransform rect = altmisBirMesaleGrubu.GetComponent<RectTransform>();

            float sure = 1.05f;
            float t = 0f;
            while (t < sure)
            {
                t += Time.deltaTime;
                float p = Mathf.Clamp01(t / sure);
                float alfa = Mathf.Sin(p * Mathf.PI);
                if (altmisBirMesaleCanvasGrubu != null) altmisBirMesaleCanvasGrubu.alpha = alfa;
                if (rect != null)
                {
                    float s = 0.96f + Mathf.Sin(p * Mathf.PI * 3f) * 0.05f;
                    rect.localScale = new Vector3(s, s, 1f);
                }
                yield return null;
            }

            if (rect != null) rect.localScale = Vector3.one;
            if (altmisBirMesaleCanvasGrubu != null) altmisBirMesaleCanvasGrubu.alpha = 0f;
            altmisBirMesaleGrubu.SetActive(false);
        }
        else
        {
            yield return new WaitForSeconds(0.9f);
        }

        if (macDakikaRozetImg != null) macDakikaRozetImg.color = RozetNormalRenk;
        altmisBirEfektCoroutini = null;
    }

    public void MacSonuHoronAcKapat()
    {
        if (HoronAktifMi())
        {
            HoronuDurdurVeSifirla();
        }
        else
        {
            MacSonuHoronTetikle();
        }
    }

    public void SezonSonuHoronAcKapat()
    {
        if (HoronAktifMi())
        {
            HoronuDurdurVeSifirla();
        }
        else
        {
            SezonSonuHoronTetikle();
        }
    }

    private bool HoronAktifMi()
    {
        return horonAnimasyonCoroutini != null || (sesYoneticisi != null && sesYoneticisi.HoronCaliyorMu);
    }

    private void HoronuDurdurVeSifirla()
    {
        if (sesYoneticisi != null) sesYoneticisi.HoronDurdur();
        if (horonAnimasyonCoroutini != null)
        {
            StopCoroutine(horonAnimasyonCoroutini);
            horonAnimasyonCoroutini = null;
        }

        HoronPozisyonlariniSifirla(macHoronZiplamaObjeleri, macHoronBaslangicPozisyonlari);
        HoronPozisyonlariniSifirla(sezonSonuHoronZiplamaObjeleri, sezonHoronBaslangicPozisyonlari);
        HoronButonMetinleriniGuncelle(false);
    }

    private void HoronButonMetinleriniGuncelle(bool caliyor)
    {
        if (macSonucuHoronButonu != null)
        {
            TMP_Text metin = macSonucuHoronButonu.GetComponentInChildren<TMP_Text>();
            if (metin != null) metin.text = caliyor ? "HORONU DURDUR" : "HORON TEP!";
        }

        if (sezonSonuHoronButonu != null)
        {
            TMP_Text metin = sezonSonuHoronButonu.GetComponentInChildren<TMP_Text>();
            if (metin != null) metin.text = caliyor ? "HORONU DURDUR" : "HORON TEP! (TEKRAR KUTLA)";
        }
    }

    public void MacSonuHoronTetikle()
    {
        if (sesYoneticisi != null) sesYoneticisi.HoronCalsin();

        if (macHoronBaslikMetni != null) macHoronBaslikMetni.text = "HORON ZAMANI!";
        PanelAyarla(macHoronKutlamaObj, true);
        HoronButonMetinleriniGuncelle(true);

        if (horonAnimasyonCoroutini != null) StopCoroutine(horonAnimasyonCoroutini);
        horonAnimasyonCoroutini = StartCoroutine(HoronZiplamaCoroutini(macHoronZiplamaObjeleri, macHoronBaslangicPozisyonlari, 30.0f));

        if (parlamaCoroutini != null) StopCoroutine(parlamaCoroutini);
        parlamaCoroutini = StartCoroutine(BordoMaviParlamaCoroutini(1.2f, true));
    }

    public void SezonSonuHoronTetikle()
    {
        if (sesYoneticisi != null) sesYoneticisi.HoronCalsin();
        PanelAyarla(sezonSonuHoronObj, true);
        HoronButonMetinleriniGuncelle(true);

        if (horonAnimasyonCoroutini != null) StopCoroutine(horonAnimasyonCoroutini);
        horonAnimasyonCoroutini = StartCoroutine(HoronZiplamaCoroutini(sezonSonuHoronZiplamaObjeleri, sezonHoronBaslangicPozisyonlari, 30.0f));
    }

    private IEnumerator HoronZiplamaCoroutini(RectTransform[] objeler, Vector2[] baslangiclar, float sure)
    {
        if (objeler == null || objeler.Length == 0 || baslangiclar == null)
        {
            horonAnimasyonCoroutini = null;
            HoronButonMetinleriniGuncelle(false);
            yield break;
        }

        // 7/8'lik Horon ritmiyle senkron (her 8'lik adım ~0.095s) yukarı-aşağı sıçrama + hafif omuz sallama!
        float t = 0f;
        const float adimSuresi = 0.095f;
        bool muzikBasladi = sesYoneticisi != null && sesYoneticisi.HoronCaliyorMu;

        while (t < sure)
        {
            if (muzikBasladi && sesYoneticisi != null && !sesYoneticisi.HoronCaliyorMu)
            {
                break;
            }

            t += Time.deltaTime;
            float olcuFazi = (t / (adimSuresi * 2f)) * Mathf.PI;

            for (int i = 0; i < objeler.Length && i < baslangiclar.Length; i++)
            {
                if (objeler[i] == null) continue;

                float fazFarki = i * 0.55f;
                float ziplama = Mathf.Abs(Mathf.Sin(olcuFazi + fazFarki)) * 18f;
                float egim = Mathf.Sin(olcuFazi + fazFarki) * 6.5f;

                objeler[i].anchoredPosition = baslangiclar[i] + new Vector2(0f, ziplama);
                objeler[i].localRotation = Quaternion.Euler(0f, 0f, egim);
            }

            yield return null;
        }

        HoronPozisyonlariniSifirla(objeler, baslangiclar);
        horonAnimasyonCoroutini = null;
        HoronButonMetinleriniGuncelle(false);
    }

    private void HoronBaslangicPozisyonlariniKaydet()
    {
        macHoronBaslangicPozisyonlari = PozisyonlariOku(macHoronZiplamaObjeleri);
        sezonHoronBaslangicPozisyonlari = PozisyonlariOku(sezonSonuHoronZiplamaObjeleri);
    }

    private static Vector2[] PozisyonlariOku(RectTransform[] objeler)
    {
        if (objeler == null) return null;
        Vector2[] pozisyonlar = new Vector2[objeler.Length];
        for (int i = 0; i < objeler.Length; i++)
        {
            pozisyonlar[i] = objeler[i] != null ? objeler[i].anchoredPosition : Vector2.zero;
        }
        return pozisyonlar;
    }

    private static void HoronPozisyonlariniSifirla(RectTransform[] objeler, Vector2[] baslangiclar)
    {
        if (objeler == null || baslangiclar == null) return;
        for (int i = 0; i < objeler.Length && i < baslangiclar.Length; i++)
        {
            if (objeler[i] != null)
            {
                objeler[i].anchoredPosition = baslangiclar[i];
                objeler[i].localRotation = Quaternion.identity;
            }
        }
    }

    private void CanliEfektleriTemizle()
    {
        if (sesYoneticisi != null) sesYoneticisi.HoronDurdur();
        if (golEfektCoroutini != null) { StopCoroutine(golEfektCoroutini); golEfektCoroutini = null; }
        if (kartSarsintiCoroutini != null) { StopCoroutine(kartSarsintiCoroutini); kartSarsintiCoroutini = null; }
        if (parlamaCoroutini != null) { StopCoroutine(parlamaCoroutini); parlamaCoroutini = null; }
        if (altmisBirEfektCoroutini != null) { StopCoroutine(altmisBirEfektCoroutini); altmisBirEfektCoroutini = null; }
        if (horonAnimasyonCoroutini != null) { StopCoroutine(horonAnimasyonCoroutini); horonAnimasyonCoroutini = null; }

        if (macSonucuKartiRect != null) macSonucuKartiRect.anchoredPosition = Vector2.zero;
        if (macDakikaRozetImg != null) macDakikaRozetImg.color = RozetNormalRenk;
        if (macEfektParlamaImg != null) macEfektParlamaImg.color = new Color(1f, 1f, 1f, 0f);

        if (golKutlamaGrubu != null) golKutlamaGrubu.alpha = 0f;
        if (golKutlamaBanner != null)
        {
            RectTransform gRect = golKutlamaBanner.GetComponent<RectTransform>();
            if (gRect != null)
            {
                gRect.localScale = Vector3.one;
                gRect.localRotation = Quaternion.identity;
            }
        }
        PanelAyarla(golKutlamaBanner, false);

        if (altmisBirMesaleCanvasGrubu != null) altmisBirMesaleCanvasGrubu.alpha = 0f;
        PanelAyarla(altmisBirMesaleGrubu, false);

        PanelAyarla(macHoronKutlamaObj, false);
        PanelAyarla(sezonSonuHoronObj, false);

        HoronPozisyonlariniSifirla(macHoronZiplamaObjeleri, macHoronBaslangicPozisyonlari);
        HoronPozisyonlariniSifirla(sezonSonuHoronZiplamaObjeleri, sezonHoronBaslangicPozisyonlari);
        HoronButonMetinleriniGuncelle(false);
    }

    private void CanliMacDurdur()
    {
        if (canliMacCoroutini != null)
        {
            StopCoroutine(canliMacCoroutini);
            canliMacCoroutini = null;
        }
        canliMacOynuyor = false;
        CanliEfektleriTemizle();
    }

    private static List<CanliMacOlayi> CanliMacOlaylariUret(MacSimulasyonSonucu sonuc)
    {
        List<CanliMacOlayi> olaylar = new List<CanliMacOlayi>();
        List<int> kullanilanDakikalar = new List<int> { 61 };

        int RastgeleDakikaAl(int minD, int maxD)
        {
            for (int deneme = 0; deneme < 25; deneme++)
            {
                int d = UnityEngine.Random.Range(minD, maxD + 1);
                if (!kullanilanDakikalar.Contains(d)) { kullanilanDakikalar.Add(d); return d; }
            }
            return UnityEngine.Random.Range(minD, maxD + 1);
        }

        string[] tsGolMetinleri =
        {
            "GOL! Trabzonspor harika bir atakla ağları sarstı!",
            "GOOOOL! Bordo-Mavililer tribünleri ayağa kaldırdı!",
            "GOL! Ceza sahasında müthiş bitiricilik, Trabzonspor attı!",
            "GOOOOL! Fırtına gibi geldiler, top ağlarda!"
        };

        for (int i = 0; i < sonuc.trabzonGol; i++)
        {
            int dk = RastgeleDakikaAl(7, 87);
            olaylar.Add(new CanliMacOlayi
            {
                dakika = dk,
                metin = "<color=#54C5F8><b>" + dk + "' " + tsGolMetinleri[i % tsGolMetinleri.Length] + "</b></color>",
                tsGol = true
            });
        }

        for (int i = 0; i < sonuc.rakipGol; i++)
        {
            int dk = RastgeleDakikaAl(10, 86);
            olaylar.Add(new CanliMacOlayi
            {
                dakika = dk,
                metin = dk + "' " + sonuc.macBilgisi.rakipAdi + " golü buldu...",
                rakipGol = true
            });
        }

        // Her maçta özel 61. Dakika Şovu!
        string altmisBirMetin = sonuc.macBilgisi.evSahibiMi
            ? "<color=#FFD54F><b>61' PAPARA PARK İNLİYOR! Bordo-Mavi Meşale Şovu!</b></color>"
            : "<color=#54C5F8><b>61' Deplasman tribünü susturulamıyor!</b></color>";
        olaylar.Add(new CanliMacOlayi
        {
            dakika = 61,
            metin = altmisBirMetin,
            altmisBirinciDakika = true
        });

        if (olaylar.Count < 3)
        {
            int dk1 = RastgeleDakikaAl(22, 42);
            olaylar.Add(new CanliMacOlayi { dakika = dk1, metin = dk1 + "' " + sonuc.macBilgisi.rakipAdi + " tehlikeli geldi, kalecimiz gole izin vermedi!" });
        }

        if (olaylar.Count < 4)
        {
            int dk2 = RastgeleDakikaAl(68, 84);
            olaylar.Add(new CanliMacOlayi { dakika = dk2, metin = dk2 + "' Trabzonspor orta sahada baskıyı artırdı!" });
        }

        olaylar.Sort((a, b) => a.dakika.CompareTo(b.dakika));

        if (sonuc.penaltiOynandi)
        {
            olaylar.Add(new CanliMacOlayi
            {
                dakika = 90,
                metin = sonuc.penaltiKazandi
                    ? "<color=#54C5F8><b>PENALTILAR: Kalecimiz devleşti, Trabzonspor 5-4 kazandı!</b></color>"
                    : "PENALTILAR: Şanssız seri sonu, penaltılarda 3-4 kaybettik..."
            });
        }

        return olaylar;
    }

    private static string CanliSkorMetni(SiradakiMacBilgisi mac, int tsGol, int rakipGol)
    {
        return mac.evSahibiMi
            ? LigYoneticisi.TrabzonsporAdi + " " + tsGol + " - " + rakipGol + " " + mac.rakipAdi
            : mac.rakipAdi + " " + rakipGol + " - " + tsGol + " " + LigYoneticisi.TrabzonsporAdi;
    }

    private static string SonSatirlariBirlestir(List<string> satirlar, int maksSatir)
    {
        int baslangic = Mathf.Max(0, satirlar.Count - maksSatir);
        StringBuilder sb = new StringBuilder();
        for (int i = baslangic; i < satirlar.Count; i++)
        {
            if (i > baslangic) sb.Append('\n');
            sb.Append(satirlar[i]);
        }
        return sb.ToString();
    }

    private void HaftalikHubiGuncelle()
    {
        if (ligYoneticisi == null) return;

        SiradakiMacBilgisi mac = ligYoneticisi.SiradakiMaciGetir();
        TakimBilgisi ts = ligYoneticisi.TrabzonsporBilgisiGetir();
        int sira = ligYoneticisi.TrabzonsporSirasiniGetir();

        if (haftaMetni != null)
        {
            if (mac.avrupaMaciMi) haftaMetni.text = "S" + sezonNumarasi + " • AVRUPA";
            else if (mac.turkiyeKupasiMi) haftaMetni.text = "S" + sezonNumarasi + " • KUPA";
            else haftaMetni.text = "S" + sezonNumarasi + " • H" + mac.ligHaftasi + "/34";
        }

        if (hubSezonHedefiMetni != null)
            hubSezonHedefiMetni.text = "Sezon " + sezonNumarasi + " Hedefi: " + sezonHedefMetni;

        if (hubMuzeMetni != null)
            hubMuzeMetni.text = "Müze: L(" + superLigKupasi + ") K(" + turkiyeKupasi + ") A(" + avrupaKupasi + ")";

        if (hubHocaBilgiMetni != null)
            hubHocaBilgiMetni.text = "Hoca: " + HocaKisaBilgisiGetir(seciliHoca);

        if (hubTurnuvaMetni != null) hubTurnuvaMetni.text = mac.turnuvaEtiketi;

        if (hubTurnuvaRozeti != null)
        {
            if (mac.avrupaMaciMi) hubTurnuvaRozeti.color = RozetAvrupaRenk;
            else if (mac.turkiyeKupasiMi) hubTurnuvaRozeti.color = RozetTurkiyeKupasiRenk;
            else if (mac.derbiMi) hubTurnuvaRozeti.color = RozetDerbiRenk;
            else hubTurnuvaRozeti.color = RozetNormalRenk;
        }

        if (hubRakipMetni != null)
        {
            hubRakipMetni.text = mac.evSahibiMi
                ? LigYoneticisi.TrabzonsporAdi + " vs " + mac.rakipAdi + "\n(Papara Park - Ev)"
                : mac.rakipAdi + " vs " + LigYoneticisi.TrabzonsporAdi + "\n(Deplasman)";
        }

        if (hubSahaVeGucMetni != null)
        {
            string bonusBilgisi = mac.evSahibiMi
                ? "Papara Park Ev Avantajı Aktif"
                : "Deplasman • Rakip Ev Avantajı (+3)";
            hubSahaVeGucMetni.text = bonusBilgisi + "\nRakip Gücü: " + mac.rakipGucu;
        }

        if (hubLigSirasiMetni != null) hubLigSirasiMetni.text = sira + ".";
        if (hubPuanMetni != null) hubPuanMetni.text = ts.puan.ToString();
        if (hubKadroGucuMetni != null) hubKadroGucuMetni.text = kadroGucu.ToString();

        if (hubAvrupaDurumMetni != null)
        {
            hubAvrupaDurumMetni.text = "Avrupa: " + ligYoneticisi.AvrupaDurumMetniGetir()
                + "  •  T. Kupası: " + ligYoneticisi.TurkiyeKupasiDurumMetniGetir();
        }

        if (haftayiIlerletButonMetni != null)
        {
            if (mac.avrupaMaciMi) haftayiIlerletButonMetni.text = "AVRUPA MAÇINA ÇIK";
            else if (mac.turkiyeKupasiMi) haftayiIlerletButonMetni.text = "TÜRKİYE KUPASI MAÇINA ÇIK";
            else if (mac.derbiMi) haftayiIlerletButonMetni.text = "DERBİYE ÇIK";
            else haftayiIlerletButonMetni.text = "HAFTAYI İLERLET / MAÇA ÇIK";
        }
    }

    private void KartArayuzunuGuncelle(KartVerisi kart, string rozetBasligi, Color rozetRengi)
    {
        if (kartTuruMetni != null) kartTuruMetni.text = rozetBasligi;
        if (kartTuruRozeti != null) kartTuruRozeti.color = rozetRengi;
        if (kartEkBilgiMetni != null) kartEkBilgiMetni.text = "Sezon " + sezonNumarasi + "  •  Kadro Gücü: " + kadroGucu;
        if (karakterAdiMetni != null) karakterAdiMetni.text = kart.karakterAdi;
        if (soruMetni != null) soruMetni.text = kart.soruMetni;

        bool gorselVar = kart.karakterGorseli != null;
        if (karakterPortreCercevesi != null) karakterPortreCercevesi.color = rozetRengi;
        if (karakterGorselImage != null)
        {
            karakterGorselImage.sprite = kart.karakterGorseli;
            karakterGorselImage.enabled = gorselVar;
        }
        if (varsayilanArmaObjesi != null) varsayilanArmaObjesi.SetActive(!gorselVar);
    }

    private void PuanDurumunuGuncelle()
    {
        if (ligYoneticisi == null || puanSatirTakimMetinleri == null) return;

        IReadOnlyList<TakimBilgisi> tablo = ligYoneticisi.PuanTablosu;
        int satirSayisi = Mathf.Min(tablo.Count, puanSatirTakimMetinleri.Length);

        for (int i = 0; i < satirSayisi; i++)
        {
            TakimBilgisi takim = tablo[i];
            bool trabzonMu = takim.ad == LigYoneticisi.TrabzonsporAdi;

            if (puanSatirSiraMetinleri != null && i < puanSatirSiraMetinleri.Length && puanSatirSiraMetinleri[i] != null)
                puanSatirSiraMetinleri[i].text = (i + 1).ToString();

            if (puanSatirTakimMetinleri[i] != null)
            {
                puanSatirTakimMetinleri[i].text = takim.ad;
                puanSatirTakimMetinleri[i].color = trabzonMu ? new Color(0.46f, 0.85f, 1f, 1f) : Color.white;
            }

            if (puanSatirOMetinleri != null && i < puanSatirOMetinleri.Length && puanSatirOMetinleri[i] != null)
                puanSatirOMetinleri[i].text = takim.oynanan.ToString();

            if (puanSatirAvMetinleri != null && i < puanSatirAvMetinleri.Length && puanSatirAvMetinleri[i] != null)
                puanSatirAvMetinleri[i].text = IsaretliMetin(takim.Averaj);

            if (puanSatirPMetinleri != null && i < puanSatirPMetinleri.Length && puanSatirPMetinleri[i] != null)
                puanSatirPMetinleri[i].text = takim.puan.ToString();

            if (puanSatirArkaPlanlari != null && i < puanSatirArkaPlanlari.Length && puanSatirArkaPlanlari[i] != null)
            {
                if (trabzonMu) puanSatirArkaPlanlari[i].color = TabloTrabzonRenk;
                else if (i >= 15) puanSatirArkaPlanlari[i].color = TabloDusmeRenk;
                else puanSatirArkaPlanlari[i].color = (i % 2 == 0) ? TabloSatirCift : TabloSatirTek;
            }
        }

        if (puanDurumuAvrupaOzetMetni != null)
        {
            puanDurumuAvrupaOzetMetni.text = "Avrupa: " + ligYoneticisi.AvrupaDurumMetniGetir()
                + "  •  T. Kupası: " + ligYoneticisi.TurkiyeKupasiDurumMetniGetir()
                + "  •  Güç: " + kadroGucu;
        }
    }

    private void SezonSonunuAc()
    {
        CanliEfektleriTemizle();
        oyunBitti = true;

        PanelAyarla(haftalikHubPanel, false);
        PanelAyarla(kartPanel, false);
        PanelAyarla(macSonucuPanel, false);
        PanelAyarla(kritikUyariPanel, false);
        PanelAyarla(puanDurumuPanel, false);
        PanelAyarla(teknikDirektorPanel, false);
        PanelAyarla(sponsorPanel, false);
        PanelAyarla(biletPanel, false);
        PanelAyarla(tesislerPanel, false);
        PanelAyarla(muzePanel, false);

        int sira = ligYoneticisi != null ? ligYoneticisi.TrabzonsporSirasiniGetir() : 1;
        TakimBilgisi ts = ligYoneticisi != null ? ligYoneticisi.TrabzonsporBilgisiGetir() : null;
        int puan = ts != null ? ts.puan : 0;
        int averaj = ts != null ? ts.Averaj : 0;
        bool avrupaSampiyonu = ligYoneticisi != null && ligYoneticisi.AvrupaSampiyonuOldu;
        bool kupaSampiyonu = ligYoneticisi != null && ligYoneticisi.TurkiyeKupasiSampiyonuOldu;
        string avrupaOzet = ligYoneticisi != null ? ligYoneticisi.AvrupaDurumMetniGetir() : string.Empty;
        string kupaOzet = ligYoneticisi != null ? ligYoneticisi.TurkiyeKupasiDurumMetniGetir() : string.Empty;

        string sponsorOdulNotu = string.Empty;
        if (sira == 1)
        {
            superLigKupasi++;
            if (sezonSponsoru == SponsorTuru.SampiyonlukPrimi)
            {
                kasa = Mathf.Clamp(kasa + 25, MinDeger, MaxDeger);
                yonetim = Mathf.Clamp(yonetim + 10, MinDeger, MaxDeger);
                sponsorOdulNotu = "\nSponsor Şampiyonluk Primi: +25 Kasa, +10 Yönetim!";
            }
        }

        if (avrupaSampiyonu) avrupaKupasi++;

        BasarimlariKontrolEt();
        BarlariAnindaGuncelle();

        bool sampiyonluk = (sira == 1 || avrupaSampiyonu || kupaSampiyonu);
        PanelAyarla(sezonSonuHoronObj, false);
        if (sezonSonuHoronButonu != null) sezonSonuHoronButonu.gameObject.SetActive(sampiyonluk);

        if (sampiyonluk)
        {
            if (sesYoneticisi != null) sesYoneticisi.TitresimCal();
        }
        else if (sesYoneticisi != null)
        {
            if (sira <= sezonHedefSirasi) sesYoneticisi.GalibiyetSesiCal();
            else sesYoneticisi.UyariSesiCal();
        }

        sonSezonHedefiTuttu = (sira <= sezonHedefSirasi) || avrupaSampiyonu || kupaSampiyonu;
        if (!sonSezonHedefiTuttu)
        {
            kariyerAktif = false;
            KaydiSil();
        }

        string baslik;
        if (sira == 1) baslik = "HORON ZAMANI! • SÜPER LİG ŞAMPİYONU!";
        else if (avrupaSampiyonu) baslik = "HORON ZAMANI! • AVRUPA ŞAMPİYONU!";
        else if (kupaSampiyonu) baslik = "HORON ZAMANI! • TÜRKİYE KUPASI ŞAMPİYONU!";
        else if (sonSezonHedefiTuttu) baslik = "SEZON " + sezonNumarasi + " KARNESİ • BAŞARILI!";
        else baslik = "SEZON " + sezonNumarasi + " • HEDEF TUTMADI";

        if (sezonSonuBaslikMetni != null)
        {
            sezonSonuBaslikMetni.text = baslik;
            sezonSonuBaslikMetni.color = sonSezonHedefiTuttu ? SonucGalibiyetRenk : SonucMaglubiyetRenk;
        }

        if (sezonSonuUnvanMetni != null)
        {
            sezonSonuUnvanMetni.text = "Başkanlık Unvanın: " + BaskanlikUnvaniHesapla();
        }

        if (sezonSonuLigOzetMetni != null)
        {
            sezonSonuLigOzetMetni.text = "Süper Lig Finali: " + sira + ". Sıra  •  " + puan + " Puan  •  Av: " + IsaretliMetin(averaj);
        }

        if (sezonSonuAvrupaOzetMetni != null)
        {
            sezonSonuAvrupaOzetMetni.text = "Avrupa: " + avrupaOzet + "  •  T. Kupası: " + kupaOzet
                + "\nMüze: Lig (" + superLigKupasi + ") • Kupa (" + turkiyeKupasi + ") • Avrupa (" + avrupaKupasi + ")";
        }

        if (sezonSonuHedefDurumMetni != null)
        {
            sezonSonuHedefDurumMetni.text = (sonSezonHedefiTuttu
                ? "Hedef (" + sezonHedefMetni + "): BAŞARILDI!"
                : "Hedef (" + sezonHedefMetni + "): TUTMADI!") + sponsorOdulNotu;
            sezonSonuHedefDurumMetni.color = sonSezonHedefiTuttu ? SonucGalibiyetRenk : SonucMaglubiyetRenk;
        }

        if (sezonSonuStatOzetMetni != null)
        {
            sezonSonuStatOzetMetni.text = "Kadro Gücü: " + kadroGucu
                + " • Altyapı Sv." + altyapiSeviye + " • Tesis Sv." + stadyumSeviye
                + "\nTaraftar: " + taraftar + " • Kasa: " + kasa + " • Moral: " + moral + " • Yönetim: " + yonetim;
        }

        if (sezonSonuYeniSezonButonMetni != null)
        {
            sezonSonuYeniSezonButonMetni.text = sonSezonHedefiTuttu
                ? "YENİ SEZONA BAŞLA (SEZON " + (sezonNumarasi + 1) + ")"
                : "YENİ KARİYER BAŞLAT";
        }

        PanelAyarla(sezonSonuPanel, true);

        if (sampiyonluk)
        {
            SezonSonuHoronTetikle();
        }
    }

    private void GameOverAc(string baslik, string sebep)
    {
        CanliMacDurdur();
        oyunBitti = true;
        kariyerAktif = false;
        transferModuAktif = false;
        basinToplantisiAktif = false;
        sonMacBasinAdayi = false;
        KaydiSil();

        if (sesYoneticisi != null)
        {
            sesYoneticisi.UyariSesiCal();
            sesYoneticisi.TitresimCal();
        }

        if (kartKaydirma != null) kartKaydirma.EtkilesimiAyarla(false);

        PanelAyarla(haftalikHubPanel, false);
        PanelAyarla(kartPanel, false);
        PanelAyarla(macSonucuPanel, false);
        PanelAyarla(kritikUyariPanel, false);
        PanelAyarla(puanDurumuPanel, false);
        PanelAyarla(teknikDirektorPanel, false);
        PanelAyarla(sponsorPanel, false);
        PanelAyarla(biletPanel, false);
        PanelAyarla(tesislerPanel, false);
        PanelAyarla(muzePanel, false);

        if (gameOverBaslikMetni != null) gameOverBaslikMetni.text = baslik;
        if (gameOverUnvanMetni != null) gameOverUnvanMetni.text = "Başkanlık Unvanın: " + BaskanlikUnvaniHesapla();
        if (gameOverSebepMetni != null) gameOverSebepMetni.text = sebep;

        if (gameOverSureMetni != null)
        {
            int hafta = ligYoneticisi != null ? Mathf.Clamp(ligYoneticisi.MevcutLigHaftasi, 1, LigYoneticisi.ToplamLigHaftasi) : 1;
            int puan = ligYoneticisi != null ? ligYoneticisi.TrabzonsporBilgisiGetir().puan : 0;
            gameOverSureMetni.text = "Sezon " + sezonNumarasi + " • " + hafta + ". Hafta • " + puan + " Puan";
        }

        PanelAyarla(gameOverPanel, true);
    }

    private void ButonDinleyicileriniBagla()
    {
        DinleyiciBagla(devamEtButonu, KariyereDevamEt);
        DinleyiciBagla(yeniKariyerButonu, YeniKariyerBaslat);
        DinleyiciBagla(menuMuzeButonu, MuzePaneliniAc);

        DinleyiciBagla(hocaHucumcuButonu, () => TeknikDirektorSec(TeknikDirektorTuru.HucumcuHoca));
        DinleyiciBagla(hocaAltyapiciButonu, () => TeknikDirektorSec(TeknikDirektorTuru.AltyapiciHoca));
        DinleyiciBagla(hocaEfsaneButonu, () => TeknikDirektorSec(TeknikDirektorTuru.EfsaneHoca));

        DinleyiciBagla(sponsorGarantiButonu, () => SponsorSec(SponsorTuru.Garanti));
        DinleyiciBagla(sponsorSampiyonlukButonu, () => SponsorSec(SponsorTuru.SampiyonlukPrimi));

        DinleyiciBagla(biletUcuzButonu, () => BiletFiyatiSec(0));
        DinleyiciBagla(biletNormalButonu, () => BiletFiyatiSec(1));
        DinleyiciBagla(biletPahaliButonu, () => BiletFiyatiSec(2));

        DinleyiciBagla(hubTesislerButonu, TesislerPaneliniAc);
        DinleyiciBagla(altyapiYukseltButonu, AltyapiTesisiniYukselt);
        DinleyiciBagla(stadyumYukseltButonu, StadyumTesisiniYukselt);
        DinleyiciBagla(tesislerKapatButonu, TesislerPaneliniKapat);

        DinleyiciBagla(hubMuzeButonu, MuzePaneliniAc);
        DinleyiciBagla(muzeKapatButonu, MuzePaneliniKapat);

        DinleyiciBagla(hubAnaMenuButonu, AnaMenuyuAc);
        DinleyiciBagla(hubSesButonu, SesAcKapat);
        DinleyiciBagla(hubHocayiKovButonu, HocayiKov);
        DinleyiciBagla(haftayiIlerletButonu, HaftayiIlerlet);
        DinleyiciBagla(macSonucuHizliGecButonu, CanliMaciHizliGec);
        DinleyiciBagla(macSonucuHoronButonu, MacSonuHoronAcKapat);
        DinleyiciBagla(macSonucuDevamButonu, MacSonucundanDevamEt);
        DinleyiciBagla(kritikUyariDevamButonu, KritikUyaridanDevamEt);
        DinleyiciBagla(puanDurumuAcButonu, PuanDurumuAcKapat);
        DinleyiciBagla(puanDurumuKapatButonu, PuanDurumuKapat);
        DinleyiciBagla(yenidenBaslaButonu, OyunuSifirla);
        DinleyiciBagla(gameOverAnaMenuButonu, AnaMenuyuAc);
        DinleyiciBagla(sezonSonuHoronButonu, SezonSonuHoronAcKapat);
        DinleyiciBagla(sezonSonuYeniSezonButonu, SezonSonuAnaAksiyon);
        DinleyiciBagla(sezonSonuAnaMenuButonu, AnaMenuyuAc);
    }

    private static void DinleyiciBagla(Button buton, UnityEngine.Events.UnityAction aksiyon)
    {
        if (buton == null) return;
        buton.onClick.RemoveAllListeners();
        buton.onClick.AddListener(aksiyon);
    }

    private void BarlariAnindaGuncelle()
    {
        BarAyarla(taraftarBar, taraftar, taraftarNormalRenk, true);
        BarAyarla(kasaBar, kasa, kasaNormalRenk, true);
        BarAyarla(moralBar, moral, moralNormalRenk, true);
        BarAyarla(yonetimBar, yonetim, yonetimNormalRenk, true);
        DegerMetinleriniGuncelle();
    }

    private void BarlariYumusakGuncelle()
    {
        BarAyarla(taraftarBar, taraftar, taraftarNormalRenk, false);
        BarAyarla(kasaBar, kasa, kasaNormalRenk, false);
        BarAyarla(moralBar, moral, moralNormalRenk, false);
        BarAyarla(yonetimBar, yonetim, yonetimNormalRenk, false);
    }

    private void BarAyarla(Image bar, int deger, Color normalRenk, bool aninda)
    {
        if (bar == null) return;

        float hedefDoluluk = Mathf.Clamp01(deger / 100f);
        bar.fillAmount = aninda
            ? hedefDoluluk
            : Mathf.Lerp(bar.fillAmount, hedefDoluluk, Time.deltaTime * barGecisHizi);

        bool tehlikede = deger <= 20;
        bar.color = tehlikede ? tehlikeRengi : normalRenk;
    }

    private void DegerMetinleriniGuncelle()
    {
        if (taraftarDegerMetni != null) taraftarDegerMetni.text = taraftar.ToString();
        if (kasaDegerMetni != null) kasaDegerMetni.text = kasa.ToString();
        if (moralDegerMetni != null) moralDegerMetni.text = moral.ToString();
        if (yonetimDegerMetni != null) yonetimDegerMetni.text = yonetim.ToString();
    }

    private static void OnizlemeNoktasiniAyarla(GameObject nokta, bool aktif)
    {
        if (nokta != null && nokta.activeSelf != aktif) nokta.SetActive(aktif);
    }

    private static void PanelAyarla(GameObject panel, bool aktif)
    {
        if (panel != null && panel.activeSelf != aktif) panel.SetActive(aktif);
    }

    private static string IsaretliMetin(int deger)
    {
        return deger > 0 ? "+" + deger : deger.ToString();
    }
}
