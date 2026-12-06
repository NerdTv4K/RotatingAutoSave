using System;
using System.Collections.Generic;

namespace Autozapis
{
    // Tłumaczenia na pozostałe języki gry (poza PL i EN, które są w kodzie przy Mod.T).
    // Klucz = tekst angielski z Mod.T; brak wpisu → zostaje angielski.
    // Kolejność: de, es, fr, ko, pt (brazylijski), ru, zh (uproszczony) – tak jak lista języków w grze.
    internal static class Tlumaczenia
    {
        private static readonly string[] Jezyki = { "de", "es", "fr", "ko", "pt", "ru", "zh" };
        private static Dictionary<string, string[]> slownik;

        internal static string Daj(string en, string jezyk)
        {
            try
            {
                int i = Array.IndexOf(Jezyki, jezyk);
                if (i < 0) return en;
                if (slownik == null) slownik = Zbuduj();
                return slownik.TryGetValue(en, out var t) && i < t.Length && !string.IsNullOrEmpty(t[i]) ? t[i] : en;
            }
            catch { return en; }
        }

        private static void D(Dictionary<string, string[]> d, string en, params string[] t) => d[en] = t;

        private static Dictionary<string, string[]> Zbuduj()
        {
            var d = new Dictionary<string, string[]>();
            const string N = "Rotating AutoSave";

            D(d, "Autosave every X minutes into a few slots per city – the oldest is overwritten. Never touches your own saves.",
                "Autospeichern alle X Minuten in mehrere Slots pro Stadt – der älteste wird überschrieben. Deine eigenen Spielstände bleiben unberührt.",
                "Autoguardado cada X minutos en varias ranuras por ciudad: se sobrescribe la más antigua. Nunca toca tus propias partidas.",
                "Sauvegarde auto toutes les X minutes dans plusieurs emplacements par ville – le plus ancien est écrasé. Ne touche jamais à vos sauvegardes.",
                "X분마다 도시별 여러 슬롯에 자동 저장 – 가장 오래된 슬롯을 덮어씁니다. 직접 만든 저장 파일은 건드리지 않습니다.",
                "Salvamento automático a cada X minutos em alguns slots por cidade – o mais antigo é sobrescrito. Nunca mexe nos seus próprios saves.",
                "Автосохранение каждые X минут в несколько слотов на город – самый старый перезаписывается. Ваши собственные сохранения не затрагиваются.",
                "每隔 X 分钟自动保存到每座城市的多个存档位——覆盖最旧的一个。从不触碰你自己的存档。");

            D(d, "Autosave", "Autospeichern", "Autoguardado", "Sauvegarde auto", "자동 저장", "Salvamento automático", "Автосохранение", "自动保存");
            D(d, "Every how many minutes", "Alle wie viele Minuten", "Cada cuántos minutos", "Toutes les combien de minutes", "저장 간격(분)", "A cada quantos minutos", "Каждые сколько минут", "每隔几分钟");
            D(d, "Only playing time counts. Saving uses the same path as the game's built-in autosave.",
                "Nur Spielzeit zählt. Gespeichert wird auf demselben Weg wie beim eingebauten Autospeichern.",
                "Solo cuenta el tiempo de juego. Se guarda por la misma vía que el autoguardado integrado del juego.",
                "Seul le temps de jeu compte. La sauvegarde passe par le même chemin que la sauvegarde auto intégrée du jeu.",
                "플레이 시간만 계산합니다. 게임 내장 자동 저장과 같은 방식으로 저장합니다.",
                "Só conta o tempo de jogo. Salva pelo mesmo caminho do salvamento automático do próprio jogo.",
                "Учитывается только игровое время. Сохранение идёт тем же путём, что и встроенное автосохранение игры.",
                "只计算游戏时间。保存方式与游戏内置的自动保存完全相同。");
            D(d, "Slots per city", "Slots pro Stadt", "Ranuras por ciudad", "Emplacements par ville", "도시별 슬롯 수", "Slots por cidade", "Слотов на город", "每座城市的存档位");
            D(d, "Saves named \"<city> – auto 1…N\". When all are used, the oldest is overwritten – no new files pile up.",
                "Spielstände „<Stadt> – auto 1…N“. Sind alle belegt, wird der älteste überschrieben – es werden nicht mehr Dateien.",
                "Partidas «<ciudad> – auto 1…N». Cuando todas están ocupadas, se sobrescribe la más antigua: no se acumulan archivos.",
                "Sauvegardes « <ville> – auto 1…N ». Quand tout est occupé, la plus ancienne est écrasée – les fichiers ne s'accumulent pas.",
                "저장 이름은 \"<도시> – auto 1…N\"입니다. 모두 사용 중이면 가장 오래된 것을 덮어써서 파일이 늘어나지 않습니다.",
                "Saves chamados \"<cidade> – auto 1…N\". Quando todos estão em uso, o mais antigo é sobrescrito – os arquivos não se acumulam.",
                "Сохранения «<город> – auto 1…N». Когда все заняты, перезаписывается самое старое – файлов не прибавляется.",
                "存档名为“<城市> – auto 1…N”。全部占用时覆盖最旧的一个——文件不会越积越多。");

            D(d, "Pause", "Pause", "Pausa", "Pause", "일시 정지", "Pausa", "Пауза", "暂停");
            D(d, "Pause the game while autosaving", "Spiel während des Autospeicherns pausieren", "Pausar el juego durante el autoguardado", "Mettre le jeu en pause pendant la sauvegarde auto", "자동 저장 중 게임 일시 정지", "Pausar o jogo durante o salvamento automático", "Ставить игру на паузу во время автосохранения", "自动保存时暂停游戏");
            D(d, "Recommended. Saving while the simulation runs can corrupt the file, especially in big cities. The mod pauses the game for the few seconds of saving, shows it on screen and resumes it by itself (only if it paused it).",
                "Empfohlen. Speichern bei laufender Simulation kann die Datei beschädigen, besonders in großen Städten. Der Mod pausiert das Spiel für die paar Sekunden des Speicherns, zeigt das an und setzt es selbst fort (nur wenn er es pausiert hat).",
                "Recomendado. Guardar con la simulación en marcha puede dañar el archivo, sobre todo en ciudades grandes. El mod pausa el juego durante los segundos del guardado, lo muestra en pantalla y lo reanuda solo (únicamente si lo pausó él).",
                "Recommandé. Sauvegarder pendant que la simulation tourne peut corrompre le fichier, surtout dans les grandes villes. Le mod met le jeu en pause pendant les quelques secondes de sauvegarde, l'affiche à l'écran et le relance tout seul (uniquement s'il l'a mis en pause).",
                "권장. 시뮬레이션이 돌아가는 중에 저장하면 특히 큰 도시에서 파일이 손상될 수 있습니다. 모드는 저장하는 몇 초 동안 게임을 멈추고 화면에 알린 뒤 스스로 다시 시작합니다(모드가 멈춘 경우에만).",
                "Recomendado. Salvar com a simulação rodando pode corromper o arquivo, principalmente em cidades grandes. O mod pausa o jogo pelos poucos segundos do salvamento, mostra isso na tela e retoma sozinho (só se ele mesmo pausou).",
                "Рекомендуется. Сохранение во время работы симуляции может повредить файл, особенно в больших городах. Мод ставит игру на паузу на несколько секунд сохранения, показывает это на экране и сам снимает паузу (только если ставил её он).",
                "推荐。模拟运行时保存可能损坏存档，尤其是大城市。模组会在保存的几秒内暂停游戏、在屏幕上提示，并自动恢复（仅当暂停是它设置的）。");
            D(d, "Don't save while the game is paused", "Nicht speichern, solange das Spiel pausiert ist", "No guardar mientras el juego está en pausa", "Ne pas sauvegarder quand le jeu est en pause", "게임이 일시 정지된 동안에는 저장 안 함", "Não salvar enquanto o jogo está pausado", "Не сохранять, пока игра на паузе", "游戏暂停时不保存");
            D(d, "Paused time is not counted – the save comes after you resume.",
                "Pausenzeit zählt nicht – gespeichert wird nach dem Fortsetzen.",
                "El tiempo en pausa no cuenta: el guardado llega al reanudar.",
                "Le temps en pause n'est pas compté – la sauvegarde viendra après la reprise.",
                "일시 정지 시간은 계산하지 않습니다 – 다시 시작한 뒤에 저장합니다.",
                "O tempo pausado não conta – o salvamento vem depois que você retomar.",
                "Время на паузе не считается – сохранение произойдёт после снятия паузы.",
                "暂停时间不计入——恢复游戏后才会保存。");
            D(d, "\"Saving… / Saved\" notice in the corner", "Hinweis „Speichere… / Gespeichert“ in der Ecke", "Aviso «Guardando… / Guardado» en la esquina", "Message « Sauvegarde… / Sauvegardé » dans le coin", "모서리에 \"저장 중… / 저장됨\" 알림", "Aviso \"Salvando… / Salvo\" no canto", "Уведомление «Сохраняю… / Сохранено» в углу", "角落显示“正在保存… / 已保存”提示");

            D(d, "Cleanup", "Aufräumen", "Limpieza", "Nettoyage", "정리", "Limpeza", "Очистка", "清理");
            D(d, "Delete autosaves of cities not played for the given number of days", "Autospeicherstände von Städten löschen, die so viele Tage nicht gespielt wurden", "Borrar autoguardados de ciudades no jugadas desde hace los días indicados", "Supprimer les sauvegardes auto des villes non jouées depuis le nombre de jours indiqué", "지정한 일수 동안 플레이하지 않은 도시의 자동 저장 삭제", "Apagar salvamentos automáticos de cidades não jogadas há o número de dias indicado", "Удалять автосохранения городов, в которые не играли указанное число дней", "删除指定天数内未游玩城市的自动存档");
            D(d, "Days", "Tage", "Días", "Jours", "일수", "Dias", "Дней", "天数");
            D(d, " days", " Tage", " días", " jours", "일", " dias", " дн.", " 天");
            D(d, "Off by default. ONLY this mod's files (\"– auto N\") are deleted, checked when a city loads. Your own saves are never touched.",
                "Standardmäßig aus. Gelöscht werden NUR Dateien dieses Mods („– auto N“), geprüft beim Laden einer Stadt. Deine eigenen Spielstände bleiben immer unberührt.",
                "Desactivado por defecto. Se borran SOLO los archivos de este mod («– auto N»), comprobados al cargar una ciudad. Tus propias partidas nunca se tocan.",
                "Désactivé par défaut. SEULS les fichiers de ce mod (« – auto N ») sont supprimés, vérifiés au chargement d'une ville. Vos propres sauvegardes ne sont jamais touchées.",
                "기본값은 꺼짐. 이 모드의 파일(\"– auto N\")만 삭제하며, 도시를 불러올 때 확인합니다. 직접 만든 저장 파일은 절대 건드리지 않습니다.",
                "Desligado por padrão. SOMENTE os arquivos deste mod (\"– auto N\") são apagados, verificados ao carregar uma cidade. Seus próprios saves nunca são tocados.",
                "По умолчанию выключено. Удаляются ТОЛЬКО файлы этого мода («– auto N»), проверка при загрузке города. Ваши собственные сохранения никогда не затрагиваются.",
                "默认关闭。只删除本模组的文件（“– auto N”），在载入城市时检查。你自己的存档绝不会被动。");
            D(d, "Delete autosaves of cities not played for:", "Autospeicherstände löschen von Städten, nicht gespielt seit:", "Borrar autoguardados de ciudades no jugadas desde:", "Supprimer les sauvegardes auto des villes non jouées depuis :", "다음 기간 동안 플레이하지 않은 도시의 자동 저장 삭제:", "Apagar salvamentos automáticos de cidades não jogadas há:", "Удалять автосохранения городов, в которые не играли:", "删除未游玩超过以下天数的城市自动存档：");

            D(d, "Autosave: saving…", "Autospeichern: speichere…", "Autoguardado: guardando…", "Sauvegarde auto : en cours…", "자동 저장: 저장 중…", "Salvamento automático: salvando…", "Автосохранение: сохраняю…", "自动保存：正在保存…");
            D(d, "Autosave: saved", "Autospeichern: gespeichert", "Autoguardado: guardado", "Sauvegarde auto : terminée", "자동 저장: 저장됨", "Salvamento automático: salvo", "Автосохранение: сохранено", "自动保存：已保存");
            D(d, "Autosave: skipped", "Autospeichern: übersprungen", "Autoguardado: omitido", "Sauvegarde auto : ignorée", "자동 저장: 건너뜀", "Salvamento automático: ignorado", "Автосохранение: пропущено", "自动保存：已跳过");
            D(d, " – game resumed.", " – Spiel läuft weiter.", " – juego reanudado.", " – jeu relancé.", " – 게임 재개.", " – jogo retomado.", " – игра продолжена.", "——游戏已恢复。");
            D(d, "Autosave: game paused while saving – saving during simulation can corrupt the file.\nIf it bothers you, turn it off in Options → " + N + ".",
                "Autospeichern: Spiel während des Speicherns pausiert – Speichern bei laufender Simulation kann die Datei beschädigen.\nWenn es dich stört, schalte es aus unter Optionen → " + N + ".",
                "Autoguardado: juego en pausa mientras se guarda – guardar con la simulación en marcha puede dañar el archivo.\nSi te molesta, desactívalo en Opciones → " + N + ".",
                "Sauvegarde auto : jeu en pause pendant la sauvegarde – sauvegarder pendant la simulation peut corrompre le fichier.\nSi cela vous gêne, désactivez-le dans Options → " + N + ".",
                "자동 저장: 저장하는 동안 게임 일시 정지 – 시뮬레이션 중 저장하면 파일이 손상될 수 있습니다.\n불편하다면 옵션 → " + N + "에서 끌 수 있습니다.",
                "Salvamento automático: jogo pausado durante o salvamento – salvar com a simulação rodando pode corromper o arquivo.\nSe incomodar, desligue em Opções → " + N + ".",
                "Автосохранение: игра на паузе на время сохранения – сохранение во время симуляции может повредить файл.\nЕсли мешает, отключите в Настройки → " + N + ".",
                "自动保存：保存期间游戏已暂停——模拟运行时保存可能损坏存档。\n如果觉得打扰，可在 选项 → " + N + " 中关闭。");

            D(d, "• The pause notice now stays on screen for 8 more seconds after saving – before, it vanished after 2–3 s, too fast to read.\n• All game languages: German, Spanish, French, Korean, Portuguese, Russian and Chinese added.",
                "• Der Pausenhinweis bleibt jetzt nach dem Speichern noch 8 s sichtbar – vorher verschwand er nach 2–3 s, zu schnell zum Lesen.\n• Alle Spielsprachen: Deutsch, Spanisch, Französisch, Koreanisch, Portugiesisch, Russisch und Chinesisch hinzugefügt.",
                "• El aviso de pausa ahora sigue en pantalla 8 s más tras guardar; antes desaparecía a los 2–3 s, demasiado rápido para leerlo.\n• Todos los idiomas del juego: añadidos alemán, español, francés, coreano, portugués, ruso y chino.",
                "• Le message de pause reste maintenant 8 s de plus après la sauvegarde – avant, il disparaissait après 2–3 s, trop vite pour être lu.\n• Toutes les langues du jeu : allemand, espagnol, français, coréen, portugais, russe et chinois ajoutés.",
                "• 일시 정지 알림이 이제 저장 후 8초 더 표시됩니다 – 전에는 2~3초 만에 사라져 읽을 수 없었습니다.\n• 게임의 모든 언어 지원: 독일어, 스페인어, 프랑스어, 한국어, 포르투갈어, 러시아어, 중국어 추가.",
                "• O aviso de pausa agora fica na tela por mais 8 s depois de salvar – antes sumia após 2–3 s, rápido demais para ler.\n• Todos os idiomas do jogo: alemão, espanhol, francês, coreano, português, russo e chinês adicionados.",
                "• Уведомление о паузе теперь остаётся на экране ещё 8 с после сохранения – раньше оно исчезало через 2–3 с, не успев прочитаться.\n• Все языки игры: добавлены немецкий, испанский, французский, корейский, португальский, русский и китайский.",
                "• 暂停提示现在会在保存后再停留 8 秒——以前 2–3 秒就消失，来不及看。\n• 支持游戏全部语言：新增德语、西班牙语、法语、韩语、葡萄牙语、俄语和中文。");
            D(d, "Every few minutes of play the mod saves the city to a separate save \"<city> – auto 1…N\". When all slots are used, the oldest is overwritten – no new files pile up. Saving uses exactly the same path as the game's built-in autosave.",
                "Alle paar Spielminuten speichert der Mod die Stadt in einen eigenen Spielstand „<Stadt> – auto 1…N“. Sind alle Slots belegt, wird der älteste überschrieben – es werden nicht mehr Dateien. Gespeichert wird genau wie beim eingebauten Autospeichern.",
                "Cada pocos minutos de juego el mod guarda la ciudad en una partida aparte «<ciudad> – auto 1…N». Cuando todas las ranuras están ocupadas, se sobrescribe la más antigua: no se acumulan archivos. Se guarda exactamente igual que el autoguardado integrado.",
                "Toutes les quelques minutes de jeu, le mod sauvegarde la ville dans une sauvegarde séparée « <ville> – auto 1…N ». Quand tous les emplacements sont pris, le plus ancien est écrasé – les fichiers ne s'accumulent pas. La sauvegarde passe exactement par le même chemin que la sauvegarde auto du jeu.",
                "플레이 몇 분마다 도시를 별도 저장 파일 \"<도시> – auto 1…N\"에 저장합니다. 모든 슬롯이 차면 가장 오래된 것을 덮어써서 파일이 늘어나지 않습니다. 게임 내장 자동 저장과 똑같은 방식으로 저장합니다.",
                "A cada poucos minutos de jogo o mod salva a cidade num save separado \"<cidade> – auto 1…N\". Quando todos os slots estão em uso, o mais antigo é sobrescrito – os arquivos não se acumulam. Salva exatamente pelo mesmo caminho do salvamento automático do jogo.",
                "Каждые несколько минут игры мод сохраняет город в отдельное сохранение «<город> – auto 1…N». Когда все слоты заняты, перезаписывается самое старое – файлов не прибавляется. Сохранение идёт точно тем же путём, что и встроенное автосохранение.",
                "每玩几分钟，模组就把城市保存到单独的存档“<城市> – auto 1…N”。所有存档位用完后覆盖最旧的一个——文件不会越积越多。保存方式与游戏内置的自动保存完全相同。");
            D(d, "• Your own saves are never touched.\n• Doesn't save while paused, in editors or during another save.\n• Changes nothing in the simulation and doesn't use Harmony.\n• Options → " + N + " – interval, number of slots, notice, cleanup of old autosaves.",
                "• Deine eigenen Spielstände bleiben unberührt.\n• Speichert nicht in der Pause, in Editoren oder während eines anderen Speichervorgangs.\n• Ändert nichts an der Simulation und nutzt kein Harmony.\n• Optionen → " + N + " – Intervall, Anzahl der Slots, Hinweis, Aufräumen alter Autospeicherstände.",
                "• Tus propias partidas nunca se tocan.\n• No guarda en pausa, en los editores ni durante otro guardado.\n• No cambia nada de la simulación y no usa Harmony.\n• Opciones → " + N + ": intervalo, número de ranuras, aviso, limpieza de autoguardados antiguos.",
                "• Vos propres sauvegardes ne sont jamais touchées.\n• Ne sauvegarde pas en pause, dans les éditeurs ni pendant une autre sauvegarde.\n• Ne change rien à la simulation et n'utilise pas Harmony.\n• Options → " + N + " – intervalle, nombre d'emplacements, message, nettoyage des anciennes sauvegardes auto.",
                "• 직접 만든 저장 파일은 절대 건드리지 않습니다.\n• 일시 정지 중, 에디터에서, 다른 저장 중에는 저장하지 않습니다.\n• 시뮬레이션을 전혀 바꾸지 않으며 Harmony를 쓰지 않습니다.\n• 옵션 → " + N + " – 간격, 슬롯 수, 알림, 오래된 자동 저장 정리.",
                "• Seus próprios saves nunca são tocados.\n• Não salva pausado, nos editores nem durante outro salvamento.\n• Não muda nada na simulação e não usa Harmony.\n• Opções → " + N + " – intervalo, número de slots, aviso, limpeza de salvamentos automáticos antigos.",
                "• Ваши собственные сохранения не затрагиваются.\n• Не сохраняет на паузе, в редакторах и во время другого сохранения.\n• Ничего не меняет в симуляции и не использует Harmony.\n• Настройки → " + N + " – интервал, число слотов, уведомление, очистка старых автосохранений.",
                "• 绝不触碰你自己的存档。\n• 暂停时、编辑器中或其他保存进行时不会保存。\n• 不改变任何模拟，也不使用 Harmony。\n• 选项 → " + N + "——间隔、存档位数量、提示、清理旧自动存档。");

            // Wspólne okno powitalne (TekstyOkna).
            D(d, "Welcome to {0}!", "Willkommen bei {0}!", "¡Bienvenido a {0}!", "Bienvenue dans {0} !", "{0}에 오신 것을 환영합니다!", "Bem-vindo ao {0}!", "Добро пожаловать в {0}!", "欢迎使用 {0}！");
            D(d, "{0} – updated to {1}", "{0} – aktualisiert auf {1}", "{0}: actualizado a {1}", "{0} – mis à jour en {1}", "{0} – {1}(으)로 업데이트됨", "{0} – atualizado para {1}", "{0} – обновлено до {1}", "{0} 已更新到 {1}");
            D(d, "Welcome to NerdTV mods!", "Willkommen bei den NerdTV-Mods!", "¡Bienvenido a los mods de NerdTV!", "Bienvenue dans les mods NerdTV !", "NerdTV 모드에 오신 것을 환영합니다!", "Bem-vindo aos mods da NerdTV!", "Добро пожаловать в моды NerdTV!", "欢迎使用 NerdTV 模组！");
            D(d, "NerdTV mods – what's new", "NerdTV-Mods – was ist neu", "Mods de NerdTV: novedades", "Mods NerdTV – nouveautés", "NerdTV 모드 – 새로운 점", "Mods da NerdTV – novidades", "Моды NerdTV – что нового", "NerdTV 模组——更新内容");
            D(d, "What's new:", "Neu:", "Novedades:", "Nouveautés :", "새로운 점:", "Novidades:", "Что нового:", "更新内容：");
            D(d, "New", "Neu", "Nuevo", "Nouveau", "신규", "Novo", "Новый", "新");
            D(d, "Remind me later", "Später erinnern", "Recordármelo más tarde", "Me le rappeler plus tard", "나중에 알림", "Lembrar depois", "Напомнить позже", "稍后提醒");
            D(d, "Don't show again", "Nicht mehr anzeigen", "No volver a mostrar", "Ne plus afficher", "다시 보지 않기", "Não mostrar novamente", "Больше не показывать", "不再显示");
            return d;
        }
    }
}
