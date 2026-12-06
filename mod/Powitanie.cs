using System.IO;
using ColossalFramework.IO;
using NerdTVWspolne;

namespace Autozapis
{
    // Wpis tego moda we WSPÓLNYM oknie modów NerdTV (_ModWspolne\WspolnePowitanie.cs).
    internal static class Powitanie
    {
        private static string Plik => Path.Combine(DataLocation.localApplicationData, "Autozapis_powitanie.txt");
        private static string Zapisana { get { try { return File.Exists(Plik) ? File.ReadAllText(Plik).Trim() : null; } catch { return null; } } }

        // Lista zmian bieżącej wersji – podmieniać przy każdym wydaniu.
        private static string Zmiany => Mod.T("• Komunikat o pauzie zostaje teraz na ekranie jeszcze 8 s po zapisie – wcześniej znikał po 2–3 s, zanim dało się go przeczytać.\n• Wszystkie języki gry: dodane niemiecki, hiszpański, francuski, koreański, portugalski, rosyjski i chiński.","• The pause notice now stays on screen for 8 more seconds after saving – before, it vanished after 2–3 s, too fast to read.\n• All game languages: German, Spanish, French, Korean, Portuguese, Russian and Chinese added.");

        internal static void PokazWMenu()
        {
            var zapisana = Zapisana;
            if (zapisana == Mod.Wersja) return;
            WspolnePowitanie.Zglos(Mod.Nazwa, Mod.Wersja, zapisana != null, () => Zmiany, () => new[]
            {
                Mod.T("Co kilka minut gry mod zapisuje miasto do osobnego zapisu „<miasto> – auto 1…N”. Gdy wszystkie sloty są zajęte, nadpisuje najstarszy – plików nie przybywa. Zapis idzie dokładnie tą samą drogą co wbudowany autozapis gry.",
                      "Every few minutes of play the mod saves the city to a separate save \"<city> – auto 1…N\". When all slots are used, the oldest is overwritten – no new files pile up. Saving uses exactly the same path as the game's built-in autosave."),
                Mod.T("• Twoich ręcznych zapisów mod nigdy nie rusza.\n• Nie zapisuje na pauzie, w edytorach ani w trakcie innego zapisu.\n• Nie zmienia niczego w symulacji i nie używa Harmony.\n• Opcje → " + Mod.Nazwa + " – co ile minut, liczba slotów, komunikat, sprzątanie starych autozapisów.",
                      "• Your own saves are never touched.\n• Doesn't save while paused, in editors or during another save.\n• Changes nothing in the simulation and doesn't use Harmony.\n• Options → " + Mod.Nazwa + " – interval, number of slots, notice, cleanup of old autosaves."),
            }, () => File.WriteAllText(Plik, Mod.Wersja), Teksty);
        }

        internal static void Usun() => WspolnePowitanie.Usun();

        internal static TekstyOkna Teksty() => new TekstyOkna
        {
            Witaj = Mod.T("Witaj w {0}!", "Welcome to {0}!"),
            Zaktualizowano = Mod.T("{0} – zaktualizowano do {1}", "{0} – updated to {1}"),
            WitajWiele = Mod.T("Witaj w modach NerdTV!", "Welcome to NerdTV mods!"),
            AktualizacjeWiele = Mod.T("Mody NerdTV – co nowego", "NerdTV mods – what's new"),
            CoNowego = Mod.T("Co nowego:", "What's new:"),
            Nowy = Mod.T("nowy", "New"),
            Pozniej = Mod.T("Przypomnij później", "Remind me later"),
            NiePokazuj = Mod.T("Nie pokazuj więcej", "Don't show again"),
        };
    }
}
