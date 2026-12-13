using System.Globalization;
using QuestPDF.Fluent;
using QuestPDF.Infrastructure;
using WallCalendar;

QuestPDF.Settings.License = LicenseType.Community;

Console.Write("Vyberte jazyk kalendáře / Vyberte jazyk kalendára (1 = CZ, 2 = SK): ");
var choice = Console.ReadLine()?.Trim();

// The default language is Czech; selecting "2" or "sk" switches it to Slovak.
bool isSlovak = choice == "2" || string.Equals(choice, "sk", StringComparison.OrdinalIgnoreCase);

string cultureName = isSlovak ? "sk-SK" : "cs-CZ";
string holidaysFile = isSlovak ? "skholidays.txt" : "czholidays.txt";
string namesFile = isSlovak ? "sknames.txt" : "cznames.txt";

// Culture settings (names of months and days of the week)
var culture = new CultureInfo(cultureName);
CultureInfo.DefaultThreadCurrentCulture = culture;
CultureInfo.DefaultThreadCurrentUICulture = culture;
CultureInfo.CurrentCulture = culture;
CultureInfo.CurrentUICulture = culture;

try
{
    var doc = new CalendarLogic
    {
        Holidays = CalendarLogic.LoadCalendarItemsFromFile(holidaysFile),
        Names = CalendarLogic.LoadCalendarItemsFromFile(namesFile),
        Events = CalendarLogic.LoadCalendarItemsFromFile("events.txt"),
        Language = isSlovak ? "sk" : "cs", // Property for calculating Easter in CalendarLogic
        PictureFolder = "pictures",
        Bleed = 0
    };

    doc.GeneratePdfAndShow();
}
catch (Exception ex)
{
    Console.WriteLine($"Nepodařilo se vytvořit kalendář / Nepodarilo sa vytvoriť kalendár: {ex.Message}");
    return 1;
}

return 0;