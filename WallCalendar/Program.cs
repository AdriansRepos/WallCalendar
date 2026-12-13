using System.Globalization;
using QuestPDF.Fluent;
using QuestPDF.Infrastructure;
using WallCalendar;

QuestPDF.Settings.License = LicenseType.Community;

// Czech names of months and days (set also as the default for any other thread)
var culture = new CultureInfo("cs-CZ");
CultureInfo.DefaultThreadCurrentCulture = culture;
CultureInfo.CurrentCulture = culture;

try
{
    var doc = new CalendarLogic
    {
        Holidays = CalendarLogic.LoadCalendarItemsFromFile("czholidays.txt"),
        Names = CalendarLogic.LoadCalendarItemsFromFile("cznames.txt"),
        Events = CalendarLogic.LoadCalendarItemsFromFile("events.txt"),
        PictureFolder = "pictures",
        Bleed = 0
    };

    doc.GeneratePdfAndShow();
}
catch (Exception ex)
{
    Console.WriteLine($"Nepodařilo se vytvořit kalendář: {ex.Message}");
    return 1;
}

return 0;