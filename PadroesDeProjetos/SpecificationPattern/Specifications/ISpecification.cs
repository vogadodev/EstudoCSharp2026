using PadroesDeProjetos.SpecificationPattern.Models;

namespace PadroesDeProjetos.SpecificationPattern.Specifications
{
    public interface ISpecification<T>  where T : IEntity
    {
        bool IsSatisfiedBy(T entity);
    }
}
