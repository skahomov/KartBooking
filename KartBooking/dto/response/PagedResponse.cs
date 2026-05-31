namespace KartBooking.dto.response;

/// <summary>
/// Универсальный контракт для пагинированного ответа.
/// </summary>
/// <typeparam name="T">Тип элементов на странице</typeparam>
public record PagedResponse<T>
{
    /// <summary>Элементы текущей страницы</summary>
    public IEnumerable<T> Items { get; init; } = [];

    /// <summary>Номер текущей страницы (начиная с 1)</summary>
    public int PageNumber { get; init; }

    /// <summary>Размер страницы</summary>
    public int PageSize { get; init; }

    /// <summary>Общее количество элементов</summary>
    public int TotalCount { get; init; }

    /// <summary>Общее количество страниц</summary>
    public int TotalPages { get; init; }

    /// <summary>Есть ли следующая страница</summary>
    public bool HasNextPage => PageNumber < TotalPages;

    /// <summary>Есть ли предыдущая страница</summary>
    public bool HasPreviousPage => PageNumber > 1;
}