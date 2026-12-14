using System.Linq.Expressions;

namespace VkRadio.Patterns.Specification;

public interface ISpecification<T>
{
    List<Expression<Func<T, bool>>> WhereExpressions { get; }

    List<(Expression<Func<T, object>> KeySelector, bool Descending)> OrderExpressions { get; }

    List<Expression<Func<T, object>>> IncludeExpressions { get; }

    int? Take { get; }

    int? Skip { get; }

    //bool AsNoTracking { get; }

    // Runs the specification in-memory for isolated unit tests
    IEnumerable<T> Evaluate(IEnumerable<T> entities);
}

//public interface ISpecification<T, TResult> : ISpecification<T>
//{
//    Expression<Func<T, TResult>>? Selector { get; }

//    new IEnumerable<TResult> Evaluate(IEnumerable<T> entities);
//}
