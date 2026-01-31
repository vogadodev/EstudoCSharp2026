using Microsoft.AspNetCore.Mvc;
using PadroesDeProjetos.SpecificationPattern.Records;
using PadroesDeProjetos.SpecificationPattern.Specifications.CustomerSpec;

namespace PadroesDeProjetos.SpecificationPattern.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CustomerController: ControllerBase
    {
        private readonly IIsLeadSpecification _isLeadSpecification;
        public CustomerController(IIsLeadSpecification isLeadSpecification)
        {
            _isLeadSpecification = isLeadSpecification;
        }
        [HttpPost("created")]
        public IActionResult CreatedCustomer()
        {
            var customer = new Models.Customer(
                id: "1",
                name: " ",
                address: new Address("Main St", "123", "City"),
                phoneNumber: null,
                email: "");
            _isLeadSpecification.IsSatisfiedBy(customer);            

            return Ok("Specification Pattern - CustomerController");
        }
    }
}
