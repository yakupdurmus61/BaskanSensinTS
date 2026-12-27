using System;
using System.Collections.Generic;
using UnityEngine;

public enum TeknikDirektorTuru
{
    Yok = 0,
    HucumcuHoca = 1,
    AltyapiciHoca = 2,
    EfsaneHoca = 3
}

[Serializable]
public class TakimBilgisi
{
    public string ad;
    public int guc;
    public int oynanan;
    public int galibiyet;
    public int beraberlik;
    public int maglubiyet;
    public int atilanGol;
    public int yenilenGol;
    public int puan;

    public int Averaj => atilanGol - yenilenGol;

    public TakimBilgisi()
    {
    }

    public TakimBilgisi(string ad, int guc)
    {
        this.ad = ad;
        this.guc = guc;
    }

    public TakimBilgisi Kopyala()
    {
        return new TakimBilgisi
        {
            ad = ad,
            guc = guc,
            oynanan = oynanan,
            galibiyet = galibiyet,
            beraberlik = beraberlik,
            maglubiyet = maglubiyet,
            atilanGol = atilanGol,
            yenilenGol = yenilenGol,
            puan = puan
        };
    }

    public void IstatistikleriSifirla()
    {
        oynanan = 0;
        galibiyet = 0;
        beraberlik = 0;
        maglubiyet = 0;
        atilanGol = 0;
        yenilenGol = 0;
        puan = 0;
    }
}

[Serializable]
public struct FiksturMaci
{
    public int evSahibiIndeks;
    public int deplasmanIndeks;
    public bool evSahibiMi;
}

[Serializable]
public class FiksturHaftasi
{
    public List<FiksturMaci> maclar = new List<FiksturMaci>();
}

[Serializable]
public class KupaRakipKaydi
{
    public string rakipAdi;
    public int rakipGucu;
    public bool evSahibiMi;
    public string turAdi;
}

[Serializable]
public class LigKayitVerisi
{
    public List<TakimBilgisi> takimlar = new List<TakimBilgisi>();
    public List<FiksturHaftasi> fikstur = new List<FiksturHaftasi>();
    public List<KupaRakipKaydi> turkiyeKupasiProgrami = new List<KupaRakipKaydi>();
    public int trabzonIndeks;
    public int mevcutLigHaftasi;
    public bool avrupaMaciSirada;
    public int oynananAvrupaMaci;
    public int avrupaGrupPuani;
    public int avrupaGalibiyet;
    public int avrupaBeraberlik;
    public int avrupaMaglubiyet;
    public bool avrupadanElendi;
    public bool avrupaSampiyonuOldu;
    public bool avrupaFinaliOynadi;
    public bool avrupaCeyrekOynadi;
    public bool turkiyeKupasiSirada;
    public int oynananTurkiyeKupasiMaci;
    public bool turkiyeKupasindanElendi;
    public bool turkiyeKupasiSampiyonuOldu;
    public bool turkiyeKupasiFinaliOynadi;
    public bool sezonBitti;
}

public struct SiradakiMacBilgisi
{
    public int ligHaftasi;
    public bool avrupaMaciMi;
    public bool turkiyeKupasiMi;
    public bool derbiMi;
    public bool evSahibiMi;
    public bool elemeTuruMu;
    public string turnuvaEtiketi;
    public string rakipAdi;
    public int rakipGucu;
}

public struct MacSimulasyonSonucu
{
    public SiradakiMacBilgisi macBilgisi;
    public int trabzonGol;
    public int rakipGol;
    public bool galibiyet;
    public bool beraberlik;
    public bool penaltiOynandi;
    public bool penaltiKazandi;
    public bool turkiyeKupasiKazanildi;
    public bool avrupaKupasiKazanildi;
    public string sonucBasligi;
    public string skorMetni;
    public string puanOzeti;
    public int taraftarEtkisi;
    public int moralEtkisi;
    public int yonetimEtkisi;
}

public class LigYoneticisi : MonoBehaviour
{
    public const string TrabzonsporAdi = "Trabzonspor";
    public const int ToplamLigHaftasi = 34;
    public const int VarsayilanKadroGucu = 75;

    private const float StatEtkiCarpani = 0.36f;
    private const float PaparaParkTabanBonus = 3f;
    private const float PaparaParkTaraftarBonusu = 0.04f;
    private const float DeplasmanRakipAvantaji = 3f;

    private readonly List<TakimBilgisi> takimlar = new List<TakimBilgisi>();
    private readonly List<FiksturHaftasi> fikstur = new List<FiksturHaftasi>();
    private readonly List<TakimBilgisi> siraliTablo = new List<TakimBilgisi>();

    private readonly List<(string ad, int guc, bool evSahibiMi, string turAdi, bool eleme)> avrupaProgrami =
        new List<(string ad, int guc, bool evSahibiMi, string turAdi, bool eleme)>();

    private readonly List<KupaRakipKaydi> turkiyeKupasiProgrami = new List<KupaRakipKaydi>();

    private int trabzonIndeks;
    private int mevcutLigHaftasi = 1;
    private bool avrupaMaciSirada;
    private int oynananAvrupaMaci;
    private int avrupaGrupPuani;
    private int avrupaGalibiyet;
    private int avrupaBeraberlik;
    private int avrupaMaglubiyet;
    private bool avrupadanElendi;
    private bool avrupaSampiyonuOldu;
    private bool avrupaFinaliOynadi;
    private bool avrupaCeyrekOynadi;

    private bool turkiyeKupasiSirada;
    private int oynananTurkiyeKupasiMaci;
    private bool turkiyeKupasindanElendi;
    private bool turkiyeKupasiSampiyonuOldu;
    private bool turkiyeKupasiFinaliOynadi;

    private bool sezonBitti;

    public int MevcutLigHaftasi => mevcutLigHaftasi;
    public bool SezonBittiMi => sezonBitti;
    public bool AvrupaMaciSiradaMi => avrupaMaciSirada;
    public bool TurkiyeKupasiSiradaMi => turkiyeKupasiSirada;
    public bool OzelKupaMaciSiradaMi => avrupaMaciSirada || turkiyeKupasiSirada;
    public int AvrupaGrupPuani => avrupaGrupPuani;
    public int OynananAvrupaMaci => oynananAvrupaMaci;
    public bool AvrupaSampiyonuOldu => avrupaSampiyonuOldu;
    public bool TurkiyeKupasiSampiyonuOldu => turkiyeKupasiSampiyonuOldu;
    public IReadOnlyList<TakimBilgisi> PuanTablosu => siraliTablo;

    private void Awake()
    {
        if (takimlar.Count == 0)
        {
            YeniSezonBaslat(VarsayilanKadroGucu);
        }
    }

    public void YeniSezonBaslat(int trabzonKadroGucu = VarsayilanKadroGucu)
    {
        mevcutLigHaftasi = 1;
        avrupaMaciSirada = false;
        oynananAvrupaMaci = 0;
        avrupaGrupPuani = 0;
        avrupaGalibiyet = 0;
        avrupaBeraberlik = 0;
        avrupaMaglubiyet = 0;
        avrupadanElendi = false;
        avrupaSampiyonuOldu = false;
        avrupaFinaliOynadi = false;
        avrupaCeyrekOynadi = false;

        turkiyeKupasiSirada = false;
        oynananTurkiyeKupasiMaci = 0;
        turkiyeKupasindanElendi = false;
        turkiyeKupasiSampiyonuOldu = false;
        turkiyeKupasiFinaliOynadi = false;

        sezonBitti = false;

        TakimlariOlustur(trabzonKadroGucu);
        FiksturuOlustur();
        AvrupaPrograminiOlustur();
        TurkiyeKupasiPrograminiOlustur();
        TabloyuSirala();
    }

    public void TrabzonKadroGucunuSenkronizeEt(int kadroGucu)
    {
        if (takimlar.Count > trabzonIndeks)
        {
            takimlar[trabzonIndeks].guc = kadroGucu;
        }
    }

    public LigKayitVerisi KayitOlustur()
    {
        LigKayitVerisi veri = new LigKayitVerisi
        {
            trabzonIndeks = trabzonIndeks,
            mevcutLigHaftasi = mevcutLigHaftasi,
            avrupaMaciSirada = avrupaMaciSirada,
            oynananAvrupaMaci = oynananAvrupaMaci,
            avrupaGrupPuani = avrupaGrupPuani,
            avrupaGalibiyet = avrupaGalibiyet,
            avrupaBeraberlik = avrupaBeraberlik,
            avrupaMaglubiyet = avrupaMaglubiyet,
            avrupadanElendi = avrupadanElendi,
            avrupaSampiyonuOldu = avrupaSampiyonuOldu,
            avrupaFinaliOynadi = avrupaFinaliOynadi,
            avrupaCeyrekOynadi = avrupaCeyrekOynadi,
            turkiyeKupasiSirada = turkiyeKupasiSirada,
            oynananTurkiyeKupasiMaci = oynananTurkiyeKupasiMaci,
            turkiyeKupasindanElendi = turkiyeKupasindanElendi,
            turkiyeKupasiSampiyonuOldu = turkiyeKupasiSampiyonuOldu,
            turkiyeKupasiFinaliOynadi = turkiyeKupasiFinaliOynadi,
            sezonBitti = sezonBitti
        };

        for (int i = 0; i < takimlar.Count; i++)
        {
            veri.takimlar.Add(takimlar[i].Kopyala());
        }

        for (int h = 0; h < fikstur.Count; h++)
        {
            FiksturHaftasi kopyaHafta = new FiksturHaftasi();
            kopyaHafta.maclar.AddRange(fikstur[h].maclar);
            veri.fikstur.Add(kopyaHafta);
        }

        for (int k = 0; k < turkiyeKupasiProgrami.Count; k++)
        {
            KupaRakipKaydi r = turkiyeKupasiProgrami[k];
            veri.turkiyeKupasiProgrami.Add(new KupaRakipKaydi
            {
                rakipAdi = r.rakipAdi,
                rakipGucu = r.rakipGucu,
                evSahibiMi = r.evSahibiMi,
                turAdi = r.turAdi
            });
        }

        return veri;
    }

    public bool KayitYukle(LigKayitVerisi veri, int trabzonKadroGucu)
    {
        if (veri == null || veri.takimlar == null || veri.takimlar.Count == 0 || veri.fikstur == null || veri.fikstur.Count == 0)
        {
            return false;
        }

        takimlar.Clear();
        for (int i = 0; i < veri.takimlar.Count; i++)
        {
            TakimBilgisi yuklenen = veri.takimlar[i].Kopyala();
            yuklenen.guc = yuklenen.ad == TrabzonsporAdi
                ? trabzonKadroGucu
                : VarsayilanTakimGucunuGetir(yuklenen.ad, yuklenen.guc);
            takimlar.Add(yuklenen);
        }

        fikstur.Clear();
        for (int h = 0; h < veri.fikstur.Count; h++)
        {
            FiksturHaftasi hafta = new FiksturHaftasi();
            if (veri.fikstur[h] != null && veri.fikstur[h].maclar != null)
            {
                hafta.maclar.AddRange(veri.fikstur[h].maclar);
            }
            fikstur.Add(hafta);
        }

        trabzonIndeks = Mathf.Clamp(veri.trabzonIndeks, 0, takimlar.Count - 1);
        mevcutLigHaftasi = Mathf.Clamp(veri.mevcutLigHaftasi, 1, ToplamLigHaftasi + 1);
        avrupaMaciSirada = veri.avrupaMaciSirada;
        oynananAvrupaMaci = veri.oynananAvrupaMaci;
        avrupaGrupPuani = veri.avrupaGrupPuani;
        avrupaGalibiyet = veri.avrupaGalibiyet;
        avrupaBeraberlik = veri.avrupaBeraberlik;
        avrupaMaglubiyet = veri.avrupaMaglubiyet;
        avrupadanElendi = veri.avrupadanElendi;
        avrupaSampiyonuOldu = veri.avrupaSampiyonuOldu;
        avrupaFinaliOynadi = veri.avrupaFinaliOynadi;
        avrupaCeyrekOynadi = veri.avrupaCeyrekOynadi;

        turkiyeKupasiSirada = veri.turkiyeKupasiSirada;
        oynananTurkiyeKupasiMaci = veri.oynananTurkiyeKupasiMaci;
        turkiyeKupasindanElendi = veri.turkiyeKupasindanElendi;
        turkiyeKupasiSampiyonuOldu = veri.turkiyeKupasiSampiyonuOldu;
        turkiyeKupasiFinaliOynadi = veri.turkiyeKupasiFinaliOynadi;

        sezonBitti = veri.sezonBitti;

        AvrupaPrograminiOlustur();
        turkiyeKupasiProgrami.Clear();
        if (veri.turkiyeKupasiProgrami != null && veri.turkiyeKupasiProgrami.Count > 0)
        {
            turkiyeKupasiProgrami.AddRange(veri.turkiyeKupasiProgrami);
        }
        else
        {
            TurkiyeKupasiPrograminiOlustur();
        }

        TabloyuSirala();
        return true;
    }

    public SiradakiMacBilgisi SiradakiMaciGetir()
    {
        if (avrupaMaciSirada && oynananAvrupaMaci < avrupaProgrami.Count)
        {
            var avrupa = avrupaProgrami[oynananAvrupaMaci];
            return new SiradakiMacBilgisi
            {
                ligHaftasi = Mathf.Clamp(mevcutLigHaftasi - 1, 1, ToplamLigHaftasi),
                avrupaMaciMi = true,
                turkiyeKupasiMi = false,
                derbiMi = false,
                evSahibiMi = avrupa.evSahibiMi,
                elemeTuruMu = avrupa.eleme,
                turnuvaEtiketi = "AVRUPA KUPASI • " + avrupa.turAdi,
                rakipAdi = avrupa.ad,
                rakipGucu = avrupa.guc
            };
        }

        if (turkiyeKupasiSirada && oynananTurkiyeKupasiMaci < turkiyeKupasiProgrami.Count)
        {
            KupaRakipKaydi kupa = turkiyeKupasiProgrami[oynananTurkiyeKupasiMaci];
            return new SiradakiMacBilgisi
            {
                ligHaftasi = Mathf.Clamp(mevcutLigHaftasi - 1, 1, ToplamLigHaftasi),
                avrupaMaciMi = false,
                turkiyeKupasiMi = true,
                derbiMi = DerbiRakibiMi(kupa.rakipAdi),
                evSahibiMi = kupa.evSahibiMi,
                elemeTuruMu = true,
                turnuvaEtiketi = "ZİRAAT TÜRKİYE KUPASI • " + kupa.turAdi,
                rakipAdi = kupa.rakipAdi,
                rakipGucu = kupa.rakipGucu
            };
        }

        int haftaIndeks = Mathf.Clamp(mevcutLigHaftasi - 1, 0, fikstur.Count - 1);
        List<FiksturMaci> haftaMaclari = fikstur[haftaIndeks].maclar;

        for (int i = 0; i < haftaMaclari.Count; i++)
        {
            FiksturMaci mac = haftaMaclari[i];
            if (mac.evSahibiIndeks == trabzonIndeks || mac.deplasmanIndeks == trabzonIndeks)
            {
                bool evSahibi = mac.evSahibiMi;
                int rakipIdx = evSahibi ? mac.deplasmanIndeks : mac.evSahibiIndeks;
                TakimBilgisi rakip = takimlar[rakipIdx];
                bool derbi = DerbiRakibiMi(rakip.ad);

                return new SiradakiMacBilgisi
                {
                    ligHaftasi = mevcutLigHaftasi,
                    avrupaMaciMi = false,
                    turkiyeKupasiMi = false,
                    derbiMi = derbi,
                    evSahibiMi = evSahibi,
                    elemeTuruMu = false,
                    turnuvaEtiketi = derbi
                        ? "DERBİ HAFTASI • " + mevcutLigHaftasi + ". HAFTA"
                        : "SÜPER LİG • " + mevcutLigHaftasi + ". HAFTA",
                    rakipAdi = rakip.ad,
                    rakipGucu = rakip.guc
                };
            }
        }

        return default;
    }

    public MacSimulasyonSonucu SiradakiMaciSimuleEt(
        int kadroGucu,
        int taraftar,
        int kasa,
        int moral,
        int yonetim,
        TeknikDirektorTuru hoca = TeknikDirektorTuru.Yok,
        float ekstraEvBonusu = 0f)
    {
        TrabzonKadroGucunuSenkronizeEt(kadroGucu);
        SiradakiMacBilgisi mac = SiradakiMaciGetir();

        float statSkoru = (moral * 0.4f) + (taraftar * 0.3f) + (yonetim * 0.15f) + (kasa * 0.15f);
        float statFarki = (statSkoru - 50f) * StatEtkiCarpani;
        float evBonusu = mac.evSahibiMi ? (PaparaParkTabanBonus + taraftar * PaparaParkTaraftarBonusu + ekstraEvBonusu) : 0f;
        float efsaneDerbiBonusu = (hoca == TeknikDirektorTuru.EfsaneHoca && mac.derbiMi) ? 3f : 0f;

        float trabzonMacGucu = kadroGucu + statFarki + evBonusu + efsaneDerbiBonusu;
        float rakipEvAvantaji = mac.evSahibiMi ? 0f : DeplasmanRakipAvantaji;
        float rakipMacGucu = mac.rakipGucu + rakipEvAvantaji;

        bool hucumcuHoca = hoca == TeknikDirektorTuru.HucumcuHoca;
        GercekciSkorHesapla(trabzonMacGucu, rakipMacGucu, hucumcuHoca, out int tsGol, out int rakipGol);

        bool penaltiOynandi = false;
        bool penaltiKazandi = false;
        if (mac.elemeTuruMu && tsGol == rakipGol)
        {
            penaltiOynandi = true;
            float penaltiSansi = 0.50f + ((moral - 50f) * 0.004f) + ((kadroGucu - mac.rakipGucu) * 0.005f);
            penaltiKazandi = UnityEngine.Random.value < Mathf.Clamp(penaltiSansi, 0.28f, 0.80f);
        }

        bool galibiyet = tsGol > rakipGol || (penaltiOynandi && penaltiKazandi);
        bool beraberlik = !mac.elemeTuruMu && tsGol == rakipGol;

        MacSimulasyonSonucu sonuc = new MacSimulasyonSonucu
        {
            macBilgisi = mac,
            trabzonGol = tsGol,
            rakipGol = rakipGol,
            galibiyet = galibiyet,
            beraberlik = beraberlik,
            penaltiOynandi = penaltiOynandi,
            penaltiKazandi = penaltiKazandi
        };

        sonuc.skorMetni = mac.evSahibiMi
            ? TrabzonsporAdi + " " + tsGol + " - " + rakipGol + " " + mac.rakipAdi
            : mac.rakipAdi + " " + rakipGol + " - " + tsGol + " " + TrabzonsporAdi;

        if (mac.avrupaMaciMi)
        {
            AvrupaMaciniIsle(mac, ref sonuc);
        }
        else if (mac.turkiyeKupasiMi)
        {
            TurkiyeKupasiMaciniIsle(mac, ref sonuc);
        }
        else
        {
            LigHaftasiniIsle(mac, ref sonuc);
        }

        return sonuc;
    }

    public int TrabzonsporSirasiniGetir()
    {
        for (int i = 0; i < siraliTablo.Count; i++)
        {
            if (siraliTablo[i].ad == TrabzonsporAdi)
            {
                return i + 1;
            }
        }

        return 1;
    }

    public TakimBilgisi TrabzonsporBilgisiGetir()
    {
        return takimlar[trabzonIndeks];
    }

    public string AvrupaDurumMetniGetir()
    {
        if (avrupaSampiyonuOldu) return "Avrupa Şampiyonu!";
        if (avrupaFinaliOynadi) return "Avrupa Finalisti";
        if (avrupadanElendi)
        {
            return avrupaCeyrekOynadi
                ? "Çeyrek Finalde Elendi"
                : "Grupta Elendi (" + avrupaGrupPuani + " P)";
        }
        if (oynananAvrupaMaci == 0) return "Grup (0 P)";
        if (oynananAvrupaMaci < 6) return "Grup " + oynananAvrupaMaci + "/6 (" + avrupaGrupPuani + " P)";
        if (oynananAvrupaMaci == 6) return "Çeyrek Finalde";
        return "Finalde!";
    }

    public string TurkiyeKupasiDurumMetniGetir()
    {
        if (turkiyeKupasiSampiyonuOldu) return "Şampiyon!";
        if (turkiyeKupasiFinaliOynadi) return "Finalist";
        if (turkiyeKupasindanElendi) return "Elendi";

        switch (oynananTurkiyeKupasiMaci)
        {
            case 0: return "Son 16";
            case 1: return "Çeyrek Final";
            case 2: return "Yarı Final";
            default: return "Final";
        }
    }

    public static bool DerbiRakibiMi(string takimAdi)
    {
        return takimAdi == "Fenerbahçe" || takimAdi == "Galatasaray" || takimAdi == "Beşiktaş";
    }

    private void LigHaftasiniIsle(SiradakiMacBilgisi mac, ref MacSimulasyonSonucu sonuc)
    {
        int haftaIndeks = Mathf.Clamp(mevcutLigHaftasi - 1, 0, fikstur.Count - 1);
        List<FiksturMaci> haftaMaclari = fikstur[haftaIndeks].maclar;

        for (int i = 0; i < haftaMaclari.Count; i++)
        {
            FiksturMaci fm = haftaMaclari[i];
            if (fm.evSahibiIndeks == trabzonIndeks || fm.deplasmanIndeks == trabzonIndeks)
            {
                int evGol = mac.evSahibiMi ? sonuc.trabzonGol : sonuc.rakipGol;
                int depGol = mac.evSahibiMi ? sonuc.rakipGol : sonuc.trabzonGol;
                MacSkorunuTabloyaIsle(takimlar[fm.evSahibiIndeks], takimlar[fm.deplasmanIndeks], evGol, depGol);
            }
            else
            {
                TakimBilgisi ev = takimlar[fm.evSahibiIndeks];
                TakimBilgisi dep = takimlar[fm.deplasmanIndeks];
                GercekciSkorHesapla(ev.guc + DeplasmanRakipAvantaji, dep.guc, false, out int evGol, out int depGol);
                MacSkorunuTabloyaIsle(ev, dep, evGol, depGol);
            }
        }

        TabloyuSirala();

        if (sonuc.galibiyet)
        {
            sonuc.sonucBasligi = mac.derbiMi ? "DERBİ ZAFERİ!" : "GALİBİYET!";
            sonuc.puanOzeti = "+3 Puan • Lig Sırası: " + TrabzonsporSirasiniGetir() + ".";
            sonuc.taraftarEtkisi = 4;
            sonuc.moralEtkisi = 5;
            sonuc.yonetimEtkisi = 4;
        }
        else if (sonuc.beraberlik)
        {
            sonuc.sonucBasligi = "BERABERLİK";
            sonuc.puanOzeti = "+1 Puan • Lig Sırası: " + TrabzonsporSirasiniGetir() + ".";
            sonuc.taraftarEtkisi = -1;
            sonuc.moralEtkisi = -1;
            sonuc.yonetimEtkisi = 0;
        }
        else
        {
            sonuc.sonucBasligi = mac.derbiMi ? "DERBİ YENİLGİSİ" : "MAĞLUBİYET";
            sonuc.puanOzeti = "0 Puan • Lig Sırası: " + TrabzonsporSirasiniGetir() + ".";
            sonuc.taraftarEtkisi = -4;
            sonuc.moralEtkisi = -4;
            sonuc.yonetimEtkisi = -3;
        }

        int bitenHafta = mevcutLigHaftasi;
        mevcutLigHaftasi++;

        // Avrupa Kupası (4, 8, 12, 16, 20, 24, 28, 32. haftalar sonrası)
        if (!avrupadanElendi && !avrupaSampiyonuOldu && bitenHafta % 4 == 0 && oynananAvrupaMaci < avrupaProgrami.Count)
        {
            avrupaMaciSirada = true;
        }

        // Ziraat Türkiye Kupası (10, 16, 24 ve 30. haftalar sonrası)
        if (!turkiyeKupasindanElendi && !turkiyeKupasiSampiyonuOldu &&
            (bitenHafta == 10 || bitenHafta == 16 || bitenHafta == 24 || bitenHafta == 30) &&
            oynananTurkiyeKupasiMaci < turkiyeKupasiProgrami.Count)
        {
            turkiyeKupasiSirada = true;
        }

        if (!avrupaMaciSirada && !turkiyeKupasiSirada && mevcutLigHaftasi > ToplamLigHaftasi)
        {
            sezonBitti = true;
        }
    }

    private void AvrupaMaciniIsle(SiradakiMacBilgisi mac, ref MacSimulasyonSonucu sonuc)
    {
        oynananAvrupaMaci++;

        if (!mac.elemeTuruMu)
        {
            if (sonuc.galibiyet)
            {
                avrupaGrupPuani += 3;
                avrupaGalibiyet++;
                sonuc.sonucBasligi = "AVRUPA ZAFERİ!";
                sonuc.puanOzeti = "+3 Avrupa Puanı (Toplam: " + avrupaGrupPuani + " P)";
                sonuc.taraftarEtkisi = 4;
                sonuc.moralEtkisi = 5;
                sonuc.yonetimEtkisi = 4;
            }
            else if (sonuc.beraberlik)
            {
                avrupaGrupPuani += 1;
                avrupaBeraberlik++;
                sonuc.sonucBasligi = "AVRUPA'DA BERABERLİK";
                sonuc.puanOzeti = "+1 Avrupa Puanı (Toplam: " + avrupaGrupPuani + " P)";
                sonuc.taraftarEtkisi = -1;
                sonuc.moralEtkisi = -1;
                sonuc.yonetimEtkisi = 0;
            }
            else
            {
                avrupaMaglubiyet++;
                sonuc.sonucBasligi = "AVRUPA'DA MAĞLUBİYET";
                sonuc.puanOzeti = "0 Avrupa Puanı (Toplam: " + avrupaGrupPuani + " P)";
                sonuc.taraftarEtkisi = -4;
                sonuc.moralEtkisi = -4;
                sonuc.yonetimEtkisi = -3;
            }

            if (oynananAvrupaMaci == 6)
            {
                if (avrupaGrupPuani >= 9)
                {
                    sonuc.puanOzeti += " • ÇEYREK FİNALE ÇIKTIK!";
                }
                else
                {
                    avrupadanElendi = true;
                    sonuc.puanOzeti += " • Gruptan Çıkamadık";
                }
            }
        }
        else
        {
            bool finalMi = oynananAvrupaMaci >= avrupaProgrami.Count;
            if (finalMi) avrupaFinaliOynadi = true;
            else avrupaCeyrekOynadi = true;

            string penaltiNotu = sonuc.penaltiOynandi
                ? (sonuc.penaltiKazandi ? " • Penaltılarla Kazandık (5-4)!" : " • Penaltılarla Kaybettik (3-4)")
                : string.Empty;

            if (sonuc.galibiyet)
            {
                avrupaGalibiyet++;
                if (finalMi)
                {
                    avrupaSampiyonuOldu = true;
                    sonuc.avrupaKupasiKazanildi = true;
                    sonuc.sonucBasligi = "AVRUPA ŞAMPİYONU TRABZONSPOR!";
                    sonuc.puanOzeti = "Tarihi Kupa Trabzon'a Geldi!" + penaltiNotu;
                    sonuc.taraftarEtkisi = 10;
                    sonuc.moralEtkisi = 8;
                    sonuc.yonetimEtkisi = 10;
                }
                else
                {
                    sonuc.sonucBasligi = "AVRUPA FİNALİNDEYİZ!";
                    sonuc.puanOzeti = "Eleme Turunu Geçtik!" + penaltiNotu;
                    sonuc.taraftarEtkisi = 5;
                    sonuc.moralEtkisi = 5;
                    sonuc.yonetimEtkisi = 4;
                }
            }
            else
            {
                avrupaMaglubiyet++;
                avrupadanElendi = true;
                sonuc.sonucBasligi = finalMi ? "AVRUPA FİNALİNDE VEDA" : "AVRUPA'YA VEDA";
                sonuc.puanOzeti = (finalMi ? "Finalde Kaybettik" : "Çeyrek Finalde Elendik") + penaltiNotu;
                sonuc.taraftarEtkisi = -4;
                sonuc.moralEtkisi = -4;
                sonuc.yonetimEtkisi = -3;
            }
        }

        avrupaMaciSirada = false;
        if (!turkiyeKupasiSirada && mevcutLigHaftasi > ToplamLigHaftasi)
        {
            sezonBitti = true;
        }
    }

    private void TurkiyeKupasiMaciniIsle(SiradakiMacBilgisi mac, ref MacSimulasyonSonucu sonuc)
    {
        oynananTurkiyeKupasiMaci++;
        bool finalMi = oynananTurkiyeKupasiMaci >= turkiyeKupasiProgrami.Count;

        if (finalMi)
        {
            turkiyeKupasiFinaliOynadi = true;
        }

        string penaltiNotu = sonuc.penaltiOynandi
            ? (sonuc.penaltiKazandi ? " • Penaltılarla Kazandık (5-4)!" : " • Penaltılarla Kaybettik (3-4)")
            : string.Empty;

        if (sonuc.galibiyet)
        {
            if (finalMi)
            {
                turkiyeKupasiSampiyonuOldu = true;
                sonuc.turkiyeKupasiKazanildi = true;
                sonuc.sonucBasligi = "TÜRKİYE KUPASI ŞAMPİYONU!";
                sonuc.puanOzeti = "Ziraat Türkiye Kupası Müzeye Girdi!" + penaltiNotu;
                sonuc.taraftarEtkisi = 10;
                sonuc.moralEtkisi = 8;
                sonuc.yonetimEtkisi = 10;
            }
            else
            {
                string sonrakiTur = oynananTurkiyeKupasiMaci == 1 ? "Çeyrek Finale"
                    : (oynananTurkiyeKupasiMaci == 2 ? "Yarı Finale" : "FİNALE");
                sonuc.sonucBasligi = "KUPADA TUR ATLADIK!";
                sonuc.puanOzeti = "Türkiye Kupası'nda " + sonrakiTur + " Yükseldik!" + penaltiNotu;
                sonuc.taraftarEtkisi = 5;
                sonuc.moralEtkisi = 5;
                sonuc.yonetimEtkisi = 4;
            }
        }
        else
        {
            turkiyeKupasindanElendi = true;
            sonuc.sonucBasligi = finalMi ? "KUPA FİNALİNDE VEDA" : "TÜRKİYE KUPASI'NA VEDA";
            sonuc.puanOzeti = (finalMi ? "Finalde Kupayı Kaybettik" : "Kupadan Elendik") + penaltiNotu;
            sonuc.taraftarEtkisi = -4;
            sonuc.moralEtkisi = -4;
            sonuc.yonetimEtkisi = -3;
        }

        turkiyeKupasiSirada = false;
        if (!avrupaMaciSirada && mevcutLigHaftasi > ToplamLigHaftasi)
        {
            sezonBitti = true;
        }
    }

    private void TakimlariOlustur(int trabzonKadroGucu)
    {
        takimlar.Clear();
        takimlar.Add(new TakimBilgisi(TrabzonsporAdi, trabzonKadroGucu));
        takimlar.Add(new TakimBilgisi("Galatasaray", 83));
        takimlar.Add(new TakimBilgisi("Fenerbahçe", 82));
        takimlar.Add(new TakimBilgisi("Beşiktaş", 79));
        takimlar.Add(new TakimBilgisi("Başakşehir", 75));
        takimlar.Add(new TakimBilgisi("Samsunspor", 73));
        takimlar.Add(new TakimBilgisi("Göztepe", 72));
        takimlar.Add(new TakimBilgisi("Eyüpspor", 71));
        takimlar.Add(new TakimBilgisi("Kasımpaşa", 70));
        takimlar.Add(new TakimBilgisi("Konyaspor", 70));
        takimlar.Add(new TakimBilgisi("Antalyaspor", 69));
        takimlar.Add(new TakimBilgisi("Rizespor", 69));
        takimlar.Add(new TakimBilgisi("Alanyaspor", 68));
        takimlar.Add(new TakimBilgisi("Gaziantep FK", 68));
        takimlar.Add(new TakimBilgisi("Kayserispor", 67));
        takimlar.Add(new TakimBilgisi("Sivasspor", 67));
        takimlar.Add(new TakimBilgisi("Bodrum FK", 65));
        takimlar.Add(new TakimBilgisi("Adana Demirspor", 64));

        trabzonIndeks = 0;
    }

    private static int VarsayilanTakimGucunuGetir(string ad, int yedek)
    {
        switch (ad)
        {
            case TrabzonsporAdi: return VarsayilanKadroGucu;
            case "Galatasaray": return 83;
            case "Fenerbahçe": return 82;
            case "Beşiktaş": return 79;
            case "Başakşehir": return 75;
            case "Samsunspor": return 73;
            case "Göztepe": return 72;
            case "Eyüpspor": return 71;
            case "Kasımpaşa": return 70;
            case "Konyaspor": return 70;
            case "Antalyaspor": return 69;
            case "Rizespor": return 69;
            case "Alanyaspor": return 68;
            case "Gaziantep FK": return 68;
            case "Kayserispor": return 67;
            case "Sivasspor": return 67;
            case "Bodrum FK": return 65;
            case "Adana Demirspor": return 64;
            default: return yedek;
        }
    }

    private void TurkiyeKupasiPrograminiOlustur()
    {
        turkiyeKupasiProgrami.Clear();

        // Turlara göre giderek zorlaşan gerçekçi Süper Lig kupa rakipleri
        List<TakimBilgisi> altOrta = new List<TakimBilgisi>();
        List<TakimBilgisi> ustOrta = new List<TakimBilgisi>();
        List<TakimBilgisi> devler = new List<TakimBilgisi>();

        for (int i = 0; i < takimlar.Count; i++)
        {
            if (i == trabzonIndeks) continue;
            TakimBilgisi t = takimlar[i];
            if (t.guc <= 69) altOrta.Add(t);
            else if (t.guc <= 75) ustOrta.Add(t);
            else devler.Add(t);
        }

        TakimBilgisi r1 = altOrta[UnityEngine.Random.Range(0, altOrta.Count)];
        TakimBilgisi r2 = ustOrta[UnityEngine.Random.Range(0, ustOrta.Count)];
        TakimBilgisi r3 = devler[UnityEngine.Random.Range(0, devler.Count)];
        TakimBilgisi r4 = devler[(devler.IndexOf(r3) + 1) % devler.Count];

        turkiyeKupasiProgrami.Add(new KupaRakipKaydi { rakipAdi = r1.ad, rakipGucu = r1.guc, evSahibiMi = true, turAdi = "SON 16 TURU" });
        turkiyeKupasiProgrami.Add(new KupaRakipKaydi { rakipAdi = r2.ad, rakipGucu = r2.guc, evSahibiMi = false, turAdi = "ÇEYREK FİNAL" });
        turkiyeKupasiProgrami.Add(new KupaRakipKaydi { rakipAdi = r3.ad, rakipGucu = r3.guc, evSahibiMi = true, turAdi = "YARI FİNAL" });
        turkiyeKupasiProgrami.Add(new KupaRakipKaydi { rakipAdi = r4.ad, rakipGucu = r4.guc, evSahibiMi = false, turAdi = "BÜYÜK FİNAL" });
    }

    private void FiksturuOlustur()
    {
        fikstur.Clear();
        int n = takimlar.Count;

        List<int> sira = new List<int>(n);
        sira.Add(trabzonIndeks);

        List<int> rakipler = new List<int>(n - 1);
        for (int i = 0; i < n; i++)
        {
            if (i != trabzonIndeks)
            {
                rakipler.Add(i);
            }
        }

        for (int i = rakipler.Count - 1; i > 0; i--)
        {
            int j = UnityEngine.Random.Range(0, i + 1);
            int gecici = rakipler[i];
            rakipler[i] = rakipler[j];
            rakipler[j] = gecici;
        }

        sira.AddRange(rakipler);

        int ilkYariHafta = n - 1;
        List<FiksturHaftasi> ilkYari = new List<FiksturHaftasi>(ilkYariHafta);

        for (int hafta = 0; hafta < ilkYariHafta; hafta++)
        {
            FiksturHaftasi haftaObj = new FiksturHaftasi();

            for (int i = 0; i < n / 2; i++)
            {
                int t1 = sira[i];
                int t2 = sira[n - 1 - i];

                bool ilkTakimEvSahibi = (i == 0)
                    ? (hafta % 2 == 0)
                    : ((i % 2 == 0) ^ (hafta % 2 == 1));

                int evIdx = ilkTakimEvSahibi ? t1 : t2;
                int depIdx = ilkTakimEvSahibi ? t2 : t1;

                haftaObj.maclar.Add(new FiksturMaci
                {
                    evSahibiIndeks = evIdx,
                    deplasmanIndeks = depIdx,
                    evSahibiMi = evIdx == trabzonIndeks
                });
            }

            ilkYari.Add(haftaObj);

            int son = sira[n - 1];
            for (int k = n - 1; k > 1; k--)
            {
                sira[k] = sira[k - 1];
            }
            sira[1] = son;
        }

        for (int h = 0; h < ilkYari.Count; h++)
        {
            fikstur.Add(ilkYari[h]);
        }

        for (int h = 0; h < ilkYari.Count; h++)
        {
            FiksturHaftasi rovans = new FiksturHaftasi();
            List<FiksturMaci> kaynak = ilkYari[h].maclar;
            for (int i = 0; i < kaynak.Count; i++)
            {
                FiksturMaci m = kaynak[i];
                int yeniEv = m.deplasmanIndeks;
                int yeniDep = m.evSahibiIndeks;

                rovans.maclar.Add(new FiksturMaci
                {
                    evSahibiIndeks = yeniEv,
                    deplasmanIndeks = yeniDep,
                    evSahibiMi = yeniEv == trabzonIndeks
                });
            }
            fikstur.Add(rovans);
        }
    }

    private void AvrupaPrograminiOlustur()
    {
        avrupaProgrami.Clear();
        avrupaProgrami.Add(("Anderlecht", 76, true, "GRUP 1. MAÇ", false));
        avrupaProgrami.Add(("Olympiakos", 78, false, "GRUP 2. MAÇ", false));
        avrupaProgrami.Add(("AZ Alkmaar", 77, true, "GRUP 3. MAÇ", false));
        avrupaProgrami.Add(("Lazio", 82, false, "GRUP 4. MAÇ", false));
        avrupaProgrami.Add(("Eintracht Frankfurt", 81, true, "GRUP 5. MAÇ", false));
        avrupaProgrami.Add(("FC Porto", 83, false, "GRUP 6. MAÇ", false));
        avrupaProgrami.Add(("AS Roma", 84, true, "ÇEYREK FİNAL", true));
        avrupaProgrami.Add(("Tottenham Hotspur", 86, false, "AVRUPA FİNALİ", true));
    }

    private void TabloyuSirala()
    {
        siraliTablo.Clear();
        siraliTablo.AddRange(takimlar);
        siraliTablo.Sort((a, b) =>
        {
            int cmp = b.puan.CompareTo(a.puan);
            if (cmp != 0) return cmp;
            cmp = b.Averaj.CompareTo(a.Averaj);
            if (cmp != 0) return cmp;
            cmp = b.atilanGol.CompareTo(a.atilanGol);
            if (cmp != 0) return cmp;
            return string.Compare(a.ad, b.ad, StringComparison.Ordinal);
        });
    }

    private static void MacSkorunuTabloyaIsle(TakimBilgisi ev, TakimBilgisi dep, int evGol, int depGol)
    {
        ev.oynanan++;
        dep.oynanan++;
        ev.atilanGol += evGol;
        ev.yenilenGol += depGol;
        dep.atilanGol += depGol;
        dep.yenilenGol += evGol;

        if (evGol > depGol)
        {
            ev.galibiyet++;
            ev.puan += 3;
            dep.maglubiyet++;
        }
        else if (evGol < depGol)
        {
            dep.galibiyet++;
            dep.puan += 3;
            ev.maglubiyet++;
        }
        else
        {
            ev.beraberlik++;
            dep.beraberlik++;
            ev.puan += 1;
            dep.puan += 1;
        }
    }

    /// <summary>
    /// Kadro gücü farkını gerçekçi yansıtan futbol motoru:
    /// - Büyük güç farklarında (örn. 95 vs 69) favori çok yüksek oranda kazanır ve zayıf takım sürpriz yapsa bile fark atamaz (max 1 fark).
    /// - Hücumcu Hoca: Gol atma şansı +%15, gol yeme riski +%10.
    /// </summary>
    private static void GercekciSkorHesapla(float gucA, float gucB, bool aHucumcuHoca, out int golA, out int golB)
    {
        float hamFark = Mathf.Clamp(gucA - gucB, -35f, 35f);
        float gunlukForm = UnityEngine.Random.Range(-5f, 5f);
        float efektifFark = hamFark + gunlukForm;

        float beraberlikSansi = Mathf.Clamp(0.27f - Mathf.Abs(efektifFark) * 0.0075f, 0.06f, 0.27f);
        float aKazanmaOrani = 1f / (1f + Mathf.Exp(-efektifFark / 7.5f));
        float aGalibiyetSansi = (1f - beraberlikSansi) * aKazanmaOrani;

        float zar = UnityEngine.Random.value;

        if (zar < beraberlikSansi)
        {
            float bZar = UnityEngine.Random.value;
            int skor = bZar < 0.28f ? 0 : (bZar < 0.72f ? 1 : (bZar < 0.94f ? 2 : 3));
            golA = skor;
            golB = skor;

            // Hücumcu Hoca: beraberliklerde bile daha gollü maç eğilimi
            if (aHucumcuHoca && UnityEngine.Random.value < 0.15f)
            {
                golA++;
                if (UnityEngine.Random.value < 0.10f)
                {
                    golB++;
                }
            }
            return;
        }

        bool aKazandi = zar < (beraberlikSansi + aGalibiyetSansi);
        float kazananGercekAvantaji = aKazandi ? hamFark : -hamFark;

        int golFarki = 1;
        // Sürpriz galibiyet yapan çok daha zayıf bir takım (avantaj < -6) fark atamaz; en fazla 1 farkla (1-0, 2-1) kazanır!
        if (kazananGercekAvantaji >= -6f)
        {
            float pozitifAvantaj = Mathf.Max(0f, kazananGercekAvantaji);
            float ikiGolSansi = Mathf.Clamp(0.16f + pozitifAvantaj * 0.014f, 0.10f, 0.48f);
            float ucGolSansi = Mathf.Clamp(-0.02f + pozitifAvantaj * 0.010f, 0.00f, 0.24f);
            float dortGolSansi = pozitifAvantaj >= 18f ? 0.09f : 0f;

            float farkZar = UnityEngine.Random.value;
            if (farkZar < dortGolSansi) golFarki = 4;
            else if (farkZar < dortGolSansi + ucGolSansi) golFarki = 3;
            else if (farkZar < dortGolSansi + ucGolSansi + ikiGolSansi) golFarki = 2;
        }

        float yenilenZar = UnityEngine.Random.value;
        int yenilenGol = yenilenZar < 0.56f ? 0 : (yenilenZar < 0.90f ? 1 : 2);
        if (golFarki >= 3 && yenilenGol > 1)
        {
            yenilenGol = 1;
        }

        int kazananGol = yenilenGol + golFarki;

        if (aKazandi)
        {
            golA = kazananGol;
            golB = yenilenGol;
        }
        else
        {
            golA = yenilenGol;
            golB = kazananGol;
        }

        // Hücumcu Hoca etkisi: Gol atma şansı +%15, gol yeme riski +%10
        if (aHucumcuHoca)
        {
            if (UnityEngine.Random.value < 0.15f)
            {
                golA++;
            }

            if (UnityEngine.Random.value < 0.10f)
            {
                golB++;
            }
        }
    }
}
