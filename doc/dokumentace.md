# Plánování směn v nemocnici

| Údaj              | Hodnota                                                        |
| ----------------- | -------------------------------------------------------------- |
| Autor             | Tobiáš Bíreš                                                   |
| Kontakt           | bires@spsejecna.cz                                             |
| Škola             | SPŠE Ječná                                                     |
| Datum vypracování | 1. 1. 2027                                                     |
| Druh práce        | Školní projekt z předmětu Počítačové vybavení                  |
| Ověřená verze     | [6eef3ca](https://github.com/tobiceqq/projekt1/commit/6eef3ca) |

## 1. Co program řeší

Na oddělení je potřeba každý den obsadit denní a noční službu. Někteří lékaři nemohou o víkendu, jiní smějí pracovat jen v noci. Na směně může být potřeba i lékař s určitou kvalifikací. Program zkouší různé možnosti a počítá rozpisy, které splňují zadaná pravidla.

Uživatel může být například vedoucí oddělení. Před sestavením rozpisu si může ověřit, ve kterých dnech nemá nikoho na výměnu. Pokud potřebuje jen jeden použitelný rozpis, může hledání po prvním výsledku ukončit.

### Funkční požadavky

- Načíst pravidla ze souboru JSON a upozornit na chyby v zadání.
- Zkontrolovat, jestli je pro jednotlivé směny dost lidí s potřebnou kvalifikací.
- Najít platné rozpisy bez duplicit. Každý lékař smí mít nejvýše jednu službu za den.
- Umožnit hledání všech rozpisů i nastavení časového nebo početního limitu.
- Zobrazit stav výpočtu, umožnit pauzu, pokračování, zastavení a restart.
- Zobrazit náhled, uložit rozpisy do CSV a zaznamenat průběh výpočtu.

### Nefunkční požadavky

- Spuštění bez vývojového prostředí.
- Změna pravidel a údajů o lékařích bez úprav zdrojového kódu.
- Ovládání v češtině i během výpočtu.
- Omezená velikost fronty úloh a náhledu kvůli spotřebě paměti.
- Automatizované testy pravidel i celých zadání.

### Diagram případů užití

```mermaid
flowchart LR
    U["Vedoucí oddělení"]
    subgraph A["Plánování směn"]
        N(["Načíst konfiguraci"])
        D(["Ověřit personální rezervu"])
        H(["Spustit hledání rozpisů"])
        R(["Řídit výpočet a sledovat stav"])
        Z(["Zobrazit náhled"])
        E(["Uložit rozpisy do CSV"])
    end
    U --- N
    U --- D
    U --- H
    U --- R
    U --- Z
    U --- E
```

## 2. Spuštění aplikace

### Spuštění z GitHubu

Ke spuštění projektu je potřeba **.NET 10 SDK**. Vývojové prostředí není potřeba.

1. V Průzkumníku otevřít `projekt1-main.zip` a vybrat **Extrahovat vše**.
2. V rozbaleném projektu otevřít složku `projekt1-main`, ve které jsou vedle sebe `bin`, `config`, `src` a `test`.
3. Otevřít složku `bin` a dvojklikem spustit **`run.bat`**.

Stejnou aplikaci lze spustit z terminálu v kořeni projektu příkazem

```powershell
dotnet run --project src -c Release
```

### Samostatná aplikace pro Windows x64

Stažený ZIP obsahuje zdrojové soubory. Samostatnou aplikaci stačí vytvořit jednou na počítači s .NET 10 SDK.

1. V rozbaleném projektu spustit **`bin\build.bat`**. Při prvním sestavení může být potřeba internet pro stažení balíčků z NuGetu.
2. Po úspěšném sestavení otevřít v kořeni projektu nově vytvořenou složku `vystupy\Windows`.
3. Dvojklikem spustit **`PROJEKT.exe`**.

Na jiný počítač s Windows x64 lze přenést celou složku `Windows` včetně podsložky `config`. Pro spuštění hotového EXE už není potřeba instalovat .NET.

## 3. Ovládání

Po spuštění se načte [config/config.json](../config/config.json) se zadáním **Kontrola pondělí**. V konzoli se zobrazí údaje o zadání a nabídka. Každá volba se potvrzuje klávesou Enter.

### První výpočet

1. Zadat `2` pro spuštění výpočtu.
2. Počkat na zprávu „Prohledány všechny možnosti“. U výchozího zadání se najde 9 rozpisů.
3. Zadat `7` pro zobrazení denních a nočních služeb.
4. Zadat `8` pro uložení náhledu do CSV. Program vypíše cestu k souboru.
5. Zadat `0` pro ukončení aplikace.

### Změna zadání

Volbou `1` lze načíst jiné zadání. Například po zadání názvu `VO1` se načte soubor `config/VO1.json`. Výpočet se spustí volbou `2`. V tomto případě vzniknou čtyři rozpisy pro Adama a Barboru na pondělí a úterý.

Zadání lze vybrat také přímo při spuštění z kořene projektu.

```powershell
dotnet run --project src -- VO1
```

### Přehled voleb

| Volba           | Funkce                                                                                |
| --------------- | ------------------------------------------------------------------------------------- |
| `1`             | Načíst jiný soubor. Prázdný řádek načte znovu původní soubor včetně případných úprav. |
| `2`             | Spustit první výpočet pro načtené zadání.                                             |
| `3`             | Zobrazit stav pracovníků, počet úloh ve frontě a počet nalezených rozpisů.            |
| `4` / `5`       | Pozastavit výpočet nebo pokračovat. Časový limit běží i během pauzy.                  |
| `6`             | Spustit výpočet od začátku se stejným nastavením. Soubor se znovu nenačítá.           |
| `7`             | Zobrazit nejvýše 10 prvních nalezených rozpisů.                                       |
| `8`             | Uložit aktuální náhled do CSV.                                                        |
| `9`             | Zkontrolovat počet dostupných lékařů, kvalifikace a případné dny bez náhrady.         |
| `s`             | Zastavit hledání a zachovat dosavadní náhled.                                         |
| `?` nebo Enter  | Zobrazit nabídku.                                                                     |
| `0` nebo Ctrl+C | Ukončit program.                                                                      |

Po úspěšném načtení nového souboru se předchozí výpočet ukončí a náhled se vymaže. Pokud soubor obsahuje chybu, původní výpočet pokračuje.

### Kdy je počet rozpisů konečný?

| Zpráva                      | Význam                                                                                                 |
| --------------------------- | ------------------------------------------------------------------------------------------------------ |
| Prohledány všechny možnosti | Program našel všechny platné rozpisy.                                                                  |
| Bez řešení                  | Program zjistil rozpor v požadavcích nebo po prohledání všech možností nenašel žádný rozpis.           |
| Dosažen limit rozpisů       | Byl nalezen požadovaný počet rozpisů. Další mohou existovat.                                           |
| Čas vypršel / Zastaveno     | Hledání skončilo předčasně. Nula nalezených rozpisů v tomto případě ještě nevylučuje existenci řešení. |

## 4. Konfigurace a import JSON

Každé zadání je samostatný soubor ve formátu JSON s kódováním UTF-8. Volba `1` přijímá krátký název zadání i cestu k vlastnímu souboru. Relativní cesta se počítá od pracovní složky programu.

Názvy položek rozlišují velká a malá písmena. Každá položka smí být v jednom objektu jen jednou. Neznámé položky, komentáře ani čárka za poslední hodnotou nejsou povolené. Vynechané volitelné položky dostanou výchozí hodnotu.

### Zjednodušené zadání VO1

```json
{
  "Nemocnice": "VO1",
  "Zacatek": "2027-02-01",
  "Dni": 2,
  "Lekari": [{ "Jmeno": "Adam" }, { "Jmeno": "Barbora" }]
}
```

### Hlavní položky

Čísla jsou celá. Běžné číselné položky mají typ `int` s horní mezí 2 147 483 647. Výjimkou je `Limit` typu `long`. Logické hodnoty jsou `true` nebo `false`.

| Položka          | Povinná nebo výchozí hodnota | Význam a rozsah                                                                     |
| ---------------- | ---------------------------- | ----------------------------------------------------------------------------------- |
| `Nemocnice`      | povinná                      | Neprázdný název nemocnice nebo úlohy.                                               |
| `Zacatek`        | povinná                      | První datum v podobě `YYYY-MM-DD`. Celé období se musí vejít mezi roky 0001 a 9999. |
| `Dni`            | povinná                      | Délka období od 1 do 62 dnů.                                                        |
| `Lekari`         | povinná                      | Pole 1 až 100 lékařů.                                                               |
| `Autor`          | `""`                         | Textová informace o autorovi konfigurace. Výpočet neovlivní.                        |
| `Pracovnici`     | 2                            | Počet výpočetních vláken od 1 do 64. Počet lékařů určuje pole `Lekari`.             |
| `Rezim`          | `"VSE"`                      | `VSE` projde možnosti, `LIMIT` hlídá počet výsledků, `TIMEOUT` hlídá čas.           |
| `Limit`          | 1                            | Od 1 do 9 223 372 036 854 775 807 rozpisů. Použije se v režimu `LIMIT`.             |
| `Sekundy`        | 30                           | Od 1 do 86 400 sekund v režimu `TIMEOUT`.                                           |
| `ZakazPoNocni`   | `false`                      | Při `true` nesmí mít lékař po noční následující den denní službu.                   |
| `UkladatVse`     | `false`                      | Při `true` se každý nalezený rozpis zapisuje průběžně do CSV.                       |
| `Denni`, `Nocni` | po jednom lékaři             | Dva samostatné objekty obsazení.                                                    |
| `Zmeny`          | `[]`                         | Pole výjimek z běžného obsazení.                                                    |

Hodnoty `Limit` a `Sekundy` musí být platné i v režimu, který je nepoužívá.

### Lékař

Dny se číslují od 1 do `Dni` od začátku plánu. Například při začátku ve středu je den 1 středa. Kód při práci s polem používá index 0. Jména a názvy oborů se porovnávají přesně.

| Položka                  | Výchozí hodnota    | Pravidlo                                                                                                 |
| ------------------------ | ------------------ | -------------------------------------------------------------------------------------------------------- |
| `Jmeno`                  | povinné            | Jedinečné neprázdné jméno bez řídicích znaků a mezer na okrajích.                                        |
| `MuzeDenni`, `MuzeNocni` | obě `true`         | Povolí lékaři příslušný druh služby.                                                                     |
| `NedostupneDny`          | `[]`               | Čísla dnů, kdy nesmí pracovat vůbec.                                                                     |
| `BezDenni`, `BezNocni`   | `[]`               | Čísla dnů zakázaných jen pro daný druh služby.                                                           |
| `MinSmen`                | 0                  | Nezáporné minimum služeb za celé období.                                                                 |
| `MaxSmen`                | maximum typu `int` | Nejméně `MinSmen`. Nula lékaře vyřadí ze všech směn.                                                     |
| `MaxDniZaSebou`          | maximum typu `int` | Alespoň 1. Volný den přeruší řadu služeb.                                                                |
| `MaxNociZaSebou`         | maximum typu `int` | Alespoň 1. Denní směna nebo volno přeruší řadu nocí.                                                     |
| `MinDennichTydne`        | 0                  | Od 0 do 7 denních služeb v každém sedmidenním úseku od začátku plánu. Platí i pro poslední neúplný úsek. |
| `Kvalifikace`            | `[]`               | Pole neprázdných názvů oborů.                                                                            |
| `NesmiS`                 | `[]`               | Jména lékařů, se kterými nesmí být na stejné směně.                                                      |
| `DnyZakazuDvojic`        | `[]`               | Omezí platnost `NesmiS` na uvedené dny. Prázdné pole znamená zákaz po celé období.                       |
| `VyzadujeJednohoZ`       | `[]`               | Pokud je seznam vyplněný, na stejné směně musí být aspoň jeden uvedený kolega.                           |
| `Preferuje`              | `""`               | `D` pro den, `N` pro noc, prázdný text bez preference. Mění pořadí hledání, nezaručuje přidělení směny.  |

U vztahů musí každé jméno patřit jinému lékaři ze stejného souboru. Pro zákaz společné směny stačí uvést vztah u jednoho z dvojice.

### Obsazení a výjimky

V objektu obsazení je volitelný `Pocet` od 0 do 100, výchozí 1. Nula znamená, že směnu není třeba obsadit. Volitelný objekt `Kvalifikace` je ve výchozím stavu prázdný. Každý klíč je neprázdný název oboru, hodnota je celé minimum od 1 do `Pocet`. Lékař s více obory se může započítat do více minim.

Následující ukázka je část konfigurace pro období dlouhé alespoň sedm dní.

```json
{
  "Denni": { "Pocet": 2, "Kvalifikace": { "Chirurgie": 1 } },
  "Zmeny": [{ "Dny": [6, 7], "Nocni": false, "Obsazeni": { "Pocet": 1 } }]
}
```

Každá změna vyžaduje neprázdné pole `Dny`, logickou hodnotu `Nocni` a objekt `Obsazeni`. Stejnou směnu ve stejný den nelze změnit dvakrát. Změna nahrazuje celé obsazení. V příkladu se šestý a sedmý den vyžaduje jeden člověk bez povinného oboru. Pokud má i on být chirurg, musí se kvalifikace zopakovat uvnitř změny.

## 5. Návrh aplikace

| Umístění                            | Obsah                                                             |
| ----------------------------------- | ----------------------------------------------------------------- |
| [src/Program.cs](../src/Program.cs) | Vstupní bod, menu, čtení voleb a výpis zpráv.                     |
| [src/Modely](../src/Modely)         | Nastavení, lékaři, směny a rozpis.                                |
| [src/Sluzby](../src/Sluzby)         | Načtení, kontrola pravidel, hledání, řízení vláken, export a log. |
| [config](../config)                 | Šest ukázkových vstupů JSON.                                      |
| [bin](../bin)                       | Skripty pro Windows.                                              |
| [test](../test)                     | Testovací projekt a čtyři sady testů.                             |
| `doc`                               | Dokumentace v jednom souboru Markdown.                            |
| `logs`, `vystupy`                   | Vznikají při používání programu.                                  |

### Diagram tříd (UML)

Diagram ukazuje hlavní třídy a vybrané metody. Šipka s přerušovanou čarou znamená, že jedna třída používá druhou.

```mermaid
classDiagram
    class Program {
        +Main(args)
    }
    class SpravceKonfigurace {
        +Nacti(cesta)
        +Over(k)
    }
    class Konfigurace {
        +int Dni
        +string Rezim
        +Potreba(den, noc)
    }
    class Lekar {
        +string Jmeno
        +int MinSmen
        +int MaxSmen
    }
    class SpravceVypoctu {
        +long Pocet
        +Pauza(pozastavit)
        +Zastav()
        +Nahled()
    }
    class Planovac {
        +Hledej(nalezeno, stop)
        ~Projdi()
    }
    class Rozpis {
        +Nastav(den, lekar, smena)
        +Kopie()
    }
    class Pravidla {
        +MuzeSlouzit()
        +PlatnyTym()
        +SplnitelnaMinima()
    }
    Program ..> SpravceKonfigurace
    SpravceKonfigurace ..> Konfigurace
    Konfigurace "1" *-- "1..100" Lekar
    Konfigurace "1" *-- "2" Obsazeni : zaklad
    Konfigurace "1" *-- "0..*" Zmena
    Zmena *-- Obsazeni
    Program --> SpravceVypoctu
    SpravceVypoctu --> Konfigurace
    SpravceVypoctu --> Planovac
    SpravceVypoctu ..> Diagnostika
    SpravceVypoctu --> Logger
    SpravceVypoctu ..> Export
    Planovac ..> Pravidla
    Planovac ..> Rozpis
    Export ..> Rozpis
    Rozpis --> Smena
```

### Jak vzniká rozpis

Program používá **backtracking**. Postupně obsazuje jednotlivé dny. Když už rozpis nejde dokončit, vrátí se k předchozímu výběru a zkusí jinou možnost.

1. Pro daný den se vyberou lékaři, kteří mají čas a nepřekročili limit směn.
2. Z dostupných lékařů se sestaví denní tým. Zkontrolují se kvalifikace a vztahy mezi lékaři.
3. Ze zbývajících lékařů se stejným způsobem sestaví noční tým.
4. Program ověří, jestli ještě lze splnit minimální počty směn. Pokud někomu chybějí dvě služby a zbývá už jen jeden den, nemá smysl v této variantě pokračovat.
5. Pokud jsou pravidla splněna, výpočet pokračuje dalším dnem. Po obsazení posledního dne se započítá hotový rozpis.
6. Při návratu se odeberou přidělené služby, upraví se počty směn a vyzkouší se další kombinace.

Na jedné směně tvoří Adam a Barbora stejný tým jako Barbora a Adam. Aby se stejná možnost nezapočítala dvakrát, vybírá se další člen týmu vždy až za předchozím v seznamu.

Třída `Rozpis` ukládá služby do tabulky. Řádky představují dny a sloupce jednotlivé lékaře. Každé políčko má hodnotu `Volno`, `Denni` nebo `Nocni`. Pracovní tabulka se během hledání mění, proto se do náhledu ukládají kopie hotových rozpisů.

### Rozdělení práce mezi vlákna

Program používá návrhový vzor **producent a konzumenti**. Jedno vlákno připraví možné rozpisy prvního dne a vloží jejich kopie do fronty. Další vlákna, označená v programu jako pracovníci, si z fronty vybírají úlohy a dopočítají zbývající dny.

U VO1 jsou pro první den dvě možnosti. Jeden pracovník může pokračovat s Adamem na denní směně a druhý s Barborou. Každý najde dvě možnosti pro úterý. Při čtyřech pracovnících tak mohou dva zůstat bez úlohy.

- Fronta `BlockingCollection` pojme čtyřnásobek počtu pracovníků. Po naplnění čeká na uvolnění místa.
- Zámek `lock` zajistí, že se při přijetí výsledku zkontroluje limit, přidělí číslo a případně zapíše CSV vždy jen pro jeden rozpis najednou.
- `ManualResetEventSlim` umožňuje pozastavení a pokračování. `CancellationToken` slouží k zastavení práce včetně ukončení po vypršení času.

Třída `SpravceVypoctu` funguje jako **fasáda**. Sdružuje ovládání vláken do několika metod. Při volbě `4` tak stačí zavolat `Pauza(true)`. Podrobnosti o jednotlivých vláknech řeší správce.

## 6. Průběh výpočtu

Sekvenční diagram ukazuje, co se stane po výběru zadání, spuštění výpočtu a uložení výsledků.

```mermaid
sequenceDiagram
    actor U as Uživatel
    participant M as Program
    participant K as SpravceKonfigurace
    participant S as SpravceVypoctu
    participant D as Diagnostika
    participant P as Planovac
    participant E as Export
    U->>M: 1 – vybrat soubor
    M->>K: Načíst a zkontrolovat JSON
    alt Chybný soubor
        K-->>M: Chyba
        M-->>U: Vysvětlení chyby
    else Platný soubor
        K-->>M: Konfigurace
        U->>M: 2 – spustit výpočet
        M->>S: Zahájit výpočet
        S->>D: Ověřit počty a kvalifikace
        D-->>S: Výsledek kontroly
        alt Nedostatek lékařů
            S-->>M: Bez řešení a důvod
        else Základní kontrola prošla
            S->>P: Rozdělit práci a hledat rozpisy
            loop Každý nalezený rozpis
                P-->>S: Hotový rozpis
                S->>S: Započítat výsledek
                opt Zapnuté průběžné ukládání
                    S->>E: Zapsat rozpis do CSV
                end
            end
            S-->>M: Počet rozpisů a důvod ukončení
        end
        M-->>U: Souhrn
        opt Je k dispozici náhled
            U->>M: 8 – uložit náhled
            M->>E: Vytvořit CSV
            M-->>U: Cesta k souboru
        end
    end
```

Volba `9` umožňuje provést základní kontrolu i samostatně. Dostatek lidí na každou směnu ještě nezaručuje platný rozpis. Překážkou mohou být například zakázané dvojice nebo povinné volno po několika službách.

## 7. Export a záznam průběhu

### CSV

Soubor používá UTF-8 s BOM, středník mezi sloupci a jeden řádek pro každý den každého uloženého rozpisu. Všechny čtyři sloupce jsou povinné.

```text
Rozpis;Datum;Denní;Noční
1;2027-02-01;"Adam";"Barbora"
1;2027-02-02;"Adam";"Barbora"
```

| Sloupec | Obsah                                                      |
| ------- | ---------------------------------------------------------- |
| Rozpis  | Celé číslo od 1. Stejné číslo spojuje dny jednoho rozpisu. |
| Datum   | Datum ve formátu `YYYY-MM-DD`.                             |
| Denní   | Jména denního týmu oddělená čárkou a mezerou.              |
| Noční   | Jména nočního týmu stejným způsobem.                       |

Obě pole se jmény jsou v uvozovkách. Prázdný tým se zapíše jako `""`. Uvozovka uvnitř jména se zdvojí. Pokud pole začíná znakem `=`, `+`, `-` nebo `@`, program před něj doplní apostrof kvůli otevření v tabulkovém procesoru.

- Volba `8` vytvoří `vystupy/<id>-nahled-<čas>.csv`. Obsahuje nejvýše deset rozpisů dostupných v okamžiku exportu.
- Při `UkladatVse: true` vzniká od spuštění `vystupy/<id>.csv`. Obsahuje všechny přijaté výsledky daného běhu až do zastavení. Při nulovém počtu řešení obsahuje jen záhlaví.

CSV slouží k prohlížení výsledků. Zpět do plánovače lze načíst pouze konfiguraci JSON.

### Log

Každý běh má vlastní identifikátor složený z času a náhodného identifikátoru GUID. Soubor `logs/<id>.log` zachycuje čas, číslo procesu, číslo vlákna a zprávu. Podle společného identifikátoru lze dohledat log ke konkrétnímu exportu. Relativní cesty se počítají od pracovní složky programu.

## 8. Chyby a jejich řešení

Chyby se vypisují přímo do konzole. Aplikace pro ně nemá vlastní číselné kódy. Skripty `build.bat` a `run.bat` při selhání příkazu dotnet vracejí kód 1.

| Problém                              | Řešení                                                                                             |
| ------------------------------------ | -------------------------------------------------------------------------------------------------- |
| Příkaz `dotnet` se nenašel           | Ověřit instalaci přes `dotnet --list-sdks`. Pro práci se zdrojovým kódem nainstalovat .NET 10 SDK. |
| NuGet nemůže stáhnout balíčky        | Zkontrolovat připojení k internetu a dostupnost zdroje NuGet.                                      |
| Soubor nebo složka neexistuje        | Zkontrolovat cestu a příponu souboru. Volbou `1` načíst správný soubor.                            |
| Chybný JSON                          | Podle čísla řádku a názvu položky opravit zápis, datový typ nebo název klíče.                      |
| Neplatná jména nebo vztahy           | Zkontrolovat duplicity, mezery a přesný zápis jmen v seznamech kolegů.                             |
| Neplatné limity, dny nebo obsazení   | Porovnat hodnoty s tabulkami v části 4. Po opravě znovu načíst soubor.                             |
| Neznámá volba                        | Zadat `?` pro zobrazení nabídky.                                                                   |
| Zatím není co zobrazit ani uložit    | Volbou `3` ověřit stav výpočtu. Náhled je dostupný až po nalezení prvního rozpisu.                 |
| Bez řešení                           | Volbou `9` prověřit dostupnost a kvalifikace. Potom zkontrolovat minima směn a vztahy v týmu.      |
| Chybí oprávnění ke čtení nebo zápisu | Ověřit přístup ke konfiguraci a možnost zápisu do složek `logs` a `vystupy`.                       |
| Chyba výpočtu                        | Zkontrolovat zprávu v konzoli a příslušný log. Při chybě zápisu ověřit také volné místo na disku.  |

## 9. Technologie, závislosti a licence

Aplikace je napsaná v C# pro `net10.0`. Ověření proběhlo ve Windows s .NET SDK 10.0.405. Aplikace využívá standardní knihovny .NET pro konzoli, práci se soubory, `System.Text.Json`, vlákna a bezpečnou frontu. Projekt `src/PROJEKT.csproj` nemá přímé odkazy na další balíčky NuGet.

Rozhraním je konzole, argument s cestou a soubory JSON, CSV a LOG. Program nemá databázi, vlastní síťový protokol, server ani připojení k nemocničnímu systému. Diagramy jsou zapsané v Mermaid a lze je zobrazit v náhledu Markdown na GitHubu.

### Testovací projekt

| Přímý balíček             | Verze  | Úloha                                       | Licence podle balíčku |
| ------------------------- | ------ | ------------------------------------------- | --------------------- |
| Microsoft.NET.Test.Sdk    | 18.7.1 | Spuštění testů přes dotnet test             | MIT                   |
| xunit                     | 2.9.3  | Testovací metody a kontroly výsledků        | Apache-2.0            |
| xunit.runner.visualstudio | 3.1.5  | Vyhledání a spuštění testů xUnit ve VSTestu | Apache-2.0            |

Nepřímé závislosti při ověření:

- Microsoft.CodeCoverage, Microsoft.TestPlatform.ObjectModel a Microsoft.TestPlatform.TestHost ve verzi 18.7.1.
- Newtonsoft.Json 13.0.3, xunit.abstractions 2.0.3 a xunit.analyzers 1.18.0.
- xunit.assert, xunit.core, xunit.extensibility.core a xunit.extensibility.execution ve verzi 2.9.3.

Seznam lze po obnovení balíčků zkontrolovat příkazem `dotnet list test package --include-transitive`.

### Autorství a využití AI

Autorem školního projektu je Tobiáš Bíreš.

Při vývoji projektu jsem využíval nástroje ChatGPT a Codex od OpenAI, zejména při návrhu a implementaci paralelního
zpracování, synchronizaci vláken, tvorbě testů, hledání chyb
a zpracování dokumentace.

Průběh vývoje projektu je zaznamenán v historii Gitu.

### Licence a použití

Repozitář je soukromý a k vlastnímu kódu není přiložena veřejná licence. Projekt je určen k výuce a hodnocení. Knihovny se instalují jako samostatné balíčky a jejich licence jsou uvedené výše. Ukázková data slouží k ověření algoritmu. Program nekontroluje všechny podmínky skutečného nemocničního provozu.

## 10. Testování a výsledky

Testy se spouštějí z kořene projektu.

```powershell
dotnet test test/PROJEKT.Tests.csproj -c Release
```

Dne 1. 1. 2027 prošlo v čisté kopii commitu `6eef3ca` všech **38 testů**. Žádný neselhal a žádný nebyl přeskočen. Samotný běh testů trval přibližně dvě sekundy. VSTest při ověření použil náhradní dočasnou složku pro testovací výstupy.

| Soubor              | Úspěšné | Co kontroluje                                                                        |
| ------------------- | ------: | ------------------------------------------------------------------------------------ |
| KonfiguraceTests.cs |      11 | Načtení, chybný JSON, chybějící soubor, rozsah dnů, jména, limity a změnu obsazení.  |
| PravidlaTests.cs    |      12 | Dostupnost, kolize služeb, odpočinek, řady směn, minima, kvalifikace a vztahy.       |
| PlanovacTests.cs    |       4 | Jedinečnost výsledků, počet řešení, pořadí týmu a nedostatek lidí.                   |
| VypocetTests.cs     |      11 | Dodané konfigurace, paralelní běh, limity, pauzu, pokračování, zastavení, CSV a log. |

### Výsledky dodaných konfigurací

| Soubor                               | Dní | Režim | Výsledek a význam                                                                            |
| ------------------------------------ | --: | ----- | -------------------------------------------------------------------------------------------- |
| [config.json](../config/config.json) |   1 | VSE   | 9 rozpisů. Na denní jsou tři možnosti a pro každou zbývají tři možnosti na noc.              |
| [VO1.json](../config/VO1.json)       |   2 | VSE   | 4 různé rozpisy. Důkaz je uveden pod tabulkou.                                               |
| [VT2.json](../config/VT2.json)       |   7 | VSE   | 4 066 278 rozpisů při zadané dostupnosti, minimu Davida, maximu Evy a zákazu denní po noční. |
| [VU3.json](../config/VU3.json)       |   7 | LIMIT | Nalezeno prvních 10 rozpisů. Obě směny vyžadují dvojici s alespoň jedním chirurgem.          |
| [O4V.json](../config/O4V.json)       |  28 | LIMIT | Nalezen 1 rozpis. O víkendech jsou na denní dva lékaři místo tří.                            |
| [R5X.json](../config/R5X.json)       |   7 | VSE   | 0 rozpisů. Dne 5. 2. 2027 jsou k dispozici jen Eva a Filip na čtyři místa.                   |

U VU3 a O4V je ověřeno dosažení limitu. Celkový počet všech řešení se v těchto dvou případech nezjišťoval.

### Ruční kontrola VO1

Každý den může mít denní směnu Adam nebo Barbora. Druhý lékař musí na noční. V této konfiguraci není omezení mezi pondělím a úterým, takže jsou možné právě 2 × 2 = 4 rozpisy.

| Pondělí den | Pondělí noc | Úterý den | Úterý noc |
| ----------- | ----------- | --------- | --------- |
| Adam        | Barbora     | Adam      | Barbora   |
| Adam        | Barbora     | Barbora   | Adam      |
| Barbora     | Adam        | Adam      | Barbora   |
| Barbora     | Adam        | Barbora   | Adam      |

Po zapnutí zákazu denní směny po noční zůstanou první a poslední řádek. Tuto změnu ověřuje i automatizovaný test.

### Ověření požadavků

- **Vstupy a diagnostika.** Testy ověřily odmítnutí chybných vstupů. Ve spuštěném EXE odhalila diagnostika R5X oba chybějící lékaře.
- **Správnost výpočtu.** Výsledek VO1 odpovídá ručnímu výpočtu. Test s pěti dny našel při jednom i čtyřech pracovnících stejných 32 možností. Samostatné testy ověřily početní i časový limit.
- **Ovládání a export.** Testy ověřily řízení běhu a zápis souborů. Při spuštění přes `run.bat VO1` se zobrazily čtyři rozpisy a export náhledu vytvořil osm datových řádků a záhlaví.
- **Provoz bez IDE.** Skript `build.bat` vytvořil samostatnou verzi pro Windows x64. Spuštění `PROJEKT.exe R5X` proběhlo úspěšně na vývojovém počítači. Spuštění na školním PC se samostatně neověřovalo.

Testy pokrývají hlavní funkce i několik krajních situací. U VT2 test hlídá, zda se výsledek po úpravě kódu nezměnil. U VO1 je navíc možné všechny varianty ověřit ručně podle tabulky.

## 11. Historie projektu a známá omezení

| Datum        | Commit               | Změna                                              |
| ------------ | -------------------- | -------------------------------------------------- |
| 17. 12. 2026 | `c7798f9`            | Založení projektu a třída lékaře.                  |
| 21. 12. 2026 | `b5fc3c7`            | Kombinace denních a nočních služeb.                |
| 27. 12. 2026 | `51fcd15`, `10cc213` | Rekurzivní výpočet VO1 a dostupnost lékařů ve VT2. |
| 31. 12. 2026 | `25eba54`            | Rozdělení složek, JSON a rozšíření pravidel.       |
| 1. 1. 2027   | `7efbc9f`            | Paralelní výpočet, menu, export a logování.        |
| 1. 1. 2027   | `6eef3ca`            | Automatizované testy.                              |

### Známá omezení

- Počet možností rychle roste. I u dvou lékařů bez dalších omezení jsou pro každý den dvě možnosti, tedy pro 28 dní už 268 435 456 rozpisů. Pro první kontrolu větší úlohy je vhodný režim `LIMIT`.
- Průběžné ukládání všech výsledků může rychle zaplnit disk. Po skončení běhu bez této volby lze zpětně uložit jen náhled.
- Preference řídí pořadí zkoušení. Program nevybírá nejrovnoměrnější rozpis. Při souběžném běhu se může měnit i první nalezená varianta.
- Týdenní minimum se automaticky nekrátí pro poslední neúplný týden. Při dvou zbývajících dnech nejde splnit minimum tří denních služeb.
- U VU3 test ověřuje zastavení po deseti rozpisech. Správnost přepisu kvalifikací ze zadání do JSON je nutné ověřit samostatně.
