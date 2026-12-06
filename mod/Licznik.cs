using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using ColossalFramework;
using ColossalFramework.IO;
using ColossalFramework.Packaging;
using ColossalFramework.UI;
using UnityEngine;

namespace Autozapis
{
    // Odlicza czas gry na głównym wątku (Update) i w odpowiedniej chwili prosi grę o autozapis.
    // Każdy błąd = pominięty zapis + wpis w logu, nigdy wyjątek do gry.
    internal sealed class Licznik : MonoBehaviour
    {
        static GameObject obiekt;
        float czas;          // sekundy gry od ostatniego zapisu
        string oczekiwany;   // ścieżka zapisu w toku (null = brak)
        bool widzialemZapis; // SavePanel.isSaving było true dla naszego zapisu
        float start;         // czas rozpoczęcia zapisu (Time.realtimeSinceStartup)
        DateTime przedZapisem;
        int bledy;
        bool mojaPauza;      // pauzę na czas zapisu założył mod

        internal static void Utworz()
        {
            try
            {
                if (obiekt != null) return;
                obiekt = new GameObject("NerdTV_Autozapis");
                obiekt.AddComponent<Licznik>();
                Log.Info("licznik uruchomiony: co " + Ustawienia.MinutyOk + " min, sloty " + Ustawienia.SlotyOk);
            }
            catch (Exception e) { Log.Blad("utwórz licznik", e); }
        }

        internal static void Usun()
        {
            try { if (obiekt != null) UnityEngine.Object.Destroy(obiekt); } catch { }
            obiekt = null;
        }

        void Update()
        {
            try
            {
                Komunikat.Tick();
                if (oczekiwany != null) { Pilnuj(); return; }
                if (!WGrze()) return;
                if (!(Ustawienia.Pauza.value && Pauza())) czas += Time.unscaledDeltaTime;
                if (czas < Odstep) return;
                var panel = Panel();
                if (panel == null) return; // spróbujemy w kolejnej klatce
                Zapisz(panel);
            }
            catch (Exception e)
            {
                czas = 0f; oczekiwany = null; Wznow();
                if (bledy++ < 20) Log.Blad("licznik", e);
            }
        }

        // Odstęp w sekundach. Plik Autozapis_test.txt (liczba sekund) skraca go – tylko do testów, gracz go nie ma.
        static float testOdstep = -1f;
        static float Odstep
        {
            get
            {
                if (testOdstep < 0f)
                {
                    testOdstep = 0f;
                    try
                    {
                        var p = Path.Combine(DataLocation.localApplicationData, "Autozapis_test.txt");
                        if (File.Exists(p) && float.TryParse(File.ReadAllText(p).Trim(), out var s) && s >= 10f) { testOdstep = s; Log.Info("TEST: odstęp " + s + " s"); }
                    }
                    catch { }
                }
                return testOdstep > 0f ? testOdstep : Ustawienia.MinutyOk * 60f;
            }
        }

        static bool WGrze()
        {
            if (!Singleton<LoadingManager>.exists || !Singleton<ToolManager>.exists || !Singleton<SimulationManager>.exists) return false;
            var lm = Singleton<LoadingManager>.instance;
            if (!lm.m_loadingComplete || lm.m_currentlyLoading) return false;
            var p = Singleton<ToolManager>.instance.m_properties;
            return p != null && p.m_mode == ItemClass.Availability.Game;
        }

        static bool Pauza()
        {
            var s = Singleton<SimulationManager>.instance;
            return s.SimulationPaused || s.ForcedSimulationPaused;
        }

        // Panel zapisu gry, o ile teraz wolno zapisać: nic się nie zapisuje, okna zapisu/wczytania są zamknięte.
        static SavePanel Panel()
        {
            if (SavePanel.isSaving) return null;
            var sp = UIView.library?.Get<SavePanel>("SavePanel");
            if (sp == null || sp.component == null || sp.component.isVisible) return null;
            var lp = UIView.library.Get<LoadPanel>("LoadPanel");
            if (lp != null && lp.component != null && lp.component.isVisible) return null;
            return sp;
        }

        void Zapisz(SavePanel panel)
        {
            czas = 0f;
            var miasto = Singleton<SimulationManager>.instance.m_metaData?.m_CityName;
            var nazwa = Sloty.Nastepny(miasto, out var sciezka);
            if (nazwa == null) return;
            przedZapisem = File.Exists(sciezka) ? File.GetLastWriteTime(sciezka) : DateTime.MinValue;
            oczekiwany = sciezka; widzialemZapis = false; start = Time.realtimeSinceStartup;
            Log.Info("zapis: " + nazwa);
            // Pauza na czas zapisu: zapis w trakcie biegnącej symulacji potrafi uszkodzić plik w dużych miastach.
            mojaPauza = false;
            if (Ustawienia.PauzujZapis.value && !Pauza())
            {
                Singleton<SimulationManager>.instance.SimulationPaused = true;
                mojaPauza = true;
            }
            if (mojaPauza)
                Komunikat.Pokaz(TekstPauzy(), 0f);
            else if (Ustawienia.Komunikat.value) Komunikat.Pokaz(Mod.T("Autozapis: zapisuję…", "Autosave: saving…"), 0f);
            panel.AutoSave(nazwa); // ta sama metoda, której używa wbudowany autozapis gry
            widzialemZapis = SavePanel.isSaving;
            if (!widzialemZapis) Zakoncz(false, "gra nie rozpoczęła zapisu");
        }

        void Pilnuj()
        {
            if (SavePanel.isSaving)
            {
                widzialemZapis = true;
                if (Time.realtimeSinceStartup - start > 600f) Zakoncz(false, "zapis trwa ponad 10 min");
                return;
            }
            bool ok = File.Exists(oczekiwany) && File.GetLastWriteTime(oczekiwany) > przedZapisem;
            Zakoncz(ok, ok ? null : "brak pliku po zapisie");
        }

        void Zakoncz(bool ok, string powod)
        {
            var s = Time.realtimeSinceStartup - start;
            if (ok) Log.Info("zapisano w " + s.ToString("0.0") + " s: " + Path.GetFileName(oczekiwany));
            else Log.Info("zapis pominięty: " + powod);
            bool wznowiono = Wznow();
            var wynik = ok ? Mod.T("Autozapis: zapisano", "Autosave: saved") : Mod.T("Autozapis: pominięto", "Autosave: skipped");
            // Zapis trwa często 2–3 s – za krótko, żeby przeczytać wyjaśnienie pauzy. Gra rusza od razu,
            // a wyjaśnienie zostaje jeszcze 8 s z dopiskiem o wyniku.
            if (wznowiono)
                Komunikat.Pokaz(TekstPauzy() + "\n" + wynik + Mod.T(" – gra wznowiona.", " – game resumed."), 8f);
            else if (Ustawienia.Komunikat.value) Komunikat.Pokaz(wynik, 4f);
            else Komunikat.Ukryj();
            oczekiwany = null;
        }

        static string TekstPauzy() =>
            Mod.T("Autozapis: gra wstrzymana na czas zapisu – zapis w trakcie symulacji może uszkodzić plik.\nJeśli to przeszkadza, wyłączysz to w Opcje → " + Mod.Nazwa + ".",
                  "Autosave: game paused while saving – saving during simulation can corrupt the file.\nIf it bothers you, turn it off in Options → " + Mod.Nazwa + ".");

        // Zdejmuje tylko pauzę założoną przez mod.
        bool Wznow()
        {
            if (!mojaPauza) return false;
            mojaPauza = false;
            try { Singleton<SimulationManager>.instance.SimulationPaused = false; return true; }
            catch (Exception e) { Log.Blad("wznowienie", e); return false; }
        }

        void OnDestroy() { Wznow(); Komunikat.Usun(); }
    }

    // Nazwy i pliki slotów. Mod rusza WYŁĄCZNIE pliki „<miasto> – auto N.crp” w folderze zapisów.
    internal static class Sloty
    {
        const string Znacznik = " – auto ";
        static readonly Regex Wzor = new Regex("^(.+) – auto ([1-5])\\.crp$", RegexOptions.IgnoreCase);

        internal static string Baza(string miasto)
        {
            var b = (miasto ?? "").Trim();
            foreach (var c in PathEscaper.kInvalidPathChars) b = b.Replace(c.ToString(), "");
            b = b.Trim();
            if (b.Length > 60) b = b.Substring(0, 60).Trim();
            return b.Length == 0 ? "City" : b;
        }

        static string Sciezka(string nazwa) =>
            Path.Combine(DataLocation.saveLocation, PathUtils.AddExtension(PathEscaper.Escape(nazwa), PackageManager.packageExtension));

        // Pierwszy wolny slot, a gdy wszystkie zajęte – najstarszy.
        internal static string Nastepny(string miasto, out string sciezka)
        {
            var baza = Baza(miasto);
            string wybor = null; sciezka = null;
            var najstarszy = DateTime.MaxValue;
            for (int i = 1; i <= Ustawienia.SlotyOk; i++)
            {
                var n = baza + Znacznik + i;
                var p = Sciezka(n);
                if (!File.Exists(p)) { sciezka = p; return n; }
                var t = File.GetLastWriteTime(p);
                if (t < najstarszy) { najstarszy = t; wybor = n; sciezka = p; }
            }
            return wybor;
        }

        // Kasuje autozapisy miast, których żaden slot nie był zapisany od N dni (nigdy bieżącego miasta).
        internal static void Sprzataj()
        {
            try
            {
                var dir = DataLocation.saveLocation;
                if (!Directory.Exists(dir)) return;
                var biezace = Baza(Singleton<SimulationManager>.instance.m_metaData?.m_CityName);
                var grupy = new Dictionary<string, List<FileInfo>>(StringComparer.OrdinalIgnoreCase);
                foreach (var f in new DirectoryInfo(dir).GetFiles("*.crp", SearchOption.TopDirectoryOnly))
                {
                    var m = Wzor.Match(f.Name);
                    if (!m.Success) continue;
                    var miasto = m.Groups[1].Value;
                    if (!grupy.TryGetValue(miasto, out var l)) grupy[miasto] = l = new List<FileInfo>();
                    l.Add(f);
                }
                var granica = DateTime.Now.AddDays(-Ustawienia.DniOk);
                foreach (var kv in grupy)
                {
                    if (string.Equals(kv.Key, biezace, StringComparison.OrdinalIgnoreCase)) continue;
                    var ost = DateTime.MinValue;
                    foreach (var f in kv.Value) if (f.LastWriteTime > ost) ost = f.LastWriteTime;
                    if (ost >= granica) continue;
                    foreach (var f in kv.Value)
                    {
                        try { f.Delete(); Log.Info("usunięto stary autozapis: " + f.Name); }
                        catch (Exception e) { Log.Blad("usuwanie " + f.Name, e); }
                    }
                }
            }
            catch (Exception e) { Log.Blad("sprzątanie", e); }
        }
    }

    // Mały komunikat w prawym górnym rogu, w zielonym stylu NerdTV.
    internal static class Komunikat
    {
        static UIPanel panel;
        static UILabel napis;
        static UIPanel pasek;
        static float ukryjO; // Time.realtimeSinceStartup; 0 = nie ukrywać samoczynnie

        internal static void Pokaz(string tekst, float naIle)
        {
            try
            {
                if (panel == null)
                {
                    var view = UIView.GetAView();
                    if (view == null) return;
                    panel = view.AddUIComponent(typeof(UIPanel)) as UIPanel;
                    panel.name = "NerdTV_AutozapisKomunikat";
                    panel.backgroundSprite = "GenericPanelWhite";
                    panel.color = new Color32(31, 42, 34, 235);
                    panel.isInteractive = false;
                    napis = panel.AddUIComponent<UILabel>();
                    napis.textColor = new Color32(234, 243, 222, 255);
                    napis.textScale = .85f;
                    pasek = panel.AddUIComponent<UIPanel>();
                    pasek.backgroundSprite = "GenericPanelWhite";
                    pasek.color = new Color32(59, 109, 17, 255);
                    pasek.size = new Vector2(4f, 30f);
                    pasek.relativePosition = Vector3.zero;
                }
                napis.text = tekst;
                var wys = Mathf.Max(30f, napis.height + 12f);
                panel.size = new Vector2(napis.width + 26f, wys);
                napis.relativePosition = new Vector3(14f, (wys - napis.height) / 2f);
                pasek.height = wys;
                var v = panel.GetUIView();
                panel.relativePosition = new Vector3(v.fixedWidth - panel.width - 16f, 64f);
                panel.Show();
                panel.BringToFront();
                ukryjO = naIle > 0f ? Time.realtimeSinceStartup + naIle : 0f;
            }
            catch (Exception e) { Log.Blad("komunikat", e); }
        }

        internal static void Tick()
        {
            if (panel != null && ukryjO > 0f && Time.realtimeSinceStartup > ukryjO) { ukryjO = 0f; Ukryj(); }
        }

        internal static void Ukryj() { try { if (panel != null) panel.Hide(); } catch { } }

        internal static void Usun()
        {
            try { if (panel != null) UnityEngine.Object.Destroy(panel.gameObject); } catch { }
            panel = null; napis = null; pasek = null;
        }
    }
}
