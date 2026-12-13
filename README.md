## 🌐 Jazyk / Language Selection

*Klikněte na sekci níže pro zobrazení v češtině nebo angličtině.*
*Click on a section below to toggle between Czech and English.*

---

<details open>
<summary>🇨🇿 <strong>ČEŠTINA (Czech Version)</strong></summary>

# WallCalendar – Generátor nástěnného kalendáře v C#

Tento projekt je jednoduchá, ale praktická aplikace v jazyce **C# (.NET)** pro automatické generování tiskového nástěnného kalendáře ve formátu PDF.

Aplikace využívá knihovnu **QuestPDF** pro vytváření profesionálně vypadajících dokumentů a umožňuje kombinovat:

- fotografie pro jednotlivé měsíce,
- státní svátky české, i slovenské,
- jmeniny české, i slovenské,
- vlastní události,
- automaticky generovaný měsíční kalendář.

Výsledkem je vícestránkový PDF dokument připravený pro tisk.

---

## Funkce aplikace

### Generování kalendáře

- Dvoujazyčná verze, možnost přepínání mezi českým a slovenským kalendářem
- Automatické vytvoření kalendáře pro celý zadaný rok
- Vytvoření úvodní titulní stránky s fotografií
- Vytvoření samostatné fotografie pro každý měsíc
- Vytvoření kalendářové stránky pro každý měsíc
- Automatické vytvoření závěrečné stránky
- Export do PDF dokumentu

### Fotografie

- Podpora obrázků:
  - JPG
  - JPEG
  - PNG
  - TIFF
  - TIF
- Automatické přiřazení fotografií podle čísla měsíce
- Samostatná titulní stránka (00)
- Samostatná závěrečná stránka (99)
- Automatické zobrazení zástupného místa (placeholder), pokud obrázek neexistuje

### Státní svátky

- Načítání svátků z externího textového souboru
- Automatický výpočet pohyblivých velikonočních svátků:
  - Velký pátek
  - Velikonoční neděle (Boží Hod velikonoční)
  - Velikonoční pondělí
- Zvýraznění svátků červenou barvou

### Jmeniny

- Načítání jmenin z externího textového souboru
- Zobrazení jmeniny v příslušném dni kalendáře

### Události

- Načítání vlastních událostí z textového souboru
- Možnost přidání narozenin, výročí, firemních akcí a dalších významných dnů
- Barevné zvýraznění událostí

### Formátování kalendáře

- Automatické přizpůsobení počtu řádků podle konkrétního měsíce
- Správné zarovnání týdnů
- Automatické doplnění dnů předchozího a následujícího měsíce
- Zvýraznění víkendů
- Zvýraznění svátků
- České a slovenské názvy měsíců
- České a slovenské názvy dnů v týdnu

---

## Konfigurace vstupních souborů

Aplikace používá několik jednoduchých textových souborů.

### holidays.txt

Obsahuje pevně stanovené státní svátky.

Příklad:

```text
1,1,Den obnovy samostatného českého státu
5,1,Svátek práce
12,24,Štědrý den
```

### names.txt

Obsahuje jmeniny.

```text
1,1,Nový rok
1,2,Karina
1,3,Radmila
```

### events.txt

Obsahuje vlastní uživatelské události.

```text
3,12,Narozeniny
7,25,Dovolená
11,1,Výročí firmy
```

### pictures/

Adresář obsahující obrázky jednotlivých měsíců.

```text
pictures/
├── 00.jpg
├── 01.jpg
├── 02.jpg
├── ...
├── 12.jpg
└── 99.jpg
```

---

## Struktura projektu

```text
WallCalendar/
├── Assets/
│   ├── stranka_kalendare.png
│   ├── stranka_obrazku.png
│   └── tvorba_kalendare.png
├── pictures/
│   ├── 00.jpg
│   ├── 01.jpg
│   ├── 02.jpg
│   ├── ...
│   ├── 12.jpg
│   └── 99.jpg
├── CalendarLogic.cs
├── Program.cs
├── WallCalendar.csproj
├── czholidays.txt
├── skholidays.txt
├── cznames.txt
├── sknames.txt
├── events.txt
├── NuGet.Config
├── README.md
└── WallCalendar.sln
```

### Odpovědnost jednotlivých částí

#### Program.cs

Vstupní bod aplikace.

Zajišťuje:

- nastavení české lokalizace,
- načtení datových souborů,
- vytvoření instance kalendáře,
- generování PDF dokumentu,
- zpracování chyb.

#### CalendarLogic.cs

Hlavní logika aplikace.

Obsahuje:

- generování PDF dokumentu,
- načítání dat ze souborů,
- výpočet velikonočních svátků,
- tvorbu kalendářových stránek,
- tvorbu fotografických stránek,
- formátování výstupu.

---

## Použité technologie

### .NET

- C#
- DateOnly
- LINQ
- IEnumerable<T>
- Record typy
- File API

### QuestPDF

- IDocument
- IDocumentContainer
- Kompozice stránek
- Tabulkové rozvržení
- Dynamická tvorba PDF
- Práce s obrázky

### Lokalizace

- CultureInfo
- cs-CZ a sk-SK kultura
- Automatické české a slovenské  názvy měsíců
- Automatické a slovenské české názvy dnů

---

## Použité techniky

- Objektově orientované programování (OOP)
- Oddělení vstupní vrstvy od logiky
- Generování PDF dokumentů
- Práce se souborovým systémem
- Validace vstupních dat
- Parsování textových souborů
- Automatický výpočet pohyblivých svátků
- Dynamické sestavení kalendářové mřížky
- Práce s kolekcemi
- LINQ dotazy
- Exception handling (try-catch)
- Automatické škálování obrázků
- Lokalizace pomocí CultureInfo

---

## Ukázka použití

```csharp
var doc = new CalendarLogic
{
    Holidays = CalendarLogic.LoadCalendarItemsFromFile("holidays.txt"),
    Names = CalendarLogic.LoadCalendarItemsFromFile("names.txt"),
    Events = CalendarLogic.LoadCalendarItemsFromFile("events.txt"),
    PictureFolder = "pictures",
    Bleed = 0
};

doc.GeneratePdfAndShow();
```

---

## Vlastnosti generovaného kalendáře

- Formát stránky nastavitelný v milimetrech
- Možnost nastavení spadávky (bleed)
- Automatický počet řádků podle konkrétního měsíce
- Víkendy zvýrazněné červenou barvou
- Svátky zvýrazněné kurzívou
- Jmeniny zobrazené v kalendářových polích
- Události zvýrazněné modrou barvou
- Podpora profesionálního tisku
- Možnost nastavení jazyka a národní verze kalendáře (český/slovensky)

---

## Možná budoucí rozšíření

- Export do PNG
- Generování stolních kalendářů
- Automatické načítání svátků z internetu
- Grafické uživatelské rozhraní (WPF)
- Přidávání událostí přes GUI
- Integrace s Outlook kalendářem
- Podpora QR kódů

---

## Release

**v1.0.0**

- První veřejná verze
- Generování PDF kalendáře
- Podpora fotografií
- Načítání svátků
- Načítání jmenin
- Načítání událostí
- Automatický výpočet velikonočních svátků
- Česká lokalizace
- Generování profesionálního PDF pomocí QuestPDF

**v1.1.0**

- Doplněná slovenská lokalizace
- Možnost přepínání mezi jazyky

---

### 📸 Ukázky aplikace

#### Tvorba kalendáře

![Tvorba kalendáře](WallCalendar/Assets/tvorba_kalendare.png)

#### Stránka obrázku

![Stránka obrázku](WallCalendar/Assets/stranka_obrazku.png)

#### Stránka kalendária

![Stránka kalendária](WallCalendar/Assets/stranka_kalendare.png)

</details>

---

<details>
<summary>🇺🇸 <strong>ENGLISH (English Version)</strong></summary>

# WallCalendar – Wall Calendar Generator in C#

This project is a simple yet practical application written in **C# (.NET)** designed to automatically generate a printable wall calendar in PDF format.

The application utilizes the **QuestPDF** library to create professional-looking documents and allows for the integration of:

- photos for individual months,
- public holidays czech and slovak,
- name days czech and slovak,
- custom events,
- an automatically generated monthly calendar.

The result is a multi-page PDF document ready for printing. ---

## Application Features

### Calendar Generation

- Bilingual version, option to switch between Czech and Slovak calendars
- Automatic creation of a calendar for the entire specified year
- Creation of an introductory cover page with a photo
- Creation of a separate photo for each month
- Creation of a calendar page for each month
- Automatic creation of a final page
- Export to a PDF document

### Photos

- Supported image formats:
- JPG
- JPEG
- PNG
- TIFF
- TIF
- Automatic assignment of photos based on the month number
- Dedicated cover page (00)
- Dedicated final page (99)
- Automatic display of a placeholder if an image is missing

### Public Holidays

- Loading of holidays from an external text file
- Automatic calculation of movable Easter holidays:
- Good Friday
- Easter Sunday (Easter Day)
- Easter Monday
- Highlighting of holidays in red

### Name Days

- Loading of name days from an external text file
- Display of the name day on the corresponding calendar date

### Events

- Loading of custom events from a text file
- Option to add birthdays, anniversaries, corporate events, and other significant dates
- Color-coding of events

### Calendar Formatting

- Automatic adjustment of the number of rows based on the specific month
- Correct alignment of weeks
- Automatic inclusion of days from the preceding and following months
- Highlighting of weekends
- Highlighting of public holidays
- Czech and Slovaklabels months
- Czech and Slovak names for the days of the week

---

## Input File Configuration

The application uses several simple text files.

### holidays.txt

Contains fixed public holidays.

Example:

```text
1,1,Restoration of the Independent Czech State Day
5,1,Labour Day
12,24,Christmas Eve
```

### names.txt

Contains name days.

```text
1,1,New Year's Day
1,2,Karina
1,3,Radmila
```

### events.txt

Contains custom user events.

```text
3,12,Birthday
7,25,Vacation
11,1,Company Anniversary
```

### pictures/

A directory containing images for individual months.

```text
pictures/
├── 00.jpg
├── 01.jpg
├── 02.jpg
├── ...
├── 12.jpg
└── 99.jpg
```

---

## Project Structure

```text
WallCalendar/
├── Assets/
│   ├── stranka_kalendare.png
│   ├── stranka_obrazku.png
│   └── tvorba_kalendare.png
├── pictures/
│   ├── 00.jpg
│   ├── 01.jpg
│   ├── 02.jpg
│   ├── ...
│   ├── 12.jpg
│   └── 99.jpg
├── CalendarLogic.cs
├── Program.cs
├── WallCalendar.csproj
├── czholidays.txt
├── skholidays.txt
├── cznames.txt
├── sknames.txt
├── events.txt
├── NuGet.Config
├── README.md
└── WallCalendar.sln
```

### Responsibilities of Individual Components

#### Program.cs

The application's entry point.

Handles:

- setting the Czech locale,
- loading data files,
- instantiating the calendar,
- generating the PDF document,
- error handling.

#### CalendarLogic.cs

The core logic of the application. Includes:

- PDF document generation,
- loading data from files,
- calculation of Easter holidays,
- creation of calendar pages,
- creation of photo pages,
- output formatting.

---

## Technologies Used

### .NET

- C#
- DateOnly
- LINQ
- IEnumerable<T>
- Record types
- File API

### QuestPDF

- IDocument
- IDocumentContainer
- Page composition
- Table layout
- Dynamic PDF creation
- Working with images

### Localization

- CultureInfo
- cs-CZ and sk-SK culture
- Automatic Czech and Slovak month names
- Automatic Czech and Slovak day names

---

## Techniques Used

- Object-Oriented Programming (OOP)
- Separation of the input layer from logic
- PDF document generation
- Working with the file system
- Input data validation
- Parsing text files
- Automatic calculation of movable holidays
- Dynamic construction of the calendar grid
- Working with collections
- LINQ queries
- Exception handling (try-catch)
- Automatic image scaling
- Localization using CultureInfo

---

## Usage Example

```csharp
var doc = new CalendarLogic
{
Holidays = CalendarLogic.LoadCalendarItemsFromFile("holidays.txt"),
Names = CalendarLogic.LoadCalendarItemsFromFile("names.txt"),
Events = CalendarLogic.LoadCalendarItemsFromFile("events.txt"),
PictureFolder = "pictures",
Bleed = 0
};

doc.GeneratePdfAndShow();
```

---

## Features of the Generated Calendar

- Option to set the language and national version of the calendar (Czech/Slovak)
- Page format configurable in millimeters
- Bleed settings available
- Automatic adjustment of the number of rows based on the specific month
- Weekends highlighted in red
- Public holidays highlighted in italics
- Name days displayed within the calendar cells
- Events highlighted in blue
- Support for professional printing

---

## Potential Future Enhancements

- Export to PNG
- Generation of desk calendars
- Automatic retrieval of public holidays from the internet
- Graphical User Interface (WPF)
- Adding events via the GUI
- Integration with Outlook Calendar
- QR code support

---

## Release

**v1.0.0**

- Initial public release
- PDF calendar generation
- Photo support
- Loading

**v1.1.0**

- Added Slovak localization
- Option to switch between languages

---

### 📸 App Screenshots

#### Creating a calendar

![Creating a calendar](WallCalendar/Assets/tvorba_kalendare.png)

#### Image page

![Image page](WallCalendar/Assets/stranka_obrazku.png)

#### Calendar Page

![Calendar Page](WallCalendar/Assets/stranka_kalendare.png)

</details>