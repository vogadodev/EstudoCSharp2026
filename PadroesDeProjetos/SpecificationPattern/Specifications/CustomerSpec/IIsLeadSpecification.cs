using PadroesDeProjetos.SpecificationPattern.Models;

namespace PadroesDeProjetos.SpecificationPattern.Specifications.CustomerSpec
{
    public class IIsLeadSpecification : ISpecification<Customer>
    {
        public bool IsSatisfiedBy(Customer entity)
        {
            return !string.IsNullOrWhiteSpace(entity.Name)
                &&( !string.IsNullOrWhiteSpace(entity.PhoneNumber) || !string.IsNullOrWhiteSpace(entity.Email));
        }
    }
}
