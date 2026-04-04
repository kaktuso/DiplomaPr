namespace Diploma1.Domain.ValueObjects;

/// <summary>
/// Value Object для диапазона дат.
/// Используется для задания периодов (аттестация, медкомиссия, инвентаризация и т.п.).
/// </summary>
public record DateRange
{
    /// <summary>
    /// Начальная дата диапазона.
    /// </summary>
    public DateTime Start { get; }

    /// <summary>
    /// Конечная дата диапазона.
    /// </summary>
    public DateTime End { get; }

    private DateRange(DateTime start, DateTime end)
    {
        Start = start;
        End = end;
    }

    /// <summary>
    /// Создаёт диапазон дат.
    /// </summary>
    /// <param name="start">Начальная дата.</param>
    /// <param name="end">Конечная дата.</param>
    /// <exception cref="ArgumentException">Если начальная дата больше конечной.</exception>
    public static DateRange Create(DateTime start, DateTime end)
    {
        if (start > end)
            throw new ArgumentException(
                $"Начальная дата ({start:dd.MM.yyyy}) не может быть позже конечной ({end:dd.MM.yyyy}).");

        return new DateRange(start.Date, end.Date);
    }

    /// <summary>
    /// Пытается создать диапазон дат.
    /// </summary>
    public static bool TryCreate(DateTime start, DateTime end, out DateRange? result)
    {
        result = null;

        if (start > end)
            return false;

        result = new DateRange(start.Date, end.Date);
        return true;
    }

    /// <summary>
    /// Создаёт диапазон для одного дня.
    /// </summary>
    public static DateRange SingleDay(DateTime date)
        => new(date.Date, date.Date);

    /// <summary>
    /// Создаёт диапазон для текущего месяца.
    /// </summary>
    public static DateRange CurrentMonth()
    {
        var now = DateTime.Today;
        var start = new DateTime(now.Year, now.Month, 1);
        var end = start.AddMonths(1).AddDays(-1);
        return new DateRange(start, end);
    }

    /// <summary>
    /// Создаёт диапазон для текущего года.
    /// </summary>
    public static DateRange CurrentYear()
    {
        var year = DateTime.Today.Year;
        return new DateRange(new DateTime(year, 1, 1), new DateTime(year, 12, 31));
    }

    /// <summary>
    /// Создаёт диапазон за последние N дней от сегодняшней даты.
    /// </summary>
    public static DateRange LastDays(int days)
    {
        if (days <= 0)
            throw new ArgumentOutOfRangeException(nameof(days), "Количество дней должно быть положительным.");

        var today = DateTime.Today;
        return new DateRange(today.AddDays(-days), today);
    }

    /// <summary>
    /// Создаёт диапазон за последние N месяцев от сегодняшней даты.
    /// </summary>
    public static DateRange LastMonths(int months)
    {
        if (months <= 0)
            throw new ArgumentOutOfRangeException(nameof(months), "Количество месяцев должно быть положительным.");

        var today = DateTime.Today;
        return new DateRange(today.AddMonths(-months), today);
    }

    /// <summary>
    /// Проверяет, входит ли указанная дата в диапазон (включительно).
    /// </summary>
    public bool Contains(DateTime date)
        => date.Date >= Start && date.Date <= End;

    /// <summary>
    /// Проверяет, пересекается ли данный диапазон с другим.
    /// </summary>
    public bool Overlaps(DateRange other)
        => Start <= other.End && End >= other.Start;

    /// <summary>
    /// Возвращает пересечение двух диапазонов или null, если они не пересекаются.
    /// </summary>
    public DateRange? Intersect(DateRange other)
    {
        if (!Overlaps(other))
            return null;

        var maxStart = Start > other.Start ? Start : other.Start;
        var minEnd = End < other.End ? End : other.End;
        return new DateRange(maxStart, minEnd);
    }

    /// <summary>
    /// Возвращает объединение двух диапазонов (покрывающий диапазон).
    /// </summary>
    public DateRange Union(DateRange other)
    {
        var minStart = Start < other.Start ? Start : other.Start;
        var maxEnd = End > other.End ? End : other.End;
        return new DateRange(minStart, maxEnd);
    }

    /// <summary>
    /// Возвращает продолжительность диапазона в днях (включительно).
    /// </summary>
    public int DurationInDays => (End - Start).Days + 1;

    /// <summary>
    /// Возвращает продолжительность диапазона.
    /// </summary>
    public TimeSpan Duration => End - Start;

    /// <summary>
    /// Проверяет, истёк ли диапазон (конечная дата в прошлом).
    /// </summary>
    public bool IsExpired => End < DateTime.Today;

    /// <summary>
    /// Проверяет, является ли текущая дата внутри диапазона.
    /// </summary>
    public bool IsActive => Contains(DateTime.Today);

    /// <summary>
    /// Возвращает количество дней до окончания диапазона от сегодня.
    /// Отрицательное значение означает, что диапазон уже истёк.
    /// </summary>
    public int DaysUntilEnd => (End - DateTime.Today).Days;

    /// <summary>
    /// Возвращает последовательность всех дат в диапазоне.
    /// </summary>
    public IEnumerable<DateTime> EnumerateDays()
    {
        for (var date = Start; date <= End; date = date.AddDays(1))
            yield return date;
    }

    public override string ToString()
        => Start == End
            ? Start.ToString("dd.MM.yyyy")
            : $"{Start:dd.MM.yyyy} — {End:dd.MM.yyyy}";
}
