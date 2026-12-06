using System;
using ColossalFramework.UI;
using ICities;
using UnityEngine;

// WSPÓLNA strona opcji modów NerdTV (zielony styl „miejski”).
// Ten sam plik jest wkompilowany w każdy nasz mod – nie edytować kopii w modach osobno.
//
// Strona jest budowana OD ZERA z własnych elementów z ręcznie liczoną pozycją y (bez szablonów gry
// i bez ich autoLayout), więc nic nie nachodzi na siebie. Użycie w OnSettingsUI:
//   var s = new StronaOpcji(helper);
//   s.Grupa("Tytuł"); s.Suwak(...); s.Checkbox(...); s.Opis("...");
//   s.Zakoncz();
// Gdy cokolwiek się nie uda, konstruktor/metoda rzuca wyjątek – mod wtedy buduje zwykłe opcje gry.
namespace NerdTVWspolne
{
    internal sealed class StronaOpcji
    {
        private static readonly Color32 Tlo = new Color32(31, 42, 34, 255);           // #1f2a22
        private static readonly Color32 Ramka = new Color32(59, 109, 17, 255);        // #3b6d11
        private static readonly Color32 Jasny = new Color32(234, 243, 222, 255);      // #eaf3de
        private static readonly Color32 Pasek = new Color32(51, 64, 47, 255);         // #33402f
        private static readonly Color32 Wypelnienie = new Color32(151, 196, 89, 255); // #97c459
        private static readonly Color32 OpisKolor = new Color32(185, 200, 185, 255);
        private static readonly Color32 Najechany = new Color32(200, 230, 160, 255);

        private const string Bialy = "GenericPanelWhite";
        private const float Wciecie = 26f;      // wcięcie napisu checkboxa i opisów
        private const float Pole = 16f;         // bok kwadratu checkboxa
        private const float OdstepWiersza = 10f;
        private const float OdstepPoOpisie = 16f;

        private readonly UIPanel strona;
        private readonly float szer;
        private float y;

        internal StronaOpcji(UIHelperBase helper)
        {
            var kontener = (helper as UIHelper)?.self as UIComponent;
            if (kontener == null) throw new InvalidOperationException("brak strony opcji");
            strona = kontener.AddUIComponent<UIPanel>();
            strona.name = "NerdTV_strona";
            strona.autoLayout = false;
            szer = Mathf.Max(560f, kontener.width - 40f);
            strona.width = szer;
            strona.height = 10f;
        }

        // Pasek nagłówka grupy jak w oknach NerdTV.
        internal void Grupa(string tytul)
        {
            if (y > 0f) y += 8f;
            var pasek = Panel(strona, Ramka, true);
            pasek.relativePosition = new Vector3(0f, y);
            var l = Napis(pasek, tytul, 1.05f, Jasny);
            pasek.size = new Vector2(szer, l.height + 12f);
            l.relativePosition = new Vector3(10f, (pasek.height - l.height) / 2f);
            y += pasek.height + 12f;
        }

        internal void Checkbox(string tekst, bool wartosc, Action<bool> zmiana)
        {
            var wiersz = strona.AddUIComponent<UIPanel>();
            wiersz.relativePosition = new Vector3(0f, y);
            var l = Napis(wiersz, tekst, 1f, Jasny);
            float h = Mathf.Max(l.height, Pole + 4f);
            wiersz.size = new Vector2(szer, h);
            l.relativePosition = new Vector3(Wciecie, (h - l.height) / 2f);

            // Kwadrat na środku wysokości napisu (czcionka ma pusty margines pod literami → 1 px wyżej).
            var ramka = Panel(wiersz, Ramka);
            ramka.size = new Vector2(Pole, Pole);
            ramka.relativePosition = new Vector3(0f, Mathf.Round((h - Pole) / 2f) - 1f);
            var pole = Panel(ramka, Tlo);
            pole.size = new Vector2(Pole - 2f, Pole - 2f);
            pole.relativePosition = new Vector3(1f, 1f);
            var znak = Panel(pole, Wypelnienie);
            znak.size = new Vector2(Pole - 8f, Pole - 8f);
            znak.relativePosition = new Vector3(3f, 3f);
            znak.isVisible = wartosc;

            bool stan = wartosc;
            wiersz.isInteractive = true;
            wiersz.eventClicked += (c, e) =>
            {
                try { stan = !stan; znak.isVisible = stan; zmiana(stan); }
                catch (Exception ex) { Debug.Log("[NerdTV] opcje – checkbox: " + ex.Message); }
            };
            wiersz.eventMouseEnter += (c, e) => l.textColor = Najechany;
            wiersz.eventMouseLeave += (c, e) => l.textColor = Jasny;
            y += h + OdstepWiersza;
        }

        // Tytuł z wartością w jednej linii, pod nim tor suwaka (tor 6 px, zielone wypełnienie, jasny uchwyt).
        internal void Suwak(string tytul, float min, float max, float krok, float wartosc, Func<float, string> format, Action<float> zmiana, bool zWcieciem = false)
        {
            float x = zWcieciem ? Wciecie : 0f;
            var l = Napis(strona, tytul + ": " + format(wartosc), 1f, Jasny);
            l.relativePosition = new Vector3(x, y);
            y += l.height + 6f;

            const float wys = 18f, tor = 6f, kciukSz = 12f;
            float dl = Mathf.Min(420f, szer - x - 20f);
            var s = strona.AddUIComponent<UISlider>();
            s.size = new Vector2(dl, wys);
            s.relativePosition = new Vector3(x, y);
            s.minValue = min; s.maxValue = max; s.stepSize = krok;

            var t = Panel(s, Pasek);
            t.size = new Vector2(dl, tor);
            t.relativePosition = new Vector3(0f, (wys - tor) / 2f);
            var pas = Panel(s, Wypelnienie);
            pas.height = tor;
            pas.relativePosition = t.relativePosition;
            var kciuk = Panel(s, Jasny);
            kciuk.size = new Vector2(kciukSz, wys);
            s.thumbObject = kciuk;

            Action odswiez = () =>
            {
                float f = max > min ? Mathf.Clamp01((s.value - min) / (max - min)) : 0f;
                pas.width = Mathf.Max(1f, dl * f);
            };
            s.value = wartosc;
            odswiez();
            s.eventValueChanged += (c, v) =>
            {
                try { odswiez(); l.text = tytul + ": " + format(v); zmiana(v); }
                catch (Exception ex) { Debug.Log("[NerdTV] opcje – suwak: " + ex.Message); }
            };
            y += wys + OdstepWiersza;
        }

        // Opis pod pozycją: mniejszy, przygaszony, zawijany; wcięty do poziomu napisu checkboxa.
        internal void Opis(string tekst, bool zWcieciem = true)
        {
            float x = zWcieciem ? Wciecie : 0f;
            var l = strona.AddUIComponent<UILabel>();
            l.autoSize = false; l.wordWrap = true; l.autoHeight = true;
            l.width = szer - x - 10f;
            l.textScale = .8f; l.textColor = OpisKolor;
            l.isInteractive = false;
            l.text = tekst;
            l.relativePosition = new Vector3(x, y - 4f);
            y += l.height - 4f + OdstepPoOpisie;
        }

        internal void Zakoncz() => strona.height = y + 10f;

        // Kwadratowe elementy: EmptySprite (ostre rogi); GenericPanelWhite przy kilkunastu px robi się kółkiem.
        private static UIPanel Panel(UIComponent rodzic, Color32 kolor, bool zaokraglony = false)
        {
            var p = rodzic.AddUIComponent<UIPanel>();
            p.backgroundSprite = zaokraglony ? Bialy : "EmptySprite";
            p.color = kolor;
            p.isInteractive = false;
            return p;
        }

        private static UILabel Napis(UIComponent rodzic, string tekst, float skala, Color32 kolor)
        {
            var l = rodzic.AddUIComponent<UILabel>();
            l.autoSize = true;
            l.textScale = skala;
            l.textColor = kolor;
            l.isInteractive = false;
            l.text = tekst;
            return l;
        }
    }
}
