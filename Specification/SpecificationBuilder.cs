using System.Linq.Expressions;

namespace VkRadio.Patterns.Specification;

internal sealed class SpecificationBuilder<T>(Specification<T> spec) : ISpecificationBuilder<T>
{
    public ISpecificationBuilder<T> Where(Expression<Func<T, bool>> criteria)
    {
        spec.WhereExpressions.Add(criteria);
        return this;
    }

    public ISpecificationBuilder<T> OrderBy(Expression<Func<T, object>> keySelector)
    {
        spec.OrderExpressions.Add((keySelector, false));
        return this;
    }

    public ISpecificationBuilder<T> OrderByDescending(Expression<Func<T, object>> keySelector)
    {
        spec.OrderExpressions.Add((keySelector, true));
        return this;
    }

    public ISpecificationBuilder<T> Include(Expression<Func<T, object>> keySelector)
    {
        spec.IncludeExpressions.Add(keySelector);
        return this;
    }

    public ISpecificationBuilder<T> Skip(int skip)
    {
        spec.Skip = skip;
        return this;
    }

    public ISpecificationBuilder<T> Take(int take)
    {
        spec.Take = take;
        return this;
    }

    //public ISpecificationBuilder<T> AsNoTracking()
    //{
    //    spec.AsNoTracking = true;
    //    return this;
    //}
}

//internal sealed class SpecificationBuilder<T, TResult>(Specification<T, TResult> spec) : ISpecificationBuilder<T, TResult>
//{
//    public ISpecificationBuilder<T, TResult> Select(Expression<Func<T, TResult>> selector)
//    {
//        spec.Selector = selector;
//        return this;
//    }

//    public ISpecificationBuilder<T> Where(Expression<Func<T, bool>> criteria)
//    {
//        spec.WhereExpressions.Add(criteria);
//        return this;
//    }

//    public ISpecificationBuilder<T> OrderBy(Expression<Func<T, object>> keySelector)
//    {
//        spec.OrderExpressions.Add((keySelector, false));
//        return this;
//    }

//    public ISpecificationBuilder<T> OrderByDescending(Expression<Func<T, object>> keySelector)
//    {
//        spec.OrderExpressions.Add((keySelector, true));
//        return this;
//    }

//    public ISpecificationBuilder<T> Skip(int skip)
//    {
//        spec.Skip = skip;
//        return this;
//    }

//    public ISpecificationBuilder<T> Take(int take)
//    {
//        spec.Take = take;
//        return this;
//    }

//    public ISpecificationBuilder<T> AsNoTracking()
//    {
//        spec.AsNoTracking = true;
//        return this;
//    }
//}
