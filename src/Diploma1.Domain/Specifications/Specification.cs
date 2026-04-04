namespace Diploma1.Domain.Specifications;

/// <summary>
/// Базовый интерфейс спецификации (паттерн Specification).
/// Позволяет описывать бизнес-правила в виде компонуемых предикатов.
/// </summary>
/// <typeparam name="T">Тип сущности, к которой применяется спецификация.</typeparam>
public interface ISpecification<T>
{
    /// <summary>
    /// Проверяет, удовлетворяет ли сущность данной спецификации.
    /// </summary>
    bool IsSatisfiedBy(T entity);

    /// <summary>
    /// Возвращает предикат для фильтрации коллекций.
    /// </summary>
    Func<T, bool> ToFunc();
}

/// <summary>
/// Базовая реализация спецификации с поддержкой комбинирования.
/// </summary>
public abstract class Specification<T> : ISpecification<T>
{
    public abstract bool IsSatisfiedBy(T entity);

    public Func<T, bool> ToFunc() => IsSatisfiedBy;

    /// <summary>
    /// Логическое И двух спецификаций.
    /// </summary>
    public Specification<T> And(Specification<T> other)
        => new AndSpecification<T>(this, other);

    /// <summary>
    /// Логическое ИЛИ двух спецификаций.
    /// </summary>
    public Specification<T> Or(Specification<T> other)
        => new OrSpecification<T>(this, other);

    /// <summary>
    /// Логическое НЕ (инверсия спецификации).
    /// </summary>
    public Specification<T> Not()
        => new NotSpecification<T>(this);
}

/// <summary>
/// Комбинация двух спецификаций через логическое И.
/// </summary>
internal sealed class AndSpecification<T> : Specification<T>
{
    private readonly Specification<T> _left;
    private readonly Specification<T> _right;

    public AndSpecification(Specification<T> left, Specification<T> right)
    {
        _left = left;
        _right = right;
    }

    public override bool IsSatisfiedBy(T entity)
        => _left.IsSatisfiedBy(entity) && _right.IsSatisfiedBy(entity);
}

/// <summary>
/// Комбинация двух спецификаций через логическое ИЛИ.
/// </summary>
internal sealed class OrSpecification<T> : Specification<T>
{
    private readonly Specification<T> _left;
    private readonly Specification<T> _right;

    public OrSpecification(Specification<T> left, Specification<T> right)
    {
        _left = left;
        _right = right;
    }

    public override bool IsSatisfiedBy(T entity)
        => _left.IsSatisfiedBy(entity) || _right.IsSatisfiedBy(entity);
}

/// <summary>
/// Инверсия спецификации (логическое НЕ).
/// </summary>
internal sealed class NotSpecification<T> : Specification<T>
{
    private readonly Specification<T> _inner;

    public NotSpecification(Specification<T> inner)
    {
        _inner = inner;
    }

    public override bool IsSatisfiedBy(T entity)
        => !_inner.IsSatisfiedBy(entity);
}

/// <summary>
/// Методы расширения для применения спецификаций к коллекциям.
/// </summary>
public static class SpecificationExtensions
{
    /// <summary>
    /// Фильтрует коллекцию по спецификации.
    /// </summary>
    public static IEnumerable<T> Where<T>(this IEnumerable<T> source, ISpecification<T> spec)
        => source.Where(spec.ToFunc());

    /// <summary>
    /// Проверяет, есть ли хотя бы один элемент, удовлетворяющий спецификации.
    /// </summary>
    public static bool Any<T>(this IEnumerable<T> source, ISpecification<T> spec)
        => source.Any(spec.ToFunc());

    /// <summary>
    /// Проверяет, все ли элементы удовлетворяют спецификации.
    /// </summary>
    public static bool All<T>(this IEnumerable<T> source, ISpecification<T> spec)
        => source.All(spec.ToFunc());

    /// <summary>
    /// Подсчитывает количество элементов, удовлетворяющих спецификации.
    /// </summary>
    public static int Count<T>(this IEnumerable<T> source, ISpecification<T> spec)
        => source.Count(spec.ToFunc());

    /// <summary>
    /// Возвращает первый элемент, удовлетворяющий спецификации, или null.
    /// </summary>
    public static T? FirstOrDefault<T>(this IEnumerable<T> source, ISpecification<T> spec)
        => source.FirstOrDefault(spec.ToFunc());
}
