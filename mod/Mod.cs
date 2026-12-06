using System;
using ColossalFramework;
using ColossalFramework.UI;
using ICities;
using UnityEngine;

namespace Autozapis
{
    // Autozapis z rotacją slotów. Bez Harmony, bez zmian w symulacji:
    // zapis idzie przez SavePanel.AutoSave – dokładnie tę samą ścieżkę, której używa wbudowany autozapis gry.
    public sealed class Mod : IUserMod
    {
        internal const string Nazwa = "Rotating AutoSave";
        internal const string Wersja = "1.0.1";
        public string Name => Nazwa + " " + Wersja;
        public string Description => T("Autozapis co X minut do kilku slotów na miasto – najstarszy jest nadpisywany. Nie rusza Twoich zapisów.",
                                       "Autosave every X minutes into a few slots per city – the oldest is overwritten. Never touches your own saves.");

        // Język ustawiony w grze (2 litery: pl, en, de, es, fr, ko, pt, ru, zh) – tylko odczyt, mod nigdy go nie zmienia.
        internal static string Jezyk
        {
            get
            {
                try
                {
                    var j = ColossalFramework.Globalization.LocaleManager.instance.language;
                    return string.IsNullOrEmpty(j) ? "en" : j.Substring(0, Math.Min(2, j.Length)).ToLowerInvariant();
                }
                catch { return "en"; }
            }
        }
        internal static bool PL => Jezyk == "pl";
        // PL i EN w kodzie; pozostałe języki gry z Tlumaczenia.cs (klucz = tekst angielski), brak → angielski.
        internal static string T(string pl, string en) { var j = Jezyk; return j == "pl" ? pl : j == "en" ? en : Tlumaczenia.Daj(en, j); }

        public Mod() { Ustawienia.Przygotuj(); }

        public void OnEnabled()
        {
            Ustawienia.Przygotuj();
            try { Powitanie.PokazWMenu(); } catch (Exception e) { Log.Blad("powitanie", e); }
            // Mod włączony w trakcie gry – od razu startuje licznik.
            try { if (Singleton<LoadingManager>.exists && Singleton<LoadingManager>.instance.m_loadingComplete) Licznik.Utworz(); } catch (Exception e) { Log.Blad("start", e); }
        }

        public void OnDisabled()
        {
            try { Powitanie.Usun(); } catch { }
            Licznik.Usun();
            Komunikat.Usun();
        }

        public void OnSettingsUI(UIHelperBase helper)
        {
            try { OpcjeNerdTV(helper); return; }
            catch (Exception e) { Log.Blad("opcje NerdTV – zwykłe opcje gry", e); }
            OpcjeGry(helper);
        }

        // Strona opcji w zielonym stylu NerdTV (_ModWspolne\WspolneOpcje.cs), układ liczony ręcznie.
        static void OpcjeNerdTV(UIHelperBase helper)
        {
            var s = new NerdTVWspolne.StronaOpcji(helper);
            s.Grupa(T("Autozapis", "Autosave"));
            s.Suwak(T("Co ile minut", "Every how many minutes"), 5f, 60f, 1f, Ustawienia.Minuty.value, v => Min((int)v), v => Ustawienia.Minuty.value = (int)v);
            s.Opis(T("Liczy się tylko czas gry. Zapis idzie tą samą drogą co wbudowany autozapis gry.",
                     "Only playing time counts. Saving uses the same path as the game's built-in autosave."), false);
            s.Suwak(T("Liczba slotów na miasto", "Slots per city"), 1f, 5f, 1f, Ustawienia.Sloty.value, v => ((int)v).ToString(), v => Ustawienia.Sloty.value = (int)v);
            s.Opis(T("Zapisy „<miasto> – auto 1…N”. Gdy wszystkie są zajęte, nadpisywany jest najstarszy – plików nie przybywa.",
                     "Saves named \"<city> – auto 1…N\". When all are used, the oldest is overwritten – no new files pile up."), false);

            s.Grupa(T("Pauza", "Pause"));
            s.Checkbox(T("Wstrzymaj grę na czas autozapisu", "Pause the game while autosaving"), Ustawienia.PauzujZapis.value, v => Ustawienia.PauzujZapis.value = v);
            s.Opis(T("Zalecane. Zapis w trakcie biegnącej symulacji potrafi uszkodzić plik, zwłaszcza w dużych miastach. Mod wstrzymuje grę na kilka sekund zapisu, pokazuje to na ekranie i sam ją wznawia (tylko jeśli to on ją zatrzymał).",
                     "Recommended. Saving while the simulation runs can corrupt the file, especially in big cities. The mod pauses the game for the few seconds of saving, shows it on screen and resumes it by itself (only if it paused it)."));
            s.Checkbox(T("Nie zapisuj, gdy gra stoi na pauzie", "Don't save while the game is paused"), Ustawienia.Pauza.value, v => Ustawienia.Pauza.value = v);
            s.Opis(T("Czas na pauzie nie jest liczony – zapis przyjdzie po wznowieniu gry.",
                     "Paused time is not counted – the save comes after you resume."));
            s.Checkbox(T("Komunikat „Zapisuję… / Zapisano” w rogu ekranu", "\"Saving… / Saved\" notice in the corner"), Ustawienia.Komunikat.value, v => Ustawienia.Komunikat.value = v);

            s.Grupa(T("Sprzątanie", "Cleanup"));
            s.Checkbox(T("Kasuj autozapisy miast nieużywanych od podanej liczby dni", "Delete autosaves of cities not played for the given number of days"), Ustawienia.Kasuj.value, v => Ustawienia.Kasuj.value = v);
            s.Suwak(T("Dni", "Days"), 7f, 180f, 1f, Ustawienia.Dni.value, v => Dni((int)v), v => Ustawienia.Dni.value = (int)v, true);
            s.Opis(T("Domyślnie wyłączone. Kasowane są WYŁĄCZNIE pliki tego moda („– auto N”), sprawdzane przy wczytaniu miasta. Twoich ręcznych zapisów mod nigdy nie rusza.",
                     "Off by default. ONLY this mod's files (\"– auto N\") are deleted, checked when a city loads. Your own saves are never touched."));
            s.Zakoncz();
        }

        // Zapasowe zwykłe opcje gry – gdy strona NerdTV się nie zbuduje.
        static void OpcjeGry(UIHelperBase helper)
        {
            try
            {
                var g = helper.AddGroup(T("Autozapis", "Autosave"));
                UILabel lMin = null, lSlot = null, lDni = null;
                string tMin = T("Co ile minut", "Every how many minutes"), tSlot = T("Liczba slotów na miasto", "Slots per city"), tDni = T("Dni", "Days");
                var s1 = g.AddSlider(tMin, 5f, 60f, 1f, Ustawienia.Minuty.value,
                    v => { Ustawienia.Minuty.value = (int)v; if (lMin != null) lMin.text = tMin + ": " + Min((int)v); }) as UISlider;
                lMin = Wartosc(s1, tMin + ": " + Min(Ustawienia.Minuty.value));
                Opis(g, T("Liczy się tylko czas gry. Zapis idzie tą samą drogą co wbudowany autozapis gry.",
                          "Only playing time counts. Saving uses the same path as the game's built-in autosave."));

                var s2 = g.AddSlider(tSlot, 1f, 5f, 1f, Ustawienia.Sloty.value,
                    v => { Ustawienia.Sloty.value = (int)v; if (lSlot != null) lSlot.text = tSlot + ": " + (int)v; }) as UISlider;
                lSlot = Wartosc(s2, tSlot + ": " + Ustawienia.Sloty.value);
                Opis(g, T("Zapisy „<miasto> – auto 1…N”. Gdy wszystkie są zajęte, nadpisywany jest najstarszy – plików nie przybywa.",
                          "Saves named \"<city> – auto 1…N\". When all are used, the oldest is overwritten – no new files pile up."));

                g.AddCheckbox(T("Nie zapisuj, gdy gra stoi na pauzie", "Don't save while the game is paused"),
                    Ustawienia.Pauza.value, v => Ustawienia.Pauza.value = v);
                Opis(g, T("Czas na pauzie nie jest liczony – zapis przyjdzie po wznowieniu gry.",
                          "Paused time is not counted – the save comes after you resume."), true);

                g.AddCheckbox(T("Wstrzymaj grę na czas autozapisu", "Pause the game while autosaving"),
                    Ustawienia.PauzujZapis.value, v => Ustawienia.PauzujZapis.value = v);
                Opis(g, T("Zalecane. Zapis w trakcie biegnącej symulacji potrafi uszkodzić plik, zwłaszcza w dużych miastach. Mod wstrzymuje grę na kilka sekund zapisu, pokazuje to na ekranie i sam ją wznawia (tylko jeśli to on ją zatrzymał).",
                          "Recommended. Saving while the simulation runs can corrupt the file, especially in big cities. The mod pauses the game for the few seconds of saving, shows it on screen and resumes it by itself (only if it paused it)."), true);

                g.AddCheckbox(T("Komunikat „Zapisuję… / Zapisano” w rogu ekranu", "\"Saving… / Saved\" notice in the corner"),
                    Ustawienia.Komunikat.value, v => Ustawienia.Komunikat.value = v);

                g.AddCheckbox(T("Kasuj autozapisy miast nieużywanych od:", "Delete autosaves of cities not played for:"),
                    Ustawienia.Kasuj.value, v => Ustawienia.Kasuj.value = v);
                var s3 = g.AddSlider(tDni, 7f, 180f, 1f, Ustawienia.Dni.value,
                    v => { Ustawienia.Dni.value = (int)v; if (lDni != null) lDni.text = tDni + ": " + Dni((int)v); }) as UISlider;
                lDni = Wartosc(s3, tDni + ": " + Dni(Ustawienia.Dni.value));
                Opis(g, T("Domyślnie wyłączone. Kasowane są WYŁĄCZNIE pliki tego moda („– auto N”), sprawdzane przy wczytaniu miasta. Twoich ręcznych zapisów mod nigdy nie rusza.",
                          "Off by default. ONLY this mod's files (\"– auto N\") are deleted, checked when a city loads. Your own saves are never touched."));
            }
            catch (Exception e) { Log.Blad("opcje", e); }
        }

        static string Min(int m) => m + " min";
        static string Dni(int d) => d + T(" dni", " days");

        // Wartość suwaka dopisana do jego tytułu („Co ile minut: 15 min”) – nic nie nachodzi na opisy.
        static UILabel Wartosc(UISlider s, string tekst)
        {
            try
            {
                var l = s?.parent?.Find<UILabel>("Label");
                if (l == null) return null;
                l.text = tekst;
                return l;
            }
            catch { return null; }
        }

        // Opis pod pozycją. Pod checkboxem wcięty do poziomu jego napisu; dolny margines oddziela od następnej pozycji.
        static void Opis(UIHelperBase g, string tekst, bool podCheckboxem = false)
        {
            try
            {
                var panel = (g as UIHelper)?.self as UIComponent;
                if (panel == null) return;
                var l = panel.AddUIComponent<UILabel>();
                l.autoSize = false; l.wordWrap = true; l.autoHeight = true;
                l.width = 680f; l.textScale = .8f; l.textColor = new Color32(185, 200, 185, 255);
                l.padding = new RectOffset(podCheckboxem ? 26 : 0, 0, 0, 8);
                l.text = tekst;
            }
            catch { }
        }
    }

    // Ustawienia w pliku ustawień gry (mechanizm Colossal Order) – zmieniane tylko w menu Opcje.
    internal static class Ustawienia
    {
        const string Plik = "NerdTVAutozapis";
        internal static SavedInt Minuty, Sloty, Dni;
        internal static SavedBool Pauza, Komunikat, Kasuj, PauzujZapis;

        internal static void Przygotuj()
        {
            if (Minuty != null) return;
            try
            {
                if (GameSettings.FindSettingsFileByName(Plik) == null)
                    GameSettings.AddSettingsFile(new SettingsFile { fileName = Plik });
            }
            catch (Exception e) { Log.Blad("plik ustawień", e); }
            Minuty = new SavedInt("minuty", Plik, 15, true);
            Sloty = new SavedInt("sloty", Plik, 3, true);
            Dni = new SavedInt("dni", Plik, 30, true);
            Pauza = new SavedBool("pauza", Plik, true, true);
            Komunikat = new SavedBool("komunikat", Plik, true, true);
            Kasuj = new SavedBool("kasuj", Plik, false, true);
            PauzujZapis = new SavedBool("pauzujZapis", Plik, true, true);
        }

        internal static int MinutyOk => Mathf.Clamp(Minuty.value, 5, 60);
        internal static int SlotyOk => Mathf.Clamp(Sloty.value, 1, 5);
        internal static int DniOk => Mathf.Clamp(Dni.value, 7, 180);
    }

    public sealed class Wczytanie : LoadingExtensionBase
    {
        public override void OnLevelLoaded(LoadMode mode)
        {
            try
            {
                if (mode != LoadMode.NewGame && mode != LoadMode.LoadGame && mode != LoadMode.NewGameFromScenario && mode != LoadMode.LoadScenario)
                    return; // edytory – nic nie robimy
                Licznik.Utworz();
                if (Ustawienia.Kasuj.value) Sloty.Sprzataj();
            }
            catch (Exception e) { Log.Blad("po wczytaniu", e); }
        }

        public override void OnLevelUnloading()
        {
            Licznik.Usun();
            Komunikat.Usun();
        }
    }

    internal static class Log
    {
        internal static void Info(string s) => Debug.Log("[Autozapis] " + s);
        internal static void Blad(string gdzie, Exception e) => Debug.Log("[Autozapis] BŁĄD (" + gdzie + "): " + e);
    }
}
