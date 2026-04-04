namespace Diploma1.Application.Queries;

/// <summary>
/// Результат постраничной выборки.
/// </summary>
/// <typeparam name="T">Тип элемента.</typeparam>
public sealed class PagedResult<T>
{
    /// <summary>
    /// Элементы текущей страницы.
    /// </summary>
    public IReadOnlyList<T> Items { get; }

    /// <summary>
    /// Общее количество элементов (без пагинации).
    /// </summary>
    public int TotalCount { get; }

    /// <summary>
    /// Текущая страница (1-based).
    /// </summary>
    public int Page { get; }

    /// <summary>
    /// Размер страницы.
    /// </summary>
    public int PageSize { get; }

    /// <summary>
    /// Общее количество страниц.
    /// </summary>
    public int TotalPages => PageSize > 0 ? (int)Math.Ceiling((double)TotalCount / PageSize) : 0;

    /// <summary>
    /// Есть ли предыдущая страница.
    /// </summary>
    public bool HasPreviousPage => Page > 1;

    /// <summary>
    /// Есть ли следующая страница.
    /// </summary>
    public bool HasNextPage => Page < TotalPages;

    /// <summary>
    /// Индекс первого элемента на текущей странице (0-based).
    /// </summary>
    public int FirstItemIndex => (Page - 1) * PageSize;

    /// <summary>
    /// Индекс последнего элемента на текущей странице (0-based).
    /// </summary>
    public int LastItemIndex => Math.Min(FirstItemIndex + PageSize - 1, TotalCount - 1);

    public PagedResult(IReadOnlyList<T> items, int totalCount, int page, int pageSize)
    {
        Items = items;
        TotalCount = totalCount;
        Page = page;
        PageSize = pageSize;
    }

    /// <summary>
    /// Создаёт пустой результат.
    /// </summary>
    public static PagedResult<T> Empty(int page = 1, int pageSize = 20)
        => new(Array.Empty<T>(), 0, page, pageSize);

    /// <summary>
    /// Создаёт результат из полной коллекции с применением пагинации.
    /// </summary>
    public static PagedResult<T> FromCollection(IEnumerable<T> source, int page, int pageSize)
    {
        var list = source.ToList();
        var items = list
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToList();

        return new PagedResult<T>(items, list.Count, page, pageSize);
    }

    /// <summary>
    /// Преобразует элементы страницы в другой тип.
    /// </summary>
    public PagedResult<TResult> Map<TResult>(Func<T, TResult> selector)
    {
        var mapped = Items.Select(selector).ToList();
        return new PagedResult<TResult>(mapped, TotalCount, Page, PageSize);
    }
}
