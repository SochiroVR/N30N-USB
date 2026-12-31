# N30N USB für Steam Frame

Eine Aufnahme auf den Desktop ziehen oder einen Ordner vom PC auf die Steam Frame kopieren. **N30N USB** zeigt links den PC und rechts die Frame. Über beiden Listen steht der aktuelle Pfad. So siehst du vor dem Kopieren, wo die Dateien landen.

## Sprachauswahl ab 1.1.0

Deutsch, Englisch, Französisch, Spanisch, Niederländisch, Russisch und vereinfachtes Chinesisch sind integriert. Die App startet in der Windows-Anzeigesprache, sonst auf Englisch. Unten rechts kannst du die Sprache sofort wechseln und mit **Wie Windows** zur Automatik zurückkehren. Die manuelle Wahl steht unter `%LOCALAPPDATA%\N30N\USB\language.txt`. Windows-Dialoge folgen den Systemeinstellungen.

## Download für Windows · 1.1.0

| Paket | Prüfsumme |
| --- | --- |
| [**Windows 64 Bit · x64**](https://github.com/SochiroVR/N30N-USB/releases/download/v1.1.0/N30N-USB-Steam-Frame-1.1.0-win-x64.zip) | [SHA-256](https://github.com/SochiroVR/N30N-USB/releases/download/v1.1.0/N30N-USB-Steam-Frame-1.1.0-win-x64.zip.sha256) |
| [Windows 32 Bit · x86](https://github.com/SochiroVR/N30N-USB/releases/download/v1.1.0/N30N-USB-Steam-Frame-1.1.0-win-x86.zip) | [SHA-256](https://github.com/SochiroVR/N30N-USB/releases/download/v1.1.0/N30N-USB-Steam-Frame-1.1.0-win-x86.zip.sha256) |

Unter **Windows → Einstellungen → System → Info** findest du deinen Systemtyp. Lade das passende Windows-Paket herunter. Die von GitHub automatisch erzeugten Archive „Source code“ enthalten nur die Projektdateien.

![N30N USB mit zwei Ordnerlisten und simulierten Beispieldateien](docs/N30N-USB.png)

*Beispielansicht mit simulierten Ordnern. Die Pfade auf deinem Gerät können abweichen.*

## In vier Schritten zur ersten Datei

1. **ZIP entpacken** und `N30N USB.exe` aus dem entpackten Ordner starten.
2. Auf der Frame in Steam unter **Einstellungen → System** den Entwicklermodus einschalten. Ein USB-Datenkabel hinten am Kopfband und am PC einstecken. Die Frame wach halten und bei einer Anfrage nur den eigenen PC bestätigen.
3. **Zielordner öffnen.** Rechts öffnet sich normalerweise der Downloads-Ordner der Frame. Mit einem Doppelklick wechselst du in einen Unterordner. Zieh eine Datei aus dem Explorer in die rechte Liste oder nutze „Dateien wählen“.
4. **Zurück auf den PC** geht es direkt aus der rechten Liste auf den Desktop, in ein Explorer-Fenster oder in die linke Liste. Nach dem Kopieren „Trennen“ wählen. Schalte den Entwicklermodus wieder aus, wenn du ihn nicht mehr brauchst.

N30N USB ist ein eigenes Fenster. Die Frame erhält keinen Laufwerksbuchstaben. Über den Rechtsklick kannst du auf beiden Seiten Ordner anlegen, Dateien löschen und die letzte Löschung im jeweiligen Ordner zurückholen.

**Wichtig beim Ersetzen** — die alte Version landet nicht im Papierkorb. Sichere wichtige Dateien vorher. Innerhalb der App ist „Überspringen“ die Standardwahl bei Namenskonflikten. Außerhalb der App entscheidet der Explorer. Der N30N-Papierkorb belegt weiter Speicherplatz.

## Voraussetzungen und Grenzen

- Windows 10 x86 oder x64 beziehungsweise Windows 11 x64, .NET Framework 4.8 oder 4.8.1 und WinUSB. Die Anwendung ist unsigniert. Sicherheitsfunktionen eingeschaltet lassen.
- Der direkte Transfer läuft lokal ohne SSH, zusätzliche Serverinstallation oder Internetverbindung. N30N USB spricht selbst einen Teil des ADB-Protokolls. Es enthält keine Google Platform-Tools. Bei belegtem USB zuerst andere USB-Werkzeuge schließen. Der optionale lokale ADB-Modus ist nur für einen bereits laufenden, vertrauenswürdigen Dienst vorgesehen.
- Die Frame-Seite zeigt reguläre Dateien und sichtbare Ordner unter `/home/steamos`. Versteckte Dateien, symbolische Links und Spezialdateien werden beim Rücktransfer ausgelassen. Für ein vollständiges Systembackup ist das Werkzeug ungeeignet.
- Die App prüft Kopien per SHA-256. Beim Ziehen in den Explorer prüft sie die temporäre Kopie vor der Übergabe an Windows.
- [Anleitung, Datenschutz und Fehlerhilfe](docs/START.txt) · [Komponenten und technische Quellen](docs/KOMPONENTEN.txt)

## Quellcode und Tests

Die Oberfläche steht in [Ui.cs](src/Ui.cs), die Übertragung in [Files.cs](src/Files.cs) und [Receive.cs](src/Receive.cs). [Usb.cs](src/Usb.cs), [Session.cs](src/Session.cs) und [Protocol.cs](src/Protocol.cs) bilden die Verbindung zur Frame.

Zum Bauen brauchst du Windows x64, das .NET 8 SDK und .NET Framework 4.8 oder neuer. Für die Tests wird zusätzlich die Shell von Git für Windows benötigt. Starte die Befehle nacheinander in PowerShell im Projektordner.

```powershell
.\Paket.ps1 -Arch x64
.\Paket.ps1 -Arch x86
.\qa\TestRestart.ps1
```

Die Pakete entstehen im Projektordner, die entpackten Dateien unter `dist\1.1.0`. Mit `.\build.ps1 -Arch x64` baust du nur die Anwendung. Die Tests laufen mit einer simulierten Frame.

**Stand 1.1.0** — je 212 Prüfungen für x64 und x86 sowie sechs simulierte App-Neustarts unter Windows x64. USB-Transfer, Drag & Drop, Dateiaktionen und erneutes Öffnen wurden mit Vorversionen an einer echten Frame getestet. Der 32-Bit-Build wurde als 32-Bit-Prozess unter 64-Bit-Windows geprüft. Ein separates 32-Bit-Windows und der optionale lokale ADB-Modus wurden nicht praktisch getestet.

## Lizenz

Kostenlos nutzbar und mit einsehbarem Quellcode unter der [eigenen N30N-Lizenz](LICENSE). Du kannst das Programm für deinen eigenen Gebrauch bauen und anpassen. Für die fertigen Pakete gelten die [Nutzungsbedingungen](docs/LIZENZ.txt). Bitte verlinke für Downloads diese Seite. Die Schrift [Oxanium](assets/OFL.txt) steht unter der SIL Open Font License 1.1.

Ein unabhängiges Projekt von [N30N Gaming](https://n30n-gaming.de/). Steam und Steam Frame sind Marken von Valve Corporation. Es besteht keine offizielle Verbindung zu Valve, Google oder SideQuest.
