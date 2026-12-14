using System.Linq.Expressions;

namespace VkRadio.Patterns.Specification;

public interface ISpecificationBuilder<T>
{
    ISpecificationBuilder<T> Where(Expression<Func<T, bool>> criteria);

    ISpecificationBuilder<T> OrderBy(Expression<Func<T, object>> keySelector);

    ISpecificationBuilder<T> OrderByDescending(Expression<Func<T, object>> keySelector);

    ISpecificationBuilder<T> Include(Expression<Func<T, object>> keySelector);

    ISpecificationBuilder<T> Skip(int skip);

    ISpecificationBuilder<T> Take(int take);

    //ISpecificationBuilder<T> AsNoTracking();
}

//public interface ISpecificationBuilder<T, TResult> : ISpecificationBuilder<T>
//{
//    ISpecificationBuilder<T, TResult> Select(Expression<Func<T, TResult>> selector);
//}
