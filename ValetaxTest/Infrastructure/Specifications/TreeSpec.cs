using System.Linq.Expressions;
using ValetaxTest.Abstractions.Specifications;

namespace ValetaxTest.Infrastructure.Specifications
{
    public class TreeSpec<T> : BaseSpecification<T> where T : class
    {
        public TreeSpec(Expression<Func<T,bool>> criteria) : base (criteria)
        { }
    }
}
