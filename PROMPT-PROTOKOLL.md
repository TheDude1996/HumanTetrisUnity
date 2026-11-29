# Prompt-Protokoll — HumanTetrisUnity

Dieses Protokoll fasst die Prompts aus den Claude-Code-Chats zu diesem Projekt zusammen und hält fest, was jeweils umgesetzt wurde. Ausgewertet wurden die beiden Chats vom 02.11.2026 im Projektordner sowie der Chat zur Scan-Pipeline vom 05.11.2026 (Ordner `pipeline tool`). Ältere Arbeiten (vor dem 02.11.2026) sind nur über die Git-Historie nachvollziehbar. Zu den Arbeiten vom 03.11.2026 liegt auf diesem Rechner kein Chat vor; sie sind anhand der Commits zusammengefasst. Rückfragen und reine Bestätigungen („ja“) sind beim jeweiligen Schritt mit erfasst.

## 02.11.2026 — Code-Review und Branch `fix/review-bugs`

### 1. Fehler aus dem Code-Review beheben

**Prompt:** Eingefügter Review-Bericht (u. a. „Build schlägt fehl: KinectSteuerung.cs enthält using UnityEditor; … Melodie klingt schief …“), danach: „ja fixen, aber nicht committen ich glaube wir sollten vor dem fixen einen pull von main machen um sicher zu sein die aktuelle verrsion der kollegen zu haben“

**Umsetzung:** `main` gepullt (4 neue Commits der Kollegen, Stand `f4db326`), die Fixes darauf neu eingebaut: Build-Fehler, Doppel-Hold, Gesten auf bereits gelandeten Steinen, schiefe Melodie (Voice-Pool mit `PlayScheduled` statt Pitch-Änderung an einer AudioSource).

### 2. Commit und Push auf eigenem Branch

**Prompt:** „comitte unter einem neuen branch in diesem branch werden wir dann auch weiterarbeiten“ / „push den branch“

**Umsetzung:** Commit `0772566` auf `fix/review-bugs`, Branch auf GitHub gepusht. Git-Autor global auf Severin Benthin gesetzt.

### 3. CLAUDE.md anlegen

**Prompt:** „erstelle eine claude.md und dokumentiere dort den stand des projekts“

**Umsetzung:** `CLAUDE.md` mit Umgebung, Szenen, Skripten, Steuerung, Audio, Fallstricken und aktuellem Stand angelegt.

## 02.11.2026 — Grafik, Audio, Spielmechanik, Spielerdaten (Branch `feature/grafik-audio-spielerdaten`)

### 4. Kamera auf das ganze Spielfeld

**Prompt:** „kannst du das vorsdchu fenster bitte so anpassen das ich die gesamte spiel fläche sehe“

**Umsetzung:** Spielkamera in `Tetris.unity` mittig vor das Feld gesetzt und zurückgezogen, sodass der ganze Rahmen sichtbar ist.

### 5. Ghost, Umrandung, Startposition und Block-Schattierung

**Prompt:** „es kommt jetzt zu anzeigefehlernm bei den ghosts, sowie die umrandng bei den blöcken ist auch fehlerhaft. dessweitern starten die blöcke im unteren drittel“ / „Baue bitte schatierungen für die blöcke wie auf diesem bild“

**Umsetzung:** Anzeigefehler behoben, Blöcke bekamen eine klassische Tetris-Schattierung als echte Geometrie (flache Mitte, vier abgeschrägte Kanten).

### 6. Klassische Spielfeldhöhe

**Prompt:** „setzte die start position der blöcke auf die klassiche tertis höhe“ / „ja“

**Umsetzung:** Grid von 40 auf 20 Reihen verkleinert (`KinectSteuerung.height`), Steine starten in den obersten zwei Reihen. Blöcke und Köpfe erscheinen dadurch etwa doppelt so groß.

### 7. Block-Form überarbeiten

**Prompts:** „bau bitte das kachel mesh so um das es auch oben und unten auf den 3d blöcken zu sehen ist, am besten alle seiten“ / „mach auch die glaskästen mit den köpfgen in der form und mach die tetrominos etwas weniger rund“ / „verstärke bitte den kontrast von block und kante, an den glas kästen mach die linuien halb so dick“ / „mach an den glas kästen einfach dei selbe kante wie an den anderen blöcken das sollte besser aussehen“ / „die kanten sind alle sehr gleich grau... überlege eine lösung“

**Umsetzung:** Neues Mesh `Assets/Blöcke/BevelCube.asset` mit Schrägen an allen 12 Kanten (8 % der Blockbreite). Glaskästen nutzen dasselbe Mesh, die schwarzen Kanten-Stäbe wurden aus `Glascube.prefab` entfernt. Eigener Shader `Assets/Shaders/BevelBlock.shader`, damit jede Kante in der Blockfarbe unterschiedlich hell erscheint statt einheitlich grau.

### 8. Melodie überarbeiten

**Prompts:** „bitte schau dir nochmal den midi player an das hört sich absulut nicht an wie die tetris melodie“ / „kannst du es so machen das durch schnellersd abspielen der ton höher wird pitch bend, dafür muss das smple aber glaube unterschiedlich lang sein“ / „dar anfang ist schon gut in der mitte ist es noch komisch, ich glaube es fehlt etewas sustain bei den noten sie enden so abrupt“

**Umsetzung:** Neue MIDI-Datei `Korobeiniki.mid` mit korrekter Melodie (die alte enthielt falsche Töne). `WAVMIDIPlayer.cs` schneidet das Sample pro Note passend zu, sodass jede Note trotz Tonhöhe ihre MIDI-Länge hat, und baut Noten wie ein Sampler aus Anschlag, Sustain-Schleife und Ausklingen.

### 9. Begleitung unter die Stimme

**Prompts:** „können wir die orgninale tertis melodie irgendwie mit 10 lautstärke drunter legen …“ / „mach es auf 20 und den bass doppelöt so laut“ / „in welcher datei kann ich das einstellen“

**Umsetzung:** Die Originalaufnahme wurde aus Urheberrechtsgründen nicht verwendet. Stattdessen synthetische 8-Bit-Begleitung (Rechteck-Melodie 20 %, Dreieck-Bass 40 %), einstellbar im Inspector am Objekt `WAVMIDIPlayer` in `Tetris.unity`.

### 10. Wall Kicks, Level und Punkte

**Prompt:** „lass uns 2 weiter dinge angehen 1 wall kicks, drehen am Rand. sowie level und entsprechende punkte steigerung“

**Umsetzung:** Wall Kicks in `KinectSteuerung.TryRotate` (Verschiebung um 1–2 Felder bzw. 1 Feld hoch). Punkte 100/300/500/800 × Level, Level alle 10 Linien, Fallzeit pro Level im `GameManager`.

### 11. Spielordner aus dem Optionsmenü öffnen

**Prompt:** „gibt es die möglichkeit über den options butten einen windows explorer in der game directory zu öffnen“

**Umsetzung:** Button „OPEN GAME FOLDER“ im Optionsmenü (`MainMenu.OpenGameFolder()`).

### 12. Spielerdaten aus dem Scan-Netzwerkordner

**Prompt:** „wir haben eine scan pipeline die an einen netzwerk ordnber ordner mit fortlaufender nummer übermittelt, in diesen ordner liegen jewils die player heads später sollen auch die sampels und highscores in diesen ordner zurück gesichert werden, es benötigt die option die daten zur runtime zu laden baue das“ / „C:\Users\sever\Desktop\putput nutze dien pfad zum testen der ordner strucktur“

**Umsetzung:** `PlayerDataManager.cs` mit `HumanTetris_config.json`: Köpfe werden zur Laufzeit per glTFast aus `<scansRoot>/Playermodell_XXXX/` geladen, Spielerauswahl im Hauptmenü, `sample.wav` und `highscore.json` werden in den Spielerordner zurückgeschrieben. Mit `putput` als Testordner geprüft.

### 13. Helligkeit und Auslieferung der Scans

**Prompt:** „das sind die gleichen modelle auf der website sind sie gut von der helligkeit versuche es über die konfiguration anzupassen ist es möglich den ordener puput in dem die scans liegen zusammen mit dem spiel auszuliefern? …“

**Umsetzung:** `headBrightness` und `headSelfLight` in der Konfiguration, zwei Fehler behoben, die die Köpfe zusätzlich abgedunkelt hatten. Scans liegen jetzt im Projekt unter `Scans/` und werden per `Assets/Editor/CopyScansOnBuild.cs` neben die .exe kopiert.

### 14. Kopfgröße

**Prompts:** „finde heraus wie viel größer man die köpfe skalieren kann ohne das sie aus den blöcken herausschauen“ / „zeig mal head size 0,95“ / „hinten fehlt die glas kante“ / „Richte diese 0,95 Kopfgröße noch fest in den Code ein und commite und pushen“

**Umsetzung:** Vermessung aller vier Scans: bis `headSize` 1,0 ragt kein Kopf aus dem Glas. Standard auf 0,95 gesetzt (Commit `7d756db`). Fehlende hintere Glaskanten im `BevelBlock`-Shader behoben.

### 15. Commits, Push und Push-Erlaubnis

**Prompts:** „Commite das in den neuen Branch“ / „Ja und comutte ruhig das MCP mit werde das morgen auf der Entwicklungs Maschine eh brauchen“ / „! git push -u origin feature/grafik-audio-spielerdaten“ / „… Richte das ein“

**Umsetzung:** Commits `646c793` (Grafik, Audio, Wall Kicks/Scoring, Spielerdaten) und `a7d639f` (Unity-MCP-Paket, CLAUDE.md) auf `feature/grafik-audio-spielerdaten`, vom Nutzer selbst gepusht (inkl. Köpfe über Git LFS, ca. 76 MB). Erlaubnis für `git push` in `.claude/settings.local.json` eingerichtet (nur lokal).

### 16. Hauptmenü im Website-Stil

**Prompts:** „Schau dir im Browser die lokal gehostete human Tetris Seite an, erstelle in einem ähnlichen Stiel das Hauptmenü“ / „Sind diese Texte noch im Hauptmenü oder ist es blank wie bei der Optionen Seite. …“ / „Ja“

**Umsetzung:** Neon-Arcade-Hauptmenü nach Vorlage der lokal gehosteten Website (Farben, Schrift, Raster, Glow), Zusatztexte entfernt, sodass es wie die Optionen-Seite aufgebaut ist. Commit `e400684`.

### 17. Spielbildschirm und Tetromino-Haufen

**Prompts:** „Baue den Spiel Bildschirm ähnlich aus behalte aber die Background Farbe und das Gitter“ / „Nutze eine aufgelockerte zusammensetzung aus tetroominos wie im 1screenshot das sieht doch viel cooler aus“ / „Schau bitte das alle 4 köpfe 2 mal im Main Menu zu sehen sind ein Kollege fehlt ganz ein anderer ist dreimal dabei ..“ / „passe das gitter im hintergund an doe lock größe an“

**Umsetzung:** Spielbildschirm im Neon-Stil (Spielfeld mit rotem Verlauf und Gitter bleibt). `MenuTetrominoPile.cs` baut im Menü einen aufgelockerten Haufen aus echten Tetrominos, alle Köpfe gleichmäßig verteilt. Menü-Raster auf Blockgröße angepasst.

### 18. FPS-Counter und Test-Build

**Prompts:** „blrnde bitte einen debugg fbs counter ein“ / „mach einen test build“ / „nein nutze weiterhin diesen branch der soll der aktuelle alternative zustand sein“

**Umsetzung:** `FpsCounter.cs` (F3 schaltet um). Development-Build unter `projektwoche/TestBuild` (außerhalb des Repos), Köpfe laden dort aus dem mitkopierten `Scans`-Ordner. Commit `86658be` auf `feature/grafik-audio-spielerdaten`.

### 19. Game-Over-Screen

**Prompt:** „Stil Game-Over-Screen auch im Neon-Look um“

**Umsetzung:** Game-Over-Szene im Neon-Look mit Ergebnis-Karte (Score, Level, Linien, „NEW BEST!“), R = Neustart, Esc = Hauptmenü. Commit `6770969`.

### 20. Doku mit Screenshot-Galerie

**Prompt:** „Erstelle eine schöne Menschen lesbare Doku unsere Arbeiten am Spiel nutze auch die Screenshots die du gemacht hast alle als eine Art Galerie“

**Umsetzung:** Abgebrochen. Es wurden nur Screenshots nach `docs/images/` exportiert (6 Bilder), die Doku selbst entstand nicht.

## 03.11.2026 — Weiterentwicklung (aus der Git-Historie, kein Chat vorhanden)

Die Prompts dieses Tages sind nicht erhalten. Umgesetzt wurde laut Commits auf `feature/grafik-audio-spielerdaten`:

- `c652dee` Umschalter Kinect/Tastatur (Feldbreite 9 bzw. 11), Modus wird in den Highscores gespeichert.
- `0087862` Posierter Dummy-Körper in den Steinen, großer Kopf im O-Stein (`BigHeadBlock.cs`).
- `bde3ad1` Modell-Vorschau des Kopfes in der Spielerauswahl (`PlayerPreview.cs`).
- `8ab4f8c` Kinect: schnelleres Gesten-Timing, Debug-Menü (F5) und Kinect-Vorschau (F6).
- `f6ebd87` Begleitung/Bass standardmäßig 50 %, Doku aktualisiert.

## 05.11.2026 — Low-Poly-Köpfe (Chat im Ordner `pipeline tool`)

### 21. Skript für polygonreduzierte Köpfe

**Prompt:** „… erstelle ein neues skript das mithilfe von blender die ply kopfscans in polygon reduzierte glb datein umwandelt“

**Umsetzung:** `pipeline tool/ply_head_to_lowpoly_glb.py`: Cleanup, Decimate auf 5.000 Dreiecke, Farbe und Normal-Map vom High-Poly-Scan auf das Low-Poly gebacken, GLB-Export.

### 22. Test in Spiel und Blender

**Prompts:** „öfnne mir das glb in muman tetris“ / „öfnne mir die low poly variante in blender“

**Umsetzung:** Testkopf im TestBuild geladen (fehlerfrei laut Player-Log) und in Blender geöffnet.

### 23. Alle vier Köpfe ersetzen

**Prompt:** „ok mach das mit allen 4 scans und lege sie entsprechend in playermodell nach aktueller names konvention ab“ / „starte das spiel“

**Umsetzung:** `PlayerHead.glb`/`.png` in `Playermodell_0001`–`0004` (Joel, Joko, Kacpar, Severin) in `Scans/` und `TestBuild/Scans` ersetzt: ca. 3.600–3.900 Vertices statt ca. 240.000, ca. 4 MB statt 16–18 MB pro Kopf. Highscores blieben erhalten, die High-Poly-Originale liegen weiter in `Desktop/putput`. Noch nicht committet.

### 24. Prompt-Protokoll

**Prompt:** „schau dir bitte das claude md von human tetris an und ergänze es ggf mit einem prompt protokoll werte dafür ggf die dazugehörigen chats aus“

**Umsetzung:** Dieses Protokoll angelegt und `CLAUDE.md` aktualisiert (Verweis hierauf, aktueller Stand, Kopf-Größen).

## 10.11.2026 — Glaskästen, Hauptmenü und Dummy-Posen

Drei Chats im Projektordner: der Hauptchat („Claude zum PATH hinzufügen“, gibt Aufträge an einen Neben-Chat weiter), ein Chat zum Startfehler des MCP-Servers und der Neben-Chat, in dem die Umsetzung lief.

### 25. Kanten und Glas in Steinfarbe, klarer Kopfkasten

**Prompt:** (Screenshot der Tetromino-Prefabs) „wir wollen die glaskästen weiterentwickeln alle kanten an den terominos sollenb in block farbe sein, dessweiteren möchten wir die glas kästen durchsichtig in ihrer jewiligen farbe einfärben am kopf block soll die vordere scheibe durchsichtig bleiben damit man die köpfe klar erennen kann“

**Umsetzung:** Shader `BevelBlock` um `_Highlight`/`_Darken` (wie stark Kanten Richtung Weiß/Schwarz schattiert werden) und `_FrontClear` (Scheibe zur Kamera durchsichtig) erweitert; Standardwerte lassen alle anderen Materialien unverändert. `DummyTetrominoBuilder` setzt Tönung und Kanten jetzt bei jedem Neubau und legt pro Stein ein `<Stein>_Kopfglas.mat` für den Kopfkasten an (O-Stein: alle vier Zellen). Ghost-Prefabs unverändert. Alle 7 Prefabs neu gebaut, Kontrolle über die Vorschaubilder in `Temp/DummyPreviews`. Da der Unity-MCP-Server nicht erreichbar war, lief der Neubau über ein temporäres Editor-Skript (danach wieder gelöscht). Später als `fdad2de` committet.

### 26. MCP-Server startet nicht (PyYAML)

**Prompt:** Eingefügte Fehlermeldung beim Start des MCP-for-Unity-Servers über `uvx` („error: Failed to build `pyyaml==6.0.3`“ …)

**Umsetzung:** Ursache erklärt: `uvx` nimmt das System-Python 3.15, für das es noch keine fertigen PyYAML-Pakete gibt, und zum Kompilieren fehlt der C++-Compiler. Lösung: `uvx` mit `--python 3.12` starten (auch in der MCP-Konfiguration) oder `UV_PYTHON=3.12` setzen.

### 27. Spieltest, MCP-Verbindung, Commits und Haufen nur mit Spieler 1–4

**Prompts:** „Erst im Spiel testen“ / „verbinde den mcp server neu“ / „Ja, committen“ / „Ja, pushen“ / „comitte auch diese manuellen änderungen“ / „Ja, pushen“ / „im haupt menu sollen nur die modelle 1-4 angezeigt werden“ / „Ja, beides“

**Umsetzung:** Der MCP-Server lief, aber Unity hatte sich nicht angemeldet; die Bridge über ein temporäres Editor-Skript neu gestartet. Glaskästen im Play-Mode geprüft (Menü und Spiel), Commit `fdad2de` gepusht. Manuelle Änderungen (Level alle 4 Linien, schnellere Fallzeiten, Spawner y = 68, Scans `Playermodell_0005`/`0006`, neue `kinect_sample.wav`) als `c17481c` committet und gepusht. `MenuTetrominoPile` zeigt im Haufen nur noch die Köpfe der Spieler 1–4 (`minPlayerNumber`/`maxPlayerNumber`); die Spielerauswahl enthält weiter alle Spieler (`e52ee61`, gepusht).

### 28. Steine im Hauptmenü: großer Kopf im O, kein Dummy kopfüber

**Prompt:** (Screenshots eines O- und eines L-Steins aus dem Menü-Haufen) „diese steine im hauptmenu musst du nochmal anschauen“

**Umsetzung:** Im Haufen fehlte beim O-Stein der große Kopf (die Skripte, auch `BigHeadBlock`, werden dort entfernt), und die Köpfe standen immer aufrecht, auch wenn der Dummy durch die Drehung kopfüber stand. Jetzt: O-Stein mit großem Kopf über alle vier Zellen (`PlayerDataManager.CreateBigHead`), Köpfe drehen mit dem Stein und folgen der Pose (`tiltZ`), und Drehungen mit kopfüber stehendem Dummy werden beim Aufbau des Haufens ausgelassen (`bdaa407`).

### 29. Dummy ragt aus den Glaskästen

**Prompt:** (Screenshot eines blauen J-Steins) „bei manchen blöcken sind die körper nicht ganz im block drin wie zum beispiel auf dem screenshot finde heraus welche blöcke es betrifft und passe sie an“

**Umsetzung:** Neues Prüfwerkzeug `Tools/Dummy in Tetrominos/Check bounds` (`DummyTetrominoBuilder.CheckBounds`): prüft alle Vertices der `DummyPart`-Meshes gegen die Zellen des Steins. Betroffen waren 6 von 7 Steinen (O hat keinen Dummy): J/L Füße 1,4 Einheiten seitlich hinaus und Zehen 1,0 nach vorne, I Schultern/Arme 0,35 zu breit, S/Z/T Füße bzw. Knie bis 0,9 nach vorne und Becken 0,45 unter der Zelle. Angepasst: I Arme gerade nach unten; J/L Dummy kleiner (k 6,5), Knie angewinkelt, Arm steiler in die obere Zelle; S/Z k 6,2, Beine gestreckt mit Zehen nach oben; T k 6,2, Arme leicht gesenkt, Schneidersitz flacher, Füße seitlich. Neue Pose-Felder `footA`/`footB` (Zehenrichtung). Alle Prefabs neu gebaut, Prüfung meldet keinen Überstand mehr, Vorschaubilder kontrolliert (`0e744aa`).

### 30. Abschluss: Szene, Commits, Protokoll

**Prompts:** „Nein, so lassen“ (ein beim Testen in `Tetris.unity` mitgespeichertes Objekt `HeadTemplate Playermodell_0006` nicht zurücksetzen) / „commite“ / „Ja, pushen“ / „sind alle promps von heute im protokoll“

**Umsetzung:** `bdaa407` und `0e744aa` committet und gepusht; `Tetris.unity` zeigte danach ohnehin keine Änderung mehr. Protokoll für den 10.11. vervollständigt (Originalwortlaut der Aufträge aus dem Hauptchat, Chat zum PyYAML-Fehler, diese Schlussrunde).

## 17.11.2026 — Weiße Linie im Game-Fenster, Bestenliste im Hauptmenü

### 31. Weiße Linie durch das Spielfeld

**Prompt:** (Screenshot des Game-Fensters) „woher kommt diese weiße linien die durch das spielfeld geht und wie bekommen wir sie weg“

**Umsetzung:** Keine Änderung. Die Linie (1 Pixel, halb durchsichtig, über allem, von der linken unteren Spielfeldecke nach oben und rechts) ist sehr wahrscheinlich ein Editor-Gizmo; im Game-Fenster war „Gizmos“ eingeschaltet. In der Szene fand sich kein Objekt, das sie zeichnet. Lösung: Gizmos im Game-Fenster ausschalten; im Build erscheinen sie ohnehin nicht.

### 32. Top 5 der Bestenliste im Hauptmenü

**Prompt:** „wie haben eine highscore JSON datei mit "Score" Werten. Wir möchten die Top 5 höchsten scores als tabelle im hauptmenü in unity abbilden die datei mit den werten heißt "leaderboard.json". es soll immer nur der beste score von einem spieler sein (wenn ein spieler zwei scores in der top 5 hat soll nur der bessere angezeigt werden)“

**Umsetzung:** `PlayerDataManager.GetTopScores(count)` liest `leaderboard.json`, nimmt pro Spieler nur die beste Runde (alle Modi zusammen) und sortiert absteigend. Neues Skript `LeaderboardTable.cs` schreibt die Tabelle (Platz, Spieler, Score, Modus; gewählter Spieler in Lime) in einen TMP-Text; `MainMenu` liest sie bei REFRESH und beim Spielerwechsel neu ein. Die Karte `LeaderboardCard` (Kopie der `PlayerCard`, links am Bildrand) baut `Tools/Leaderboard/Add to Main Menu` (`Assets/Editor/LeaderboardSetup.cs`) in die Szene, da der Unity-MCP-Server nicht erreichbar war.

### 33. Bestenliste nach links, getrennt nach Kinect und Tastatur

**Prompt:** (Screenshot des Hauptmenüs mit eingezeichnetem Pfeil nach links) „leaderboard soll nach links verschoben werden (wie in screenshot)und wir wollen zwei getrennte leaderboard für kinect und keyboard.“

**Umsetzung:** Die erste Karte landete in der Mitte, weil sie am 100 × 100 großen `MainMenu`-Objekt statt am Bildrand verankert war, und der Text war zu groß. Jetzt zwei Karten `LeaderboardKinect` und `LeaderboardKeyboard` übereinander links neben dem Titel (x = -735, 350 × 320), Schrift 28, ohne Spalte MODE. `GetTopScores(count, mode)` filtert nach Modus (alte Runden ohne Modus = Tastatur).

### 34. Bestenlisten weiter links, Überschriften ohne Nummer

**Prompt:** „noch weiter nach links damit man den ganzen titel "human tetris" sieht außerdem entferne bei main menu die nummerierung bei 01 / Spieler soll nur Spieler heißen 02 / Top 5 kinect soll nur top 5 kinect und 03 / top 5 keyboard nur top 5 keyboard“

**Umsetzung:** Karten auf x = -770 und 320 breit (rechte Kante -610, der Titel beginnt bei -565). Überschriften „TOP 5 KINECT“, „TOP 5 KEYBOARD“ und „SPIELER“ (statt „01 / SPIELER“); `LeaderboardSetup` setzt alle drei.

### 35. Bestenlisten an den linken Bildrand

**Prompt:** (Screenshot: Karte verdeckt das „H“ im Titel) „man sieht das "H" in dem titel immer noch nicht. verschieben die beiden tabellen noch weiter nach links“

**Umsetzung:** Die Rechnung davor ging von 16:9 aus, das Game-Fenster war aber breiter, und der Titel beginnt bei x = -682 (nicht -565). Die Karten hängen jetzt am linken Bildrand (16 Einheiten Abstand, 256 × 280, Schrift 24), dafür ist `MainMenu` auf den ganzen Canvas gezogen (die übrigen Kinder sind mittig verankert und bleiben an ihrem Platz).

### 36. Spielernamen aus name.txt

**Prompt:** „wir möchten die player nummern mit namen verknüpfen, die namen sollen als .txt in den playerordnern gespeichert werden, und im spieler menu sowie in der bestenliste ausgegeben werden, die .txt wird vom pipline tool mit in den ordner gelegt, sie wird wie folgt aussehen NAME.txt, sollen wir den namen in die datei oder als name nutzen“

**Umsetzung:** Empfehlung: fester Dateiname `name.txt`, Name in der ersten Zeile (UTF-8), weil Dateinamen keine Zeichen wie `/ : ? *` erlauben und Umlaute je nach Tool kaputtgehen. `PlayerDataManager.GetPlayerName(player)` liest die Datei (zwischengespeichert, REFRESH liest neu); gibt es keine `name.txt`, aber eine andere `.txt`, gilt deren Dateiname als Name. `GetDisplayName(player, maxLength)` kürzt mit „…“ und schützt per `<noparse>` vor Rich-Text im Namen; ohne Name bleibt es bei „P0004“. Spielerkarte: „Name  #0004“, Bestenliste: Name statt „P0004“ (`LeaderboardTable.maxNameLength` = 8). Die Pipeline (`gui_app.py`) schreibt die Datei noch nicht.

### 37. Neuer Stand von GitHub und Test-Build

**Prompt:** „clone den aktuellsten stand aus gibhub“, dann „mach einen neuen Test-Build“

**Umsetzung:** Kein neuer Clone, sondern `git pull` auf `feature/grafik-audio-spielerdaten` (9 neue Commits bis `bd36b90`). Build über Unity-MCP (`manage_build`, Windows 64, Development) nach `projektwoche/TestBuild`. Dass `HumanTetris.exe` gleich bleibt, ist normal (Unity-Starter; das Spiel steckt in `HumanTetris_Data`).

### 38. Immer Vollbild, Kinect-Fehlermeldung ausgeblendet

**Prompt:** „es geht nicht auf fullscreen“, dann „Yes, force it“ und „wie krige ich die kinekt fehjlermeldung ausgeblendet“

**Umsetzung:** Unity hatte in der Registry den Fenstermodus 1280 × 720 gespeichert, der die Projekteinstellung überschreibt. Neues Skript `ForceFullscreen.cs` (`RuntimeInitializeOnLoadMethod`, nur im Build) setzt beim Start `FullScreenWindow` in nativer Auflösung und schaltet die rote Fehlerkonsole von Development-Builds ab (`Debug.developerConsoleEnabled = false`), die ohne Kinect „NuiInitialize Failed“ zeigte. Fehler stehen weiter in `Player.log`.

### 39. sample.wav von Spieler 8 wird nicht geladen

**Prompt:** „wie muss das sample i, player ordner heißen“, dann „teste warum das sample.wac bei ülayer 8 nicht geöaden wird starte dafür die exe sichtbar“

**Umsetzung:** Name `sample.wav` im Spieler-Ordner war richtig. Die Datei (PCM, 16 Bit, Stereo) hatte aber einen `LIST`-Chunk vor den Audiodaten; `WavUtility` las die Daten fest hinter `fmt ` und bekam so 0 s Audio (Player.log: „aufbereitet: 0.00 s“, Asserts sind im Build stumm). `WavUtility.ToAudioClip` geht jetzt die Chunks durch und meldet ungültige Dateien im Log.

### 40. Esc beendet das Spiel statt Pausenmenü

**Prompt:** „es stürzt beim esc drücken ab anstatt das menü zu öffnen wav geht jetzt“

**Umsetzung:** Kein Absturz: `KinectManager.Update` (Original-SDK) rief bei Esc `Application.Quit()` auf, entfernt. Außerdem `PauseMenu` abgesichert: zwei Komponenten in `Tetris.unity` reagierten beide auf Esc (gemeinsamer `static`-Zustand, ein Wechsel pro Frame), und „Hauptmenü“ setzt `Time.timeScale` wieder auf 1.
