using System.Globalization;
using QuestPDF.Fluent;
using QuestPDF.Infrastructure;
using QuestPDF.Helpers;

namespace WallCalendar;

public class CalendarLogic : IDocument
{
    private static readonly char[] FieldSeparators = [',', ';', '|', '\t'];
    private static readonly string[] ImageExtensions = [".jpg", ".jpeg", ".png", ".tiff", ".tif"];

    // Properties

    public DateOnly DateBegin { get; set; } = new DateOnly(DateTime.Now.Year + 1, 1, 1);

    public DateOnly DateEnd { get; set; } = new DateOnly(DateTime.Now.Year + 1, 12, 31);

    public IEnumerable<CalendarItem> Holidays { get; set; } = [];

    public IEnumerable<CalendarItem> Names { get; set; } = [];

    public IEnumerable<CalendarItem> Events { get; set; } = [];

    public string Language { get; set; } = "cs";

    public string? PictureFolder { get; set; }

    public int PageWidth { get; set; } = 297;

    public int PageHeight { get; set; } = 210;

    public int Bleed { get; set; } = 0;

    public void Compose(IDocumentContainer container)
    {
        // Add title page to the document
        container = this.AddPicturePage(container, 0);

        // Add months
        var currentMonth = this.DateBegin;
        while (currentMonth <= this.DateEnd)
        {
            Console.WriteLine($"Generating {currentMonth:MMMM yyyy}:");

            // Add picture and calendar page to the document
            container = this.AddPicturePage(container, currentMonth.Month);
            container = this.AddCalendarPage(container, currentMonth.Year, currentMonth.Month);

            // Increase month
            currentMonth = currentMonth.AddMonths(1);
        }

        // Add end page to the document
        this.AddPicturePage(container, 99);
    }

    /// <summary>
    /// Loads calendar items from a text file (month, day, text). The file is read only once
    /// and invalid lines are skipped.
    /// </summary>
    public static List<CalendarItem> LoadCalendarItemsFromFile (string fileName)
    {
        var items = new List<CalendarItem>();

        foreach (var line in File.ReadLines(fileName))
        {
            // Skip comments and empty lines
            if (string.IsNullOrWhiteSpace(line) || line.StartsWith('#'))
                continue;

            // Parse lines and skip invalid ones
            var parts = line.Split(FieldSeparators, 3);
            if (parts.Length != 3
                || !int.TryParse(parts[0], out var month)
                || !int.TryParse(parts[1], out var day))
                continue;

            items.Add(new CalendarItem(month, day, parts[2].Trim()));
        }

        return items;
    }

    /// <summary>
    /// Holidays whose date changes every year (Good Friday and Easter Monday).
    /// They are calculated, so holidays.txt contains only fixed-date holidays.
    /// </summary>
    private static IEnumerable<CalendarItem> GetMovableHolidays (int year, string lang)
    {
        var easterSunday = GetEasterSunday(year);
        var goodFriday = easterSunday.AddDays(-2);
        var easterMonday = easterSunday.AddDays(1);

        string goodFridayName = lang == "sk" ? "Veľký piatok" : "Velký pátek";
        string easterSundayName = lang == "sk" ? "Veľkonočná nedeľa" : "Boží hod velikonoční";
        string easterMondayName = lang == "sk" ? "Veľkonočný pondelok" : "Velikonoční pondělí";

        yield return new CalendarItem(goodFriday.Month, goodFriday.Day, goodFridayName);
        yield return new CalendarItem(easterSunday.Month, easterSunday.Day, easterSundayName);
        yield return new CalendarItem(easterMonday.Month, easterMonday.Day, easterMondayName);
    }

    /// <summary>
    /// Easter Sunday in the Gregorian calendar (anonymous Gregorian algorithm).
    /// </summary>
    private static DateOnly GetEasterSunday (int year)
    {
        int a = year % 19;
        int b = year / 100;
        int c = year % 100;
        int d = b / 4;
        int e = b % 4;
        int f = (b + 8) / 25;
        int g = (b - f + 1) / 3;
        int h = (19 * a + b - d - g + 15) % 30;
        int i = c / 4;
        int k = c % 4;
        int l = (32 + 2 * e + 2 * i - h - k) % 7;
        int m = (a + 11 * h + 22 * l) / 451;
        int month = (h + l - 7 * m + 114) / 31;
        int day = (h + l - 7 * m + 114) % 31 + 1;

        return new DateOnly(year, month, day);
    }

    private IDocumentContainer AddPicturePage (IDocumentContainer container, int month)
    {
        if (string.IsNullOrWhiteSpace(this.PictureFolder))
            return container;
        var picturePath = Path.Combine(this.PictureFolder, $"{month:00}");

        return container.Page(page =>
        {
            page.Size(new PageSize(this.PageWidth + 2 * this.Bleed, this.PageHeight + 2 * this.Bleed, Unit.Millimetre));
            page.Margin(0, Unit.Millimetre);

            // Add image if found
            var imageFound = false;
            foreach (var extension in ImageExtensions)
            {
                if (File.Exists(picturePath + extension))
                {
                    page.Content().Image(picturePath + extension).FitArea().WithRasterDpi(300);
                    imageFound = true;
                    break;
                }
            }

            // Add placeholder if image not found
            if (!imageFound) page.Content().AlignMiddle().Text($"PLACEHOLDER FOR\n{picturePath}")
                .AlignCenter().FontFamily("Lato");
        });
    }

    private IDocumentContainer AddCalendarPage (IDocumentContainer container, int year, int month)
    {
        // Generate calendar interval to match entire weeks
        var calendarBegin = new DateTime(year, month, 1);
        while (calendarBegin.DayOfWeek != CultureInfo.CurrentCulture.DateTimeFormat.FirstDayOfWeek)
        {
            calendarBegin = calendarBegin.AddDays(-1);
        }

        var calendarEnd = new DateTime(year, month, 1).AddMonths(1);
        while (calendarEnd.DayOfWeek != CultureInfo.CurrentCulture.DateTimeFormat.FirstDayOfWeek)
        {
            calendarEnd = calendarEnd.AddDays(1);
        }

        // Calculate row height based on number of weeks in the month
        var numberOfWeeks = (int)Math.Ceiling((calendarEnd - calendarBegin).TotalDays / 7);
        var rowHeight = 169f / numberOfWeeks;
        Console.WriteLine($"  Number of weeks: {numberOfWeeks}");

        // Materialize the items once for the whole page (they are searched for every day)
        var holidays = this.Holidays.Concat(GetMovableHolidays(year, this.Language)).ToList();
        var names = this.Names.ToList();
        var events = this.Events.ToList();

        container = container.Page(page =>
        {
            // page.Size(PageSizes.A4.Landscape()); // A4 landscape
            page.Size(new PageSize(this.PageWidth + 2 * this.Bleed, this.PageHeight + 2 * this.Bleed, Unit.Millimetre));
            page.DefaultTextStyle(style => style.FontFamily("Lato").FontSize(12));
            page.Margin(10 + this.Bleed, Unit.Millimetre);
            page.MarginTop(15 + this.Bleed, Unit.Millimetre);
            page.Header()
                .Height(15 , Unit.Millimetre)
                .Row(r =>
                {
                    r.RelativeItem().Text(new DateOnly(year, month, 1).ToString("MMMM yyyy").ToUpper()).FontSize(24).Light();
                    // r.RelativeItem().Text("Here come some picture description.").AlignRight().FontSize(8);
                });

            // Create table
            page.Content().Table(table =>
            {
                // Define columns
                table.ColumnsDefinition(columns =>
                {
                    for (var i = 0; i < 7; i++)
                    {
                        columns.RelativeColumn();
                    }
                });

                var currentDay = calendarBegin;
                while(true)
                {
                    // Get day properties
                    var todaysEvents = events.Where(e => e.Month == currentDay.Month && e.Day == currentDay.Day);
                    var todaysHolidays = holidays.Where(e => e.Month == currentDay.Month && e.Day == currentDay.Day);
                    var todaysNames = names.Where(e => e.Month == currentDay.Month && e.Day == currentDay.Day);
                    var isExtraDay = currentDay.Month != month;
                    var isHoliday = todaysHolidays.Any() || currentDay.DayOfWeek == DayOfWeek.Saturday || currentDay.DayOfWeek == DayOfWeek.Sunday;

                    // Bold text only for holidays and weekends of the current month
                    var isEmphasized = isHoliday && !isExtraDay;

                    // Create table cell
                    var cell = table.Cell()
                        .Border(.5f, Unit.Point)
                        .Height(rowHeight, Unit.Millimetre)
                        .PaddingHorizontal(2, Unit.Millimetre);

                    // Format according to day properties
                    if (isExtraDay && isHoliday)
                    {
                        cell = cell.DefaultTextStyle(style => style.FontColor(Color.FromHex("#F0A8A8")));
                    }
                    else if (isExtraDay)
                    {
                        cell = cell.DefaultTextStyle(style => style.FontColor(Color.FromHex("#ccc")));
                    }
                    else if (isHoliday)
                    {
                        cell = cell.DefaultTextStyle(style => style.FontColor(Color.FromHex("#FF0000")));                    
                    }                    

                    cell.Column(c =>
                    {
                        // Day name and number
                        var dayNameText = currentDay.ToString("dddd", CultureInfo.CurrentCulture);
                        dayNameText = CultureInfo.CurrentCulture.TextInfo.ToUpper(dayNameText[..1]) + dayNameText[1..];
                        c.Item().Row(row =>
                        {
                            var dayName = row.RelativeItem().Text(dayNameText).AlignLeft().FontSize(10);
                            if (isEmphasized) dayName = dayName.Bold();

                            var dayNumber = row.AutoItem().Text(currentDay.Day.ToString()).AlignRight();
                            if (isEmphasized) dayNumber = dayNumber.Bold();
                        });

                        // Name days
                        foreach (var name in todaysNames)
                        {
                            c.Item().PaddingBottom(2, Unit.Millimetre).Text(name.Text).AlignRight().FontSize(10);
                        }

                        // Holidays
                        foreach (var holiday in todaysHolidays)
                        {
                            c.Item().Text(holiday.Text).AlignLeft().FontSize(8).Italic();
                        }

                        // Events
                        var eventColor = Color.FromHex(isExtraDay ? "#AFEEEE" : "#00BFFF");
                        foreach (var ev in todaysEvents)
                        {
                            c.Item().Text(ev.Text).AlignLeft().FontSize(8).FontColor(eventColor);
                        }
                    });

                    // Prepare next day
                    currentDay = currentDay.AddDays(1);
                    if (currentDay == calendarEnd)
                        break;
                }
            });
        });
        
        return container;
    }

    public record CalendarItem (int Month, int Day, string Text);
}