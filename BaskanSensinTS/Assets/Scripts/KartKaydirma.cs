using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class KartKaydirma : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    [Header("Bağlantılar")]
    [SerializeField] private OyunYoneticisi oyunYoneticisi;
    [SerializeField] private RectTransform kartRect;
    [SerializeField] private CanvasGroup kartCanvasGroup;
    [SerializeField] private CanvasGroup onizlemeGrubu;
    [SerializeField] private Image onizlemeArkaPlan;
    [SerializeField] private TMP_Text onizlemeMetni;

    [Header("Kaydırma Ayarları")]
    [SerializeField] private float kaydirmaEsigi = 150f;
    [SerializeField] private float onizlemeBaslangicEsigi = 20f;
    [SerializeField] private float maksSuruklemeMesafesi = 420f;
    [SerializeField] private float maksEgilmeAcisi = 13f;
    [SerializeField] private float merkezeDonusHizi = 14f;
    [SerializeField] private float cikisSuresi = 0.18f;
    [SerializeField] private float girisSuresi = 0.16f;

    [Header("Önizleme Renkleri")]
    [SerializeField] private Color solRenk = new Color(0.55f, 0.08f, 0.22f, 0.94f);
    [SerializeField] private Color sagRenk = new Color(0.10f, 0.48f, 0.72f, 0.94f);

    private Canvas ustCanvas;
    private Vector2 baslangicPozisyonu;
    private bool baslangicHazirlandi;
    private bool surukleniyor;
    private bool animasyonOynuyor;
    private bool etkilesimAktif = true;
    private KartVerisi aktifKart;
    private int sonOnizlemeYonu;
    private Coroutine gecisCoroutini;

    private void Awake()
    {
        BaslangiciHazirla();
    }

    private void BaslangiciHazirla()
    {
        if (baslangicHazirlandi)
        {
            return;
        }

        if (kartRect == null)
        {
            kartRect = GetComponent<RectTransform>();
        }

        if (kartCanvasGroup == null)
        {
            kartCanvasGroup = GetComponent<CanvasGroup>();
        }

        ustCanvas = GetComponentInParent<Canvas>();
        baslangicPozisyonu = Vector2.zero;
        baslangicHazirlandi = true;
    }

    private void Update()
    {
        if (kartRect == null || surukleniyor || animasyonOynuyor)
        {
            return;
        }

        float dt = Time.deltaTime * merkezeDonusHizi;
        kartRect.anchoredPosition = Vector2.Lerp(kartRect.anchoredPosition, baslangicPozisyonu, dt);
        kartRect.localRotation = Quaternion.Lerp(kartRect.localRotation, Quaternion.identity, dt);

        if (onizlemeGrubu != null && onizlemeGrubu.alpha > 0.001f)
        {
            onizlemeGrubu.alpha = Mathf.Lerp(onizlemeGrubu.alpha, 0f, dt);
        }
    }

    public void KartAyarla(KartVerisi kart, bool girisAnimasyonuOynat = true)
    {
        BaslangiciHazirla();

        aktifKart = kart;
        sonOnizlemeYonu = 0;

        if (oyunYoneticisi != null)
        {
            oyunYoneticisi.OnizlemeGuncelle(0);
        }

        if (gecisCoroutini != null)
        {
            StopCoroutine(gecisCoroutini);
            gecisCoroutini = null;
        }

        animasyonOynuyor = false;
        surukleniyor = false;

        if (kartRect != null)
        {
            kartRect.anchoredPosition = baslangicPozisyonu;
            kartRect.localRotation = Quaternion.identity;
        }

        if (onizlemeGrubu != null)
        {
            onizlemeGrubu.alpha = 0f;
        }

        if (girisAnimasyonuOynat && isActiveAndEnabled)
        {
            gecisCoroutini = StartCoroutine(KartGirisAnimasyonu());
        }
        else
        {
            if (kartRect != null)
            {
                kartRect.localScale = Vector3.one;
            }

            if (kartCanvasGroup != null)
            {
                kartCanvasGroup.alpha = 1f;
            }
        }
    }

    public void EtkilesimiAyarla(bool aktif)
    {
        etkilesimAktif = aktif;
        if (!aktif)
        {
            surukleniyor = false;
            if (oyunYoneticisi != null)
            {
                oyunYoneticisi.OnizlemeGuncelle(0);
            }
        }
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        BaslangiciHazirla();

        if (!etkilesimAktif || animasyonOynuyor || aktifKart == null || kartRect == null)
        {
            return;
        }

        if (ustCanvas == null)
        {
            ustCanvas = GetComponentInParent<Canvas>();
        }

        surukleniyor = true;
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (!surukleniyor || !etkilesimAktif || animasyonOynuyor || kartRect == null)
        {
            return;
        }

        float olcek = (ustCanvas != null && ustCanvas.scaleFactor > 0.001f) ? ustCanvas.scaleFactor : 1f;
        float yeniX = Mathf.Clamp(
            kartRect.anchoredPosition.x + (eventData.delta.x / olcek),
            baslangicPozisyonu.x - maksSuruklemeMesafesi,
            baslangicPozisyonu.x + maksSuruklemeMesafesi
        );

        float xFarki = yeniX - baslangicPozisyonu.x;
        float yYay = -Mathf.Abs(xFarki) * 0.08f;

        kartRect.anchoredPosition = new Vector2(yeniX, baslangicPozisyonu.y + yYay);

        float egimOrani = Mathf.Clamp(xFarki / kaydirmaEsigi, -1.4f, 1.4f);
        kartRect.localRotation = Quaternion.Euler(0f, 0f, -egimOrani * maksEgilmeAcisi);

        OnizlemeyiGuncelle(xFarki);
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (!surukleniyor)
        {
            return;
        }

        surukleniyor = false;

        if (kartRect == null)
        {
            return;
        }

        float xFarki = kartRect.anchoredPosition.x - baslangicPozisyonu.x;

        if (Mathf.Abs(xFarki) >= kaydirmaEsigi && oyunYoneticisi != null && etkilesimAktif)
        {
            bool sagaKaydirildi = xFarki > 0f;
            oyunYoneticisi.KartKaydirmaSesiCal();

            if (gecisCoroutini != null)
            {
                StopCoroutine(gecisCoroutini);
            }

            gecisCoroutini = StartCoroutine(KartCikisVeKarar(sagaKaydirildi));
        }
        else
        {
            if (Mathf.Abs(xFarki) >= onizlemeBaslangicEsigi && oyunYoneticisi != null)
            {
                oyunYoneticisi.KartKaydirmaSesiCal();
            }

            sonOnizlemeYonu = 0;
            if (oyunYoneticisi != null)
            {
                oyunYoneticisi.OnizlemeGuncelle(0);
            }
        }
    }

    private void OnizlemeyiGuncelle(float xFarki)
    {
        float mutlakX = Mathf.Abs(xFarki);
        float gorunurluk = Mathf.InverseLerp(onizlemeBaslangicEsigi, kaydirmaEsigi, mutlakX);

        if (onizlemeGrubu != null)
        {
            onizlemeGrubu.alpha = gorunurluk;
        }

        int yon = 0;
        if (mutlakX >= onizlemeBaslangicEsigi)
        {
            yon = xFarki > 0f ? 1 : -1;
        }

        if (yon != 0 && aktifKart != null)
        {
            if (onizlemeMetni != null)
            {
                onizlemeMetni.text = yon > 0 ? aktifKart.sagCevap : aktifKart.solCevap;
            }

            if (onizlemeArkaPlan != null)
            {
                onizlemeArkaPlan.color = yon > 0 ? sagRenk : solRenk;
            }
        }

        if (yon != sonOnizlemeYonu)
        {
            sonOnizlemeYonu = yon;
            if (oyunYoneticisi != null)
            {
                oyunYoneticisi.OnizlemeGuncelle(yon);
            }
        }
    }

    private IEnumerator KartCikisVeKarar(bool sagaKaydirildi)
    {
        animasyonOynuyor = true;

        Vector2 baslangic = kartRect.anchoredPosition;
        Quaternion baslangicRotasyon = kartRect.localRotation;
        float yonCarpan = sagaKaydirildi ? 1f : -1f;
        Vector2 hedefPozisyon = baslangicPozisyonu + new Vector2(yonCarpan * 1250f, -180f);
        Quaternion hedefRotasyon = Quaternion.Euler(0f, 0f, -yonCarpan * 28f);

        float gecenSure = 0f;
        while (gecenSure < cikisSuresi)
        {
            gecenSure += Time.deltaTime;
            float t = Mathf.Clamp01(gecenSure / cikisSuresi);
            float yumusakT = 1f - Mathf.Pow(1f - t, 2f);

            kartRect.anchoredPosition = Vector2.Lerp(baslangic, hedefPozisyon, yumusakT);
            kartRect.localRotation = Quaternion.Lerp(baslangicRotasyon, hedefRotasyon, yumusakT);

            if (kartCanvasGroup != null)
            {
                kartCanvasGroup.alpha = 1f - yumusakT;
            }

            yield return null;
        }

        animasyonOynuyor = false;
        gecisCoroutini = null;

        if (oyunYoneticisi != null)
        {
            oyunYoneticisi.KararVer(sagaKaydirildi);
        }
    }

    private IEnumerator KartGirisAnimasyonu()
    {
        animasyonOynuyor = true;

        Vector3 baslangicOlcek = new Vector3(0.92f, 0.92f, 1f);
        if (kartRect != null)
        {
            kartRect.localScale = baslangicOlcek;
        }

        if (kartCanvasGroup != null)
        {
            kartCanvasGroup.alpha = 0f;
        }

        float gecenSure = 0f;
        while (gecenSure < girisSuresi)
        {
            gecenSure += Time.deltaTime;
            float t = Mathf.Clamp01(gecenSure / girisSuresi);
            float yumusakT = 1f - Mathf.Pow(1f - t, 3f);

            if (kartRect != null)
            {
                kartRect.localScale = Vector3.Lerp(baslangicOlcek, Vector3.one, yumusakT);
            }

            if (kartCanvasGroup != null)
            {
                kartCanvasGroup.alpha = yumusakT;
            }

            yield return null;
        }

        if (kartRect != null)
        {
            kartRect.localScale = Vector3.one;
        }

        if (kartCanvasGroup != null)
        {
            kartCanvasGroup.alpha = 1f;
        }

        animasyonOynuyor = false;
        gecisCoroutini = null;
    }
}
