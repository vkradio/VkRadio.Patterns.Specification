using System.Linq.Expressions;

namespace VkRadio.Patterns.Specification;

public class Specification<T> : ISpecification<T>
{
    protected ISpecificationBuilder<T> Query { get; }

    protected Specification() => Query = new SpecificationBuilder<T>(this);

    public List<Expression<Func<T, bool>>> WhereExpressions { get; } = [];

    public List<(Expression<Func<T, object>> KeySelector, bool Descending)> OrderExpressions { get; } = [];

    public List<Expression<Func<T, object>>> IncludeExpressions { get; } = [];

    public int? Take { get; internal set; }

    public int? Skip { get; internal set; }

    //public bool AsNoTracking { get; internal set; }

    public virtual IEnumerable<T> Evaluate(IEnumerable<T> entities)
    {
        foreach (var criteria in WhereExpressions)
        {
            entities = entities.Where(criteria.Compile());
        }

        IOrderedEnumerable<T>? ordered = null;

        for (var i = 0; i < OrderExpressions.Count; i++)
        {
            var (selector, descending) = OrderExpressions[i];
            var compiled = selector.Compile();

            ordered = i == 0
                ? (descending ? entities.OrderByDescending(compiled) : entities.OrderBy(compiled))
                : (descending ? ordered!.ThenByDescending(compiled) : ordered!.ThenBy(compiled));
        }

        if (ordered is not null)
        {
            entities = ordered;
        }

        if (Skip.HasValue)
        {
            entities = entities.Skip(Skip.Value);
        }

        if (Take.HasValue)
        {
            entities = entities.Take(Take.Value);
        }

        return entities;
    }
}

//public abstract class Specification<T, TResult> : Specification<T>, ISpecification<T, TResult>
//{
//    protected new ISpecificationBuilder<T, TResult> Query { get; }

//    protected Specification() => Query = new SpecificationBuilder<T, TResult>(this);

//    public Expression<Func<T, TResult>>? Selector { get; internal set; }

//    public new IEnumerable<TResult> Evaluate(IEnumerable<T> entities)
//    {
//        if (Selector is null)
//        {
//            throw new InvalidOperationException("Selector must be defined for projected specifications.");
//        }

//        return base.Evaluate(entities).Select(Selector.Compile());
//    }
//}
