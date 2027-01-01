# Plánování směn v nemocnici

Konzolová aplikace v C#, která hledá možnosti, jak mezi lékaře rozdělit denní a noční služby. Načte pravidla ze souboru JSON, spočítá přípustné rozpisy a umožní je uložit do CSV.

## Spuštění - Aplikace pro Windows x64

Hotová aplikace se spouští bez instalace .NET i bez vývojového prostředí.

1. Rozbalit stažený ZIP soubor.
2. Otevřít složku `Windows`.
3. Spustit `PROJEKT.exe`.

Složka `config` musí zůstat vedle souboru `PROJEKT.exe`. Obsahuje zadání a pravidla pro plánování směn.

## Spuštění - Projekt z GitHubu

Ke spuštění ze zdrojového kódu je potřeba **.NET 10 SDK**.

1. Rozbalit stažený ZIP soubor.
2. Otevřít terminál v kořenové složce projektu, kde jsou složky `src`, `config` a `bin`.
3. Spustit aplikaci příkazem:

```powershell
dotnet run --project src -c Release -- VO1
```

Ve Windows lze aplikaci spustit také dvojklikem na `bin\run.bat`. Skript `bin\build.bat` vytvoří samostatnou aplikaci ve složce `vystupy\Windows`.

## Základní ovládání

Po spuštění se načte výchozí zadání `config/config.json` a zobrazí se menu. Každá volba se potvrzuje klávesou Enter.

- `1` – Načíst jiné zadání, například `VO1` nebo `VT2`.
- `2` – Spustit výpočet.
- `7` – Zobrazit prvních 10 nalezených rozpisů.
- `8` – Uložit náhled do souboru CSV ve složce `vystupy`.
- `0` – Ukončit aplikaci.

U výchozího zadání najde program 9 rozpisů. Pro jejich zobrazení stačí zadat `2` a po dokončení výpočtu `7`.

[Podrobná dokumentace projektu](doc/dokumentace.md)
