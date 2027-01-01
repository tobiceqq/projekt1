# Plánování směn v nemocnici

Konzolová aplikace v C#, která hledá možnosti, jak mezi lékaře rozdělit denní a noční služby. Načte pravidla ze souboru JSON, spočítá přípustné rozpisy a umožní je uložit do CSV.

## Spuštění z GitHubu

Ke spuštění projektu je potřeba **.NET 10 SDK**. Vývojové prostředí není potřeba.

1. V Průzkumníku otevřít `projekt1-main.zip` a vybrat **Extrahovat vše**.
2. V rozbaleném projektu otevřít složku `projekt1-main`, ve které jsou vedle sebe `bin`, `config`, `src` a `test`.
3. Otevřít složku `bin` a dvojklikem spustit **`run.bat`**.

Stejnou aplikaci lze spustit z terminálu v kořeni projektu příkazem

```powershell
dotnet run --project src -c Release
```

## Samostatná aplikace pro Windows x64

Stažený ZIP obsahuje zdrojové soubory. Samostatnou aplikaci stačí vytvořit jednou na počítači s .NET 10 SDK.

1. V rozbaleném projektu spustit **`bin\build.bat`**. Při prvním sestavení může být potřeba internet pro stažení balíčků z NuGetu.
2. Po úspěšném sestavení otevřít v kořeni projektu nově vytvořenou složku `vystupy\Windows`.
3. Dvojklikem spustit **`PROJEKT.exe`**.

Na jiný počítač s Windows x64 lze přenést celou složku `Windows` včetně podsložky `config`. Pro spuštění hotového EXE už není potřeba instalovat .NET.

## Základní ovládání

Po spuštění se načte výchozí zadání `config/config.json` a zobrazí se menu. Každá volba se potvrzuje klávesou Enter.

- `1` – Načíst jiné zadání, například `VO1` nebo `VT2`.
- `2` – Spustit výpočet.
- `7` – Zobrazit prvních 10 nalezených rozpisů.
- `8` – Uložit náhled do souboru CSV ve složce `vystupy`.
- `0` – Ukončit aplikaci.

U výchozího zadání najde program 9 rozpisů. Pro jejich zobrazení stačí zadat `2` a po dokončení výpočtu `7`.

[Podrobná dokumentace projektu](doc/dokumentace.md)
