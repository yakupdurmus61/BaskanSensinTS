using System.Collections;
using UnityEngine;

public class SesYoneticisi : MonoBehaviour
{
    private const string SesTercihAnahtari = "BaskanSensin_SesAcik_v1";
    private const int OrneklemeHizi = 44100;
    private const float HoronCalmaSuresi = 30f;

    [Header("Horon Müziği (Boşsa Resources/Audio/horon otomatik yüklenir)")]
    public AudioClip horonMuzigi;

    [Header("Özel Ses Klipleri (Boş bırakılırsa kodla otomatik üretilir)")]
    [SerializeField] private AudioClip kartKaydirmaKlibi;
    [SerializeField] private AudioClip galibiyetKlibi;
    [SerializeField] private AudioClip uyariKlibi;
    [SerializeField] private AudioClip butonKlibi;
    [SerializeField] private AudioClip golKlibi;
    [SerializeField] private AudioClip tribunCoskuKlibi;

    [Header("Ses Düzeyi")]
    [Range(0f, 1f)]
    [SerializeField] private float genelSesDuzeyi = 0.75f;

    private AudioSource sesKaynagi;
    private AudioSource muzikSource;
    private Coroutine horonDurdurmaCoroutini;
    private bool sesAcik = true;

    public bool SesAcikMi => sesAcik;
    public bool HoronCaliyorMu => muzikSource != null && muzikSource.isPlaying;

    private void Awake()
    {
        AudioSource[] kaynaklar = GetComponents<AudioSource>();
        sesKaynagi = kaynaklar.Length > 0 ? kaynaklar[0] : gameObject.AddComponent<AudioSource>();
        muzikSource = kaynaklar.Length > 1 ? kaynaklar[1] : gameObject.AddComponent<AudioSource>();

        sesKaynagi.playOnAwake = false;
        sesKaynagi.loop = false;
        sesKaynagi.spatialBlend = 0f;

        muzikSource.playOnAwake = false;
        muzikSource.loop = false;
        muzikSource.spatialBlend = 0f;

        if (horonMuzigi == null)
        {
            horonMuzigi = Resources.Load<AudioClip>("Audio/horon");
        }

        sesAcik = PlayerPrefs.GetInt(SesTercihAnahtari, 1) == 1;
        ProsedurelKlipleriHazirla();
    }

    public bool SesAcKapat()
    {
        sesAcik = !sesAcik;
        PlayerPrefs.SetInt(SesTercihAnahtari, sesAcik ? 1 : 0);
        PlayerPrefs.Save();

        if (sesAcik)
        {
            ButonSesiCal();
        }
        else
        {
            HoronDurdur();
        }

        return sesAcik;
    }

    public void KartSesiCal()
    {
        KlipCal(kartKaydirmaKlibi, 0.70f);
    }

    public void GalibiyetSesiCal()
    {
        KlipCal(galibiyetKlibi, 0.85f);
    }

    public void UyariSesiCal()
    {
        KlipCal(uyariKlibi, 0.85f);
    }

    public void ButonSesiCal()
    {
        KlipCal(butonKlibi, 0.45f);
    }

    public void GolSesiCal()
    {
        KlipCal(golKlibi, 0.92f);
    }

    public void TribunCoskuSesiCal()
    {
        KlipCal(tribunCoskuKlibi, 0.80f);
    }

    public void HoronCalsin()
    {
        HoronDurdur();

        if (!sesAcik || horonMuzigi == null || muzikSource == null)
        {
            return;
        }

        muzikSource.clip = horonMuzigi;
        muzikSource.time = 0f;
        muzikSource.volume = Mathf.Clamp01(genelSesDuzeyi * 0.88f);
        muzikSource.Play();

        if (isActiveAndEnabled)
        {
            horonDurdurmaCoroutini = StartCoroutine(HoronZamanlayiciCoroutini());
        }
    }

    public void HoronDurdur()
    {
        if (horonDurdurmaCoroutini != null)
        {
            StopCoroutine(horonDurdurmaCoroutini);
            horonDurdurmaCoroutini = null;
        }

        if (muzikSource != null)
        {
            muzikSource.Stop();
        }
    }

    private IEnumerator HoronZamanlayiciCoroutini()
    {
        yield return new WaitForSeconds(HoronCalmaSuresi);
        horonDurdurmaCoroutini = null;

        if (muzikSource != null)
        {
            muzikSource.Stop();
        }
    }

    public void TitresimCal()
    {
#if UNITY_ANDROID || UNITY_IOS
        Handheld.Vibrate();
#endif
    }

    private void KlipCal(AudioClip klip, float carpan)
    {
        if (!sesAcik || klip == null || sesKaynagi == null)
        {
            return;
        }

        sesKaynagi.PlayOneShot(klip, Mathf.Clamp01(genelSesDuzeyi * carpan));
    }

    private void ProsedurelKlipleriHazirla()
    {
        if (kartKaydirmaKlibi == null)
        {
            kartKaydirmaKlibi = KartKaydirmaSesiUret();
        }

        if (galibiyetKlibi == null)
        {
            galibiyetKlibi = GalibiyetAkoruUret();
        }

        if (uyariKlibi == null)
        {
            uyariKlibi = UyariSesiUret();
        }

        if (butonKlibi == null)
        {
            butonKlibi = ButonTikSesiUret();
        }

        if (golKlibi == null)
        {
            golKlibi = GolSesiUret();
        }

        if (tribunCoskuKlibi == null)
        {
            tribunCoskuKlibi = TribunCoskuSesiUret();
        }
    }

    // Hafif kağıt kaydırma + yumuşak tık sesi (~110ms)
    private static AudioClip KartKaydirmaSesiUret()
    {
        float sure = 0.11f;
        int ornekSayisi = Mathf.RoundToInt(OrneklemeHizi * sure);
        float[] veri = new float[ornekSayisi];

        System.Random rnd = new System.Random(6101);
        float filtre = 0f;

        for (int i = 0; i < ornekSayisi; i++)
        {
            float t = (float)i / OrneklemeHizi;
            float oran = (float)i / ornekSayisi;

            // Yumuşak kağıt hışırtısı (alçak geçiren filtreli gürültü)
            float beyaz = (float)(rnd.NextDouble() * 2.0 - 1.0);
            filtre = Mathf.Lerp(filtre, beyaz, 0.22f);
            float hizZarfi = Mathf.Sin(oran * Mathf.PI);

            // Kısa yumuşak tık tonu (320Hz -> 180Hz)
            float frekans = Mathf.Lerp(340f, 170f, oran);
            float tik = Mathf.Sin(2f * Mathf.PI * frekans * t) * Mathf.Exp(-t * 36f) * 0.45f;

            veri[i] = Mathf.Clamp((filtre * hizZarfi * 0.48f) + tik, -1f, 1f);
        }

        AudioClip klip = AudioClip.Create("Prosedurel_KartKaydirma", ornekSayisi, 1, OrneklemeHizi, false);
        klip.SetData(veri, 0);
        return klip;
    }

    // Coşkulu kısa majör akor arpeji (C5 -> E5 -> G5 -> C6, ~440ms)
    private static AudioClip GalibiyetAkoruUret()
    {
        float sure = 0.44f;
        int ornekSayisi = Mathf.RoundToInt(OrneklemeHizi * sure);
        float[] veri = new float[ornekSayisi];

        float[] notalar = { 523.25f, 659.25f, 783.99f, 1046.50f };
        float[] baslangiclar = { 0.00f, 0.07f, 0.14f, 0.21f };

        for (int i = 0; i < ornekSayisi; i++)
        {
            float t = (float)i / OrneklemeHizi;
            float toplam = 0f;

            for (int n = 0; n < notalar.Length; n++)
            {
                float yerelT = t - baslangiclar[n];
                if (yerelT < 0f)
                {
                    continue;
                }

                float zarf = Mathf.Min(1f, yerelT / 0.012f) * Mathf.Exp(-yerelT * 7.5f);
                float temel = Mathf.Sin(2f * Mathf.PI * notalar[n] * yerelT);
                float harmonik = Mathf.Sin(2f * Mathf.PI * notalar[n] * 2f * yerelT) * 0.22f;
                toplam += (temel + harmonik) * zarf * 0.32f;
            }

            veri[i] = Mathf.Clamp(toplam, -1f, 1f);
        }

        AudioClip klip = AudioClip.Create("Prosedurel_Galibiyet", ornekSayisi, 1, OrneklemeHizi, false);
        klip.SetData(veri, 0);
        return klip;
    }

    // Tok uyarı / mağlubiyet sesi (alçalan çift bas tonu, ~380ms)
    private static AudioClip UyariSesiUret()
    {
        float sure = 0.38f;
        int ornekSayisi = Mathf.RoundToInt(OrneklemeHizi * sure);
        float[] veri = new float[ornekSayisi];

        for (int i = 0; i < ornekSayisi; i++)
        {
            float t = (float)i / OrneklemeHizi;
            float toplam = 0f;

            // İlk tok darbe (210Hz -> 175Hz)
            float z1 = Mathf.Min(1f, t / 0.01f) * Mathf.Exp(-t * 9.5f);
            float f1 = Mathf.Lerp(215f, 170f, Mathf.Clamp01(t / 0.18f));
            toplam += (Mathf.Sin(2f * Mathf.PI * f1 * t) + Mathf.Sin(2f * Mathf.PI * (f1 * 0.5f) * t) * 0.45f) * z1 * 0.48f;

            // İkinci alçak darbe (155Hz -> 125Hz)
            float t2 = t - 0.14f;
            if (t2 >= 0f)
            {
                float z2 = Mathf.Min(1f, t2 / 0.01f) * Mathf.Exp(-t2 * 9f);
                float f2 = Mathf.Lerp(155f, 122f, Mathf.Clamp01(t2 / 0.22f));
                toplam += (Mathf.Sin(2f * Mathf.PI * f2 * t2) + Mathf.Sin(2f * Mathf.PI * (f2 * 0.5f) * t2) * 0.45f) * z2 * 0.52f;
            }

            veri[i] = Mathf.Clamp(toplam, -1f, 1f);
        }

        AudioClip klip = AudioClip.Create("Prosedurel_Uyari", ornekSayisi, 1, OrneklemeHizi, false);
        klip.SetData(veri, 0);
        return klip;
    }

    // Kısa temiz arayüz tıklama sesi (~45ms)
    private static AudioClip ButonTikSesiUret()
    {
        float sure = 0.045f;
        int ornekSayisi = Mathf.RoundToInt(OrneklemeHizi * sure);
        float[] veri = new float[ornekSayisi];

        for (int i = 0; i < ornekSayisi; i++)
        {
            float t = (float)i / OrneklemeHizi;
            float zarf = Mathf.Min(1f, t / 0.004f) * Mathf.Exp(-t * 70f);
            veri[i] = Mathf.Sin(2f * Mathf.PI * 660f * t) * zarf * 0.5f;
        }

        AudioClip klip = AudioClip.Create("Prosedurel_ButonTik", ornekSayisi, 1, OrneklemeHizi, false);
        klip.SetData(veri, 0);
        return klip;
    }

    // Coşkulu 2.45 saniyelik gol fanfarı + stadyum tribün patlaması
    private static AudioClip GolSesiUret()
    {
        float sure = 2.45f;
        int ornekSayisi = Mathf.RoundToInt(OrneklemeHizi * sure);
        float[] veri = new float[ornekSayisi];

        System.Random rnd = new System.Random(6161);
        float gurultu1 = 0f;
        float gurultu2 = 0f;

        // Çift cümleli coşkulu gol fanfarı (G4-B4-D5-G5 -> B4-D5-G5-B5-G5)
        float[] notalar = { 392.00f, 493.88f, 587.33f, 783.99f, 587.33f, 783.99f, 987.77f, 783.99f };
        float[] baslangiclar = { 0.00f, 0.09f, 0.18f, 0.28f, 0.72f, 0.88f, 1.04f, 1.24f };
        float[] sonumler = { 6.0f, 6.0f, 6.0f, 2.8f, 5.5f, 5.5f, 4.5f, 1.8f };

        for (int i = 0; i < ornekSayisi; i++)
        {
            float t = (float)i / OrneklemeHizi;
            float toplam = 0f;

            for (int n = 0; n < notalar.Length; n++)
            {
                float yerelT = t - baslangiclar[n];
                if (yerelT < 0f) continue;

                float zarf = Mathf.Min(1f, yerelT / 0.016f) * Mathf.Exp(-yerelT * sonumler[n]);
                float f = notalar[n];
                float ton = Mathf.Sin(2f * Mathf.PI * f * yerelT)
                    + Mathf.Sin(2f * Mathf.PI * f * 2f * yerelT) * 0.34f
                    + Mathf.Sin(2f * Mathf.PI * f * 3f * yerelT) * 0.14f;
                toplam += ton * zarf * 0.24f;
            }

            // 2.45 saniye boyunca süren stadyum gol uğultusu + ritmik coşku dalgası
            float beyaz = (float)(rnd.NextDouble() * 2.0 - 1.0);
            gurultu1 = Mathf.Lerp(gurultu1, beyaz, 0.14f);
            gurultu2 = Mathf.Lerp(gurultu2, gurultu1, 0.04f);
            float tribunu = gurultu1 - gurultu2;

            float girisCikis = Mathf.Min(1f, t / 0.08f) * Mathf.Min(1f, (sure - t) / 0.45f);
            float ritim = 0.78f + 0.22f * Mathf.Pow(Mathf.Abs(Mathf.Sin(2f * Mathf.PI * 2.8f * t)), 2f);
            toplam += tribunu * girisCikis * ritim * 0.85f;

            veri[i] = Mathf.Clamp(toplam, -0.95f, 0.95f);
        }

        AudioClip klip = AudioClip.Create("Prosedurel_Gol", ornekSayisi, 1, OrneklemeHizi, false);
        klip.SetData(veri, 0);
        return klip;
    }

    // 61. Dakika Papara Park tribün coşku + ritmik alkış dalgası (~850ms)
    private static AudioClip TribunCoskuSesiUret()
    {
        float sure = 0.85f;
        int ornekSayisi = Mathf.RoundToInt(OrneklemeHizi * sure);
        float[] veri = new float[ornekSayisi];

        System.Random rnd = new System.Random(61061);
        float f1 = 0f;
        float f2 = 0f;

        for (int i = 0; i < ornekSayisi; i++)
        {
            float t = (float)i / OrneklemeHizi;
            float oran = (float)i / ornekSayisi;

            float beyaz = (float)(rnd.NextDouble() * 2.0 - 1.0);
            f1 = Mathf.Lerp(f1, beyaz, 0.16f);
            f2 = Mathf.Lerp(f2, f1, 0.05f);
            float bant = f1 - f2;

            // Yükselip inen stadyum tezahürat dalgası + ritmik 3 alkış vurgusu
            float anaZarf = Mathf.Sin(oran * Mathf.PI);
            float ritim = 0.65f + 0.35f * Mathf.Pow(Mathf.Abs(Mathf.Sin(2f * Mathf.PI * 3.5f * t)), 3f);

            // Hafif tribün kornası / koro armonisi (A3 + E4)
            float koro = (Mathf.Sin(2f * Mathf.PI * 220f * t) * 0.12f + Mathf.Sin(2f * Mathf.PI * 329.63f * t) * 0.10f) * anaZarf;

            veri[i] = Mathf.Clamp((bant * anaZarf * ritim * 1.15f) + koro, -0.95f, 0.95f);
        }

        AudioClip klip = AudioClip.Create("Prosedurel_Tribun61", ornekSayisi, 1, OrneklemeHizi, false);
        klip.SetData(veri, 0);
        return klip;
    }
}
