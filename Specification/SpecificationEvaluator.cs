namespace VkRadio.Patterns.Specification;

public static class SpecificationEvaluator
{
    public static IQueryable<T> ApplySpecification<T>(this IQueryable<T> query, ISpecification<T> spec) where T : class
    {
        //if (spec.AsNoTracking) query = query.AsNoTracking();

        foreach (var include in spec.IncludeExpressions)
        {
            throw new NotImplementedException();
        }

        foreach (var criteria in spec.WhereExpressions)
        {
            query = query.Where(criteria);
        }

        IOrderedQueryable<T>? ordered = null;

        for (var i = 0; i < spec.OrderExpressions.Count; i++)
        {
            var (selector, descending) = spec.OrderExpressions[i];
            ordered = i == 0
                ? (descending ? query.OrderByDescending(selector) : query.OrderBy(selector))
                : (descending ? ordered!.ThenByDescending(selector) : ordered!.ThenBy(selector));
        }

        if (ordered is not null)
        {
            query = ordered;
        }

        if (spec.Skip.HasValue)
        {
            query = query.Skip(spec.Skip.Value);
        }

        if (spec.Take.HasValue)
        {
            query = query.Take(spec.Take.Value);
        }

        return query;
    }
}
