using System.Linq.Expressions;

namespace ValetaxTest.Abstractions.Specifications;

public interface ISpecification<T>
{
    Expression<Func<T, bool>>? Criteria { get; }

    List<Expression<Func<T, object>>> Includes { get; }
}