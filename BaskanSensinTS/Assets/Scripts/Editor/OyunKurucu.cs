using System.Collections.Generic;
using System.IO;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem.UI;
#endif

public static class OyunKurucu
{
    private const string KartKlasoru = "Assets/Cards";
    private const string SpriteKlasoru = "Assets/Sprites";
    private const string PortreKlasoru = "Assets/Sprites/Portreler";
    private const string FontKlasoru = "Assets/Fonts";
    private const string UiKokAdi = "BaskanSensin_UI";
    private const int TakimSayisi = 18;

    // Koyu Bordo-Mavi Trabzonspor renk paleti
    private static readonly Color RenkArkaPlan = new Color(0.07f, 0.03f, 0.08f, 1f);
    private static readonly Color RenkUstPanel = new Color(0.21f, 0.04f, 0.11f, 1f);
    private static readonly Color RenkBordo = new Color(0.45f, 0.05f, 0.17f, 1f);
    private static readonly Color RenkBordoKoyu = new Color(0.30f, 0.04f, 0.12f, 1f);
    private static readonly Color RenkMavi = new Color(0.17f, 0.67f, 0.89f, 1f);
    private static readonly Color RenkMaviAcik = new Color(0.46f, 0.82f, 0.97f, 1f);
    private static readonly Color RenkKartDis = new Color(0.24f, 0.60f, 0.80f, 0.55f);
    private static readonly Color RenkKartIc = new Color(0.12f, 0.07f, 0.14f, 1f);
    private static readonly Color RenkKartGolge = new Color(0.09f, 0.05f, 0.11f, 0.85f);
    private static readonly Color RenkGorselAlani = new Color(0.09f, 0.04f, 0.10f, 1f);
    private static readonly Color RenkBarZemin = new Color(0.11f, 0.05f, 0.10f, 1f);
    private static readonly Color RenkMetinAna = new Color(0.96f, 0.95f, 0.98f, 1f);
    private static readonly Color RenkMetinIkincil = new Color(0.68f, 0.81f, 0.90f, 1f);
    private static readonly Color RenkPanelKarartma = new Color(0.04f, 0.02f, 0.05f, 0.92f);
    private static readonly Color RenkModalZemin = new Color(0.14f, 0.06f, 0.14f, 1f);

    private static readonly Color RenkTaraftar = new Color(0.84f, 0.16f, 0.36f, 1f);
    private static readonly Color RenkKasa = new Color(0.95f, 0.74f, 0.22f, 1f);
    private static readonly Color RenkMoral = new Color(0.22f, 0.74f, 0.94f, 1f);
    private static readonly Color RenkYonetim = new Color(0.56f, 0.67f, 0.96f, 1f);

    private struct BarReferanslari
    {
        public Image dolguBar;
        public TMP_Text degerMetni;
        public GameObject onizlemeNoktasi;
    }

    private struct PuanTabloReferanslari
    {
        public GameObject panel;
        public Button kapatButonu;
        public TMP_Text avrupaOzetMetni;
        public Image[] satirArkaPlanlari;
        public TMP_Text[] siraMetinleri;
        public TMP_Text[] takimMetinleri;
        public TMP_Text[] oMetinleri;
        public TMP_Text[] avMetinleri;
        public TMP_Text[] pMetinleri;
    }

    [MenuItem("Trabzonspor/Sahneyi ve Kartları Kur")]
    public static void SahneyiVeKartlariKur()
    {
        List<KartVerisi> kartlar = KartlariOlustur();

        Sprite duzBeyazSprite = DuzBeyazSpriteHazirla();
        Sprite yuvarlakKutuSprite = YuvarlakKutuSpriteHazirla();
        Sprite daireSprite = DaireSpriteHazirla();
        TMP_FontAsset uiFont = TurkceFontHazirla();

        KamerayiAyarla();
        EventSystemHazirla();
        Canvas canvas = CanvasHazirla();

        Transform eskiUi = canvas.transform.Find(UiKokAdi);
        if (eskiUi != null)
        {
            Object.DestroyImmediate(eskiUi.gameObject);
        }

        // Ana UI kök objesi
        GameObject uiKok = YeniUiObjesi(UiKokAdi, canvas.transform);
        TamEkranaYay(uiKok.GetComponent<RectTransform>());

        // 1. Arka Plan
        GameObject arkaPlan = YeniUiObjesi("ArkaPlan", uiKok.transform);
        TamEkranaYay(arkaPlan.GetComponent<RectTransform>());
        Image arkaPlanImg = arkaPlan.AddComponent<Image>();
        arkaPlanImg.color = RenkArkaPlan;

        // 2. Üst Panel (Hafta + 4 Denge Çubuğu)
        GameObject ustPanel = YeniUiObjesi("UstPanel", uiKok.transform);
        RectTransform ustRect = ustPanel.GetComponent<RectTransform>();
        ustRect.anchorMin = new Vector2(0f, 1f);
        ustRect.anchorMax = new Vector2(1f, 1f);
        ustRect.pivot = new Vector2(0.5f, 1f);
        ustRect.anchoredPosition = Vector2.zero;
        ustRect.sizeDelta = new Vector2(0f, 330f);
        Image ustImg = ustPanel.AddComponent<Image>();
        ustImg.color = RenkUstPanel;

        GameObject ustCizgi = YeniUiObjesi("MaviVurguCizgisi", ustPanel.transform);
        RectTransform ustCizgiRect = ustCizgi.GetComponent<RectTransform>();
        ustCizgiRect.anchorMin = new Vector2(0f, 0f);
        ustCizgiRect.anchorMax = new Vector2(1f, 0f);
        ustCizgiRect.pivot = new Vector2(0.5f, 0f);
        ustCizgiRect.anchoredPosition = Vector2.zero;
        ustCizgiRect.sizeDelta = new Vector2(0f, 6f);
        ustCizgi.AddComponent<Image>().color = RenkMavi;

        GameObject baslikSatiri = YeniUiObjesi("BaslikSatiri", ustPanel.transform);
        RectTransform baslikRect = baslikSatiri.GetComponent<RectTransform>();
        baslikRect.anchorMin = new Vector2(0f, 1f);
        baslikRect.anchorMax = new Vector2(1f, 1f);
        baslikRect.pivot = new Vector2(0.5f, 1f);
        baslikRect.anchoredPosition = new Vector2(0f, -20f);
        baslikRect.sizeDelta = new Vector2(-72f, 74f);

        TMP_Text oyunBaslik = MetinOlustur(
            "OyunBaslikMetni",
            baslikSatiri.transform,
            "BAŞKAN SENSİN  •  TRABZONSPOR",
            27f,
            FontStyles.Bold,
            RenkMaviAcik,
            TextAlignmentOptions.MidlineLeft,
            uiFont
        );
        RectTransform oyunBaslikRect = oyunBaslik.rectTransform;
        oyunBaslikRect.anchorMin = new Vector2(0f, 0f);
        oyunBaslikRect.anchorMax = new Vector2(0.66f, 1f);
        oyunBaslikRect.offsetMin = Vector2.zero;
        oyunBaslikRect.offsetMax = Vector2.zero;

        GameObject haftaRozeti = YeniUiObjesi("HaftaRozeti", baslikSatiri.transform);
        RectTransform haftaRozetRect = haftaRozeti.GetComponent<RectTransform>();
        haftaRozetRect.anchorMin = new Vector2(1f, 0.5f);
        haftaRozetRect.anchorMax = new Vector2(1f, 0.5f);
        haftaRozetRect.pivot = new Vector2(1f, 0.5f);
        haftaRozetRect.anchoredPosition = Vector2.zero;
        haftaRozetRect.sizeDelta = new Vector2(270f, 60f);
        Image haftaRozetImg = haftaRozeti.AddComponent<Image>();
        haftaRozetImg.sprite = yuvarlakKutuSprite;
        haftaRozetImg.type = Image.Type.Sliced;
        haftaRozetImg.color = RenkBordo;

        TMP_Text haftaMetni = MetinOlustur(
            "HaftaMetni",
            haftaRozeti.transform,
            "HAFTA 1/34",
            28f,
            FontStyles.Bold,
            RenkMetinAna,
            TextAlignmentOptions.Center,
            uiFont
        );
        TamEkranaYay(haftaMetni.rectTransform);

        GameObject barAlani = YeniUiObjesi("DengeCubuklari", ustPanel.transform);
        RectTransform barAlaniRect = barAlani.GetComponent<RectTransform>();
        barAlaniRect.anchorMin = new Vector2(0f, 0f);
        barAlaniRect.anchorMax = new Vector2(1f, 0f);
        barAlaniRect.pivot = new Vector2(0.5f, 0f);
        barAlaniRect.anchoredPosition = new Vector2(0f, 24f);
        barAlaniRect.sizeDelta = new Vector2(-72f, 196f);

        HorizontalLayoutGroup barLayout = barAlani.AddComponent<HorizontalLayoutGroup>();
        barLayout.spacing = 22f;
        barLayout.childAlignment = TextAnchor.MiddleCenter;
        barLayout.childControlWidth = true;
        barLayout.childControlHeight = true;
        barLayout.childForceExpandWidth = true;
        barLayout.childForceExpandHeight = true;

        BarReferanslari taraftarRef = DengeCubuguOlustur("TaraftarBar", "TARAFTAR", RenkTaraftar, barAlani.transform, duzBeyazSprite, yuvarlakKutuSprite, daireSprite, uiFont);
        BarReferanslari kasaRef = DengeCubuguOlustur("KasaBar", "KASA", RenkKasa, barAlani.transform, duzBeyazSprite, yuvarlakKutuSprite, daireSprite, uiFont);
        BarReferanslari moralRef = DengeCubuguOlustur("MoralBar", "MORAL", RenkMoral, barAlani.transform, duzBeyazSprite, yuvarlakKutuSprite, daireSprite, uiFont);
        BarReferanslari yonetimRef = DengeCubuguOlustur("YonetimBar", "YÖNETİM", RenkYonetim, barAlani.transform, duzBeyazSprite, yuvarlakKutuSprite, daireSprite, uiFont);

        // 3. Alt Navigasyon Paneli (Dengeli 2 Buton: Puan Durumu + Tesisler & Kulüp)
        GameObject altPanel = YeniUiObjesi("AltPanel", uiKok.transform);
        RectTransform altPanelRect = altPanel.GetComponent<RectTransform>();
        altPanelRect.anchorMin = new Vector2(0f, 0f);
        altPanelRect.anchorMax = new Vector2(1f, 0f);
        altPanelRect.pivot = new Vector2(0.5f, 0f);
        altPanelRect.anchoredPosition = Vector2.zero;
        altPanelRect.sizeDelta = new Vector2(0f, 144f);
        altPanel.AddComponent<Image>().color = new Color(0.11f, 0.04f, 0.09f, 1f);

        GameObject altCizgi = YeniUiObjesi("AltBordoCizgi", altPanel.transform);
        RectTransform altCizgiRect = altCizgi.GetComponent<RectTransform>();
        altCizgiRect.anchorMin = new Vector2(0f, 1f);
        altCizgiRect.anchorMax = new Vector2(1f, 1f);
        altCizgiRect.pivot = new Vector2(0.5f, 1f);
        altCizgiRect.anchoredPosition = Vector2.zero;
        altCizgiRect.sizeDelta = new Vector2(0f, 4f);
        altCizgi.AddComponent<Image>().color = RenkBordo;

        GameObject altButonSatiri = YeniUiObjesi("AltButonSatiri", altPanel.transform);
        TamEkranaYay(altButonSatiri.GetComponent<RectTransform>(), 44f, 44f, 26f, 26f);
        HorizontalLayoutGroup altLayout = altButonSatiri.AddComponent<HorizontalLayoutGroup>();
        altLayout.spacing = 24f;
        altLayout.childAlignment = TextAnchor.MiddleCenter;
        altLayout.childControlWidth = true;
        altLayout.childControlHeight = true;
        altLayout.childForceExpandWidth = true;
        altLayout.childForceExpandHeight = true;

        Button puanDurumuAcBtn = ButonOlustur(
            "PuanDurumuAcButonu",
            altButonSatiri.transform,
            "PUAN DURUMU",
            30f,
            RenkBordo,
            RenkMetinAna,
            yuvarlakKutuSprite,
            uiFont,
            out _
        );

        Button hubTesislerBtn = ButonOlustur(
            "HubTesislerButonu",
            altButonSatiri.transform,
            "TESİSLER & KULÜP",
            30f,
            new Color(0.11f, 0.36f, 0.28f, 0.96f),
            RenkMetinAna,
            yuvarlakKutuSprite,
            uiFont,
            out _
        );

        // 4. Haftalık Hub Paneli (Orta Alan)
        GameObject haftalikHubPanel = YeniUiObjesi("HaftalikHubPanel", uiKok.transform);
        RectTransform hubRect = haftalikHubPanel.GetComponent<RectTransform>();
        hubRect.anchorMin = Vector2.zero;
        hubRect.anchorMax = Vector2.one;
        hubRect.offsetMin = new Vector2(0f, 144f);
        hubRect.offsetMax = new Vector2(0f, -330f);

        // Hub üst küçük Ana Menü butonu + Ses Aç/Kapat + Kupa Müzesi şeridi
        Button hubAnaMenuBtn = ButonOlustur(
            "HubAnaMenuButonu",
            haftalikHubPanel.transform,
            "‹ Ana Menü",
            23f,
            new Color(0.20f, 0.08f, 0.19f, 0.95f),
            RenkMetinIkincil,
            yuvarlakKutuSprite,
            uiFont,
            out _
        );
        RectTransform hubAnaMenuRect = hubAnaMenuBtn.GetComponent<RectTransform>();
        hubAnaMenuRect.anchorMin = new Vector2(0f, 1f);
        hubAnaMenuRect.anchorMax = new Vector2(0f, 1f);
        hubAnaMenuRect.pivot = new Vector2(0f, 1f);
        hubAnaMenuRect.anchoredPosition = new Vector2(80f, -14f);
        hubAnaMenuRect.sizeDelta = new Vector2(204f, 54f);

        Button hubSesBtn = ButonOlustur(
            "HubSesButonu",
            haftalikHubPanel.transform,
            "SES: AÇIK",
            22f,
            new Color(0.11f, 0.22f, 0.34f, 0.95f),
            RenkMaviAcik,
            yuvarlakKutuSprite,
            uiFont,
            out TMP_Text hubSesButonMetni
        );
        RectTransform hubSesRect = hubSesBtn.GetComponent<RectTransform>();
        hubSesRect.anchorMin = new Vector2(0f, 1f);
        hubSesRect.anchorMax = new Vector2(0f, 1f);
        hubSesRect.pivot = new Vector2(0f, 1f);
        hubSesRect.anchoredPosition = new Vector2(298f, -14f);
        hubSesRect.sizeDelta = new Vector2(204f, 54f);

        Button hubMuzeBtn = ButonOlustur(
            "HubMuzeKutusu",
            haftalikHubPanel.transform,
            "Müze: L(0) K(0) A(0)",
            22f,
            new Color(0.22f, 0.14f, 0.07f, 0.94f),
            RenkKasa,
            yuvarlakKutuSprite,
            uiFont,
            out TMP_Text hubMuzeMetni
        );
        RectTransform hubMuzeRect = hubMuzeBtn.GetComponent<RectTransform>();
        hubMuzeRect.anchorMin = new Vector2(1f, 1f);
        hubMuzeRect.anchorMax = new Vector2(1f, 1f);
        hubMuzeRect.pivot = new Vector2(1f, 1f);
        hubMuzeRect.anchoredPosition = new Vector2(-80f, -14f);
        hubMuzeRect.sizeDelta = new Vector2(484f, 54f);

        // Hub Sezon Hedefi Şeridi
        GameObject hubHedefKutusu = YeniUiObjesi("HubSezonHedefiKutusu", haftalikHubPanel.transform);
        RectTransform hubHedefRect = hubHedefKutusu.GetComponent<RectTransform>();
        hubHedefRect.anchorMin = new Vector2(0.5f, 1f);
        hubHedefRect.anchorMax = new Vector2(0.5f, 1f);
        hubHedefRect.pivot = new Vector2(0.5f, 1f);
        hubHedefRect.anchoredPosition = new Vector2(0f, -78f);
        hubHedefRect.sizeDelta = new Vector2(920f, 52f);
        Image hubHedefImg = hubHedefKutusu.AddComponent<Image>();
        hubHedefImg.sprite = yuvarlakKutuSprite;
        hubHedefImg.type = Image.Type.Sliced;
        hubHedefImg.color = new Color(0.18f, 0.06f, 0.16f, 0.95f);

        TMP_Text hubSezonHedefiMetni = MetinOlustur(
            "HubSezonHedefiMetni",
            hubHedefKutusu.transform,
            "Sezon 1 Hedefi: Süper Lig'de İlk 4'e Gir",
            24f,
            FontStyles.Bold,
            RenkMaviAcik,
            TextAlignmentOptions.Center,
            uiFont
        );
        TamEkranaYay(hubSezonHedefiMetni.rectTransform, 18f, 18f, 4f, 4f);

        // Hub Sıradaki Maç Kartı
        GameObject hubMacKartiDis = YeniUiObjesi("SiradakiMacKarti", haftalikHubPanel.transform);
        RectTransform hubMacDisRect = hubMacKartiDis.GetComponent<RectTransform>();
        hubMacDisRect.anchorMin = new Vector2(0.5f, 1f);
        hubMacDisRect.anchorMax = new Vector2(0.5f, 1f);
        hubMacDisRect.pivot = new Vector2(0.5f, 1f);
        hubMacDisRect.anchoredPosition = new Vector2(0f, -144f);
        hubMacDisRect.sizeDelta = new Vector2(920f, 448f);
        Image hubMacDisImg = hubMacKartiDis.AddComponent<Image>();
        hubMacDisImg.sprite = yuvarlakKutuSprite;
        hubMacDisImg.type = Image.Type.Sliced;
        hubMacDisImg.color = RenkKartDis;

        GameObject hubMacKartiIc = YeniUiObjesi("MacKartiIc", hubMacKartiDis.transform);
        TamEkranaYay(hubMacKartiIc.GetComponent<RectTransform>(), 5f, 5f, 5f, 5f);
        Image hubMacIcImg = hubMacKartiIc.AddComponent<Image>();
        hubMacIcImg.sprite = yuvarlakKutuSprite;
        hubMacIcImg.type = Image.Type.Sliced;
        hubMacIcImg.color = RenkKartIc;

        GameObject hubTurnuvaRozetiObj = YeniUiObjesi("TurnuvaRozeti", hubMacKartiIc.transform);
        RectTransform hubRozetRect = hubTurnuvaRozetiObj.GetComponent<RectTransform>();
        hubRozetRect.anchorMin = new Vector2(0.5f, 1f);
        hubRozetRect.anchorMax = new Vector2(0.5f, 1f);
        hubRozetRect.pivot = new Vector2(0.5f, 1f);
        hubRozetRect.anchoredPosition = new Vector2(0f, -34f);
        hubRozetRect.sizeDelta = new Vector2(760f, 76f);
        Image hubTurnuvaRozeti = hubTurnuvaRozetiObj.AddComponent<Image>();
        hubTurnuvaRozeti.sprite = yuvarlakKutuSprite;
        hubTurnuvaRozeti.type = Image.Type.Sliced;
        hubTurnuvaRozeti.color = RenkBordo;

        TMP_Text hubTurnuvaMetni = MetinOlustur(
            "HubTurnuvaMetni",
            hubTurnuvaRozetiObj.transform,
            "SÜPER LİG • 1. HAFTA",
            30f,
            FontStyles.Bold,
            RenkMetinAna,
            TextAlignmentOptions.Center,
            uiFont
        );
        TamEkranaYay(hubTurnuvaMetni.rectTransform, 16f, 16f, 6f, 6f);

        TMP_Text hubSiradakiBaslik = MetinOlustur(
            "SiradakiMacEtiketi",
            hubMacKartiIc.transform,
            "SIRADAKİ KARŞILAŞMA",
            24f,
            FontStyles.Bold,
            RenkMetinIkincil,
            TextAlignmentOptions.Center,
            uiFont
        );
        RectTransform hubSiradakiRect = hubSiradakiBaslik.rectTransform;
        hubSiradakiRect.anchorMin = new Vector2(0f, 1f);
        hubSiradakiRect.anchorMax = new Vector2(1f, 1f);
        hubSiradakiRect.pivot = new Vector2(0.5f, 1f);
        hubSiradakiRect.anchoredPosition = new Vector2(0f, -138f);
        hubSiradakiRect.sizeDelta = new Vector2(-48f, 44f);

        TMP_Text hubRakipMetni = MetinOlustur(
            "HubRakipMetni",
            hubMacKartiIc.transform,
            "Trabzonspor vs Rakip\n(Papara Park - Ev)",
            44f,
            FontStyles.Bold,
            RenkMetinAna,
            TextAlignmentOptions.Center,
            uiFont
        );
        RectTransform hubRakipRect = hubRakipMetni.rectTransform;
        hubRakipRect.anchorMin = new Vector2(0f, 0.5f);
        hubRakipRect.anchorMax = new Vector2(1f, 0.5f);
        hubRakipRect.pivot = new Vector2(0.5f, 0.5f);
        hubRakipRect.anchoredPosition = new Vector2(0f, -6f);
        hubRakipRect.sizeDelta = new Vector2(-64f, 152f);
        hubRakipMetni.enableAutoSizing = true;
        hubRakipMetni.fontSizeMin = 28f;
        hubRakipMetni.fontSizeMax = 44f;

        TMP_Text hubSahaVeGucMetni = MetinOlustur(
            "HubSahaVeGucMetni",
            hubMacKartiIc.transform,
            "Papara Park (Ev Sahibi)\nRakip Gücü: 75",
            30f,
            FontStyles.Normal,
            RenkMaviAcik,
            TextAlignmentOptions.Center,
            uiFont
        );
        RectTransform hubSahaRect = hubSahaVeGucMetni.rectTransform;
        hubSahaRect.anchorMin = new Vector2(0f, 0f);
        hubSahaRect.anchorMax = new Vector2(1f, 0f);
        hubSahaRect.pivot = new Vector2(0.5f, 0f);
        hubSahaRect.anchoredPosition = new Vector2(0f, 38f);
        hubSahaRect.sizeDelta = new Vector2(-64f, 112f);

        // Hub Lig Sırası + Puan + Kadro Gücü 3'lü Özet Kutuları
        GameObject hubOzetSatir = YeniUiObjesi("HubOzetSatiri", haftalikHubPanel.transform);
        RectTransform hubOzetRect = hubOzetSatir.GetComponent<RectTransform>();
        hubOzetRect.anchorMin = new Vector2(0.5f, 1f);
        hubOzetRect.anchorMax = new Vector2(0.5f, 1f);
        hubOzetRect.pivot = new Vector2(0.5f, 1f);
        hubOzetRect.anchoredPosition = new Vector2(0f, -610f);
        hubOzetRect.sizeDelta = new Vector2(920f, 166f);

        HorizontalLayoutGroup hubOzetLayout = hubOzetSatir.AddComponent<HorizontalLayoutGroup>();
        hubOzetLayout.spacing = 22f;
        hubOzetLayout.childControlWidth = true;
        hubOzetLayout.childControlHeight = true;
        hubOzetLayout.childForceExpandWidth = true;
        hubOzetLayout.childForceExpandHeight = true;

        TMP_Text hubLigSirasiMetni = OzetKutusuOlustur("LigSirasiKutusu", "LİG SIRASI", "1.", hubOzetSatir.transform, yuvarlakKutuSprite, uiFont);
        TMP_Text hubPuanMetni = OzetKutusuOlustur("PuanKutusu", "PUAN", "0", hubOzetSatir.transform, yuvarlakKutuSprite, uiFont);
        TMP_Text hubKadroGucuMetni = OzetKutusuOlustur("KadroGucuKutusu", "KADRO GÜCÜ", "75", hubOzetSatir.transform, yuvarlakKutuSprite, uiFont);

        // Hub Avrupa & Türkiye Kupası Durumu Bandı
        GameObject hubAvrupaKutusu = YeniUiObjesi("HubAvrupaKutusu", haftalikHubPanel.transform);
        RectTransform hubAvrupaRect = hubAvrupaKutusu.GetComponent<RectTransform>();
        hubAvrupaRect.anchorMin = new Vector2(0.5f, 1f);
        hubAvrupaRect.anchorMax = new Vector2(0.5f, 1f);
        hubAvrupaRect.pivot = new Vector2(0.5f, 1f);
        hubAvrupaRect.anchoredPosition = new Vector2(0f, -792f);
        hubAvrupaRect.sizeDelta = new Vector2(920f, 72f);
        Image hubAvrupaImg = hubAvrupaKutusu.AddComponent<Image>();
        hubAvrupaImg.sprite = yuvarlakKutuSprite;
        hubAvrupaImg.type = Image.Type.Sliced;
        hubAvrupaImg.color = new Color(0.11f, 0.20f, 0.34f, 0.90f);

        TMP_Text hubAvrupaDurumMetni = MetinOlustur(
            "HubAvrupaDurumMetni",
            hubAvrupaKutusu.transform,
            "Avrupa: Grup (0 P)  •  T. Kupası: Son 16",
            25f,
            FontStyles.Bold,
            RenkMaviAcik,
            TextAlignmentOptions.Center,
            uiFont
        );
        TamEkranaYay(hubAvrupaDurumMetni.rectTransform, 18f, 18f, 6f, 6f);

        // Hub Teknik Direktör ve Hocayı Kov Satırı
        GameObject hubHocaKutusu = YeniUiObjesi("HubHocaKutusu", haftalikHubPanel.transform);
        RectTransform hubHocaRect = hubHocaKutusu.GetComponent<RectTransform>();
        hubHocaRect.anchorMin = new Vector2(0.5f, 1f);
        hubHocaRect.anchorMax = new Vector2(0.5f, 1f);
        hubHocaRect.pivot = new Vector2(0.5f, 1f);
        hubHocaRect.anchoredPosition = new Vector2(0f, -880f);
        hubHocaRect.sizeDelta = new Vector2(920f, 84f);
        Image hubHocaImg = hubHocaKutusu.AddComponent<Image>();
        hubHocaImg.sprite = yuvarlakKutuSprite;
        hubHocaImg.type = Image.Type.Sliced;
        hubHocaImg.color = new Color(0.16f, 0.06f, 0.16f, 0.94f);

        TMP_Text hubHocaBilgiMetni = MetinOlustur(
            "HubHocaBilgiMetni",
            hubHocaKutusu.transform,
            "Hoca: Efsane Hoca (Derbi +3, -%20 Trft)",
            23f,
            FontStyles.Bold,
            RenkMetinAna,
            TextAlignmentOptions.MidlineLeft,
            uiFont
        );
        RectTransform hubHocaMetinRect = hubHocaBilgiMetni.rectTransform;
        hubHocaMetinRect.anchorMin = new Vector2(0f, 0f);
        hubHocaMetinRect.anchorMax = new Vector2(0.67f, 1f);
        hubHocaMetinRect.offsetMin = new Vector2(24f, 6f);
        hubHocaMetinRect.offsetMax = new Vector2(-10f, -6f);
        hubHocaBilgiMetni.enableAutoSizing = true;
        hubHocaBilgiMetni.fontSizeMin = 18f;
        hubHocaBilgiMetni.fontSizeMax = 24f;

        Button hubHocayiKovBtn = ButonOlustur(
            "HubHocayiKovButonu",
            hubHocaKutusu.transform,
            "HOCAYI KOV (-15 KASA)",
            20f,
            RenkBordo,
            RenkMetinAna,
            yuvarlakKutuSprite,
            uiFont,
            out _
        );
        RectTransform kovBtnRect = hubHocayiKovBtn.GetComponent<RectTransform>();
        kovBtnRect.anchorMin = new Vector2(0.68f, 0.5f);
        kovBtnRect.anchorMax = new Vector2(1f, 0.5f);
        kovBtnRect.pivot = new Vector2(0.5f, 0.5f);
        kovBtnRect.offsetMin = new Vector2(6f, -30f);
        kovBtnRect.offsetMax = new Vector2(-16f, 30f);

        // Büyük "Haftayı İlerlet / Maça Çık" Butonu
        Button haftayiIlerletBtn = ButonOlustur(
            "HaftayiIlerletButonu",
            haftalikHubPanel.transform,
            "HAFTAYI İLERLET / MAÇA ÇIK",
            38f,
            RenkMavi,
            new Color(0.05f, 0.08f, 0.14f, 1f),
            yuvarlakKutuSprite,
            uiFont,
            out TMP_Text haftayiIlerletButonMetni
        );
        RectTransform ilerletRect = haftayiIlerletBtn.GetComponent<RectTransform>();
        ilerletRect.anchorMin = new Vector2(0.5f, 0f);
        ilerletRect.anchorMax = new Vector2(0.5f, 0f);
        ilerletRect.pivot = new Vector2(0.5f, 0f);
        ilerletRect.anchoredPosition = new Vector2(0f, 118f);
        ilerletRect.sizeDelta = new Vector2(920f, 152f);

        TMP_Text hubBilgiNotu = MetinOlustur(
            "HubBilgiNotu",
            haftalikHubPanel.transform,
            "Derbi ve Avrupa maçları öncesi özel başkanlık kararları çıkar.",
            24f,
            FontStyles.Normal,
            RenkMetinIkincil,
            TextAlignmentOptions.Center,
            uiFont
        );
        RectTransform hubNotRect = hubBilgiNotu.rectTransform;
        hubNotRect.anchorMin = new Vector2(0f, 0f);
        hubNotRect.anchorMax = new Vector2(1f, 0f);
        hubNotRect.pivot = new Vector2(0.5f, 0f);
        hubNotRect.anchoredPosition = new Vector2(0f, 44f);
        hubNotRect.sizeDelta = new Vector2(-80f, 52f);

        // 5. Sürüklenebilir Kart Paneli (Sadece kart çıktığında açılır)
        GameObject kartPanel = YeniUiObjesi("KartPanel", uiKok.transform);
        RectTransform kartPanelRect = kartPanel.GetComponent<RectTransform>();
        kartPanelRect.anchorMin = Vector2.zero;
        kartPanelRect.anchorMax = Vector2.one;
        kartPanelRect.offsetMin = new Vector2(0f, 144f);
        kartPanelRect.offsetMax = new Vector2(0f, -330f);

        // Kart Türü Üst Rozeti (Normal / Derbi / Avrupa / Transfer / Zincir)
        GameObject kartTuruObj = YeniUiObjesi("KartTuruRozeti", kartPanel.transform);
        RectTransform kartTuruRect = kartTuruObj.GetComponent<RectTransform>();
        kartTuruRect.anchorMin = new Vector2(0.5f, 1f);
        kartTuruRect.anchorMax = new Vector2(0.5f, 1f);
        kartTuruRect.pivot = new Vector2(0.5f, 1f);
        kartTuruRect.anchoredPosition = new Vector2(0f, -18f);
        kartTuruRect.sizeDelta = new Vector2(820f, 62f);
        Image kartTuruRozeti = kartTuruObj.AddComponent<Image>();
        kartTuruRozeti.sprite = yuvarlakKutuSprite;
        kartTuruRozeti.type = Image.Type.Sliced;
        kartTuruRozeti.color = RenkBordo;

        TMP_Text kartTuruMetni = MetinOlustur(
            "KartTuruMetni",
            kartTuruObj.transform,
            "KULÜP GÜNDEMİ",
            26f,
            FontStyles.Bold,
            RenkMetinAna,
            TextAlignmentOptions.Center,
            uiFont
        );
        TamEkranaYay(kartTuruMetni.rectTransform, 16f, 16f, 6f, 6f);

        TMP_Text kartEkBilgiMetni = MetinOlustur(
            "KartEkBilgiMetni",
            kartPanel.transform,
            "Sezon 1  •  Kadro Gücü: 75",
            24f,
            FontStyles.Bold,
            RenkMaviAcik,
            TextAlignmentOptions.Center,
            uiFont
        );
        RectTransform kartEkRect = kartEkBilgiMetni.rectTransform;
        kartEkRect.anchorMin = new Vector2(0f, 1f);
        kartEkRect.anchorMax = new Vector2(1f, 1f);
        kartEkRect.pivot = new Vector2(0.5f, 1f);
        kartEkRect.anchoredPosition = new Vector2(0f, -86f);
        kartEkRect.sizeDelta = new Vector2(-80f, 38f);

        TMP_Text ipucuMetni = MetinOlustur(
            "KaydirmaIpucuMetni",
            kartPanel.transform,
            "← Sola veya Sağa Kaydır →",
            28f,
            FontStyles.Normal,
            RenkMetinIkincil,
            TextAlignmentOptions.Center,
            uiFont
        );
        RectTransform ipucuRect = ipucuMetni.rectTransform;
        ipucuRect.anchorMin = new Vector2(0f, 0f);
        ipucuRect.anchorMax = new Vector2(1f, 0f);
        ipucuRect.pivot = new Vector2(0.5f, 0f);
        ipucuRect.anchoredPosition = new Vector2(0f, 28f);
        ipucuRect.sizeDelta = new Vector2(-80f, 52f);

        GameObject kartKonteyner = YeniUiObjesi("KartKonteyner", kartPanel.transform);
        RectTransform kartKonteynerRect = kartKonteyner.GetComponent<RectTransform>();
        kartKonteynerRect.anchorMin = new Vector2(0.5f, 0.5f);
        kartKonteynerRect.anchorMax = new Vector2(0.5f, 0.5f);
        kartKonteynerRect.pivot = new Vector2(0.5f, 0.5f);
        kartKonteynerRect.anchoredPosition = new Vector2(0f, -14f);
        kartKonteynerRect.sizeDelta = new Vector2(880f, 1080f);

        GameObject arkaKart = YeniUiObjesi("ArkaKartGolge", kartKonteyner.transform);
        RectTransform arkaKartRect = arkaKart.GetComponent<RectTransform>();
        arkaKartRect.anchorMin = new Vector2(0.5f, 0.5f);
        arkaKartRect.anchorMax = new Vector2(0.5f, 0.5f);
        arkaKartRect.pivot = new Vector2(0.5f, 0.5f);
        arkaKartRect.anchoredPosition = new Vector2(0f, -14f);
        arkaKartRect.sizeDelta = new Vector2(820f, 1030f);
        arkaKartRect.localRotation = Quaternion.Euler(0f, 0f, -2.5f);
        Image arkaKartImg = arkaKart.AddComponent<Image>();
        arkaKartImg.sprite = yuvarlakKutuSprite;
        arkaKartImg.type = Image.Type.Sliced;
        arkaKartImg.color = RenkKartGolge;
        arkaKartImg.raycastTarget = false;

        GameObject aktifKartObj = YeniUiObjesi("AktifKart", kartKonteyner.transform);
        RectTransform aktifKartRect = aktifKartObj.GetComponent<RectTransform>();
        aktifKartRect.anchorMin = new Vector2(0.5f, 0.5f);
        aktifKartRect.anchorMax = new Vector2(0.5f, 0.5f);
        aktifKartRect.pivot = new Vector2(0.5f, 0.5f);
        aktifKartRect.anchoredPosition = Vector2.zero;
        aktifKartRect.sizeDelta = new Vector2(860f, 1050f);

        Image aktifKartDisImg = aktifKartObj.AddComponent<Image>();
        aktifKartDisImg.sprite = yuvarlakKutuSprite;
        aktifKartDisImg.type = Image.Type.Sliced;
        aktifKartDisImg.color = RenkKartDis;

        CanvasGroup kartCanvasGroup = aktifKartObj.AddComponent<CanvasGroup>();
        KartKaydirma kartKaydirma = aktifKartObj.AddComponent<KartKaydirma>();

        GameObject kartIcObj = YeniUiObjesi("KartGovde", aktifKartObj.transform);
        TamEkranaYay(kartIcObj.GetComponent<RectTransform>(), 6f, 6f, 6f, 6f);
        Image kartIcImg = kartIcObj.AddComponent<Image>();
        kartIcImg.sprite = yuvarlakKutuSprite;
        kartIcImg.type = Image.Type.Sliced;
        kartIcImg.color = RenkKartIc;
        kartIcImg.raycastTarget = false;

        GameObject karakterBandi = YeniUiObjesi("KarakterAdiBandi", kartIcObj.transform);
        RectTransform karakterBandiRect = karakterBandi.GetComponent<RectTransform>();
        karakterBandiRect.anchorMin = new Vector2(0f, 1f);
        karakterBandiRect.anchorMax = new Vector2(1f, 1f);
        karakterBandiRect.pivot = new Vector2(0.5f, 1f);
        karakterBandiRect.anchoredPosition = new Vector2(0f, -18f);
        karakterBandiRect.sizeDelta = new Vector2(-36f, 92f);
        Image karakterBandiImg = karakterBandi.AddComponent<Image>();
        karakterBandiImg.sprite = yuvarlakKutuSprite;
        karakterBandiImg.type = Image.Type.Sliced;
        karakterBandiImg.color = RenkBordo;
        karakterBandiImg.raycastTarget = false;

        TMP_Text karakterAdiMetni = MetinOlustur(
            "KarakterAdiMetni",
            karakterBandi.transform,
            "KARAKTER ADI",
            36f,
            FontStyles.Bold,
            RenkMetinAna,
            TextAlignmentOptions.Center,
            uiFont
        );
        TamEkranaYay(karakterAdiMetni.rectTransform, 20f, 20f, 8f, 8f);
        karakterAdiMetni.raycastTarget = false;

        GameObject gorselAlani = YeniUiObjesi("KarakterGorselAlani", kartIcObj.transform);
        RectTransform gorselAlaniRect = gorselAlani.GetComponent<RectTransform>();
        gorselAlaniRect.anchorMin = new Vector2(0f, 1f);
        gorselAlaniRect.anchorMax = new Vector2(1f, 1f);
        gorselAlaniRect.pivot = new Vector2(0.5f, 1f);
        gorselAlaniRect.anchoredPosition = new Vector2(0f, -128f);
        gorselAlaniRect.sizeDelta = new Vector2(-36f, 380f);
        Image gorselZeminImg = gorselAlani.AddComponent<Image>();
        gorselZeminImg.sprite = yuvarlakKutuSprite;
        gorselZeminImg.type = Image.Type.Sliced;
        gorselZeminImg.color = RenkGorselAlani;
        gorselZeminImg.raycastTarget = false;

        GameObject portreCerceveObj = YeniUiObjesi("KarakterPortreCercevesi", gorselAlani.transform);
        RectTransform portreCerceveRect = portreCerceveObj.GetComponent<RectTransform>();
        portreCerceveRect.anchorMin = new Vector2(0.5f, 0.5f);
        portreCerceveRect.anchorMax = new Vector2(0.5f, 0.5f);
        portreCerceveRect.pivot = new Vector2(0.5f, 0.5f);
        portreCerceveRect.anchoredPosition = Vector2.zero;
        portreCerceveRect.sizeDelta = new Vector2(304f, 304f);
        Image karakterPortreCercevesi = portreCerceveObj.AddComponent<Image>();
        karakterPortreCercevesi.sprite = daireSprite;
        karakterPortreCercevesi.color = RenkMavi;
        karakterPortreCercevesi.raycastTarget = false;

        GameObject varsayilanArma = ArmaOlustur("VarsayilanArma", portreCerceveObj.transform, 276f, daireSprite, uiFont);

        GameObject karakterGorselObj = YeniUiObjesi("KarakterGorseli", portreCerceveObj.transform);
        TamEkranaYay(karakterGorselObj.GetComponent<RectTransform>(), 14f, 14f, 14f, 14f);
        Image karakterGorselImg = karakterGorselObj.AddComponent<Image>();
        karakterGorselImg.preserveAspect = true;
        karakterGorselImg.enabled = false;
        karakterGorselImg.raycastTarget = false;

        GameObject soruAlani = YeniUiObjesi("SoruAlani", kartIcObj.transform);
        RectTransform soruAlaniRect = soruAlani.GetComponent<RectTransform>();
        soruAlaniRect.anchorMin = Vector2.zero;
        soruAlaniRect.anchorMax = Vector2.one;
        soruAlaniRect.offsetMin = new Vector2(44f, 40f);
        soruAlaniRect.offsetMax = new Vector2(-44f, -530f);

        TMP_Text soruMetni = MetinOlustur(
            "SoruMetni",
            soruAlani.transform,
            "Soru metni burada görünecek...",
            36f,
            FontStyles.Normal,
            RenkMetinAna,
            TextAlignmentOptions.Center,
            uiFont
        );
        TamEkranaYay(soruMetni.rectTransform);
        soruMetni.enableAutoSizing = true;
        soruMetni.fontSizeMin = 28f;
        soruMetni.fontSizeMax = 40f;
        soruMetni.raycastTarget = false;

        GameObject onizlemeBandi = YeniUiObjesi("CevapOnizlemeBandi", kartIcObj.transform);
        RectTransform onizlemeRect = onizlemeBandi.GetComponent<RectTransform>();
        onizlemeRect.anchorMin = new Vector2(0f, 1f);
        onizlemeRect.anchorMax = new Vector2(1f, 1f);
        onizlemeRect.pivot = new Vector2(0.5f, 1f);
        onizlemeRect.anchoredPosition = new Vector2(0f, -128f);
        onizlemeRect.sizeDelta = new Vector2(-36f, 148f);

        Image onizlemeArkaPlan = onizlemeBandi.AddComponent<Image>();
        onizlemeArkaPlan.sprite = yuvarlakKutuSprite;
        onizlemeArkaPlan.type = Image.Type.Sliced;
        onizlemeArkaPlan.color = new Color(0.55f, 0.08f, 0.22f, 0.94f);
        onizlemeArkaPlan.raycastTarget = false;

        CanvasGroup onizlemeGrubu = onizlemeBandi.AddComponent<CanvasGroup>();
        onizlemeGrubu.alpha = 0f;
        onizlemeGrubu.interactable = false;
        onizlemeGrubu.blocksRaycasts = false;

        TMP_Text onizlemeMetni = MetinOlustur(
            "OnizlemeMetni",
            onizlemeBandi.transform,
            "Seçim Önizlemesi",
            34f,
            FontStyles.Bold,
            RenkMetinAna,
            TextAlignmentOptions.Center,
            uiFont
        );
        TamEkranaYay(onizlemeMetni.rectTransform, 28f, 28f, 16f, 16f);
        onizlemeMetni.enableAutoSizing = true;
        onizlemeMetni.fontSizeMin = 24f;
        onizlemeMetni.fontSizeMax = 36f;
        onizlemeMetni.raycastTarget = false;

        kartPanel.SetActive(false);

        // 6. Canlı Maç ve Maç Sonucu Popup Paneli
        GameObject macSonucuPanel = YeniUiObjesi("MacSonucuPanel", uiKok.transform);
        TamEkranaYay(macSonucuPanel.GetComponent<RectTransform>());
        macSonucuPanel.AddComponent<Image>().color = RenkPanelKarartma;

        // Gol ve 61. Dakika Bordo-Mavi Kenar Parlama (Flash/Glow) Katmanı
        GameObject msParlamaObj = YeniUiObjesi("MacEfektParlama", macSonucuPanel.transform);
        RectTransform msParlamaRect = msParlamaObj.GetComponent<RectTransform>();
        msParlamaRect.anchorMin = new Vector2(0.5f, 0.5f);
        msParlamaRect.anchorMax = new Vector2(0.5f, 0.5f);
        msParlamaRect.pivot = new Vector2(0.5f, 0.5f);
        msParlamaRect.anchoredPosition = Vector2.zero;
        msParlamaRect.sizeDelta = new Vector2(984f, 1224f);
        Image msParlamaImg = msParlamaObj.AddComponent<Image>();
        msParlamaImg.sprite = yuvarlakKutuSprite;
        msParlamaImg.type = Image.Type.Sliced;
        msParlamaImg.color = new Color(1f, 1f, 1f, 0f);
        msParlamaImg.raycastTarget = false;

        GameObject msKart = YeniUiObjesi("MacSonucuKarti", macSonucuPanel.transform);
        RectTransform msKartRect = msKart.GetComponent<RectTransform>();
        msKartRect.anchorMin = new Vector2(0.5f, 0.5f);
        msKartRect.anchorMax = new Vector2(0.5f, 0.5f);
        msKartRect.pivot = new Vector2(0.5f, 0.5f);
        msKartRect.anchoredPosition = Vector2.zero;
        msKartRect.sizeDelta = new Vector2(940f, 1180f);
        Image msKartImg = msKart.AddComponent<Image>();
        msKartImg.sprite = yuvarlakKutuSprite;
        msKartImg.type = Image.Type.Sliced;
        msKartImg.color = RenkModalZemin;

        GameObject msSerit = YeniUiObjesi("UstSerit", msKart.transform);
        RectTransform msSeritRect = msSerit.GetComponent<RectTransform>();
        msSeritRect.anchorMin = new Vector2(0f, 1f);
        msSeritRect.anchorMax = new Vector2(1f, 1f);
        msSeritRect.pivot = new Vector2(0.5f, 1f);
        msSeritRect.anchoredPosition = Vector2.zero;
        msSeritRect.sizeDelta = new Vector2(0f, 16f);
        msSerit.AddComponent<Image>().color = RenkMavi;

        TMP_Text msTurnuva = MetinOlustur("MacSonucuTurnuvaMetni", msKart.transform, "SEZON 1 • SÜPER LİG • 1. HAFTA", 25f, FontStyles.Bold, RenkMetinIkincil, TextAlignmentOptions.MidlineLeft, uiFont);
        RectTransform msTurnuvaRect = msTurnuva.rectTransform;
        msTurnuvaRect.anchorMin = new Vector2(0f, 1f);
        msTurnuvaRect.anchorMax = new Vector2(0.78f, 1f);
        msTurnuvaRect.pivot = new Vector2(0f, 1f);
        msTurnuvaRect.anchoredPosition = new Vector2(44f, -44f);
        msTurnuvaRect.sizeDelta = new Vector2(-56f, 52f);

        // Canlı Dakika Rozeti (1' -> 61' -> 90' -> MS)
        GameObject dakikaRozet = YeniUiObjesi("MacDakikaRozeti", msKart.transform);
        RectTransform dakikaRozetRect = dakikaRozet.GetComponent<RectTransform>();
        dakikaRozetRect.anchorMin = new Vector2(1f, 1f);
        dakikaRozetRect.anchorMax = new Vector2(1f, 1f);
        dakikaRozetRect.pivot = new Vector2(1f, 1f);
        dakikaRozetRect.anchoredPosition = new Vector2(-44f, -40f);
        dakikaRozetRect.sizeDelta = new Vector2(146f, 58f);
        Image dakikaRozetImg = dakikaRozet.AddComponent<Image>();
        dakikaRozetImg.sprite = yuvarlakKutuSprite;
        dakikaRozetImg.type = Image.Type.Sliced;
        dakikaRozetImg.color = RenkBordo;

        TMP_Text msDakika = MetinOlustur("MacDakikaMetni", dakikaRozet.transform, "1'", 30f, FontStyles.Bold, RenkMetinAna, TextAlignmentOptions.Center, uiFont);
        TamEkranaYay(msDakika.rectTransform);

        TMP_Text msBaslik = MetinOlustur("MacSonucuBaslikMetni", msKart.transform, "MAÇ OYNANIYOR...", 42f, FontStyles.Bold, RenkMaviAcik, TextAlignmentOptions.Center, uiFont);
        RectTransform msBaslikRect = msBaslik.rectTransform;
        msBaslikRect.anchorMin = new Vector2(0f, 1f);
        msBaslikRect.anchorMax = new Vector2(1f, 1f);
        msBaslikRect.pivot = new Vector2(0.5f, 1f);
        msBaslikRect.anchoredPosition = new Vector2(0f, -112f);
        msBaslikRect.sizeDelta = new Vector2(-64f, 70f);
        msBaslik.enableAutoSizing = true;
        msBaslik.fontSizeMin = 26f;
        msBaslik.fontSizeMax = 42f;

        GameObject msSkorKutu = YeniUiObjesi("SkorKutusu", msKart.transform);
        RectTransform msSkorKutuRect = msSkorKutu.GetComponent<RectTransform>();
        msSkorKutuRect.anchorMin = new Vector2(0.5f, 1f);
        msSkorKutuRect.anchorMax = new Vector2(0.5f, 1f);
        msSkorKutuRect.pivot = new Vector2(0.5f, 1f);
        msSkorKutuRect.anchoredPosition = new Vector2(0f, -196f);
        msSkorKutuRect.sizeDelta = new Vector2(848f, 134f);
        Image msSkorKutuImg = msSkorKutu.AddComponent<Image>();
        msSkorKutuImg.sprite = yuvarlakKutuSprite;
        msSkorKutuImg.type = Image.Type.Sliced;
        msSkorKutuImg.color = RenkBordoKoyu;

        TMP_Text msSkor = MetinOlustur("MacSonucuSkorMetni", msSkorKutu.transform, "Trabzonspor 0 - 0 Rakip", 42f, FontStyles.Bold, RenkMetinAna, TextAlignmentOptions.Center, uiFont);
        TamEkranaYay(msSkor.rectTransform, 24f, 24f, 12f, 12f);
        msSkor.enableAutoSizing = true;
        msSkor.fontSizeMin = 28f;
        msSkor.fontSizeMax = 44f;

        // Canlı Dakika Anlatım Kutusu
        GameObject anlatimKutusu = YeniUiObjesi("CanliAnlatimKutusu", msKart.transform);
        RectTransform anlatimRect = anlatimKutusu.GetComponent<RectTransform>();
        anlatimRect.anchorMin = new Vector2(0.5f, 1f);
        anlatimRect.anchorMax = new Vector2(0.5f, 1f);
        anlatimRect.pivot = new Vector2(0.5f, 1f);
        anlatimRect.anchoredPosition = new Vector2(0f, -352f);
        anlatimRect.sizeDelta = new Vector2(848f, 324f);
        Image anlatimImg = anlatimKutusu.AddComponent<Image>();
        anlatimImg.sprite = yuvarlakKutuSprite;
        anlatimImg.type = Image.Type.Sliced;
        anlatimImg.color = new Color(0.08f, 0.04f, 0.10f, 0.96f);

        TMP_Text msAnlatim = MetinOlustur("MacAnlatimMetni", anlatimKutusu.transform, "1' Mücadele başladı!", 26f, FontStyles.Normal, RenkMetinAna, TextAlignmentOptions.TopLeft, uiFont);
        TamEkranaYay(msAnlatim.rectTransform, 28f, 28f, 22f, 22f);
        msAnlatim.enableAutoSizing = true;
        msAnlatim.fontSizeMin = 20f;
        msAnlatim.fontSizeMax = 26f;

        // 61. Dakika Bordo-Mavi Meşale Şovu UI Efekti (Anlatım kutusu etrafında parıltı + şerit)
        GameObject altmisBirMesaleGrubu = YeniUiObjesi("AltmisBirMesaleGrubu", msKart.transform);
        RectTransform abRect = altmisBirMesaleGrubu.GetComponent<RectTransform>();
        abRect.anchorMin = new Vector2(0.5f, 1f);
        abRect.anchorMax = new Vector2(0.5f, 1f);
        abRect.pivot = new Vector2(0.5f, 1f);
        abRect.anchoredPosition = new Vector2(0f, -338f);
        abRect.sizeDelta = new Vector2(880f, 352f);
        CanvasGroup abCanvasGroup = altmisBirMesaleGrubu.AddComponent<CanvasGroup>();
        abCanvasGroup.alpha = 0f;
        abCanvasGroup.interactable = false;
        abCanvasGroup.blocksRaycasts = false;

        Vector2[] mesaleKonumlari =
        {
            new Vector2(-416f, -44f),
            new Vector2(416f, -44f),
            new Vector2(-416f, -296f),
            new Vector2(416f, -296f)
        };
        Color[] mesaleRenkleri =
        {
            new Color(0.92f, 0.14f, 0.34f, 0.92f),
            new Color(0.24f, 0.78f, 0.98f, 0.92f),
            new Color(0.24f, 0.78f, 0.98f, 0.92f),
            new Color(0.92f, 0.14f, 0.34f, 0.92f)
        };

        for (int m = 0; m < mesaleKonumlari.Length; m++)
        {
            GameObject mesale = YeniUiObjesi("Mesale_" + (m + 1), altmisBirMesaleGrubu.transform);
            RectTransform mRect = mesale.GetComponent<RectTransform>();
            mRect.anchorMin = new Vector2(0.5f, 1f);
            mRect.anchorMax = new Vector2(0.5f, 1f);
            mRect.pivot = new Vector2(0.5f, 0.5f);
            mRect.anchoredPosition = mesaleKonumlari[m];
            mRect.sizeDelta = new Vector2(58f, 58f);
            Image mImg = mesale.AddComponent<Image>();
            mImg.sprite = daireSprite;
            mImg.color = mesaleRenkleri[m];
            mImg.raycastTarget = false;
        }

        GameObject abBant = YeniUiObjesi("AltmisBirBant", altmisBirMesaleGrubu.transform);
        RectTransform abBantRect = abBant.GetComponent<RectTransform>();
        abBantRect.anchorMin = new Vector2(0.5f, 1f);
        abBantRect.anchorMax = new Vector2(0.5f, 1f);
        abBantRect.pivot = new Vector2(0.5f, 0.5f);
        abBantRect.anchoredPosition = new Vector2(0f, -12f);
        abBantRect.sizeDelta = new Vector2(540f, 54f);
        Image abBantImg = abBant.AddComponent<Image>();
        abBantImg.sprite = yuvarlakKutuSprite;
        abBantImg.type = Image.Type.Sliced;
        abBantImg.color = new Color(0.86f, 0.62f, 0.12f, 0.96f);
        abBantImg.raycastTarget = false;

        TMP_Text abBantMetin = MetinOlustur("AltmisBirBantMetni", abBant.transform, "61. DAKİKA MEŞALE ŞOVU!", 25f, FontStyles.Bold, new Color(0.10f, 0.04f, 0.08f, 1f), TextAlignmentOptions.Center, uiFont);
        TamEkranaYay(abBantMetin.rectTransform);
        abBantMetin.raycastTarget = false;
        altmisBirMesaleGrubu.SetActive(false);

        // Maç Sonu Horon Kutlama Şeridi (Zıplayan 61 ikonları + "HORON ZAMANI!")
        GameObject macHoronKutlamaObj = HoronKutlamaSeridiOlustur(
            "MacHoronKutlama",
            msKart.transform,
            new Vector2(0f, 360f),
            yuvarlakKutuSprite,
            daireSprite,
            uiFont,
            out TMP_Text macHoronBaslikMetni,
            out RectTransform[] macHoronZiplamaObjeleri
        );
        macHoronKutlamaObj.SetActive(false);

        TMP_Text msPuan = MetinOlustur("MacSonucuPuanMetni", msKart.transform, "+3 Puan • Lig Sırası: 1.", 30f, FontStyles.Bold, RenkMaviAcik, TextAlignmentOptions.Center, uiFont);
        RectTransform msPuanRect = msPuan.rectTransform;
        msPuanRect.anchorMin = new Vector2(0f, 0f);
        msPuanRect.anchorMax = new Vector2(1f, 0f);
        msPuanRect.pivot = new Vector2(0.5f, 0f);
        msPuanRect.anchoredPosition = new Vector2(0f, 272f);
        msPuanRect.sizeDelta = new Vector2(-64f, 60f);

        TMP_Text msEtki = MetinOlustur("MacSonucuEtkiMetni", msKart.transform, "Taraftar +4  •  Moral +5  •  Yönetim +4", 25f, FontStyles.Normal, RenkMetinIkincil, TextAlignmentOptions.Center, uiFont);
        RectTransform msEtkiRect = msEtki.rectTransform;
        msEtkiRect.anchorMin = new Vector2(0f, 0f);
        msEtkiRect.anchorMax = new Vector2(1f, 0f);
        msEtkiRect.pivot = new Vector2(0.5f, 0f);
        msEtkiRect.anchoredPosition = new Vector2(0f, 200f);
        msEtkiRect.sizeDelta = new Vector2(-64f, 56f);

        // Maç Sonu Alt Buton Satırı ("HIZLI GEÇ", "HORON TEP!", "DEVAM ET")
        GameObject msButonSatiri = YeniUiObjesi("MacSonucuButonSatiri", msKart.transform);
        RectTransform msButonSatiriRect = msButonSatiri.GetComponent<RectTransform>();
        msButonSatiriRect.anchorMin = new Vector2(0.5f, 0f);
        msButonSatiriRect.anchorMax = new Vector2(0.5f, 0f);
        msButonSatiriRect.pivot = new Vector2(0.5f, 0f);
        msButonSatiriRect.anchoredPosition = new Vector2(0f, 52f);
        msButonSatiriRect.sizeDelta = new Vector2(848f, 112f);

        HorizontalLayoutGroup msBtnLayout = msButonSatiri.AddComponent<HorizontalLayoutGroup>();
        msBtnLayout.spacing = 20f;
        msBtnLayout.childAlignment = TextAnchor.MiddleCenter;
        msBtnLayout.childControlWidth = true;
        msBtnLayout.childControlHeight = true;
        msBtnLayout.childForceExpandWidth = false;
        msBtnLayout.childForceExpandHeight = true;

        Button msHizliGecBtn = ButonOlustur("MacSonucuHizliGecButonu", msButonSatiri.transform, "HIZLI GEÇ >>", 32f, RenkBordo, RenkMetinAna, yuvarlakKutuSprite, uiFont, out _);
        LayoutElement hizliLe = msHizliGecBtn.gameObject.AddComponent<LayoutElement>();
        hizliLe.preferredWidth = 560f;
        hizliLe.flexibleWidth = 0f;

        Button msHoronBtn = ButonOlustur("MacSonucuHoronButonu", msButonSatiri.transform, "HORON TEP!", 27f, new Color(0.86f, 0.58f, 0.10f, 1f), new Color(0.10f, 0.04f, 0.08f, 1f), yuvarlakKutuSprite, uiFont, out _);
        LayoutElement horonLe = msHoronBtn.gameObject.AddComponent<LayoutElement>();
        horonLe.preferredWidth = 270f;
        horonLe.flexibleWidth = 0f;
        msHoronBtn.gameObject.SetActive(false);

        Button msDevamBtn = ButonOlustur("MacSonucuDevamButonu", msButonSatiri.transform, "DEVAM ET", 34f, RenkMavi, new Color(0.05f, 0.08f, 0.14f, 1f), yuvarlakKutuSprite, uiFont, out _);
        LayoutElement devamLe = msDevamBtn.gameObject.AddComponent<LayoutElement>();
        devamLe.preferredWidth = 540f;
        devamLe.flexibleWidth = 0f;

        // Canlı Maç "GOOOOL!" / "FIRTINA ATTI!" Pop-up Banner'ı (En üst katman)
        GameObject golKutlamaBanner = YeniUiObjesi("GolKutlamaBanner", msKart.transform);
        RectTransform golRect = golKutlamaBanner.GetComponent<RectTransform>();
        golRect.anchorMin = new Vector2(0.5f, 0.5f);
        golRect.anchorMax = new Vector2(0.5f, 0.5f);
        golRect.pivot = new Vector2(0.5f, 0.5f);
        golRect.anchoredPosition = new Vector2(0f, 80f);
        golRect.sizeDelta = new Vector2(720f, 184f);
        Image golDisImg = golKutlamaBanner.AddComponent<Image>();
        golDisImg.sprite = yuvarlakKutuSprite;
        golDisImg.type = Image.Type.Sliced;
        golDisImg.color = RenkMavi;
        golDisImg.raycastTarget = false;

        CanvasGroup golCanvasGroup = golKutlamaBanner.AddComponent<CanvasGroup>();
        golCanvasGroup.alpha = 0f;
        golCanvasGroup.interactable = false;
        golCanvasGroup.blocksRaycasts = false;

        GameObject golIc = YeniUiObjesi("GolBannerIc", golKutlamaBanner.transform);
        TamEkranaYay(golIc.GetComponent<RectTransform>(), 10f, 10f, 10f, 10f);
        Image golIcImg = golIc.AddComponent<Image>();
        golIcImg.sprite = yuvarlakKutuSprite;
        golIcImg.type = Image.Type.Sliced;
        golIcImg.color = RenkBordo;
        golIcImg.raycastTarget = false;

        TMP_Text golKutlamaMetni = MetinOlustur("GolKutlamaMetni", golIc.transform, "GOOOOL!", 74f, FontStyles.Bold, RenkMetinAna, TextAlignmentOptions.Center, uiFont);
        TamEkranaYay(golKutlamaMetni.rectTransform, 18f, 18f, 10f, 10f);
        golKutlamaMetni.enableAutoSizing = true;
        golKutlamaMetni.fontSizeMin = 44f;
        golKutlamaMetni.fontSizeMax = 76f;
        golKutlamaMetni.raycastTarget = false;

        golKutlamaBanner.SetActive(false);

        macSonucuPanel.SetActive(false);

        // 6c. Teknik Direktör Seçim Paneli
        GameObject teknikDirektorPanel = YeniUiObjesi("TeknikDirektorPanel", uiKok.transform);
        TamEkranaYay(teknikDirektorPanel.GetComponent<RectTransform>());
        teknikDirektorPanel.AddComponent<Image>().color = RenkPanelKarartma;

        GameObject tdKart = YeniUiObjesi("TeknikDirektorKarti", teknikDirektorPanel.transform);
        RectTransform tdKartRect = tdKart.GetComponent<RectTransform>();
        tdKartRect.anchorMin = new Vector2(0.5f, 0.5f);
        tdKartRect.anchorMax = new Vector2(0.5f, 0.5f);
        tdKartRect.pivot = new Vector2(0.5f, 0.5f);
        tdKartRect.anchoredPosition = Vector2.zero;
        tdKartRect.sizeDelta = new Vector2(940f, 1280f);
        Image tdKartImg = tdKart.AddComponent<Image>();
        tdKartImg.sprite = yuvarlakKutuSprite;
        tdKartImg.type = Image.Type.Sliced;
        tdKartImg.color = RenkModalZemin;

        GameObject tdSerit = YeniUiObjesi("TdUstSerit", tdKart.transform);
        RectTransform tdSeritRect = tdSerit.GetComponent<RectTransform>();
        tdSeritRect.anchorMin = new Vector2(0f, 1f);
        tdSeritRect.anchorMax = new Vector2(1f, 1f);
        tdSeritRect.pivot = new Vector2(0.5f, 1f);
        tdSeritRect.anchoredPosition = Vector2.zero;
        tdSeritRect.sizeDelta = new Vector2(0f, 18f);
        tdSerit.AddComponent<Image>().color = RenkMavi;

        TMP_Text hocaSecimBaslik = MetinOlustur("HocaSecimBaslikMetni", tdKart.transform, "TEKNİK DİREKTÖRÜNÜ SEÇ", 42f, FontStyles.Bold, RenkMaviAcik, TextAlignmentOptions.Center, uiFont);
        RectTransform hocaBaslikRect = hocaSecimBaslik.rectTransform;
        hocaBaslikRect.anchorMin = new Vector2(0f, 1f);
        hocaBaslikRect.anchorMax = new Vector2(1f, 1f);
        hocaBaslikRect.pivot = new Vector2(0.5f, 1f);
        hocaBaslikRect.anchoredPosition = new Vector2(0f, -52f);
        hocaBaslikRect.sizeDelta = new Vector2(-64f, 74f);

        TMP_Text hocaAltAciklama = MetinOlustur("HocaAltAciklama", tdKart.transform, "Takımının oyun felsefesini belirle (istediğin zaman değiştirebilirsin):", 25f, FontStyles.Normal, RenkMetinIkincil, TextAlignmentOptions.Center, uiFont);
        RectTransform hocaAltRect = hocaAltAciklama.rectTransform;
        hocaAltRect.anchorMin = new Vector2(0f, 1f);
        hocaAltRect.anchorMax = new Vector2(1f, 1f);
        hocaAltRect.pivot = new Vector2(0.5f, 1f);
        hocaAltRect.anchoredPosition = new Vector2(0f, -132f);
        hocaAltRect.sizeDelta = new Vector2(-64f, 48f);

        GameObject hocaListesi = YeniUiObjesi("HocaSecenekleri", tdKart.transform);
        RectTransform hocaListRect = hocaListesi.GetComponent<RectTransform>();
        hocaListRect.anchorMin = Vector2.zero;
        hocaListRect.anchorMax = Vector2.one;
        hocaListRect.offsetMin = new Vector2(44f, 52f);
        hocaListRect.offsetMax = new Vector2(-44f, -206f);

        VerticalLayoutGroup hocaVLayout = hocaListesi.AddComponent<VerticalLayoutGroup>();
        hocaVLayout.spacing = 28f;
        hocaVLayout.childControlWidth = true;
        hocaVLayout.childControlHeight = true;
        hocaVLayout.childForceExpandWidth = true;
        hocaVLayout.childForceExpandHeight = true;

        Button hocaHucumcuBtn = HocaSecenekKartiOlustur(
            "Hoca_Hucumcu",
            "HÜCUMCU HOCA",
            "Cesur ve tempolu hücum futbolu oynatır.\n• Gol atma şansı +%15\n• Gol yeme riski +%10",
            new Color(0.56f, 0.12f, 0.22f, 1f),
            hocaListesi.transform,
            yuvarlakKutuSprite,
            uiFont
        );

        Button hocaAltyapiciBtn = HocaSecenekKartiOlustur(
            "Hoca_Altyapici",
            "ALTYAPICI HOCA",
            "Özkan Sümer Akademisi'nden yıldız çıkarır.\n• Her 5 lig haftasında Kadro Gücü +1\n• Kartlardaki Kasa gideri %20 azalır",
            new Color(0.10f, 0.44f, 0.34f, 1f),
            hocaListesi.transform,
            yuvarlakKutuSprite,
            uiFont
        );

        Button hocaEfsaneBtn = HocaSecenekKartiOlustur(
            "Hoca_Efsane",
            "EFSANE HOCA",
            "Trabzonspor camiasının unutulmaz ismi.\n• Taraftar düşüşleri %20 azalır\n• Derbi maçlarında ekstra +3 maç gücü",
            new Color(0.14f, 0.42f, 0.66f, 1f),
            hocaListesi.transform,
            yuvarlakKutuSprite,
            uiFont
        );

        teknikDirektorPanel.SetActive(false);

        // 6b. Kritik Uyarı (Son Şans) Paneli
        GameObject kritikUyariPanel = YeniUiObjesi("KritikUyariPanel", uiKok.transform);
        TamEkranaYay(kritikUyariPanel.GetComponent<RectTransform>());
        kritikUyariPanel.AddComponent<Image>().color = RenkPanelKarartma;

        GameObject kuKart = YeniUiObjesi("KritikUyariKarti", kritikUyariPanel.transform);
        RectTransform kuKartRect = kuKart.GetComponent<RectTransform>();
        kuKartRect.anchorMin = new Vector2(0.5f, 0.5f);
        kuKartRect.anchorMax = new Vector2(0.5f, 0.5f);
        kuKartRect.pivot = new Vector2(0.5f, 0.5f);
        kuKartRect.anchoredPosition = Vector2.zero;
        kuKartRect.sizeDelta = new Vector2(900f, 780f);
        Image kuKartImg = kuKart.AddComponent<Image>();
        kuKartImg.sprite = yuvarlakKutuSprite;
        kuKartImg.type = Image.Type.Sliced;
        kuKartImg.color = RenkModalZemin;

        GameObject kuSerit = YeniUiObjesi("UstUyariSeridi", kuKart.transform);
        RectTransform kuSeritRect = kuSerit.GetComponent<RectTransform>();
        kuSeritRect.anchorMin = new Vector2(0f, 1f);
        kuSeritRect.anchorMax = new Vector2(1f, 1f);
        kuSeritRect.pivot = new Vector2(0.5f, 1f);
        kuSeritRect.anchoredPosition = Vector2.zero;
        kuSeritRect.sizeDelta = new Vector2(0f, 18f);
        kuSerit.AddComponent<Image>().color = RenkKasa;

        TMP_Text kuBaslik = MetinOlustur("KritikUyariBaslikMetni", kuKart.transform, "KRİTİK UYARI!", 48f, FontStyles.Bold, RenkKasa, TextAlignmentOptions.Center, uiFont);
        RectTransform kuBaslikRect = kuBaslik.rectTransform;
        kuBaslikRect.anchorMin = new Vector2(0f, 1f);
        kuBaslikRect.anchorMax = new Vector2(1f, 1f);
        kuBaslikRect.pivot = new Vector2(0.5f, 1f);
        kuBaslikRect.anchoredPosition = new Vector2(0f, -64f);
        kuBaslikRect.sizeDelta = new Vector2(-72f, 84f);

        TMP_Text kuMetin = MetinOlustur("KritikUyariMetni", kuKart.transform, "KRİTİK UYARI! Denge dibe vurdu, toparlamazsan kovulacaksın!", 34f, FontStyles.Normal, RenkMetinAna, TextAlignmentOptions.Center, uiFont);
        RectTransform kuMetinRect = kuMetin.rectTransform;
        kuMetinRect.anchorMin = Vector2.zero;
        kuMetinRect.anchorMax = Vector2.one;
        kuMetinRect.offsetMin = new Vector2(56f, 210f);
        kuMetinRect.offsetMax = new Vector2(-56f, -170f);
        kuMetin.enableAutoSizing = true;
        kuMetin.fontSizeMin = 26f;
        kuMetin.fontSizeMax = 35f;

        Button kuDevamBtn = ButonOlustur("KritikUyariDevamButonu", kuKart.transform, "ANLADIM, TOPARLAYACAĞIM", 32f, RenkKasa, new Color(0.10f, 0.05f, 0.08f, 1f), yuvarlakKutuSprite, uiFont, out _);
        RectTransform kuBtnRect = kuDevamBtn.GetComponent<RectTransform>();
        kuBtnRect.anchorMin = new Vector2(0.5f, 0f);
        kuBtnRect.anchorMax = new Vector2(0.5f, 0f);
        kuBtnRect.pivot = new Vector2(0.5f, 0f);
        kuBtnRect.anchoredPosition = new Vector2(0f, 58f);
        kuBtnRect.sizeDelta = new Vector2(640f, 114f);

        kritikUyariPanel.SetActive(false);

        // 7. Puan Durumu Paneli (18 Takımlı Süper Lig Tablosu)
        PuanTabloReferanslari puanTabloRef = PuanDurumuPaneliOlustur(uiKok.transform, yuvarlakKutuSprite, uiFont);
        puanTabloRef.panel.SetActive(false);

        // 8. Sezon Sonu Karnesi Paneli
        GameObject sezonSonuPanel = YeniUiObjesi("SezonSonuPanel", uiKok.transform);
        TamEkranaYay(sezonSonuPanel.GetComponent<RectTransform>());
        sezonSonuPanel.AddComponent<Image>().color = RenkPanelKarartma;

        GameObject ssKart = YeniUiObjesi("SezonSonuKarti", sezonSonuPanel.transform);
        RectTransform ssKartRect = ssKart.GetComponent<RectTransform>();
        ssKartRect.anchorMin = new Vector2(0.5f, 0.5f);
        ssKartRect.anchorMax = new Vector2(0.5f, 0.5f);
        ssKartRect.pivot = new Vector2(0.5f, 0.5f);
        ssKartRect.anchoredPosition = Vector2.zero;
        ssKartRect.sizeDelta = new Vector2(920f, 1220f);
        Image ssKartImg = ssKart.AddComponent<Image>();
        ssKartImg.sprite = yuvarlakKutuSprite;
        ssKartImg.type = Image.Type.Sliced;
        ssKartImg.color = RenkModalZemin;

        GameObject ssSerit = YeniUiObjesi("UstAltinSerit", ssKart.transform);
        RectTransform ssSeritRect = ssSerit.GetComponent<RectTransform>();
        ssSeritRect.anchorMin = new Vector2(0f, 1f);
        ssSeritRect.anchorMax = new Vector2(1f, 1f);
        ssSeritRect.pivot = new Vector2(0.5f, 1f);
        ssSeritRect.anchoredPosition = Vector2.zero;
        ssSeritRect.sizeDelta = new Vector2(0f, 18f);
        ssSerit.AddComponent<Image>().color = RenkKasa;

        TMP_Text ssBaslik = MetinOlustur("SezonSonuBaslikMetni", ssKart.transform, "SEZON 1 KARNESİ", 40f, FontStyles.Bold, RenkKasa, TextAlignmentOptions.Center, uiFont);
        RectTransform ssBaslikRect = ssBaslik.rectTransform;
        ssBaslikRect.anchorMin = new Vector2(0f, 1f);
        ssBaslikRect.anchorMax = new Vector2(1f, 1f);
        ssBaslikRect.pivot = new Vector2(0.5f, 1f);
        ssBaslikRect.anchoredPosition = new Vector2(0f, -38f);
        ssBaslikRect.sizeDelta = new Vector2(-72f, 76f);
        ssBaslik.enableAutoSizing = true;
        ssBaslik.fontSizeMin = 26f;
        ssBaslik.fontSizeMax = 40f;

        GameObject sezonSonuHoronObj = HoronKutlamaSeridiOlustur(
            "SezonSonuHoronKutlama",
            ssKart.transform,
            new Vector2(0f, 1018f),
            yuvarlakKutuSprite,
            daireSprite,
            uiFont,
            out _,
            out RectTransform[] sezonSonuHoronZiplamaObjeleri
        );
        sezonSonuHoronObj.SetActive(false);

        TMP_Text ssUnvan = MetinOlustur("SezonSonuUnvanMetni", ssKart.transform, "Başkanlık Unvanın: Çaylak Başkan", 30f, FontStyles.Bold, RenkKasa, TextAlignmentOptions.Center, uiFont);
        RectTransform ssUnvanRect = ssUnvan.rectTransform;
        ssUnvanRect.anchorMin = new Vector2(0f, 1f);
        ssUnvanRect.anchorMax = new Vector2(1f, 1f);
        ssUnvanRect.pivot = new Vector2(0.5f, 1f);
        ssUnvanRect.anchoredPosition = new Vector2(0f, -214f);
        ssUnvanRect.sizeDelta = new Vector2(-72f, 48f);

        TMP_Text ssLig = MetinOlustur("SezonSonuLigOzetMetni", ssKart.transform, "Süper Lig Finali: 1. Sıra • 78 Puan • Av: +34", 31f, FontStyles.Bold, RenkMetinAna, TextAlignmentOptions.Center, uiFont);
        RectTransform ssLigRect = ssLig.rectTransform;
        ssLigRect.anchorMin = new Vector2(0f, 1f);
        ssLigRect.anchorMax = new Vector2(1f, 1f);
        ssLigRect.pivot = new Vector2(0.5f, 1f);
        ssLigRect.anchoredPosition = new Vector2(0f, -274f);
        ssLigRect.sizeDelta = new Vector2(-72f, 80f);

        TMP_Text ssAvrupa = MetinOlustur("SezonSonuAvrupaOzetMetni", ssKart.transform, "Avrupa: Çeyrek Final\nMüze: Lig (1) • Kupa (0) • Avrupa (0)", 28f, FontStyles.Bold, RenkMaviAcik, TextAlignmentOptions.Center, uiFont);
        RectTransform ssAvrupaRect = ssAvrupa.rectTransform;
        ssAvrupaRect.anchorMin = new Vector2(0f, 1f);
        ssAvrupaRect.anchorMax = new Vector2(1f, 1f);
        ssAvrupaRect.pivot = new Vector2(0.5f, 1f);
        ssAvrupaRect.anchoredPosition = new Vector2(0f, -370f);
        ssAvrupaRect.sizeDelta = new Vector2(-72f, 110f);

        TMP_Text ssHedefDurum = MetinOlustur("SezonSonuHedefDurumMetni", ssKart.transform, "Hedef (İlk 4): BAŞARILDI!", 29f, FontStyles.Bold, new Color(0.32f, 0.86f, 0.56f, 1f), TextAlignmentOptions.Center, uiFont);
        RectTransform ssHedefRect = ssHedefDurum.rectTransform;
        ssHedefRect.anchorMin = new Vector2(0f, 1f);
        ssHedefRect.anchorMax = new Vector2(1f, 1f);
        ssHedefRect.pivot = new Vector2(0.5f, 1f);
        ssHedefRect.anchoredPosition = new Vector2(0f, -496f);
        ssHedefRect.sizeDelta = new Vector2(-72f, 126f);

        TMP_Text ssStat = MetinOlustur("SezonSonuStatOzetMetni", ssKart.transform, "Kadro Gücü: 75 • Altyapı Sv.1 • Tesis Sv.1\nTaraftar: 50 • Kasa: 50 • Moral: 50 • Yönetim: 50", 25f, FontStyles.Normal, RenkMetinIkincil, TextAlignmentOptions.Center, uiFont);
        RectTransform ssStatRect = ssStat.rectTransform;
        ssStatRect.anchorMin = new Vector2(0f, 1f);
        ssStatRect.anchorMax = new Vector2(1f, 1f);
        ssStatRect.pivot = new Vector2(0.5f, 1f);
        ssStatRect.anchoredPosition = new Vector2(0f, -640f);
        ssStatRect.sizeDelta = new Vector2(-72f, 114f);

        Button ssHoronBtn = ButonOlustur("SezonSonuHoronButonu", ssKart.transform, "HORON TEP! (TEKRAR KUTLA)", 28f, new Color(0.86f, 0.58f, 0.10f, 1f), new Color(0.10f, 0.04f, 0.08f, 1f), yuvarlakKutuSprite, uiFont, out _);
        RectTransform ssHoronBtnRect = ssHoronBtn.GetComponent<RectTransform>();
        ssHoronBtnRect.anchorMin = new Vector2(0.5f, 0f);
        ssHoronBtnRect.anchorMax = new Vector2(0.5f, 0f);
        ssHoronBtnRect.pivot = new Vector2(0.5f, 0f);
        ssHoronBtnRect.anchoredPosition = new Vector2(0f, 304f);
        ssHoronBtnRect.sizeDelta = new Vector2(720f, 92f);
        ssHoronBtn.gameObject.SetActive(false);

        Button ssYeniSezonBtn = ButonOlustur("SezonSonuYeniSezonButonu", ssKart.transform, "YENİ SEZONA BAŞLA (SEZON 2)", 32f, RenkMavi, new Color(0.05f, 0.08f, 0.14f, 1f), yuvarlakKutuSprite, uiFont, out TMP_Text ssYeniSezonButonMetni);
        RectTransform ssYeniRect = ssYeniSezonBtn.GetComponent<RectTransform>();
        ssYeniRect.anchorMin = new Vector2(0.5f, 0f);
        ssYeniRect.anchorMax = new Vector2(0.5f, 0f);
        ssYeniRect.pivot = new Vector2(0.5f, 0f);
        ssYeniRect.anchoredPosition = new Vector2(0f, 174f);
        ssYeniRect.sizeDelta = new Vector2(720f, 108f);

        Button ssAnaMenuBtn = ButonOlustur("SezonSonuAnaMenuButonu", ssKart.transform, "ANA MENÜYE DÖN", 30f, RenkBordo, RenkMetinAna, yuvarlakKutuSprite, uiFont, out _);
        RectTransform ssMenuRect = ssAnaMenuBtn.GetComponent<RectTransform>();
        ssMenuRect.anchorMin = new Vector2(0.5f, 0f);
        ssMenuRect.anchorMax = new Vector2(0.5f, 0f);
        ssMenuRect.pivot = new Vector2(0.5f, 0f);
        ssMenuRect.anchoredPosition = new Vector2(0f, 48f);
        ssMenuRect.sizeDelta = new Vector2(720f, 96f);

        sezonSonuPanel.SetActive(false);

        // 9. Game Over Paneli
        GameObject gameOverPanel = YeniUiObjesi("GameOverPanel", uiKok.transform);
        TamEkranaYay(gameOverPanel.GetComponent<RectTransform>());
        gameOverPanel.AddComponent<Image>().color = RenkPanelKarartma;

        GameObject gameOverKarti = YeniUiObjesi("GameOverKarti", gameOverPanel.transform);
        RectTransform gameOverKartRect = gameOverKarti.GetComponent<RectTransform>();
        gameOverKartRect.anchorMin = new Vector2(0.5f, 0.5f);
        gameOverKartRect.anchorMax = new Vector2(0.5f, 0.5f);
        gameOverKartRect.pivot = new Vector2(0.5f, 0.5f);
        gameOverKartRect.anchoredPosition = Vector2.zero;
        gameOverKartRect.sizeDelta = new Vector2(900f, 900f);
        Image gameOverKartImg = gameOverKarti.AddComponent<Image>();
        gameOverKartImg.sprite = yuvarlakKutuSprite;
        gameOverKartImg.type = Image.Type.Sliced;
        gameOverKartImg.color = RenkModalZemin;

        GameObject goUstSerit = YeniUiObjesi("UstBordoSerit", gameOverKarti.transform);
        RectTransform goUstSeritRect = goUstSerit.GetComponent<RectTransform>();
        goUstSeritRect.anchorMin = new Vector2(0f, 1f);
        goUstSeritRect.anchorMax = new Vector2(1f, 1f);
        goUstSeritRect.pivot = new Vector2(0.5f, 1f);
        goUstSeritRect.anchoredPosition = Vector2.zero;
        goUstSeritRect.sizeDelta = new Vector2(0f, 18f);
        goUstSerit.AddComponent<Image>().color = RenkBordo;

        TMP_Text goBaslik = MetinOlustur("GameOverBaslikMetni", gameOverKarti.transform, "GÖREV SONA ERDİ", 44f, FontStyles.Bold, new Color(1f, 0.42f, 0.48f, 1f), TextAlignmentOptions.Center, uiFont);
        RectTransform goBaslikRect = goBaslik.rectTransform;
        goBaslikRect.anchorMin = new Vector2(0f, 1f);
        goBaslikRect.anchorMax = new Vector2(1f, 1f);
        goBaslikRect.pivot = new Vector2(0.5f, 1f);
        goBaslikRect.anchoredPosition = new Vector2(0f, -60f);
        goBaslikRect.sizeDelta = new Vector2(-80f, 90f);
        goBaslik.enableAutoSizing = true;
        goBaslik.fontSizeMin = 30f;
        goBaslik.fontSizeMax = 44f;

        TMP_Text goSure = MetinOlustur("GameOverSureMetni", gameOverKarti.transform, "Sezon 1 • 1. Hafta • 0 Puan", 30f, FontStyles.Bold, RenkMaviAcik, TextAlignmentOptions.Center, uiFont);
        RectTransform goSureRect = goSure.rectTransform;
        goSureRect.anchorMin = new Vector2(0f, 1f);
        goSureRect.anchorMax = new Vector2(1f, 1f);
        goSureRect.pivot = new Vector2(0.5f, 1f);
        goSureRect.anchoredPosition = new Vector2(0f, -148f);
        goSureRect.sizeDelta = new Vector2(-80f, 48f);

        TMP_Text goUnvan = MetinOlustur("GameOverUnvanMetni", gameOverKarti.transform, "Başkanlık Unvanın: Çaylak Başkan", 28f, FontStyles.Bold, RenkKasa, TextAlignmentOptions.Center, uiFont);
        RectTransform goUnvanRect = goUnvan.rectTransform;
        goUnvanRect.anchorMin = new Vector2(0f, 1f);
        goUnvanRect.anchorMax = new Vector2(1f, 1f);
        goUnvanRect.pivot = new Vector2(0.5f, 1f);
        goUnvanRect.anchoredPosition = new Vector2(0f, -202f);
        goUnvanRect.sizeDelta = new Vector2(-80f, 46f);

        TMP_Text goSebep = MetinOlustur("GameOverSebepMetni", gameOverKarti.transform, "Görevden ayrılma sebebi burada yazacak.", 32f, FontStyles.Normal, RenkMetinAna, TextAlignmentOptions.Center, uiFont);
        RectTransform goSebepRect = goSebep.rectTransform;
        goSebepRect.anchorMin = Vector2.zero;
        goSebepRect.anchorMax = Vector2.one;
        goSebepRect.offsetMin = new Vector2(56f, 300f);
        goSebepRect.offsetMax = new Vector2(-56f, -264f);
        goSebep.enableAutoSizing = true;
        goSebep.fontSizeMin = 26f;
        goSebep.fontSizeMax = 35f;

        Button yenidenBaslaBtn = ButonOlustur("YenidenBaslaButonu", gameOverKarti.transform, "YENİDEN BAŞLA", 34f, RenkMavi, new Color(0.05f, 0.08f, 0.14f, 1f), yuvarlakKutuSprite, uiFont, out _);
        RectTransform btnRect = yenidenBaslaBtn.GetComponent<RectTransform>();
        btnRect.anchorMin = new Vector2(0.5f, 0f);
        btnRect.anchorMax = new Vector2(0.5f, 0f);
        btnRect.pivot = new Vector2(0.5f, 0f);
        btnRect.anchoredPosition = new Vector2(0f, 174f);
        btnRect.sizeDelta = new Vector2(580f, 108f);

        Button goAnaMenuBtn = ButonOlustur("GameOverAnaMenuButonu", gameOverKarti.transform, "ANA MENÜ", 30f, RenkBordo, RenkMetinAna, yuvarlakKutuSprite, uiFont, out _);
        RectTransform goMenuRect = goAnaMenuBtn.GetComponent<RectTransform>();
        goMenuRect.anchorMin = new Vector2(0.5f, 0f);
        goMenuRect.anchorMax = new Vector2(0.5f, 0f);
        goMenuRect.pivot = new Vector2(0.5f, 0f);
        goMenuRect.anchoredPosition = new Vector2(0f, 52f);
        goMenuRect.sizeDelta = new Vector2(580f, 96f);

        gameOverPanel.SetActive(false);

        // 10. Ana Menü Paneli (Başlangıçta AÇIK, en üst katman)
        GameObject anaMenuPanel = YeniUiObjesi("AnaMenuPanel", uiKok.transform);
        TamEkranaYay(anaMenuPanel.GetComponent<RectTransform>());
        anaMenuPanel.AddComponent<Image>().color = RenkArkaPlan;

        GameObject menuUstBant = YeniUiObjesi("MenuUstBordoBant", anaMenuPanel.transform);
        RectTransform menuUstRect = menuUstBant.GetComponent<RectTransform>();
        menuUstRect.anchorMin = new Vector2(0f, 1f);
        menuUstRect.anchorMax = new Vector2(1f, 1f);
        menuUstRect.pivot = new Vector2(0.5f, 1f);
        menuUstRect.anchoredPosition = Vector2.zero;
        menuUstRect.sizeDelta = new Vector2(0f, 24f);
        menuUstBant.AddComponent<Image>().color = RenkBordo;

        GameObject menuUstMavi = YeniUiObjesi("MenuUstMaviSerit", anaMenuPanel.transform);
        RectTransform menuMaviRect = menuUstMavi.GetComponent<RectTransform>();
        menuMaviRect.anchorMin = new Vector2(0f, 1f);
        menuMaviRect.anchorMax = new Vector2(1f, 1f);
        menuMaviRect.pivot = new Vector2(0.5f, 1f);
        menuMaviRect.anchoredPosition = new Vector2(0f, -24f);
        menuMaviRect.sizeDelta = new Vector2(0f, 8f);
        menuUstMavi.AddComponent<Image>().color = RenkMavi;

        GameObject menuArma = ArmaOlustur("MenuTrabzonArma", anaMenuPanel.transform, 290f, daireSprite, uiFont);
        RectTransform menuArmaRect = menuArma.GetComponent<RectTransform>();
        menuArmaRect.anchorMin = new Vector2(0.5f, 1f);
        menuArmaRect.anchorMax = new Vector2(0.5f, 1f);
        menuArmaRect.pivot = new Vector2(0.5f, 1f);
        menuArmaRect.anchoredPosition = new Vector2(0f, -155f);

        TMP_Text menuBaslik = MetinOlustur("MenuBaslikMetni", anaMenuPanel.transform, "BAŞKAN SENSİN", 74f, FontStyles.Bold, RenkMetinAna, TextAlignmentOptions.Center, uiFont);
        RectTransform menuBaslikRect = menuBaslik.rectTransform;
        menuBaslikRect.anchorMin = new Vector2(0f, 1f);
        menuBaslikRect.anchorMax = new Vector2(1f, 1f);
        menuBaslikRect.pivot = new Vector2(0.5f, 1f);
        menuBaslikRect.anchoredPosition = new Vector2(0f, -480f);
        menuBaslikRect.sizeDelta = new Vector2(-80f, 96f);

        TMP_Text menuAltBaslik = MetinOlustur("MenuAltBaslikMetni", anaMenuPanel.transform, "TRABZONSPOR  •  SÜPER LİG & AVRUPA KARİYERİ", 28f, FontStyles.Bold, RenkMaviAcik, TextAlignmentOptions.Center, uiFont);
        RectTransform menuAltRect = menuAltBaslik.rectTransform;
        menuAltRect.anchorMin = new Vector2(0f, 1f);
        menuAltRect.anchorMax = new Vector2(1f, 1f);
        menuAltRect.pivot = new Vector2(0.5f, 1f);
        menuAltRect.anchoredPosition = new Vector2(0f, -584f);
        menuAltRect.sizeDelta = new Vector2(-80f, 52f);

        GameObject menuBilgiKarti = YeniUiObjesi("MenuBilgiKarti", anaMenuPanel.transform);
        RectTransform menuBilgiRect = menuBilgiKarti.GetComponent<RectTransform>();
        menuBilgiRect.anchorMin = new Vector2(0.5f, 1f);
        menuBilgiRect.anchorMax = new Vector2(0.5f, 1f);
        menuBilgiRect.pivot = new Vector2(0.5f, 1f);
        menuBilgiRect.anchoredPosition = new Vector2(0f, -680f);
        menuBilgiRect.sizeDelta = new Vector2(880f, 300f);
        Image menuBilgiImg = menuBilgiKarti.AddComponent<Image>();
        menuBilgiImg.sprite = yuvarlakKutuSprite;
        menuBilgiImg.type = Image.Type.Sliced;
        menuBilgiImg.color = new Color(0.16f, 0.05f, 0.13f, 0.95f);

        TMP_Text menuBilgiMetin = MetinOlustur(
            "MenuSezonBilgisi",
            menuBilgiKarti.transform,
            "2026–2027 SEZONU\n\nTransfer Dönemleri • Hikaye Olayları • Süper Lig & Avrupa\nTaraftar • Kasa • Moral • Yönetim dengesini koru,\nTrabzonspor'u zirveye taşı!",
            29f,
            FontStyles.Normal,
            RenkMetinAna,
            TextAlignmentOptions.Center,
            uiFont
        );
        TamEkranaYay(menuBilgiMetin.rectTransform, 36f, 36f, 24f, 24f);

        // Ana Menü Tıklanabilir Kupa Müzesi & Başarımlar Butonu
        Button menuMuzeBtn = ButonOlustur(
            "MenuMuzeKutusu",
            anaMenuPanel.transform,
            "MÜZE & BAŞARIMLAR • Lig: 0 • Kupa: 0 • Avrupa: 0",
            25f,
            new Color(0.22f, 0.14f, 0.07f, 0.94f),
            RenkKasa,
            yuvarlakKutuSprite,
            uiFont,
            out TMP_Text menuMuzeMetni
        );
        RectTransform menuMuzeRect = menuMuzeBtn.GetComponent<RectTransform>();
        menuMuzeRect.anchorMin = new Vector2(0.5f, 1f);
        menuMuzeRect.anchorMax = new Vector2(0.5f, 1f);
        menuMuzeRect.pivot = new Vector2(0.5f, 1f);
        menuMuzeRect.anchoredPosition = new Vector2(0f, -1012f);
        menuMuzeRect.sizeDelta = new Vector2(880f, 84f);

        Button devamEtBtn = ButonOlustur(
            "DevamEtButonu",
            anaMenuPanel.transform,
            "DEVAM ET",
            36f,
            RenkMavi,
            new Color(0.05f, 0.08f, 0.14f, 1f),
            yuvarlakKutuSprite,
            uiFont,
            out TMP_Text devamEtButonMetni
        );
        ColorBlock devamRenkler = devamEtBtn.colors;
        devamRenkler.disabledColor = new Color(0.40f, 0.42f, 0.48f, 0.45f);
        devamEtBtn.colors = devamRenkler;
        RectTransform devamEtRect = devamEtBtn.GetComponent<RectTransform>();
        devamEtRect.anchorMin = new Vector2(0.5f, 0f);
        devamEtRect.anchorMax = new Vector2(0.5f, 0f);
        devamEtRect.pivot = new Vector2(0.5f, 0f);
        devamEtRect.anchoredPosition = new Vector2(0f, 358f);
        devamEtRect.sizeDelta = new Vector2(780f, 134f);

        Button yeniKariyerBtn = ButonOlustur(
            "YeniKariyerButonu",
            anaMenuPanel.transform,
            "YENİ KARİYER BAŞLAT",
            36f,
            RenkBordo,
            RenkMetinAna,
            yuvarlakKutuSprite,
            uiFont,
            out _
        );
        RectTransform yeniKariyerRect = yeniKariyerBtn.GetComponent<RectTransform>();
        yeniKariyerRect.anchorMin = new Vector2(0.5f, 0f);
        yeniKariyerRect.anchorMax = new Vector2(0.5f, 0f);
        yeniKariyerRect.pivot = new Vector2(0.5f, 0f);
        yeniKariyerRect.anchoredPosition = new Vector2(0f, 194f);
        yeniKariyerRect.sizeDelta = new Vector2(780f, 134f);

        TMP_Text menuMotto = MetinOlustur("MenuMottoMetni", anaMenuPanel.transform, "BİZE HER YER TRABZON  •  1967", 24f, FontStyles.Bold, RenkMetinIkincil, TextAlignmentOptions.Center, uiFont);
        RectTransform menuMottoRect = menuMotto.rectTransform;
        menuMottoRect.anchorMin = new Vector2(0f, 0f);
        menuMottoRect.anchorMax = new Vector2(1f, 0f);
        menuMottoRect.pivot = new Vector2(0.5f, 0f);
        menuMottoRect.anchoredPosition = new Vector2(0f, 70f);
        menuMottoRect.sizeDelta = new Vector2(-80f, 48f);

        // 10b. Forma Sponsoru Seçim Paneli
        GameObject sponsorPanel = YeniUiObjesi("SponsorPanel", uiKok.transform);
        TamEkranaYay(sponsorPanel.GetComponent<RectTransform>());
        sponsorPanel.AddComponent<Image>().color = RenkPanelKarartma;

        GameObject spKart = YeniUiObjesi("SponsorKarti", sponsorPanel.transform);
        RectTransform spKartRect = spKart.GetComponent<RectTransform>();
        spKartRect.anchorMin = new Vector2(0.5f, 0.5f);
        spKartRect.anchorMax = new Vector2(0.5f, 0.5f);
        spKartRect.pivot = new Vector2(0.5f, 0.5f);
        spKartRect.anchoredPosition = Vector2.zero;
        spKartRect.sizeDelta = new Vector2(940f, 1020f);
        Image spKartImg = spKart.AddComponent<Image>();
        spKartImg.sprite = yuvarlakKutuSprite;
        spKartImg.type = Image.Type.Sliced;
        spKartImg.color = RenkModalZemin;

        GameObject spSerit = YeniUiObjesi("SponsorSerit", spKart.transform);
        RectTransform spSeritRect = spSerit.GetComponent<RectTransform>();
        spSeritRect.anchorMin = new Vector2(0f, 1f);
        spSeritRect.anchorMax = new Vector2(1f, 1f);
        spSeritRect.pivot = new Vector2(0.5f, 1f);
        spSeritRect.anchoredPosition = Vector2.zero;
        spSeritRect.sizeDelta = new Vector2(0f, 18f);
        spSerit.AddComponent<Image>().color = RenkKasa;

        TMP_Text sponsorBaslik = MetinOlustur("SponsorBaslikMetni", spKart.transform, "SEZON 1 • FORMA SPONSORU SEÇ", 40f, FontStyles.Bold, RenkKasa, TextAlignmentOptions.Center, uiFont);
        RectTransform spBaslikRect = sponsorBaslik.rectTransform;
        spBaslikRect.anchorMin = new Vector2(0f, 1f);
        spBaslikRect.anchorMax = new Vector2(1f, 1f);
        spBaslikRect.pivot = new Vector2(0.5f, 1f);
        spBaslikRect.anchoredPosition = new Vector2(0f, -52f);
        spBaslikRect.sizeDelta = new Vector2(-64f, 72f);

        GameObject spListesi = YeniUiObjesi("SponsorSecenekleri", spKart.transform);
        RectTransform spListRect = spListesi.GetComponent<RectTransform>();
        spListRect.anchorMin = Vector2.zero;
        spListRect.anchorMax = Vector2.one;
        spListRect.offsetMin = new Vector2(44f, 64f);
        spListRect.offsetMax = new Vector2(-44f, -170f);
        VerticalLayoutGroup spVLayout = spListesi.AddComponent<VerticalLayoutGroup>();
        spVLayout.spacing = 36f;
        spVLayout.childControlWidth = true;
        spVLayout.childControlHeight = true;
        spVLayout.childForceExpandWidth = true;
        spVLayout.childForceExpandHeight = true;

        Button sponsorGarantiBtn = HocaSecenekKartiOlustur(
            "Sponsor_Garanti",
            "GARANTİ SPONSOR",
            "Güvenli ve peşin kulüp geliri.\n• Hemen +12 Kasa kazanırsın\n• Sezon içi transfer bütçesini anında rahatlatır",
            new Color(0.14f, 0.56f, 0.42f, 1f),
            spListesi.transform,
            yuvarlakKutuSprite,
            uiFont
        );

        Button sponsorSampiyonlukBtn = HocaSecenekKartiOlustur(
            "Sponsor_Sampiyonluk",
            "ŞAMPİYONLUK PRİMİ SPONSORU",
            "Büyük hedefler için yüksek ödüllü anlaşma.\n• Hemen +3 Kasa\n• Sezon sonu ŞAMPİYON olursan: +25 Kasa ve +10 Yönetim!",
            new Color(0.76f, 0.52f, 0.12f, 1f),
            spListesi.transform,
            yuvarlakKutuSprite,
            uiFont
        );

        sponsorPanel.SetActive(false);

        // 10c. Bilet Fiyatı Belirleme Paneli (Önemli İç Saha Maçları)
        GameObject biletPanel = YeniUiObjesi("BiletPanel", uiKok.transform);
        TamEkranaYay(biletPanel.GetComponent<RectTransform>());
        biletPanel.AddComponent<Image>().color = RenkPanelKarartma;

        GameObject blKart = YeniUiObjesi("BiletKarti", biletPanel.transform);
        RectTransform blKartRect = blKart.GetComponent<RectTransform>();
        blKartRect.anchorMin = new Vector2(0.5f, 0.5f);
        blKartRect.anchorMax = new Vector2(0.5f, 0.5f);
        blKartRect.pivot = new Vector2(0.5f, 0.5f);
        blKartRect.anchoredPosition = Vector2.zero;
        blKartRect.sizeDelta = new Vector2(940f, 1220f);
        Image blKartImg = blKart.AddComponent<Image>();
        blKartImg.sprite = yuvarlakKutuSprite;
        blKartImg.type = Image.Type.Sliced;
        blKartImg.color = RenkModalZemin;

        GameObject blSerit = YeniUiObjesi("BiletSerit", blKart.transform);
        RectTransform blSeritRect = blSerit.GetComponent<RectTransform>();
        blSeritRect.anchorMin = new Vector2(0f, 1f);
        blSeritRect.anchorMax = new Vector2(1f, 1f);
        blSeritRect.pivot = new Vector2(0.5f, 1f);
        blSeritRect.anchoredPosition = Vector2.zero;
        blSeritRect.sizeDelta = new Vector2(0f, 18f);
        blSerit.AddComponent<Image>().color = RenkBordo;

        TMP_Text blBaslik = MetinOlustur("BiletBaslik", blKart.transform, "BİLET FİYATI BELİRLE", 42f, FontStyles.Bold, RenkMaviAcik, TextAlignmentOptions.Center, uiFont);
        RectTransform blBaslikRect = blBaslik.rectTransform;
        blBaslikRect.anchorMin = new Vector2(0f, 1f);
        blBaslikRect.anchorMax = new Vector2(1f, 1f);
        blBaslikRect.pivot = new Vector2(0.5f, 1f);
        blBaslikRect.anchoredPosition = new Vector2(0f, -48f);
        blBaslikRect.sizeDelta = new Vector2(-64f, 64f);

        TMP_Text biletMacBaslik = MetinOlustur("BiletMacBaslikMetni", blKart.transform, "Papara Park • Derbi", 27f, FontStyles.Bold, RenkMetinAna, TextAlignmentOptions.Center, uiFont);
        RectTransform blMacRect = biletMacBaslik.rectTransform;
        blMacRect.anchorMin = new Vector2(0f, 1f);
        blMacRect.anchorMax = new Vector2(1f, 1f);
        blMacRect.pivot = new Vector2(0.5f, 1f);
        blMacRect.anchoredPosition = new Vector2(0f, -118f);
        blMacRect.sizeDelta = new Vector2(-64f, 78f);

        GameObject blListesi = YeniUiObjesi("BiletSecenekleri", blKart.transform);
        RectTransform blListRect = blListesi.GetComponent<RectTransform>();
        blListRect.anchorMin = Vector2.zero;
        blListRect.anchorMax = Vector2.one;
        blListRect.offsetMin = new Vector2(44f, 52f);
        blListRect.offsetMax = new Vector2(-44f, -214f);
        VerticalLayoutGroup blVLayout = blListesi.AddComponent<VerticalLayoutGroup>();
        blVLayout.spacing = 24f;
        blVLayout.childControlWidth = true;
        blVLayout.childControlHeight = true;
        blVLayout.childForceExpandWidth = true;
        blVLayout.childForceExpandHeight = true;

        Button biletUcuzBtn = HocaSecenekKartiOlustur(
            "Bilet_Ucuz",
            "UCUZ BİLET (TARAFTAR DOLSUN)",
            "Papara Park kapalı gişe cehenneme döner!\n• Taraftar +6  •  Ev Sahibi Maç Bonusu (+4)\n• Kasa -3",
            new Color(0.14f, 0.56f, 0.42f, 1f),
            blListesi.transform,
            yuvarlakKutuSprite,
            uiFont
        );

        Button biletNormalBtn = HocaSecenekKartiOlustur(
            "Bilet_Normal",
            "NORMAL BİLET",
            "Dengeli fiyat politikası.\n• Kasa +2  •  Taraftar +1",
            new Color(0.14f, 0.44f, 0.70f, 1f),
            blListesi.transform,
            yuvarlakKutuSprite,
            uiFont
        );

        Button biletPahaliBtn = HocaSecenekKartiOlustur(
            "Bilet_Pahali",
            "PAHALI BİLET",
            "Yüksek gişe geliri ama tribün tepkisi!\n• Kasa +8\n• Taraftar -6",
            new Color(0.62f, 0.14f, 0.22f, 1f),
            blListesi.transform,
            yuvarlakKutuSprite,
            uiFont
        );

        biletPanel.SetActive(false);

        // 10d. Tesisler & Kulüp Yatırımı Paneli
        GameObject tesislerPanel = YeniUiObjesi("TesislerPanel", uiKok.transform);
        TamEkranaYay(tesislerPanel.GetComponent<RectTransform>());
        tesislerPanel.AddComponent<Image>().color = RenkPanelKarartma;

        GameObject tsKart = YeniUiObjesi("TesislerKarti", tesislerPanel.transform);
        RectTransform tsKartRect = tsKart.GetComponent<RectTransform>();
        tsKartRect.anchorMin = new Vector2(0.5f, 0.5f);
        tsKartRect.anchorMax = new Vector2(0.5f, 0.5f);
        tsKartRect.pivot = new Vector2(0.5f, 0.5f);
        tsKartRect.anchoredPosition = Vector2.zero;
        tsKartRect.sizeDelta = new Vector2(940f, 1180f);
        Image tsKartImg = tsKart.AddComponent<Image>();
        tsKartImg.sprite = yuvarlakKutuSprite;
        tsKartImg.type = Image.Type.Sliced;
        tsKartImg.color = RenkModalZemin;

        GameObject tsSerit = YeniUiObjesi("TesisSerit", tsKart.transform);
        RectTransform tsSeritRect = tsSerit.GetComponent<RectTransform>();
        tsSeritRect.anchorMin = new Vector2(0f, 1f);
        tsSeritRect.anchorMax = new Vector2(1f, 1f);
        tsSeritRect.pivot = new Vector2(0.5f, 1f);
        tsSeritRect.anchoredPosition = Vector2.zero;
        tsSeritRect.sizeDelta = new Vector2(0f, 18f);
        tsSerit.AddComponent<Image>().color = new Color(0.14f, 0.56f, 0.42f, 1f);

        TMP_Text tsBaslik = MetinOlustur("TesislerBaslik", tsKart.transform, "TESİSLER & KULÜP YATIRIMI", 40f, FontStyles.Bold, RenkMaviAcik, TextAlignmentOptions.Center, uiFont);
        RectTransform tsBaslikRect = tsBaslik.rectTransform;
        tsBaslikRect.anchorMin = new Vector2(0f, 1f);
        tsBaslikRect.anchorMax = new Vector2(1f, 1f);
        tsBaslikRect.pivot = new Vector2(0.5f, 1f);
        tsBaslikRect.anchoredPosition = new Vector2(0f, -48f);
        tsBaslikRect.sizeDelta = new Vector2(-64f, 64f);

        TMP_Text tesislerKasaBilgi = MetinOlustur("TesislerKasaBilgiMetni", tsKart.transform, "Mevcut Kasa: 50  •  Kadro Gücü: 75", 28f, FontStyles.Bold, RenkKasa, TextAlignmentOptions.Center, uiFont);
        RectTransform tsKasaRect = tesislerKasaBilgi.rectTransform;
        tsKasaRect.anchorMin = new Vector2(0f, 1f);
        tsKasaRect.anchorMax = new Vector2(1f, 1f);
        tsKasaRect.pivot = new Vector2(0.5f, 1f);
        tsKasaRect.anchoredPosition = new Vector2(0f, -120f);
        tsKasaRect.sizeDelta = new Vector2(-64f, 52f);

        GameObject tsListesi = YeniUiObjesi("TesisKartlari", tsKart.transform);
        RectTransform tsListRect = tsListesi.GetComponent<RectTransform>();
        tsListRect.anchorMin = Vector2.zero;
        tsListRect.anchorMax = Vector2.one;
        tsListRect.offsetMin = new Vector2(44f, 188f);
        tsListRect.offsetMax = new Vector2(-44f, -196f);
        VerticalLayoutGroup tsVLayout = tsListesi.AddComponent<VerticalLayoutGroup>();
        tsVLayout.spacing = 32f;
        tsVLayout.childControlWidth = true;
        tsVLayout.childControlHeight = true;
        tsVLayout.childForceExpandWidth = true;
        tsVLayout.childForceExpandHeight = true;

        Button altyapiYukseltBtn = TesisKartiOlustur(
            "Tesis_Altyapi",
            "ALTYAPI AKADEMİSİ",
            new Color(0.14f, 0.56f, 0.42f, 1f),
            tsListesi.transform,
            yuvarlakKutuSprite,
            uiFont,
            out TMP_Text altyapiSeviyeMetni,
            out TMP_Text altyapiYukseltButonMetni
        );

        Button stadyumYukseltBtn = TesisKartiOlustur(
            "Tesis_Stadyum",
            "ANTRENMAN & STADYUM TESİSİ",
            new Color(0.14f, 0.46f, 0.74f, 1f),
            tsListesi.transform,
            yuvarlakKutuSprite,
            uiFont,
            out TMP_Text stadyumSeviyeMetni,
            out TMP_Text stadyumYukseltButonMetni
        );

        Button tesislerKapatBtn = ButonOlustur("TesislerKapatButonu", tsKart.transform, "KAPAT", 34f, RenkBordo, RenkMetinAna, yuvarlakKutuSprite, uiFont, out _);
        RectTransform tsKapatRect = tesislerKapatBtn.GetComponent<RectTransform>();
        tsKapatRect.anchorMin = new Vector2(0.5f, 0f);
        tsKapatRect.anchorMax = new Vector2(0.5f, 0f);
        tsKapatRect.pivot = new Vector2(0.5f, 0f);
        tsKapatRect.anchoredPosition = new Vector2(0f, 52f);
        tsKapatRect.sizeDelta = new Vector2(520f, 102f);

        tesislerPanel.SetActive(false);

        // 10e. Müze & Başarımlar Paneli (Ana Menü'nün de üstünde açılır!)
        GameObject muzePanel = YeniUiObjesi("MuzePanel", uiKok.transform);
        TamEkranaYay(muzePanel.GetComponent<RectTransform>());
        muzePanel.AddComponent<Image>().color = RenkPanelKarartma;

        GameObject mzKart = YeniUiObjesi("MuzeKarti", muzePanel.transform);
        RectTransform mzKartRect = mzKart.GetComponent<RectTransform>();
        mzKartRect.anchorMin = new Vector2(0.5f, 0.5f);
        mzKartRect.anchorMax = new Vector2(0.5f, 0.5f);
        mzKartRect.pivot = new Vector2(0.5f, 0.5f);
        mzKartRect.anchoredPosition = Vector2.zero;
        mzKartRect.sizeDelta = new Vector2(960f, 1460f);
        Image mzKartImg = mzKart.AddComponent<Image>();
        mzKartImg.sprite = yuvarlakKutuSprite;
        mzKartImg.type = Image.Type.Sliced;
        mzKartImg.color = RenkModalZemin;

        GameObject mzSerit = YeniUiObjesi("MuzeSerit", mzKart.transform);
        RectTransform mzSeritRect = mzSerit.GetComponent<RectTransform>();
        mzSeritRect.anchorMin = new Vector2(0f, 1f);
        mzSeritRect.anchorMax = new Vector2(1f, 1f);
        mzSeritRect.pivot = new Vector2(0.5f, 1f);
        mzSeritRect.anchoredPosition = Vector2.zero;
        mzSeritRect.sizeDelta = new Vector2(0f, 18f);
        mzSerit.AddComponent<Image>().color = RenkKasa;

        TMP_Text mzBaslik = MetinOlustur("MuzeBaslik", mzKart.transform, "KUPA MÜZESİ & BAŞARIMLAR", 40f, FontStyles.Bold, RenkKasa, TextAlignmentOptions.Center, uiFont);
        RectTransform mzBaslikRect = mzBaslik.rectTransform;
        mzBaslikRect.anchorMin = new Vector2(0f, 1f);
        mzBaslikRect.anchorMax = new Vector2(1f, 1f);
        mzBaslikRect.pivot = new Vector2(0.5f, 1f);
        mzBaslikRect.anchoredPosition = new Vector2(0f, -44f);
        mzBaslikRect.sizeDelta = new Vector2(-64f, 64f);

        TMP_Text muzeKupaOzet = MetinOlustur("MuzeKupaOzetMetni", mzKart.transform, "Süper Lig: 0   •   Türkiye Kupası: 0   •   Avrupa: 0", 28f, FontStyles.Bold, RenkMetinAna, TextAlignmentOptions.Center, uiFont);
        RectTransform mzKupaRect = muzeKupaOzet.rectTransform;
        mzKupaRect.anchorMin = new Vector2(0f, 1f);
        mzKupaRect.anchorMax = new Vector2(1f, 1f);
        mzKupaRect.pivot = new Vector2(0.5f, 1f);
        mzKupaRect.anchoredPosition = new Vector2(0f, -118f);
        mzKupaRect.sizeDelta = new Vector2(-64f, 48f);

        TMP_Text muzeUnvan = MetinOlustur("MuzeUnvanMetni", mzKart.transform, "Başkanlık Unvanı: Çaylak Başkan  (0/6 Başarım)", 26f, FontStyles.Bold, RenkMaviAcik, TextAlignmentOptions.Center, uiFont);
        RectTransform mzUnvanRect = muzeUnvan.rectTransform;
        mzUnvanRect.anchorMin = new Vector2(0f, 1f);
        mzUnvanRect.anchorMax = new Vector2(1f, 1f);
        mzUnvanRect.pivot = new Vector2(0.5f, 1f);
        mzUnvanRect.anchoredPosition = new Vector2(0f, -172f);
        mzUnvanRect.sizeDelta = new Vector2(-64f, 46f);

        GameObject basarimKonteyner = YeniUiObjesi("BasarimListesi", mzKart.transform);
        RectTransform bsListRect = basarimKonteyner.GetComponent<RectTransform>();
        bsListRect.anchorMin = Vector2.zero;
        bsListRect.anchorMax = Vector2.one;
        bsListRect.offsetMin = new Vector2(44f, 180f);
        bsListRect.offsetMax = new Vector2(-44f, -240f);
        VerticalLayoutGroup bsVLayout = basarimKonteyner.AddComponent<VerticalLayoutGroup>();
        bsVLayout.spacing = 18f;
        bsVLayout.childControlWidth = true;
        bsVLayout.childControlHeight = true;
        bsVLayout.childForceExpandWidth = true;
        bsVLayout.childForceExpandHeight = true;

        (string ad, string aciklama)[] basarimBilgileri =
        {
            ("Derbi Fatihi", "FB, GS veya BJK'ye karşı bir derbi maçı kazan."),
            ("61. Dakika Efsanesi", "Taraftar çubuğunu 90 veya üzerine çıkar."),
            ("Ekonomi Profesörü", "Kulüp Kasasını 90 veya üzerine çıkar."),
            ("Üçlü Taç", "Aynı kariyerde Süper Lig, Türkiye Kupası ve Avrupa Kupası kazan."),
            ("Altyapı Mimarı", "Altyapı Akademisi'ni Seviye 3 veya üzerine yükselt."),
            ("Fırtına Serisi", "Üst üste 5 resmi maç kazan.")
        };

        Image[] basarimArkaPlanlar = new Image[basarimBilgileri.Length];
        TMP_Text[] basarimDurumlar = new TMP_Text[basarimBilgileri.Length];

        for (int i = 0; i < basarimBilgileri.Length; i++)
        {
            GameObject bKart = YeniUiObjesi("Basarim_" + (i + 1), basarimKonteyner.transform);
            Image bImg = bKart.AddComponent<Image>();
            bImg.sprite = yuvarlakKutuSprite;
            bImg.type = Image.Type.Sliced;
            bImg.color = new Color(0.14f, 0.07f, 0.15f, 0.88f);
            basarimArkaPlanlar[i] = bImg;

            TMP_Text bAd = MetinOlustur("Ad", bKart.transform, basarimBilgileri[i].ad, 29f, FontStyles.Bold, RenkMetinAna, TextAlignmentOptions.MidlineLeft, uiFont);
            RectTransform bAdRect = bAd.rectTransform;
            bAdRect.anchorMin = new Vector2(0f, 0.48f);
            bAdRect.anchorMax = new Vector2(0.76f, 1f);
            bAdRect.offsetMin = new Vector2(28f, 0f);
            bAdRect.offsetMax = new Vector2(-10f, -8f);

            TMP_Text bAcik = MetinOlustur("Aciklama", bKart.transform, basarimBilgileri[i].aciklama, 22f, FontStyles.Normal, RenkMetinIkincil, TextAlignmentOptions.MidlineLeft, uiFont);
            RectTransform bAcikRect = bAcik.rectTransform;
            bAcikRect.anchorMin = new Vector2(0f, 0f);
            bAcikRect.anchorMax = new Vector2(0.76f, 0.52f);
            bAcikRect.offsetMin = new Vector2(28f, 8f);
            bAcikRect.offsetMax = new Vector2(-10f, 0f);

            TMP_Text bDurum = MetinOlustur("Durum", bKart.transform, "KİLİTLİ", 24f, FontStyles.Bold, new Color(0.65f, 0.65f, 0.72f, 1f), TextAlignmentOptions.Center, uiFont);
            RectTransform bDurumRect = bDurum.rectTransform;
            bDurumRect.anchorMin = new Vector2(0.76f, 0f);
            bDurumRect.anchorMax = new Vector2(1f, 1f);
            bDurumRect.offsetMin = new Vector2(6f, 8f);
            bDurumRect.offsetMax = new Vector2(-20f, -8f);
            basarimDurumlar[i] = bDurum;
        }

        Button muzeKapatBtn = ButonOlustur("MuzeKapatButonu", mzKart.transform, "KAPAT", 34f, RenkBordo, RenkMetinAna, yuvarlakKutuSprite, uiFont, out _);
        RectTransform mzKapatRect = muzeKapatBtn.GetComponent<RectTransform>();
        mzKapatRect.anchorMin = new Vector2(0.5f, 0f);
        mzKapatRect.anchorMax = new Vector2(0.5f, 0f);
        mzKapatRect.pivot = new Vector2(0.5f, 0f);
        mzKapatRect.anchoredPosition = new Vector2(0f, 48f);
        mzKapatRect.sizeDelta = new Vector2(520f, 100f);

        muzePanel.SetActive(false);

        // 10f. Başarım Açıldı Bildirim Bandı (En üst katman, 2 sn görünür)
        GameObject basarimBildirimPanel = YeniUiObjesi("BasarimBildirimPanel", uiKok.transform);
        RectTransform bbRect = basarimBildirimPanel.GetComponent<RectTransform>();
        bbRect.anchorMin = new Vector2(0.5f, 1f);
        bbRect.anchorMax = new Vector2(0.5f, 1f);
        bbRect.pivot = new Vector2(0.5f, 1f);
        bbRect.anchoredPosition = new Vector2(0f, -28f);
        bbRect.sizeDelta = new Vector2(920f, 104f);

        Image bbImg = basarimBildirimPanel.AddComponent<Image>();
        bbImg.sprite = yuvarlakKutuSprite;
        bbImg.type = Image.Type.Sliced;
        bbImg.color = new Color(0.11f, 0.42f, 0.28f, 0.97f);
        bbImg.raycastTarget = false;

        CanvasGroup bbGrubu = basarimBildirimPanel.AddComponent<CanvasGroup>();
        bbGrubu.alpha = 0f;
        bbGrubu.interactable = false;
        bbGrubu.blocksRaycasts = false;

        TMP_Text bbMetin = MetinOlustur("BasarimBildirimMetni", basarimBildirimPanel.transform, "BAŞARIM AÇILDI: Derbi Fatihi", 30f, FontStyles.Bold, RenkKasa, TextAlignmentOptions.Center, uiFont);
        TamEkranaYay(bbMetin.rectTransform, 24f, 24f, 10f, 10f);
        bbMetin.raycastTarget = false;

        basarimBildirimPanel.SetActive(false);

        // 11. OyunYoneticisi & LigYoneticisi Kurulumu ve Referans Bağlama
        OyunYoneticisi yonetici = Object.FindAnyObjectByType<OyunYoneticisi>();
        if (yonetici == null)
        {
            GameObject yoneticiObj = new GameObject("OyunYoneticisi");
            yonetici = yoneticiObj.AddComponent<OyunYoneticisi>();
        }

        LigYoneticisi ligYoneticisi = yonetici.GetComponent<LigYoneticisi>();
        if (ligYoneticisi == null)
        {
            ligYoneticisi = Object.FindAnyObjectByType<LigYoneticisi>();
            if (ligYoneticisi == null)
            {
                ligYoneticisi = yonetici.gameObject.AddComponent<LigYoneticisi>();
            }
        }

        SesYoneticisi sesYoneticisi = yonetici.GetComponent<SesYoneticisi>();
        if (sesYoneticisi == null)
        {
            sesYoneticisi = Object.FindAnyObjectByType<SesYoneticisi>();
            if (sesYoneticisi == null)
            {
                sesYoneticisi = yonetici.gameObject.AddComponent<SesYoneticisi>();
            }
        }

        SerializedObject kartSO = new SerializedObject(kartKaydirma);
        kartSO.FindProperty("oyunYoneticisi").objectReferenceValue = yonetici;
        kartSO.FindProperty("kartRect").objectReferenceValue = aktifKartRect;
        kartSO.FindProperty("kartCanvasGroup").objectReferenceValue = kartCanvasGroup;
        kartSO.FindProperty("onizlemeGrubu").objectReferenceValue = onizlemeGrubu;
        kartSO.FindProperty("onizlemeArkaPlan").objectReferenceValue = onizlemeArkaPlan;
        kartSO.FindProperty("onizlemeMetni").objectReferenceValue = onizlemeMetni;
        kartSO.ApplyModifiedPropertiesWithoutUndo();
        EditorUtility.SetDirty(kartKaydirma);

        SerializedObject yoneticiSO = new SerializedObject(yonetici);
        DiziyeObjeleriYaz(yoneticiSO.FindProperty("kartListesi"), kartlar);
        yoneticiSO.FindProperty("kartKaydirma").objectReferenceValue = kartKaydirma;
        yoneticiSO.FindProperty("ligYoneticisi").objectReferenceValue = ligYoneticisi;
        yoneticiSO.FindProperty("sesYoneticisi").objectReferenceValue = sesYoneticisi;

        yoneticiSO.FindProperty("anaMenuPanel").objectReferenceValue = anaMenuPanel;
        yoneticiSO.FindProperty("devamEtButonu").objectReferenceValue = devamEtBtn;
        yoneticiSO.FindProperty("devamEtButonMetni").objectReferenceValue = devamEtButonMetni;
        yoneticiSO.FindProperty("yeniKariyerButonu").objectReferenceValue = yeniKariyerBtn;
        yoneticiSO.FindProperty("menuMuzeButonu").objectReferenceValue = menuMuzeBtn;
        yoneticiSO.FindProperty("menuMuzeMetni").objectReferenceValue = menuMuzeMetni;

        yoneticiSO.FindProperty("teknikDirektorPanel").objectReferenceValue = teknikDirektorPanel;
        yoneticiSO.FindProperty("hocaSecimBaslikMetni").objectReferenceValue = hocaSecimBaslik;
        yoneticiSO.FindProperty("hocaHucumcuButonu").objectReferenceValue = hocaHucumcuBtn;
        yoneticiSO.FindProperty("hocaAltyapiciButonu").objectReferenceValue = hocaAltyapiciBtn;
        yoneticiSO.FindProperty("hocaEfsaneButonu").objectReferenceValue = hocaEfsaneBtn;

        yoneticiSO.FindProperty("sponsorPanel").objectReferenceValue = sponsorPanel;
        yoneticiSO.FindProperty("sponsorBaslikMetni").objectReferenceValue = sponsorBaslik;
        yoneticiSO.FindProperty("sponsorGarantiButonu").objectReferenceValue = sponsorGarantiBtn;
        yoneticiSO.FindProperty("sponsorSampiyonlukButonu").objectReferenceValue = sponsorSampiyonlukBtn;

        yoneticiSO.FindProperty("biletPanel").objectReferenceValue = biletPanel;
        yoneticiSO.FindProperty("biletMacBaslikMetni").objectReferenceValue = biletMacBaslik;
        yoneticiSO.FindProperty("biletUcuzButonu").objectReferenceValue = biletUcuzBtn;
        yoneticiSO.FindProperty("biletNormalButonu").objectReferenceValue = biletNormalBtn;
        yoneticiSO.FindProperty("biletPahaliButonu").objectReferenceValue = biletPahaliBtn;

        yoneticiSO.FindProperty("tesislerPanel").objectReferenceValue = tesislerPanel;
        yoneticiSO.FindProperty("tesislerKasaBilgiMetni").objectReferenceValue = tesislerKasaBilgi;
        yoneticiSO.FindProperty("altyapiSeviyeMetni").objectReferenceValue = altyapiSeviyeMetni;
        yoneticiSO.FindProperty("altyapiYukseltButonu").objectReferenceValue = altyapiYukseltBtn;
        yoneticiSO.FindProperty("altyapiYukseltButonMetni").objectReferenceValue = altyapiYukseltButonMetni;
        yoneticiSO.FindProperty("stadyumSeviyeMetni").objectReferenceValue = stadyumSeviyeMetni;
        yoneticiSO.FindProperty("stadyumYukseltButonu").objectReferenceValue = stadyumYukseltBtn;
        yoneticiSO.FindProperty("stadyumYukseltButonMetni").objectReferenceValue = stadyumYukseltButonMetni;
        yoneticiSO.FindProperty("tesislerKapatButonu").objectReferenceValue = tesislerKapatBtn;

        yoneticiSO.FindProperty("muzePanel").objectReferenceValue = muzePanel;
        yoneticiSO.FindProperty("muzeKupaOzetMetni").objectReferenceValue = muzeKupaOzet;
        yoneticiSO.FindProperty("muzeUnvanMetni").objectReferenceValue = muzeUnvan;
        yoneticiSO.FindProperty("muzeKapatButonu").objectReferenceValue = muzeKapatBtn;
        DiziyeObjeleriYaz(yoneticiSO.FindProperty("basarimKartArkaPlanlari"), basarimArkaPlanlar);
        DiziyeObjeleriYaz(yoneticiSO.FindProperty("basarimDurumMetinleri"), basarimDurumlar);

        yoneticiSO.FindProperty("basarimBildirimPanel").objectReferenceValue = basarimBildirimPanel;
        yoneticiSO.FindProperty("basarimBildirimGrubu").objectReferenceValue = bbGrubu;
        yoneticiSO.FindProperty("basarimBildirimMetni").objectReferenceValue = bbMetin;

        yoneticiSO.FindProperty("haftaMetni").objectReferenceValue = haftaMetni;
        yoneticiSO.FindProperty("taraftarBar").objectReferenceValue = taraftarRef.dolguBar;
        yoneticiSO.FindProperty("kasaBar").objectReferenceValue = kasaRef.dolguBar;
        yoneticiSO.FindProperty("moralBar").objectReferenceValue = moralRef.dolguBar;
        yoneticiSO.FindProperty("yonetimBar").objectReferenceValue = yonetimRef.dolguBar;

        yoneticiSO.FindProperty("taraftarDegerMetni").objectReferenceValue = taraftarRef.degerMetni;
        yoneticiSO.FindProperty("kasaDegerMetni").objectReferenceValue = kasaRef.degerMetni;
        yoneticiSO.FindProperty("moralDegerMetni").objectReferenceValue = moralRef.degerMetni;
        yoneticiSO.FindProperty("yonetimDegerMetni").objectReferenceValue = yonetimRef.degerMetni;

        yoneticiSO.FindProperty("taraftarOnizlemeNoktasi").objectReferenceValue = taraftarRef.onizlemeNoktasi;
        yoneticiSO.FindProperty("kasaOnizlemeNoktasi").objectReferenceValue = kasaRef.onizlemeNoktasi;
        yoneticiSO.FindProperty("moralOnizlemeNoktasi").objectReferenceValue = moralRef.onizlemeNoktasi;
        yoneticiSO.FindProperty("yonetimOnizlemeNoktasi").objectReferenceValue = yonetimRef.onizlemeNoktasi;

        yoneticiSO.FindProperty("haftalikHubPanel").objectReferenceValue = haftalikHubPanel;
        yoneticiSO.FindProperty("hubAnaMenuButonu").objectReferenceValue = hubAnaMenuBtn;
        yoneticiSO.FindProperty("hubSesButonu").objectReferenceValue = hubSesBtn;
        yoneticiSO.FindProperty("hubSesButonMetni").objectReferenceValue = hubSesButonMetni;
        yoneticiSO.FindProperty("hubMuzeButonu").objectReferenceValue = hubMuzeBtn;
        yoneticiSO.FindProperty("hubMuzeMetni").objectReferenceValue = hubMuzeMetni;
        yoneticiSO.FindProperty("hubSezonHedefiMetni").objectReferenceValue = hubSezonHedefiMetni;
        yoneticiSO.FindProperty("hubHocaBilgiMetni").objectReferenceValue = hubHocaBilgiMetni;
        yoneticiSO.FindProperty("hubHocayiKovButonu").objectReferenceValue = hubHocayiKovBtn;
        yoneticiSO.FindProperty("hubTesislerButonu").objectReferenceValue = hubTesislerBtn;
        yoneticiSO.FindProperty("hubTurnuvaMetni").objectReferenceValue = hubTurnuvaMetni;
        yoneticiSO.FindProperty("hubTurnuvaRozeti").objectReferenceValue = hubTurnuvaRozeti;
        yoneticiSO.FindProperty("hubRakipMetni").objectReferenceValue = hubRakipMetni;
        yoneticiSO.FindProperty("hubSahaVeGucMetni").objectReferenceValue = hubSahaVeGucMetni;
        yoneticiSO.FindProperty("hubLigSirasiMetni").objectReferenceValue = hubLigSirasiMetni;
        yoneticiSO.FindProperty("hubPuanMetni").objectReferenceValue = hubPuanMetni;
        yoneticiSO.FindProperty("hubKadroGucuMetni").objectReferenceValue = hubKadroGucuMetni;
        yoneticiSO.FindProperty("hubAvrupaDurumMetni").objectReferenceValue = hubAvrupaDurumMetni;
        yoneticiSO.FindProperty("haftayiIlerletButonu").objectReferenceValue = haftayiIlerletBtn;
        yoneticiSO.FindProperty("haftayiIlerletButonMetni").objectReferenceValue = haftayiIlerletButonMetni;

        yoneticiSO.FindProperty("kartPanel").objectReferenceValue = kartPanel;
        yoneticiSO.FindProperty("kartTuruMetni").objectReferenceValue = kartTuruMetni;
        yoneticiSO.FindProperty("kartTuruRozeti").objectReferenceValue = kartTuruRozeti;
        yoneticiSO.FindProperty("kartEkBilgiMetni").objectReferenceValue = kartEkBilgiMetni;
        yoneticiSO.FindProperty("karakterAdiMetni").objectReferenceValue = karakterAdiMetni;
        yoneticiSO.FindProperty("soruMetni").objectReferenceValue = soruMetni;
        yoneticiSO.FindProperty("karakterPortreCercevesi").objectReferenceValue = karakterPortreCercevesi;
        yoneticiSO.FindProperty("karakterGorselImage").objectReferenceValue = karakterGorselImg;
        yoneticiSO.FindProperty("varsayilanArmaObjesi").objectReferenceValue = varsayilanArma;

        yoneticiSO.FindProperty("macSonucuPanel").objectReferenceValue = macSonucuPanel;
        yoneticiSO.FindProperty("macSonucuKartiRect").objectReferenceValue = msKartRect;
        yoneticiSO.FindProperty("macEfektParlamaImg").objectReferenceValue = msParlamaImg;
        yoneticiSO.FindProperty("macSonucuTurnuvaMetni").objectReferenceValue = msTurnuva;
        yoneticiSO.FindProperty("macDakikaRozetImg").objectReferenceValue = dakikaRozetImg;
        yoneticiSO.FindProperty("macDakikaMetni").objectReferenceValue = msDakika;
        yoneticiSO.FindProperty("macSonucuBaslikMetni").objectReferenceValue = msBaslik;
        yoneticiSO.FindProperty("macSonucuSkorMetni").objectReferenceValue = msSkor;
        yoneticiSO.FindProperty("macAnlatimMetni").objectReferenceValue = msAnlatim;
        yoneticiSO.FindProperty("golKutlamaBanner").objectReferenceValue = golKutlamaBanner;
        yoneticiSO.FindProperty("golKutlamaGrubu").objectReferenceValue = golCanvasGroup;
        yoneticiSO.FindProperty("golKutlamaMetni").objectReferenceValue = golKutlamaMetni;
        yoneticiSO.FindProperty("altmisBirMesaleGrubu").objectReferenceValue = altmisBirMesaleGrubu;
        yoneticiSO.FindProperty("altmisBirMesaleCanvasGrubu").objectReferenceValue = abCanvasGroup;
        yoneticiSO.FindProperty("macHoronKutlamaObj").objectReferenceValue = macHoronKutlamaObj;
        yoneticiSO.FindProperty("macHoronBaslikMetni").objectReferenceValue = macHoronBaslikMetni;
        DiziyeObjeleriYaz(yoneticiSO.FindProperty("macHoronZiplamaObjeleri"), macHoronZiplamaObjeleri);
        yoneticiSO.FindProperty("macSonucuPuanMetni").objectReferenceValue = msPuan;
        yoneticiSO.FindProperty("macSonucuEtkiMetni").objectReferenceValue = msEtki;
        yoneticiSO.FindProperty("macSonucuHizliGecButonu").objectReferenceValue = msHizliGecBtn;
        yoneticiSO.FindProperty("macSonucuHoronButonu").objectReferenceValue = msHoronBtn;
        yoneticiSO.FindProperty("macSonucuDevamButonu").objectReferenceValue = msDevamBtn;

        yoneticiSO.FindProperty("kritikUyariPanel").objectReferenceValue = kritikUyariPanel;
        yoneticiSO.FindProperty("kritikUyariBaslikMetni").objectReferenceValue = kuBaslik;
        yoneticiSO.FindProperty("kritikUyariMetni").objectReferenceValue = kuMetin;
        yoneticiSO.FindProperty("kritikUyariDevamButonu").objectReferenceValue = kuDevamBtn;

        yoneticiSO.FindProperty("puanDurumuAcButonu").objectReferenceValue = puanDurumuAcBtn;
        yoneticiSO.FindProperty("puanDurumuPanel").objectReferenceValue = puanTabloRef.panel;
        yoneticiSO.FindProperty("puanDurumuKapatButonu").objectReferenceValue = puanTabloRef.kapatButonu;
        yoneticiSO.FindProperty("puanDurumuAvrupaOzetMetni").objectReferenceValue = puanTabloRef.avrupaOzetMetni;
        DiziyeObjeleriYaz(yoneticiSO.FindProperty("puanSatirArkaPlanlari"), puanTabloRef.satirArkaPlanlari);
        DiziyeObjeleriYaz(yoneticiSO.FindProperty("puanSatirSiraMetinleri"), puanTabloRef.siraMetinleri);
        DiziyeObjeleriYaz(yoneticiSO.FindProperty("puanSatirTakimMetinleri"), puanTabloRef.takimMetinleri);
        DiziyeObjeleriYaz(yoneticiSO.FindProperty("puanSatirOMetinleri"), puanTabloRef.oMetinleri);
        DiziyeObjeleriYaz(yoneticiSO.FindProperty("puanSatirAvMetinleri"), puanTabloRef.avMetinleri);
        DiziyeObjeleriYaz(yoneticiSO.FindProperty("puanSatirPMetinleri"), puanTabloRef.pMetinleri);

        yoneticiSO.FindProperty("gameOverPanel").objectReferenceValue = gameOverPanel;
        yoneticiSO.FindProperty("gameOverBaslikMetni").objectReferenceValue = goBaslik;
        yoneticiSO.FindProperty("gameOverUnvanMetni").objectReferenceValue = goUnvan;
        yoneticiSO.FindProperty("gameOverSebepMetni").objectReferenceValue = goSebep;
        yoneticiSO.FindProperty("gameOverSureMetni").objectReferenceValue = goSure;
        yoneticiSO.FindProperty("yenidenBaslaButonu").objectReferenceValue = yenidenBaslaBtn;
        yoneticiSO.FindProperty("gameOverAnaMenuButonu").objectReferenceValue = goAnaMenuBtn;

        yoneticiSO.FindProperty("sezonSonuPanel").objectReferenceValue = sezonSonuPanel;
        yoneticiSO.FindProperty("sezonSonuBaslikMetni").objectReferenceValue = ssBaslik;
        yoneticiSO.FindProperty("sezonSonuHoronObj").objectReferenceValue = sezonSonuHoronObj;
        DiziyeObjeleriYaz(yoneticiSO.FindProperty("sezonSonuHoronZiplamaObjeleri"), sezonSonuHoronZiplamaObjeleri);
        yoneticiSO.FindProperty("sezonSonuHoronButonu").objectReferenceValue = ssHoronBtn;
        yoneticiSO.FindProperty("sezonSonuUnvanMetni").objectReferenceValue = ssUnvan;
        yoneticiSO.FindProperty("sezonSonuLigOzetMetni").objectReferenceValue = ssLig;
        yoneticiSO.FindProperty("sezonSonuAvrupaOzetMetni").objectReferenceValue = ssAvrupa;
        yoneticiSO.FindProperty("sezonSonuHedefDurumMetni").objectReferenceValue = ssHedefDurum;
        yoneticiSO.FindProperty("sezonSonuStatOzetMetni").objectReferenceValue = ssStat;
        yoneticiSO.FindProperty("sezonSonuYeniSezonButonu").objectReferenceValue = ssYeniSezonBtn;
        yoneticiSO.FindProperty("sezonSonuYeniSezonButonMetni").objectReferenceValue = ssYeniSezonButonMetni;
        yoneticiSO.FindProperty("sezonSonuAnaMenuButonu").objectReferenceValue = ssAnaMenuBtn;

        yoneticiSO.ApplyModifiedPropertiesWithoutUndo();
        EditorUtility.SetDirty(yonetici);
        EditorUtility.SetDirty(ligYoneticisi);
        EditorUtility.SetDirty(sesYoneticisi);

        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        AssetDatabase.SaveAssets();
        Selection.activeGameObject = yonetici.gameObject;

        Debug.Log("[Başkan Sensin] Kariyer sahnesi, 7 karakter portresi, SesYoneticisi ve 34 kart (10 Normal, 5 Derbi, 5 Avrupa, 6 Transfer, 3 Zincir, 5 Basın Toplantısı) başarıyla kuruldu!");
    }

    private static List<KartVerisi> KartlariOlustur()
    {
        KlasorGarantiEt(KartKlasoru);

        List<KartVerisi> olusturulanlar = new List<KartVerisi>
        {
            // === 10 NORMAL SÜPER LİG KARTI (Saha koşulu + dengeli -6..-12 / +6..+12 etkiler) ===
            KartKaydet(
                "01_Normal_AltyapiYatirimi",
                KartTuru.Normal,
                SahaKosulu.HerIkisi,
                "Altyapı Koordinatörü",
                "Özkan Sümer Futbol Akademisi'nden 3 genç yetenek A Takım için hazır. Yeni transfer yerine gençlere forma verelim mi?",
                "Tecrübeli isim alalım",
                "Gençlere şans ver!",
                -6, -10, 6, 8,
                10, 8, 8, -6
            ),
            KartKaydet(
                "02_Normal_61DakikaKoreografi",
                KartTuru.Normal,
                SahaKosulu.SadeceEvSahibi,
                "Tribün Lideri",
                "Başkanım, bu hafta 61. dakikada tüm Papara Park'ı kaplayacak dev bordo-mavi koreografi için kulüpten destek istiyoruz.",
                "Ceza riski var, olmaz",
                "61. dakika bizimdir!",
                -8, 6, -6, 8,
                12, -8, 10, -8
            ),
            KartKaydet(
                "03_Normal_YildizForvetTransferi",
                KartTuru.Normal,
                SahaKosulu.HerIkisi,
                "Sportif Direktör",
                "Avrupa'da kendini kanıtlamış tecrübeli bir golcü imza için hazır, ancak maaşı kulüp bütçesini biraz zorlayacak.",
                "Bütçeyi koruyalım",
                "Getir şu yıldızı!",
                -8, 10, -6, 8,
                12, -12, 10, -6
            ),
            KartKaydet(
                "04_Normal_StadyumSponsoru",
                KartTuru.Normal,
                SahaKosulu.SadeceEvSahibi,
                "Mali İşler Sorumlusu",
                "Global bir marka Papara Park reklam panoları için yüksek bedelli sponsorluk teklif etti, ancak bordo-mavi yerine kendi rengini öne çıkarmak istiyor.",
                "Bordo-Maviye dokunulmaz!",
                "Anlaşmayı imzala",
                10, -8, 6, -6,
                -10, 12, -6, 10
            ),
            KartKaydet(
                "05_Normal_TaraftarBaskisiHoca",
                KartTuru.Normal,
                SahaKosulu.HerIkisi,
                "Başkan Yardımcısı",
                "Son haftalarda oyun eleştiriliyor, sosyal medyada teknik direktöre tepki büyüyor. Hocaya açık destek verelim mi?",
                "Sert uyarı yapalım",
                "Hocamızın arkasındayız",
                8, -6, -10, 8,
                -8, 6, 10, -6
            ),
            KartKaydet(
                "06_Normal_KombineFiyatlari",
                KartTuru.Normal,
                SahaKosulu.SadeceEvSahibi,
                "Pazarlama Müdürü",
                "Papara Park iç saha bilet ve tribün fiyatlarında artış yaparsak kasaya ciddi nakit girecek, ancak taraftardan sert tepki gelebilir.",
                "Halkın takımıyız, sabit kalsın",
                "Geliri artırmalıyız",
                10, -10, 6, -6,
                -10, 12, -6, 10
            ),
            KartKaydet(
                "07_Normal_AcikAntrenmanHoron",
                KartTuru.Normal,
                SahaKosulu.SadeceEvSahibi,
                "Basın Sözcüsü",
                "İç saha maçı öncesi Mehmet Ali Yılmaz Tesisleri'nde taraftara açık antrenman yapıp kemençe ve horonla moral depolayalım mı?",
                "Kapalı kamp yapalım",
                "Tesisler taraftara açılsın!",
                -8, 6, -8, 8,
                10, -6, 10, -6
            ),
            KartKaydet(
                "08_Normal_YildizOyuncuyaTeklif",
                KartTuru.Normal,
                SahaKosulu.HerIkisi,
                "Menajer",
                "Altyapıdan yetişen parlayan yıldızımıza yüksek bir bonservis teklifi geldi! Satarsak kulübün borç yükü büyük ölçüde hafifler.",
                "Satmıyoruz, o bizim evladımız",
                "Teklifi kabul et",
                12, -10, 8, -8,
                -12, 12, -8, 10
            ),
            KartKaydet(
                "09_Normal_TesisVeSaglikEkibi",
                KartTuru.Normal,
                SahaKosulu.HerIkisi,
                "Kulüp Doktoru",
                "Sakatlıkları azaltmak için tesislerdeki rehabilitasyon ve analiz merkezini yenilemek istiyoruz. Bütçe ayırır mısınız?",
                "Mevcut imkanlarla devam",
                "Tesisleri yenileyelim",
                -6, 10, -8, 6,
                6, -10, 10, 8
            ),
            KartKaydet(
                "10_Normal_ScoutAgiYatirimi",
                KartTuru.Normal,
                SahaKosulu.HerIkisi,
                "Baş Gözlemci",
                "Balkanlar ve Güney Amerika'da genç yetenek avı için yeni bir scout ekibi kuralım mı? Kısa vadede maliyetli ama geleceğe yatırım.",
                "Şimdi masrafa girmeyelim",
                "Scout ağını kuralım!",
                -6, 8, -6, 6,
                8, -10, 6, 8
            ),

            // === 5 DERBİ KARTI (FB / GS / BJK) ===
            KartKaydet(
                "11_Derbi_OzelDerbiPrimi",
                KartTuru.Derbi,
                SahaKosulu.HerIkisi,
                "Takım Kaptanı",
                "Başkanım, bu hafta dev derbi var! Soyunma odası kenetlendi ama galibiyet için yönetimden özel çift derbi primi bekliyorlar.",
                "Bu forma için oynayın",
                "Çift prim benden!",
                6, 10, -10, 8,
                8, -10, 12, -6
            ),
            KartKaydet(
                "12_Derbi_HakemAtamasiTepkisi",
                KartTuru.Derbi,
                SahaKosulu.HerIkisi,
                "Kulüp Sözcüsü",
                "Derbiye atanan hakem camiada büyük tartışma yarattı! Maç öncesi TFF'ye çok sert bir resmi bildiri yayınlayalım mı?",
                "Sadece sahaya odaklanalım",
                "Sert bildiriyi yayınla!",
                -10, 6, -6, 10,
                12, -8, 8, -8
            ),
            KartKaydet(
                "13_Derbi_SakatYildizIgneRiski",
                KartTuru.Derbi,
                SahaKosulu.HerIkisi,
                "Teknik Direktör",
                "Takımın en formda yıldızı hafif sakat ama derbide iğneyle sahaya çıkmak istiyor. Risk alıp ilk 11'de başlatalım mı?",
                "Sağlığı önemli, dinlendir",
                "İğneyle sahaya sür!",
                -8, 6, -8, 8,
                10, -6, 10, -6
            ),
            KartKaydet(
                "14_Derbi_DeplasmanTribunKontenjani",
                KartTuru.Derbi,
                SahaKosulu.SadeceDeplasman,
                "Taraftar Temsilcisi",
                "Derbi deplasmanı öncesi bilet ve tribün kontenjanı krizi çıktı! Kulüp olarak taraftarımızın deplasman ulaşım ve bilet masraflarını üstlenelim mi?",
                "Bütçemiz buna uygun değil",
                "Taraftarımızı yalnız bırakmayız!",
                -10, 8, -6, 8,
                12, -10, 8, -6
            ),
            KartKaydet(
                "15_Derbi_SoyunmaOdasiKonusmasi",
                KartTuru.Derbi,
                SahaKosulu.SadeceEvSahibi,
                "Başkan Yardımcısı",
                "Papara Park'taki dev derbi öncesi kapalı gişe tribünler hazır. Soyunma odasında takıma nasıl bir konuşma yapalım?",
                "Kayıp halinde ceza var de",
                "Bordo-Mavi ruhuyla kenetle!",
                -6, 6, -10, 8,
                8, -6, 12, -6
            ),

            // === 5 AVRUPA KUPASI KARTI ===
            KartKaydet(
                "16_Avrupa_OzelCharterUcak",
                KartTuru.Avrupa,
                SahaKosulu.SadeceDeplasman,
                "Takım Menajeri",
                "Avrupa deplasmanı öncesi takımın yorulmaması için tarifeli uçuş yerine özel charter uçak ve 5 yıldızlı kamp oteli kiralayalım mı?",
                "Standart bütçeyle gidelim",
                "Özel uçak tutulsun!",
                -6, 10, -10, 8,
                6, -10, 12, -6
            ),
            KartKaydet(
                "17_Avrupa_UefaKadroBildirimi",
                KartTuru.Avrupa,
                SahaKosulu.HerIkisi,
                "Teknik Direktör",
                "UEFA kadro listesinde son bir boş yer kaldı. Altyapıdan genç yeteneğimizi mi yoksa tecrübeli yabancı oyuncuyu mu yazalım?",
                "Tecrübeli oyuncuyu yaz",
                "Trabzonlu genci listeye al!",
                -8, -6, 6, 8,
                10, 6, 8, -6
            ),
            KartKaydet(
                "18_Avrupa_TurPrimiPazarligi",
                KartTuru.Avrupa,
                SahaKosulu.HerIkisi,
                "Takım Kaptanı",
                "Avrupa gecesi öncesi tüm takım ekstra motive. Bu maçı kazanırsak Euro üzerinden özel Avrupa galibiyet primi verecek misiniz?",
                "UEFA ödülü zaten yeter",
                "Avrupa galibiyet primi söz!",
                -6, 10, -10, 8,
                8, -12, 12, -6
            ),
            KartKaydet(
                "19_Avrupa_LigOncesiRotasyon",
                KartTuru.Avrupa,
                SahaKosulu.HerIkisi,
                "Sportif Direktör",
                "Avrupa maçı temposu takımı çok yoruyor. Hafta sonu lig maçını düşünüp rotasyon mu yapalım, yoksa Avrupa'da tam kadro mu çıkalım?",
                "Rotasyon yap, ligi koru",
                "Avrupa'da tam kadro hücum!",
                -10, 6, 8, 8,
                10, 8, -8, -6
            ),
            KartKaydet(
                "20_Avrupa_UefaYayinGeliri",
                KartTuru.Avrupa,
                SahaKosulu.HerIkisi,
                "Mali İşler Sorumlusu",
                "Avrupa kupasından gelecek UEFA yayın ve katılım gelirini banka borçlarını kapatmaya mı yoksa taraftarı coşturacak yeni prim ve etkinliklere mi ayıralım?",
                "Kasaya ve borçlara aktar",
                "Takım ve tribüne yatır!",
                -8, 12, -6, 10,
                10, -10, 10, -6
            ),

            // === 6 TRANSFER DÖNEMİ KARTI (Yaz & Devre Arası) ===
            KartKaydet(
                "21_Transfer_YildizForvet",
                KartTuru.Transfer,
                SahaKosulu.HerIkisi,
                "Sportif Direktör",
                "TRANSFER TEKLİFİ: Avrupa'da çift haneli gol atan yıldız santrfor Trabzon'a gelmeye hazır! Bonservis kasayı zorlayacak ama Kadro Gücü +3 artacak.",
                "Pahalı, bütçeyi koru",
                "Yıldız golcüyü imzala! (+3 Güç)",
                -6, 6, 0, 6,
                10, -12, 8, -6,
                0, 3
            ),
            KartKaydet(
                "22_Transfer_GencOrtaSaha",
                KartTuru.Transfer,
                SahaKosulu.HerIkisi,
                "Baş Gözlemci",
                "TRANSFER TEKLİFİ: 20 yaşındaki dinamik merkez orta saha uygun bedelle alınabilir. Kadro Gücü +2 artar, uzun vadeli yatırım olur.",
                "Mevcut orta saha yeter",
                "Genç yeteneği al! (+2 Güç)",
                0, 6, 0, 6,
                6, -8, 6, 0,
                0, 2
            ),
            KartKaydet(
                "23_Transfer_LiderStoper",
                KartTuru.Transfer,
                SahaKosulu.HerIkisi,
                "Teknik Direktör",
                "TRANSFER TEKLİFİ: Savunmayı toparlayacak tecrübeli bir Avrupa stoperi boşa çıktı! İmza parası yüksek ama Kadro Gücü +3 yükselecek.",
                "Mevcut savunmayla devam",
                "Lider stoperi getir! (+3 Güç)",
                0, 8, -6, 0,
                8, -10, 6, 6,
                0, 3
            ),
            KartKaydet(
                "24_Transfer_YildizSatisi",
                KartTuru.Transfer,
                SahaKosulu.HerIkisi,
                "Menajer",
                "SATIŞ TEKLİFİ: İlk 11'in en etkili kanat oyuncusuna yurt dışından büyük bonservis teklifi geldi! Kasaya ciddi para girer ama Kadro Gücü -3 düşer.",
                "Satmıyoruz, takımda kalsın!",
                "Yıldızı sat, kasayı doldur (-3 Güç)",
                8, -6, 6, -6,
                -10, 12, -6, 8,
                0, -3
            ),
            KartKaydet(
                "25_Transfer_KiralikKanat",
                KartTuru.Transfer,
                SahaKosulu.HerIkisi,
                "Sportif Direktör",
                "TRANSFER TEKLİFİ: Premier Lig'den hızlı bir kanat oyuncusu uygun maliyetle kiralanabilir. Kadro Gücü +2 artar, taraftar heyecanlanır.",
                "Kiralık oyuncuya gerek yok",
                "Kiralık anlaşmayı yap (+2 Güç)",
                0, 6, 0, 6,
                6, -6, 6, 0,
                0, 2
            ),
            KartKaydet(
                "26_Transfer_TecrubeliSatis",
                KartTuru.Transfer,
                SahaKosulu.HerIkisi,
                "Mali İşler Sorumlusu",
                "SATIŞ TEKLİFİ: Tecrübeli orta saha oyuncumuza Körfez'den çok cazip bir teklif var. Satarsak Kasa rahatlar ama Kadro Gücü -2 geriler.",
                "Takım lideri gitmemeli",
                "Teklifi kabul et (-2 Güç)",
                8, -6, 8, -6,
                -8, 12, -6, 10,
                0, -2
            ),

            // === 3 ZİNCİRLEME HİKAYE ARKI SONUÇ KARTI ===
            KartKaydet(
                "27_Zincir_Altyapi12MTeklif",
                KartTuru.Zincir,
                SahaKosulu.HerIkisi,
                "Avrupa Scout & Menajer",
                "HİKAYE DEVAMI: 5 hafta önce A Takım'a çıkardığın altyapı yıldızımız parladı! Avrupa'dan tam 12 Milyon € resmi teklif geldi. Ne yapalım?",
                "Satmıyoruz, yeni efsanemiz! (+2 Güç)",
                "12M€ reddedilmez, sat! (-2 Güç)",
                10, -6, 8, -6,
                -10, 12, -6, 10,
                2, -2
            ),
            KartKaydet(
                "28_Zincir_YildizForvetKrizi",
                KartTuru.Zincir,
                SahaKosulu.HerIkisi,
                "Kulüp Doktoru & Menajer",
                "HİKAYE DEVAMI: 4 hafta önce büyük beklentiyle aldığımız yıldız golcü hafif sakatlık yaşadı; özel tedavi ve ekstra gol primi istiyor.",
                "Disiplin şart, talebi reddet (-1 Güç)",
                "Özel tedavi ve primi onayla (+1 Güç)",
                -6, 8, -8, 8,
                8, -10, 10, -6,
                -1, 1
            ),
            KartKaydet(
                "29_Zincir_TribunAtmosferBonusu",
                KartTuru.Zincir,
                SahaKosulu.HerIkisi,
                "Tribün Lideri",
                "HİKAYE DEVAMI: 6 hafta önceki 61. dakika desteğinle tribünler tek yumruk oldu! Yeni besteler ve dev bayraklarla takıma özel motivasyon gecesi yapalım mı?",
                "Sadece antrenmana odaklanalım",
                "Papara Park'ı inletelim! (+1 Güç)",
                -6, 6, 6, 8,
                12, -6, 12, -6,
                0, 1
            ),

            // === 5 MAÇ SONU BASIN TOPLANTISI KARTI ===
            KartKaydet(
                "30_Basin_HakemKararlari",
                KartTuru.BasinToplantisi,
                SahaKosulu.HerIkisi,
                "Muhabir",
                "BASIN TOPLANTISI: Sayın Başkan, maçtaki tartışmalı hakem kararları sosyal medyayı ayağa kaldırdı. Mikrofonlara sert bir açıklama yapacak mısınız?",
                "Sahada konuşuruz, sakin olalım",
                "Bu adaletsizliğe susmayız!",
                -8, 6, 0, 8,
                12, -6, 6, -8
            ),
            KartKaydet(
                "31_Basin_RakipHocaGondermesi",
                KartTuru.BasinToplantisi,
                SahaKosulu.HerIkisi,
                "Muhabir",
                "BASIN TOPLANTISI: Rakip teknik direktör az önce Trabzonspor'un oyununu küçümseyen sözler sarf etti. Canlı yayında cevabınız ne olacak?",
                "Muhatap almıyoruz, işimize bakarız",
                "Haddini bilsin, Trabzon'a saygı duy!",
                -6, 0, 0, 8,
                10, 0, 8, -6
            ),
            KartKaydet(
                "32_Basin_SampiyonlukIddiasi",
                KartTuru.BasinToplantisi,
                SahaKosulu.HerIkisi,
                "Muhabir",
                "BASIN TOPLANTISI: Bu kritik mücadele sonrası tüm Türkiye soruyor: Trabzonspor bu sezon şampiyonluğun en büyük favorisi mi?",
                "Maç maç önümüze bakıyoruz",
                "Kupa Trabzon'a gelecek!",
                -6, 0, 6, 8,
                12, 0, 8, -6
            ),
            KartKaydet(
                "33_Basin_TransferSozuSorusu",
                KartTuru.BasinToplantisi,
                SahaKosulu.HerIkisi,
                "Muhabir",
                "BASIN TOPLANTISI: Taraftarlar canlı yayında yeni yıldız transferi bekliyor. Kameralar önünde taraftara büyük bir transfer sözü verecek misiniz?",
                "Bütçemize göre akıllı hareket ederiz",
                "Taraftar hazır olsun, bomba geliyor!",
                -8, 8, 0, 8,
                12, -8, 6, -6
            ),
            KartKaydet(
                "34_Basin_YildizOyuncuElestirisi",
                KartTuru.BasinToplantisi,
                SahaKosulu.HerIkisi,
                "Muhabir",
                "BASIN TOPLANTISI: Bazı spor yorumcuları takımın kilit oyuncusunu bu kritik maçta yetersiz buldu. Futbolcunuza canlı yayında sahip çıkacak mısınız?",
                "Herkes daha çok çalışmalı",
                "Oyuncumuza kimse laf edemez!",
                -6, 0, -8, 8,
                8, 0, 10, -6
            )
        };

        // 7 Rol İçin Prosedürel Karakter Portrelerini Üret ve Kartlara Bağla
        Dictionary<string, Sprite> portreler = KarakterPortreleriniHazirla();
        for (int i = 0; i < olusturulanlar.Count; i++)
        {
            KartVerisi k = olusturulanlar[i];
            if (k != null && k.karakterGorseli == null)
            {
                Sprite uygunPortre = KarakterIcinPortreSec(k.karakterAdi, k.kartTuru, portreler);
                if (uygunPortre != null)
                {
                    k.karakterGorseli = uygunPortre;
                    EditorUtility.SetDirty(k);
                }
            }
        }

        // 3 Zincirleme Hikaye Arkını Bağla
        KartVerisi kartAltyapi = olusturulanlar.Find(k => k.name == "01_Normal_AltyapiYatirimi");
        KartVerisi kartAltyapiSonuc = olusturulanlar.Find(k => k.name == "27_Zincir_Altyapi12MTeklif");
        if (kartAltyapi != null && kartAltyapiSonuc != null)
        {
            kartAltyapi.sagSonrakiKart = kartAltyapiSonuc;
            kartAltyapi.sagGecikmeHafta = 5;
            EditorUtility.SetDirty(kartAltyapi);
        }

        KartVerisi kartTransferForvet = olusturulanlar.Find(k => k.name == "21_Transfer_YildizForvet");
        KartVerisi kartNormalForvet = olusturulanlar.Find(k => k.name == "03_Normal_YildizForvetTransferi");
        KartVerisi kartForvetSonuc = olusturulanlar.Find(k => k.name == "28_Zincir_YildizForvetKrizi");
        if (kartForvetSonuc != null)
        {
            if (kartTransferForvet != null)
            {
                kartTransferForvet.sagSonrakiKart = kartForvetSonuc;
                kartTransferForvet.sagGecikmeHafta = 4;
                EditorUtility.SetDirty(kartTransferForvet);
            }
            if (kartNormalForvet != null)
            {
                kartNormalForvet.sagSonrakiKart = kartForvetSonuc;
                kartNormalForvet.sagGecikmeHafta = 4;
                EditorUtility.SetDirty(kartNormalForvet);
            }
        }

        KartVerisi kartKoreografi = olusturulanlar.Find(k => k.name == "02_Normal_61DakikaKoreografi");
        KartVerisi kartTribunSonuc = olusturulanlar.Find(k => k.name == "29_Zincir_TribunAtmosferBonusu");
        if (kartKoreografi != null && kartTribunSonuc != null)
        {
            kartKoreografi.sagSonrakiKart = kartTribunSonuc;
            kartKoreografi.sagGecikmeHafta = 6;
            EditorUtility.SetDirty(kartKoreografi);
        }

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        return olusturulanlar;
    }

    private static Dictionary<string, Sprite> KarakterPortreleriniHazirla()
    {
        KlasorGarantiEt(PortreKlasoru);

        return new Dictionary<string, Sprite>
        {
            { "altyapi", PortreSpriteHazirla("Portre_Altyapi", new Color(0.08f, 0.28f, 0.22f, 1f), new Color(0.24f, 0.78f, 0.56f, 1f), 0) },
            { "tribun", PortreSpriteHazirla("Portre_Tribun", new Color(0.36f, 0.05f, 0.15f, 1f), new Color(0.20f, 0.72f, 0.94f, 1f), 1) },
            { "menajer", PortreSpriteHazirla("Portre_Menajer", new Color(0.16f, 0.14f, 0.24f, 1f), new Color(0.94f, 0.74f, 0.24f, 1f), 2) },
            { "muhabir", PortreSpriteHazirla("Portre_Muhabir", new Color(0.08f, 0.24f, 0.34f, 1f), new Color(0.32f, 0.84f, 0.96f, 1f), 3) },
            { "doktor", PortreSpriteHazirla("Portre_Doktor", new Color(0.20f, 0.10f, 0.16f, 1f), new Color(0.95f, 0.28f, 0.32f, 1f), 4) },
            { "yonetim", PortreSpriteHazirla("Portre_Yonetim", new Color(0.26f, 0.06f, 0.16f, 1f), new Color(0.84f, 0.88f, 0.96f, 1f), 5) },
            { "uefa", PortreSpriteHazirla("Portre_Uefa", new Color(0.07f, 0.14f, 0.36f, 1f), new Color(0.98f, 0.80f, 0.26f, 1f), 6) }
        };
    }

    private static Sprite KarakterIcinPortreSec(string karakterAdi, KartTuru tur, Dictionary<string, Sprite> portreler)
    {
        string ad = (karakterAdi ?? string.Empty).ToLowerInvariant();

        if (tur == KartTuru.BasinToplantisi || ad.Contains("muhabir") || ad.Contains("basın") || ad.Contains("sözcü"))
        {
            return portreler["muhabir"];
        }

        if (ad.Contains("doktor"))
        {
            return portreler["doktor"];
        }

        if (ad.Contains("tribün") || ad.Contains("taraftar"))
        {
            return portreler["tribun"];
        }

        if (ad.Contains("altyapı") || ad.Contains("teknik") || ad.Contains("kaptan") || ad.Contains("gözlemci"))
        {
            return portreler["altyapi"];
        }

        if (tur == KartTuru.Avrupa || ad.Contains("uefa") || ad.Contains("avrupa"))
        {
            return portreler["uefa"];
        }

        if (ad.Contains("menajer") || ad.Contains("sportif"))
        {
            return portreler["menajer"];
        }

        return portreler["yonetim"];
    }

    private static Sprite PortreSpriteHazirla(string dosyaAdi, Color arkaRenk, Color vurguRenk, int stilKodu)
    {
        string yol = PortreKlasoru + "/" + dosyaAdi + ".png";
        Sprite mevcut = AssetDatabase.LoadAssetAtPath<Sprite>(yol);
        if (mevcut != null)
        {
            return mevcut;
        }

        const int boyut = 256;
        float merkez = (boyut - 1) * 0.5f;
        float disYaricap = merkez - 2f;
        Texture2D tex = new Texture2D(boyut, boyut, TextureFormat.RGBA32, false);

        Color siluetRenk = new Color(0.95f, 0.93f, 0.96f, 1f);
        Color golgeRenk = Color.Lerp(arkaRenk, Color.black, 0.35f);

        for (int y = 0; y < boyut; y++)
        {
            for (int x = 0; x < boyut; x++)
            {
                float dx = x - merkez;
                float dy = y - merkez;
                float mesafe = Mathf.Sqrt(dx * dx + dy * dy);

                if (mesafe > disYaricap + 1f)
                {
                    tex.SetPixel(x, y, Color.clear);
                    continue;
                }

                float kenarAlfa = Mathf.Clamp01(disYaricap - mesafe + 0.5f);
                float radyal = Mathf.Clamp01(mesafe / disYaricap);
                Color piksel = Color.Lerp(Color.Lerp(arkaRenk, vurguRenk, 0.16f), golgeRenk, radyal * 0.85f);

                // İnce iç vurgu halkası
                if (mesafe >= disYaricap - 10f && mesafe <= disYaricap - 3f)
                {
                    piksel = Color.Lerp(piksel, vurguRenk, 0.85f);
                }

                // Stilize baş ve omuz silueti
                float kafaMesafe = Vector2.Distance(new Vector2(x, y), new Vector2(merkez, merkez + 30f));
                bool kafaIci = kafaMesafe <= 42f;

                float omuzX = (x - merkez) / 76f;
                float omuzY = (y - (merkez - 68f)) / 56f;
                bool omuzIci = (omuzX * omuzX + omuzY * omuzY) <= 1f && y < merkez - 12f;

                if (kafaIci || omuzIci)
                {
                    piksel = siluetRenk;

                    // Role özel görsel detay
                    if (omuzIci)
                    {
                        if (stilKodu == 1) // Tribün: Bordo-Mavi atkı çizgileri
                        {
                            float serit = Mathf.Sin((x + y) * 0.18f);
                            piksel = serit > 0f ? RenkBordo : RenkMavi;
                        }
                        else if (stilKodu == 2 && Mathf.Abs(x - merkez) < 11f && y < merkez - 18f) // Menajer: Altın kravat
                        {
                            piksel = vurguRenk;
                        }
                        else if (stilKodu == 4) // Doktor: Kırmızı haç amblemi
                        {
                            bool yatay = Mathf.Abs(x - merkez) < 22f && Mathf.Abs(y - (merkez - 52f)) < 7f;
                            bool dikey = Mathf.Abs(x - merkez) < 7f && Mathf.Abs(y - (merkez - 52f)) < 22f;
                            if (yatay || dikey) piksel = vurguRenk;
                        }
                        else if (stilKodu == 5 && Mathf.Abs(x - merkez) < 16f && y < merkez - 20f) // Yönetim: Bordo yaka/kravat
                        {
                            piksel = RenkBordo;
                        }
                        else if (stilKodu == 0 && y < merkez - 44f && y > merkez - 58f) // Altyapı: Eşofman şeridi
                        {
                            piksel = vurguRenk;
                        }
                    }
                }

                // Muhabir mikrofonu (sağ alt)
                if (stilKodu == 3)
                {
                    float mikBas = Vector2.Distance(new Vector2(x, y), new Vector2(merkez + 52f, merkez - 12f));
                    bool mikSap = Mathf.Abs((x - (merkez + 52f)) + (y - (merkez - 42f)) * 0.35f) < 6f && y < merkez - 18f && y > merkez - 78f;
                    if (mikBas <= 15f) piksel = vurguRenk;
                    else if (mikSap) piksel = new Color(0.22f, 0.26f, 0.32f, 1f);
                }

                // UEFA yıldız halkası (üst yay)
                if (stilKodu == 6 && y > merkez + 64f && mesafe < disYaricap - 16f)
                {
                    float aci = Mathf.Atan2(dy, dx);
                    float yildizAralik = Mathf.Abs(Mathf.Sin(aci * 6f));
                    if (yildizAralik > 0.92f && mesafe > 74f && mesafe < 92f)
                    {
                        piksel = vurguRenk;
                    }
                }

                piksel.a = kenarAlfa;
                tex.SetPixel(x, y, piksel);
            }
        }

        tex.Apply();
        PngSpriteKaydet(tex, yol, Vector4.zero);
        Object.DestroyImmediate(tex);
        return AssetDatabase.LoadAssetAtPath<Sprite>(yol);
    }

    private static KartVerisi KartKaydet(
        string dosyaAdi,
        KartTuru kartTuru,
        SahaKosulu sahaKosulu,
        string karakterAdi,
        string soruMetni,
        string solCevap,
        string sagCevap,
        int solTaraftar,
        int solKasa,
        int solMoral,
        int solYonetim,
        int sagTaraftar,
        int sagKasa,
        int sagMoral,
        int sagYonetim,
        int solKadroGucu = 0,
        int sagKadroGucu = 0)
    {
        string yol = KartKlasoru + "/" + dosyaAdi + ".asset";
        KartVerisi kart = AssetDatabase.LoadAssetAtPath<KartVerisi>(yol);

        if (kart == null)
        {
            kart = ScriptableObject.CreateInstance<KartVerisi>();
            AssetDatabase.CreateAsset(kart, yol);
        }

        kart.kartTuru = kartTuru;
        kart.sahaKosulu = sahaKosulu;
        kart.karakterAdi = karakterAdi;
        kart.soruMetni = soruMetni;
        kart.solCevap = solCevap;
        kart.sagCevap = sagCevap;
        kart.solTaraftar = solTaraftar;
        kart.solKasa = solKasa;
        kart.solMoral = solMoral;
        kart.solYonetim = solYonetim;
        kart.solKadroGucu = solKadroGucu;
        kart.sagTaraftar = sagTaraftar;
        kart.sagKasa = sagKasa;
        kart.sagMoral = sagMoral;
        kart.sagYonetim = sagYonetim;
        kart.sagKadroGucu = sagKadroGucu;
        kart.sagSonrakiKart = null;
        kart.sagGecikmeHafta = 0;
        kart.solSonrakiKart = null;
        kart.solGecikmeHafta = 0;

        EditorUtility.SetDirty(kart);
        return kart;
    }

    private static PuanTabloReferanslari PuanDurumuPaneliOlustur(Transform ebeveyn, Sprite yuvarlakSprite, TMP_FontAsset font)
    {
        GameObject panel = YeniUiObjesi("PuanDurumuPanel", ebeveyn);
        TamEkranaYay(panel.GetComponent<RectTransform>());
        panel.AddComponent<Image>().color = RenkPanelKarartma;

        GameObject kart = YeniUiObjesi("PuanDurumuKarti", panel.transform);
        RectTransform kartRect = kart.GetComponent<RectTransform>();
        kartRect.anchorMin = new Vector2(0.5f, 0.5f);
        kartRect.anchorMax = new Vector2(0.5f, 0.5f);
        kartRect.pivot = new Vector2(0.5f, 0.5f);
        kartRect.anchoredPosition = Vector2.zero;
        kartRect.sizeDelta = new Vector2(980f, 1580f);
        Image kartImg = kart.AddComponent<Image>();
        kartImg.sprite = yuvarlakSprite;
        kartImg.type = Image.Type.Sliced;
        kartImg.color = RenkModalZemin;

        // Üst başlık ve kapat butonu
        GameObject ustBar = YeniUiObjesi("TabloUstBar", kart.transform);
        RectTransform ustBarRect = ustBar.GetComponent<RectTransform>();
        ustBarRect.anchorMin = new Vector2(0f, 1f);
        ustBarRect.anchorMax = new Vector2(1f, 1f);
        ustBarRect.pivot = new Vector2(0.5f, 1f);
        ustBarRect.anchoredPosition = new Vector2(0f, -24f);
        ustBarRect.sizeDelta = new Vector2(-56f, 84f);

        TMP_Text baslik = MetinOlustur("TabloBaslik", ustBar.transform, "SÜPER LİG PUAN DURUMU", 36f, FontStyles.Bold, RenkMaviAcik, TextAlignmentOptions.MidlineLeft, font);
        RectTransform baslikRect = baslik.rectTransform;
        baslikRect.anchorMin = new Vector2(0f, 0f);
        baslikRect.anchorMax = new Vector2(0.72f, 1f);
        baslikRect.offsetMin = Vector2.zero;
        baslikRect.offsetMax = Vector2.zero;

        Button kapatBtn = ButonOlustur("PuanDurumuKapatButonu", ustBar.transform, "KAPAT", 28f, RenkBordo, RenkMetinAna, yuvarlakSprite, font, out _);
        RectTransform kapatRect = kapatBtn.GetComponent<RectTransform>();
        kapatRect.anchorMin = new Vector2(1f, 0.5f);
        kapatRect.anchorMax = new Vector2(1f, 0.5f);
        kapatRect.pivot = new Vector2(1f, 0.5f);
        kapatRect.anchoredPosition = Vector2.zero;
        kapatRect.sizeDelta = new Vector2(196f, 70f);

        // Sütun Başlık Satırı
        GameObject sutunBaslik = YeniUiObjesi("SutunBasliklari", kart.transform);
        RectTransform sbRect = sutunBaslik.GetComponent<RectTransform>();
        sbRect.anchorMin = new Vector2(0f, 1f);
        sbRect.anchorMax = new Vector2(1f, 1f);
        sbRect.pivot = new Vector2(0.5f, 1f);
        sbRect.anchoredPosition = new Vector2(0f, -124f);
        sbRect.sizeDelta = new Vector2(-56f, 52f);
        sutunBaslik.AddComponent<Image>().color = RenkBordoKoyu;

        TabloHucresiOlustur(sutunBaslik.transform, "B_Sira", "#", 0.00f, 0.11f, 24f, FontStyles.Bold, RenkMaviAcik, TextAlignmentOptions.Center, font);
        TabloHucresiOlustur(sutunBaslik.transform, "B_Takim", "TAKIM", 0.11f, 0.62f, 24f, FontStyles.Bold, RenkMaviAcik, TextAlignmentOptions.MidlineLeft, font);
        TabloHucresiOlustur(sutunBaslik.transform, "B_O", "O", 0.62f, 0.74f, 24f, FontStyles.Bold, RenkMaviAcik, TextAlignmentOptions.Center, font);
        TabloHucresiOlustur(sutunBaslik.transform, "B_Av", "Av", 0.74f, 0.87f, 24f, FontStyles.Bold, RenkMaviAcik, TextAlignmentOptions.Center, font);
        TabloHucresiOlustur(sutunBaslik.transform, "B_P", "P", 0.87f, 1.00f, 24f, FontStyles.Bold, RenkMaviAcik, TextAlignmentOptions.Center, font);

        // 18 Takım Satırı
        GameObject satirKonteyner = YeniUiObjesi("Satirlar", kart.transform);
        RectTransform skRect = satirKonteyner.GetComponent<RectTransform>();
        skRect.anchorMin = new Vector2(0f, 1f);
        skRect.anchorMax = new Vector2(1f, 1f);
        skRect.pivot = new Vector2(0.5f, 1f);
        skRect.anchoredPosition = new Vector2(0f, -184f);
        skRect.sizeDelta = new Vector2(-56f, 1240f);

        VerticalLayoutGroup vLayout = satirKonteyner.AddComponent<VerticalLayoutGroup>();
        vLayout.spacing = 4f;
        vLayout.childControlWidth = true;
        vLayout.childControlHeight = true;
        vLayout.childForceExpandWidth = true;
        vLayout.childForceExpandHeight = true;

        Image[] arkaPlanlar = new Image[TakimSayisi];
        TMP_Text[] siralar = new TMP_Text[TakimSayisi];
        TMP_Text[] takimlar = new TMP_Text[TakimSayisi];
        TMP_Text[] olar = new TMP_Text[TakimSayisi];
        TMP_Text[] avlar = new TMP_Text[TakimSayisi];
        TMP_Text[] pler = new TMP_Text[TakimSayisi];

        for (int i = 0; i < TakimSayisi; i++)
        {
            GameObject satir = YeniUiObjesi("Satir_" + (i + 1), satirKonteyner.transform);
            Image satirBg = satir.AddComponent<Image>();
            satirBg.color = (i % 2 == 0) ? new Color(0.14f, 0.06f, 0.14f, 0.85f) : new Color(0.11f, 0.04f, 0.11f, 0.85f);
            arkaPlanlar[i] = satirBg;

            siralar[i] = TabloHucresiOlustur(satir.transform, "Sira", (i + 1).ToString(), 0.00f, 0.11f, 25f, FontStyles.Bold, RenkMetinIkincil, TextAlignmentOptions.Center, font);
            takimlar[i] = TabloHucresiOlustur(satir.transform, "Takim", "Takım " + (i + 1), 0.11f, 0.62f, 26f, FontStyles.Bold, RenkMetinAna, TextAlignmentOptions.MidlineLeft, font);
            olar[i] = TabloHucresiOlustur(satir.transform, "O", "0", 0.62f, 0.74f, 25f, FontStyles.Normal, RenkMetinAna, TextAlignmentOptions.Center, font);
            avlar[i] = TabloHucresiOlustur(satir.transform, "Av", "0", 0.74f, 0.87f, 25f, FontStyles.Normal, RenkMetinIkincil, TextAlignmentOptions.Center, font);
            pler[i] = TabloHucresiOlustur(satir.transform, "P", "0", 0.87f, 1.00f, 27f, FontStyles.Bold, RenkMetinAna, TextAlignmentOptions.Center, font);
        }

        // Alt Avrupa Durumu Şeridi
        GameObject avrupaAlt = YeniUiObjesi("TabloAvrupaAltBant", kart.transform);
        RectTransform aaRect = avrupaAlt.GetComponent<RectTransform>();
        aaRect.anchorMin = new Vector2(0f, 0f);
        aaRect.anchorMax = new Vector2(1f, 0f);
        aaRect.pivot = new Vector2(0.5f, 0f);
        aaRect.anchoredPosition = new Vector2(0f, 34f);
        aaRect.sizeDelta = new Vector2(-56f, 92f);
        Image aaImg = avrupaAlt.AddComponent<Image>();
        aaImg.sprite = yuvarlakSprite;
        aaImg.type = Image.Type.Sliced;
        aaImg.color = new Color(0.11f, 0.20f, 0.34f, 0.95f);

        TMP_Text avrupaOzet = MetinOlustur("PuanDurumuAvrupaOzetMetni", avrupaAlt.transform, "Avrupa Kupası: Grup Aşaması (0 P)", 28f, FontStyles.Bold, RenkMaviAcik, TextAlignmentOptions.Center, font);
        TamEkranaYay(avrupaOzet.rectTransform, 20f, 20f, 8f, 8f);

        return new PuanTabloReferanslari
        {
            panel = panel,
            kapatButonu = kapatBtn,
            avrupaOzetMetni = avrupaOzet,
            satirArkaPlanlari = arkaPlanlar,
            siraMetinleri = siralar,
            takimMetinleri = takimlar,
            oMetinleri = olar,
            avMetinleri = avlar,
            pMetinleri = pler
        };
    }

    private static TMP_Text TabloHucresiOlustur(
        Transform satir,
        string ad,
        string icerik,
        float minX,
        float maxX,
        float boyut,
        FontStyles stil,
        Color renk,
        TextAlignmentOptions hiza,
        TMP_FontAsset font)
    {
        TMP_Text metin = MetinOlustur(ad, satir, icerik, boyut, stil, renk, hiza, font);
        RectTransform rect = metin.rectTransform;
        rect.anchorMin = new Vector2(minX, 0f);
        rect.anchorMax = new Vector2(maxX, 1f);
        rect.offsetMin = new Vector2(8f, 0f);
        rect.offsetMax = new Vector2(-8f, 0f);
        metin.textWrappingMode = TextWrappingModes.NoWrap;
        return metin;
    }

    private static Button HocaSecenekKartiOlustur(
        string ad,
        string baslik,
        string aciklama,
        Color vurguRengi,
        Transform ebeveyn,
        Sprite yuvarlakSprite,
        TMP_FontAsset font)
    {
        GameObject kart = YeniUiObjesi(ad, ebeveyn);
        Image bg = kart.AddComponent<Image>();
        bg.sprite = yuvarlakSprite;
        bg.type = Image.Type.Sliced;
        bg.color = new Color(0.18f, 0.08f, 0.19f, 0.96f);

        GameObject solSerit = YeniUiObjesi("SolVurgu", kart.transform);
        RectTransform seritRect = solSerit.GetComponent<RectTransform>();
        seritRect.anchorMin = new Vector2(0f, 0f);
        seritRect.anchorMax = new Vector2(0f, 1f);
        seritRect.pivot = new Vector2(0f, 0.5f);
        seritRect.anchoredPosition = Vector2.zero;
        seritRect.sizeDelta = new Vector2(18f, 0f);
        solSerit.AddComponent<Image>().color = vurguRengi;

        TMP_Text baslikMetin = MetinOlustur("Baslik", kart.transform, baslik, 34f, FontStyles.Bold, RenkMetinAna, TextAlignmentOptions.MidlineLeft, font);
        RectTransform baslikRect = baslikMetin.rectTransform;
        baslikRect.anchorMin = new Vector2(0f, 1f);
        baslikRect.anchorMax = new Vector2(0.70f, 1f);
        baslikRect.pivot = new Vector2(0f, 1f);
        baslikRect.anchoredPosition = new Vector2(36f, -22f);
        baslikRect.sizeDelta = new Vector2(-40f, 54f);

        TMP_Text aciklamaMetin = MetinOlustur("Aciklama", kart.transform, aciklama, 25f, FontStyles.Normal, RenkMetinIkincil, TextAlignmentOptions.TopLeft, font);
        RectTransform acikRect = aciklamaMetin.rectTransform;
        acikRect.anchorMin = new Vector2(0f, 0f);
        acikRect.anchorMax = new Vector2(0.72f, 1f);
        acikRect.offsetMin = new Vector2(36f, 20f);
        acikRect.offsetMax = new Vector2(-12f, -86f);
        aciklamaMetin.enableAutoSizing = true;
        aciklamaMetin.fontSizeMin = 20f;
        aciklamaMetin.fontSizeMax = 25f;

        Button secBtn = ButonOlustur(ad + "_SecButonu", kart.transform, "SEÇ", 30f, vurguRengi, RenkMetinAna, yuvarlakSprite, font, out _);
        RectTransform secRect = secBtn.GetComponent<RectTransform>();
        secRect.anchorMin = new Vector2(0.74f, 0.5f);
        secRect.anchorMax = new Vector2(1f, 0.5f);
        secRect.pivot = new Vector2(0.5f, 0.5f);
        secRect.offsetMin = new Vector2(8f, -48f);
        secRect.offsetMax = new Vector2(-24f, 48f);

        return secBtn;
    }

    private static Button TesisKartiOlustur(
        string ad,
        string baslik,
        Color vurguRengi,
        Transform ebeveyn,
        Sprite yuvarlakSprite,
        TMP_FontAsset font,
        out TMP_Text seviyeVeAciklamaMetni,
        out TMP_Text butonMetni)
    {
        GameObject kart = YeniUiObjesi(ad, ebeveyn);
        Image bg = kart.AddComponent<Image>();
        bg.sprite = yuvarlakSprite;
        bg.type = Image.Type.Sliced;
        bg.color = new Color(0.18f, 0.08f, 0.19f, 0.96f);

        GameObject solSerit = YeniUiObjesi("SolVurgu", kart.transform);
        RectTransform seritRect = solSerit.GetComponent<RectTransform>();
        seritRect.anchorMin = new Vector2(0f, 0f);
        seritRect.anchorMax = new Vector2(0f, 1f);
        seritRect.pivot = new Vector2(0f, 0.5f);
        seritRect.anchoredPosition = Vector2.zero;
        seritRect.sizeDelta = new Vector2(18f, 0f);
        solSerit.AddComponent<Image>().color = vurguRengi;

        TMP_Text baslikMetin = MetinOlustur("Baslik", kart.transform, baslik, 32f, FontStyles.Bold, RenkMetinAna, TextAlignmentOptions.MidlineLeft, font);
        RectTransform baslikRect = baslikMetin.rectTransform;
        baslikRect.anchorMin = new Vector2(0f, 1f);
        baslikRect.anchorMax = new Vector2(1f, 1f);
        baslikRect.pivot = new Vector2(0f, 1f);
        baslikRect.anchoredPosition = new Vector2(36f, -24f);
        baslikRect.sizeDelta = new Vector2(-64f, 52f);

        seviyeVeAciklamaMetni = MetinOlustur("SeviyeVeAciklama", kart.transform, "Seviye 1 / 5", 25f, FontStyles.Normal, RenkMetinIkincil, TextAlignmentOptions.TopLeft, font);
        RectTransform acikRect = seviyeVeAciklamaMetni.rectTransform;
        acikRect.anchorMin = new Vector2(0f, 0f);
        acikRect.anchorMax = new Vector2(1f, 1f);
        acikRect.offsetMin = new Vector2(36f, 128f);
        acikRect.offsetMax = new Vector2(-32f, -88f);
        seviyeVeAciklamaMetni.enableAutoSizing = true;
        seviyeVeAciklamaMetni.fontSizeMin = 20f;
        seviyeVeAciklamaMetni.fontSizeMax = 26f;

        Button yukseltBtn = ButonOlustur(ad + "_YukseltButonu", kart.transform, "YÜKSELT (-15 KASA)", 28f, vurguRengi, RenkMetinAna, yuvarlakSprite, font, out butonMetni);
        ColorBlock renkler = yukseltBtn.colors;
        renkler.disabledColor = new Color(0.45f, 0.45f, 0.50f, 0.65f);
        yukseltBtn.colors = renkler;

        RectTransform btnRect = yukseltBtn.GetComponent<RectTransform>();
        btnRect.anchorMin = new Vector2(0f, 0f);
        btnRect.anchorMax = new Vector2(1f, 0f);
        btnRect.pivot = new Vector2(0.5f, 0f);
        btnRect.anchoredPosition = new Vector2(10f, 24f);
        btnRect.sizeDelta = new Vector2(-84f, 84f);

        return yukseltBtn;
    }

    private static GameObject HoronKutlamaSeridiOlustur(
        string ad,
        Transform ebeveyn,
        Vector2 altKonum,
        Sprite yuvarlakSprite,
        Sprite daireSprite,
        TMP_FontAsset font,
        out TMP_Text baslikMetni,
        out RectTransform[] ziplamaObjeleri)
    {
        GameObject serit = YeniUiObjesi(ad, ebeveyn);
        RectTransform seritRect = serit.GetComponent<RectTransform>();
        seritRect.anchorMin = new Vector2(0.5f, 0f);
        seritRect.anchorMax = new Vector2(0.5f, 0f);
        seritRect.pivot = new Vector2(0.5f, 0f);
        seritRect.anchoredPosition = altKonum;
        seritRect.sizeDelta = new Vector2(780f, 84f);
        Image bg = serit.AddComponent<Image>();
        bg.sprite = yuvarlakSprite;
        bg.type = Image.Type.Sliced;
        bg.color = new Color(0.26f, 0.08f, 0.16f, 0.96f);
        bg.raycastTarget = false;

        GameObject solIkon = YeniUiObjesi("SolHoronIkon", serit.transform);
        RectTransform solRect = solIkon.GetComponent<RectTransform>();
        solRect.anchorMin = new Vector2(0f, 0.5f);
        solRect.anchorMax = new Vector2(0f, 0.5f);
        solRect.pivot = new Vector2(0.5f, 0.5f);
        solRect.anchoredPosition = new Vector2(56f, 0f);
        solRect.sizeDelta = new Vector2(56f, 56f);
        Image solImg = solIkon.AddComponent<Image>();
        solImg.sprite = daireSprite;
        solImg.color = RenkBordo;
        solImg.raycastTarget = false;
        TMP_Text solMetin = MetinOlustur("Sol61", solIkon.transform, "61", 24f, FontStyles.Bold, RenkMetinAna, TextAlignmentOptions.Center, font);
        TamEkranaYay(solMetin.rectTransform);
        solMetin.raycastTarget = false;

        baslikMetni = MetinOlustur("HoronBaslikMetni", serit.transform, "HORON ZAMANI!", 36f, FontStyles.Bold, RenkKasa, TextAlignmentOptions.Center, font);
        RectTransform baslikRect = baslikMetni.rectTransform;
        baslikRect.anchorMin = new Vector2(0.5f, 0.5f);
        baslikRect.anchorMax = new Vector2(0.5f, 0.5f);
        baslikRect.pivot = new Vector2(0.5f, 0.5f);
        baslikRect.anchoredPosition = Vector2.zero;
        baslikRect.sizeDelta = new Vector2(520f, 62f);
        baslikMetni.raycastTarget = false;

        GameObject sagIkon = YeniUiObjesi("SagHoronIkon", serit.transform);
        RectTransform sagRect = sagIkon.GetComponent<RectTransform>();
        sagRect.anchorMin = new Vector2(1f, 0.5f);
        sagRect.anchorMax = new Vector2(1f, 0.5f);
        sagRect.pivot = new Vector2(0.5f, 0.5f);
        sagRect.anchoredPosition = new Vector2(-56f, 0f);
        sagRect.sizeDelta = new Vector2(56f, 56f);
        Image sagImg = sagIkon.AddComponent<Image>();
        sagImg.sprite = daireSprite;
        sagImg.color = RenkMavi;
        sagImg.raycastTarget = false;
        TMP_Text sagMetin = MetinOlustur("Sag61", sagIkon.transform, "61", 24f, FontStyles.Bold, new Color(0.05f, 0.08f, 0.14f, 1f), TextAlignmentOptions.Center, font);
        TamEkranaYay(sagMetin.rectTransform);
        sagMetin.raycastTarget = false;

        ziplamaObjeleri = new[] { solRect, baslikRect, sagRect };
        return serit;
    }

    private static TMP_Text OzetKutusuOlustur(string ad, string etiket, string deger, Transform ebeveyn, Sprite yuvarlakSprite, TMP_FontAsset font)
    {
        GameObject kutu = YeniUiObjesi(ad, ebeveyn);
        Image bg = kutu.AddComponent<Image>();
        bg.sprite = yuvarlakSprite;
        bg.type = Image.Type.Sliced;
        bg.color = new Color(0.15f, 0.05f, 0.13f, 0.95f);

        TMP_Text ust = MetinOlustur("Etiket", kutu.transform, etiket, 23f, FontStyles.Bold, RenkMetinIkincil, TextAlignmentOptions.Center, font);
        RectTransform ustRect = ust.rectTransform;
        ustRect.anchorMin = new Vector2(0f, 1f);
        ustRect.anchorMax = new Vector2(1f, 1f);
        ustRect.pivot = new Vector2(0.5f, 1f);
        ustRect.anchoredPosition = new Vector2(0f, -24f);
        ustRect.sizeDelta = new Vector2(-24f, 40f);

        TMP_Text alt = MetinOlustur("Deger", kutu.transform, deger, 48f, FontStyles.Bold, RenkMetinAna, TextAlignmentOptions.Center, font);
        RectTransform altRect = alt.rectTransform;
        altRect.anchorMin = new Vector2(0f, 0f);
        altRect.anchorMax = new Vector2(1f, 0f);
        altRect.pivot = new Vector2(0.5f, 0f);
        altRect.anchoredPosition = new Vector2(0f, 26f);
        altRect.sizeDelta = new Vector2(-24f, 84f);

        return alt;
    }

    private static GameObject ArmaOlustur(string ad, Transform ebeveyn, float cap, Sprite daireSprite, TMP_FontAsset font)
    {
        GameObject arma = YeniUiObjesi(ad, ebeveyn);
        RectTransform armaRect = arma.GetComponent<RectTransform>();
        armaRect.anchorMin = new Vector2(0.5f, 0.5f);
        armaRect.anchorMax = new Vector2(0.5f, 0.5f);
        armaRect.pivot = new Vector2(0.5f, 0.5f);
        armaRect.anchoredPosition = Vector2.zero;
        armaRect.sizeDelta = new Vector2(cap, cap);
        Image armaDisImg = arma.AddComponent<Image>();
        armaDisImg.sprite = daireSprite;
        armaDisImg.color = RenkMavi;
        armaDisImg.raycastTarget = false;

        GameObject armaIc = YeniUiObjesi("ArmaIcDaire", arma.transform);
        TamEkranaYay(armaIc.GetComponent<RectTransform>(), cap * 0.055f, cap * 0.055f, cap * 0.055f, cap * 0.055f);
        Image armaIcImg = armaIc.AddComponent<Image>();
        armaIcImg.sprite = daireSprite;
        armaIcImg.color = RenkBordoKoyu;
        armaIcImg.raycastTarget = false;

        TMP_Text armaSayi = MetinOlustur("Arma61Metni", armaIc.transform, "61", cap * 0.36f, FontStyles.Bold, RenkMetinAna, TextAlignmentOptions.Center, font);
        RectTransform armaSayiRect = armaSayi.rectTransform;
        armaSayiRect.anchorMin = new Vector2(0f, 0.30f);
        armaSayiRect.anchorMax = new Vector2(1f, 0.92f);
        armaSayiRect.offsetMin = Vector2.zero;
        armaSayiRect.offsetMax = Vector2.zero;
        armaSayi.raycastTarget = false;

        TMP_Text armaAlt = MetinOlustur("ArmaAltMetni", armaIc.transform, "TRABZONSPOR", cap * 0.082f, FontStyles.Bold, RenkMaviAcik, TextAlignmentOptions.Center, font);
        RectTransform armaAltRect = armaAlt.rectTransform;
        armaAltRect.anchorMin = new Vector2(0f, 0.12f);
        armaAltRect.anchorMax = new Vector2(1f, 0.34f);
        armaAltRect.offsetMin = Vector2.zero;
        armaAltRect.offsetMax = Vector2.zero;
        armaAlt.raycastTarget = false;

        return arma;
    }

    private static Button ButonOlustur(
        string ad,
        Transform ebeveyn,
        string etiket,
        float fontBoyutu,
        Color arkaPlanRengi,
        Color metinRengi,
        Sprite yuvarlakSprite,
        TMP_FontAsset font,
        out TMP_Text butonMetni)
    {
        GameObject obj = YeniUiObjesi(ad, ebeveyn);
        Image img = obj.AddComponent<Image>();
        img.sprite = yuvarlakSprite;
        img.type = Image.Type.Sliced;
        img.color = arkaPlanRengi;

        Button btn = obj.AddComponent<Button>();
        ColorBlock renkler = btn.colors;
        renkler.normalColor = Color.white;
        renkler.highlightedColor = new Color(0.92f, 0.97f, 1f, 1f);
        renkler.pressedColor = new Color(0.76f, 0.86f, 0.92f, 1f);
        btn.colors = renkler;
        btn.targetGraphic = img;

        butonMetni = MetinOlustur("ButonMetni", obj.transform, etiket, fontBoyutu, FontStyles.Bold, metinRengi, TextAlignmentOptions.Center, font);
        TamEkranaYay(butonMetni.rectTransform, 18f, 18f, 8f, 8f);
        butonMetni.raycastTarget = false;
        return btn;
    }

    private static BarReferanslari DengeCubuguOlustur(
        string objeAdi,
        string etiket,
        Color dolguRengi,
        Transform ebeveyn,
        Sprite duzBeyazSprite,
        Sprite yuvarlakSprite,
        Sprite daireSprite,
        TMP_FontAsset font)
    {
        GameObject sutun = YeniUiObjesi(objeAdi, ebeveyn);
        Image sutunZemin = sutun.AddComponent<Image>();
        sutunZemin.sprite = yuvarlakSprite;
        sutunZemin.type = Image.Type.Sliced;
        sutunZemin.color = new Color(0.14f, 0.04f, 0.10f, 0.85f);

        GameObject nokta = YeniUiObjesi("OnizlemeNoktasi", sutun.transform);
        RectTransform noktaRect = nokta.GetComponent<RectTransform>();
        noktaRect.anchorMin = new Vector2(0.5f, 1f);
        noktaRect.anchorMax = new Vector2(0.5f, 1f);
        noktaRect.pivot = new Vector2(0.5f, 1f);
        noktaRect.anchoredPosition = new Vector2(0f, -14f);
        noktaRect.sizeDelta = new Vector2(18f, 18f);
        Image noktaImg = nokta.AddComponent<Image>();
        noktaImg.sprite = daireSprite;
        noktaImg.color = Color.white;
        nokta.SetActive(false);

        TMP_Text etiketMetni = MetinOlustur("Etiket", sutun.transform, etiket, 22f, FontStyles.Bold, RenkMetinIkincil, TextAlignmentOptions.Center, font);
        RectTransform etiketRect = etiketMetni.rectTransform;
        etiketRect.anchorMin = new Vector2(0f, 1f);
        etiketRect.anchorMax = new Vector2(1f, 1f);
        etiketRect.pivot = new Vector2(0.5f, 1f);
        etiketRect.anchoredPosition = new Vector2(0f, -38f);
        etiketRect.sizeDelta = new Vector2(-12f, 36f);

        GameObject barZemin = YeniUiObjesi("BarZemin", sutun.transform);
        RectTransform barZeminRect = barZemin.GetComponent<RectTransform>();
        barZeminRect.anchorMin = new Vector2(0f, 0.5f);
        barZeminRect.anchorMax = new Vector2(1f, 0.5f);
        barZeminRect.pivot = new Vector2(0.5f, 0.5f);
        barZeminRect.anchoredPosition = new Vector2(0f, -8f);
        barZeminRect.sizeDelta = new Vector2(-32f, 26f);
        Image barZeminImg = barZemin.AddComponent<Image>();
        barZeminImg.sprite = duzBeyazSprite;
        barZeminImg.color = RenkBarZemin;

        GameObject barDolgu = YeniUiObjesi("BarDolgu", barZemin.transform);
        TamEkranaYay(barDolgu.GetComponent<RectTransform>());
        Image barDolguImg = barDolgu.AddComponent<Image>();
        barDolguImg.sprite = duzBeyazSprite;
        barDolguImg.type = Image.Type.Filled;
        barDolguImg.fillMethod = Image.FillMethod.Horizontal;
        barDolguImg.fillOrigin = (int)Image.OriginHorizontal.Left;
        barDolguImg.fillAmount = 0.5f;
        barDolguImg.color = dolguRengi;

        TMP_Text degerMetni = MetinOlustur("DegerMetni", sutun.transform, "50", 30f, FontStyles.Bold, RenkMetinAna, TextAlignmentOptions.Center, font);
        RectTransform degerRect = degerMetni.rectTransform;
        degerRect.anchorMin = new Vector2(0f, 0f);
        degerRect.anchorMax = new Vector2(1f, 0f);
        degerRect.pivot = new Vector2(0.5f, 0f);
        degerRect.anchoredPosition = new Vector2(0f, 16f);
        degerRect.sizeDelta = new Vector2(-12f, 44f);

        return new BarReferanslari
        {
            dolguBar = barDolguImg,
            degerMetni = degerMetni,
            onizlemeNoktasi = nokta
        };
    }

    private static void DiziyeObjeleriYaz<T>(SerializedProperty prop, IList<T> liste) where T : Object
    {
        if (prop == null || liste == null)
        {
            return;
        }

        prop.ClearArray();
        for (int i = 0; i < liste.Count; i++)
        {
            prop.InsertArrayElementAtIndex(i);
            prop.GetArrayElementAtIndex(i).objectReferenceValue = liste[i];
        }
    }

    private static Canvas CanvasHazirla()
    {
        Canvas canvas = Object.FindAnyObjectByType<Canvas>();
        if (canvas == null)
        {
            GameObject canvasObj = new GameObject("Canvas");
            canvasObj.layer = LayerMask.NameToLayer("UI");
            canvas = canvasObj.AddComponent<Canvas>();
            canvasObj.AddComponent<CanvasScaler>();
            canvasObj.AddComponent<GraphicRaycaster>();
        }

        canvas.renderMode = RenderMode.ScreenSpaceOverlay;

        CanvasScaler scaler = canvas.GetComponent<CanvasScaler>();
        if (scaler == null)
        {
            scaler = canvas.gameObject.AddComponent<CanvasScaler>();
        }

        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1080f, 1920f);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        scaler.matchWidthOrHeight = 0.5f;

        if (canvas.GetComponent<GraphicRaycaster>() == null)
        {
            canvas.gameObject.AddComponent<GraphicRaycaster>();
        }

        return canvas;
    }

    private static void EventSystemHazirla()
    {
        EventSystem eventSystem = Object.FindAnyObjectByType<EventSystem>();
        if (eventSystem == null)
        {
            GameObject esObj = new GameObject("EventSystem");
            eventSystem = esObj.AddComponent<EventSystem>();
        }

#if ENABLE_INPUT_SYSTEM
        StandaloneInputModule eskiModul = eventSystem.GetComponent<StandaloneInputModule>();
        if (eskiModul != null)
        {
            Object.DestroyImmediate(eskiModul);
        }

        if (eventSystem.GetComponent<InputSystemUIInputModule>() == null)
        {
            eventSystem.gameObject.AddComponent<InputSystemUIInputModule>();
        }
#else
        if (eventSystem.GetComponent<StandaloneInputModule>() == null)
        {
            eventSystem.gameObject.AddComponent<StandaloneInputModule>();
        }
#endif
    }

    private static void KamerayiAyarla()
    {
        Camera anaKamera = Camera.main;
        if (anaKamera == null)
        {
            anaKamera = Object.FindAnyObjectByType<Camera>();
        }

        if (anaKamera != null)
        {
            anaKamera.backgroundColor = RenkArkaPlan;
            EditorUtility.SetDirty(anaKamera);
        }
    }

    private static TMP_FontAsset TurkceFontHazirla()
    {
        KlasorGarantiEt(FontKlasoru);
        string fontYolu = FontKlasoru + "/TrabzonsporUI_SDF.asset";
        TMP_FontAsset mevcutFont = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(fontYolu);
        if (mevcutFont != null)
        {
            return mevcutFont;
        }

        Shader sdfShader = Shader.Find("TextMeshPro/Mobile/Distance Field");
        if (sdfShader != null)
        {
            TMP_FontAsset yeniFont = TMP_FontAsset.CreateFontAsset("Segoe UI", "Regular", 90);
            if (yeniFont == null)
            {
                yeniFont = TMP_FontAsset.CreateFontAsset("Arial", "Regular", 90);
            }

            if (yeniFont != null)
            {
                yeniFont.name = "TrabzonsporUI_SDF";
                yeniFont.isMultiAtlasTexturesEnabled = true;

                AssetDatabase.CreateAsset(yeniFont, fontYolu);
                if (yeniFont.material != null)
                {
                    AssetDatabase.AddObjectToAsset(yeniFont.material, yeniFont);
                }

                if (yeniFont.atlasTextures != null)
                {
                    for (int i = 0; i < yeniFont.atlasTextures.Length; i++)
                    {
                        if (yeniFont.atlasTextures[i] != null)
                        {
                            AssetDatabase.AddObjectToAsset(yeniFont.atlasTextures[i], yeniFont);
                        }
                    }
                }

                AssetDatabase.SaveAssets();
                return yeniFont;
            }
        }

        if (TMP_Settings.instance != null && TMP_Settings.defaultFontAsset != null)
        {
            return TMP_Settings.defaultFontAsset;
        }

        Debug.LogWarning("[Başkan Sensin] TextMeshPro Essential Resources henüz içe aktarılmamış. Yazıların görünmesi için 'Window > TextMeshPro > Import TMP Essential Resources' yapıp menüyü tekrar çalıştırın.");
        return null;
    }

    private static Sprite DuzBeyazSpriteHazirla()
    {
        string yol = SpriteKlasoru + "/UI_DuzBeyaz.png";
        Sprite mevcut = AssetDatabase.LoadAssetAtPath<Sprite>(yol);
        if (mevcut != null)
        {
            return mevcut;
        }

        KlasorGarantiEt(SpriteKlasoru);
        Texture2D tex = new Texture2D(8, 8, TextureFormat.RGBA32, false);
        Color[] pikseller = new Color[64];
        for (int i = 0; i < pikseller.Length; i++)
        {
            pikseller[i] = Color.white;
        }

        tex.SetPixels(pikseller);
        tex.Apply();

        PngSpriteKaydet(tex, yol, Vector4.zero);
        Object.DestroyImmediate(tex);
        return AssetDatabase.LoadAssetAtPath<Sprite>(yol);
    }

    private static Sprite YuvarlakKutuSpriteHazirla()
    {
        string yol = SpriteKlasoru + "/UI_YuvarlakKutu.png";
        Sprite mevcut = AssetDatabase.LoadAssetAtPath<Sprite>(yol);
        if (mevcut != null)
        {
            return mevcut;
        }

        KlasorGarantiEt(SpriteKlasoru);
        const int boyut = 128;
        const float yaricap = 26f;
        Texture2D tex = new Texture2D(boyut, boyut, TextureFormat.RGBA32, false);

        for (int y = 0; y < boyut; y++)
        {
            for (int x = 0; x < boyut; x++)
            {
                float dx = Mathf.Max(yaricap - x, 0f, x - (boyut - 1 - yaricap));
                float dy = Mathf.Max(yaricap - y, 0f, y - (boyut - 1 - yaricap));
                float mesafe = Mathf.Sqrt(dx * dx + dy * dy);
                float alfa = Mathf.Clamp01(yaricap - mesafe + 0.5f);
                tex.SetPixel(x, y, new Color(1f, 1f, 1f, alfa));
            }
        }

        tex.Apply();
        PngSpriteKaydet(tex, yol, new Vector4(28f, 28f, 28f, 28f));
        Object.DestroyImmediate(tex);
        return AssetDatabase.LoadAssetAtPath<Sprite>(yol);
    }

    private static Sprite DaireSpriteHazirla()
    {
        string yol = SpriteKlasoru + "/UI_Daire.png";
        Sprite mevcut = AssetDatabase.LoadAssetAtPath<Sprite>(yol);
        if (mevcut != null)
        {
            return mevcut;
        }

        KlasorGarantiEt(SpriteKlasoru);
        const int boyut = 64;
        float merkez = (boyut - 1) * 0.5f;
        float yaricap = merkez - 1f;
        Texture2D tex = new Texture2D(boyut, boyut, TextureFormat.RGBA32, false);

        for (int y = 0; y < boyut; y++)
        {
            for (int x = 0; x < boyut; x++)
            {
                float mesafe = Vector2.Distance(new Vector2(x, y), new Vector2(merkez, merkez));
                float alfa = Mathf.Clamp01(yaricap - mesafe + 0.5f);
                tex.SetPixel(x, y, new Color(1f, 1f, 1f, alfa));
            }
        }

        tex.Apply();
        PngSpriteKaydet(tex, yol, Vector4.zero);
        Object.DestroyImmediate(tex);
        return AssetDatabase.LoadAssetAtPath<Sprite>(yol);
    }

    private static void PngSpriteKaydet(Texture2D tex, string assetYolu, Vector4 kenarSiniri)
    {
        string tamYol = Path.Combine(Directory.GetParent(Application.dataPath).FullName, assetYolu);
        File.WriteAllBytes(tamYol, tex.EncodeToPNG());
        AssetDatabase.ImportAsset(assetYolu, ImportAssetOptions.ForceUpdate);

        TextureImporter importer = AssetImporter.GetAtPath(assetYolu) as TextureImporter;
        if (importer != null)
        {
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.spriteBorder = kenarSiniri;
            importer.mipmapEnabled = false;
            importer.alphaIsTransparency = true;
            importer.SaveAndReimport();
        }
    }

    private static TMP_Text MetinOlustur(
        string ad,
        Transform ebeveyn,
        string icerik,
        float boyut,
        FontStyles stil,
        Color renk,
        TextAlignmentOptions hiza,
        TMP_FontAsset font)
    {
        GameObject obj = YeniUiObjesi(ad, ebeveyn);
        TextMeshProUGUI tmp = obj.AddComponent<TextMeshProUGUI>();
        tmp.text = icerik;
        tmp.fontSize = boyut;
        tmp.fontStyle = stil;
        tmp.color = renk;
        tmp.alignment = hiza;
        tmp.textWrappingMode = TextWrappingModes.Normal;

        if (font != null)
        {
            tmp.font = font;
        }

        return tmp;
    }

    private static GameObject YeniUiObjesi(string ad, Transform ebeveyn)
    {
        GameObject obj = new GameObject(ad, typeof(RectTransform));
        obj.layer = LayerMask.NameToLayer("UI");
        obj.transform.SetParent(ebeveyn, false);
        return obj;
    }

    private static void TamEkranaYay(RectTransform rect, float sol = 0f, float sag = 0f, float alt = 0f, float ust = 0f)
    {
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.offsetMin = new Vector2(sol, alt);
        rect.offsetMax = new Vector2(-sag, -ust);
    }

    private static void KlasorGarantiEt(string assetKlasoru)
    {
        if (AssetDatabase.IsValidFolder(assetKlasoru))
        {
            return;
        }

        string[] parcalar = assetKlasoru.Split('/');
        string mevcut = parcalar[0];
        for (int i = 1; i < parcalar.Length; i++)
        {
            string sonraki = mevcut + "/" + parcalar[i];
            if (!AssetDatabase.IsValidFolder(sonraki))
            {
                AssetDatabase.CreateFolder(mevcut, parcalar[i]);
            }

            mevcut = sonraki;
        }
    }
}
