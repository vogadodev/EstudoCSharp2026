using PadroesDeProjetos.SpecificationPattern.Records;

namespace PadroesDeProjetos.SpecificationPattern.Models
{
    public class Customer : IEntity
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public Address Address { get; set; }
        public string PhoneNumber { get; set; }
        public string Email { get; set; }
        public Customer(string id, string name, Address address, string phoneNumber, string email)
        {
            Id = id;
            Name = name;
            if(string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentException("Name is not null", nameof(name));
            }
            Address = address;
            PhoneNumber = phoneNumber;
            Email = email;
        }
    }

    //No Specification Pattern
    //Precisamos criar métodos específicos para cada regra de negócio
    //Por exemplo: o Customner é válido se informar apenas o Id e o Name?
    //Isso tem que ser visto com o ProductSpecification e confirmado com o especialista de domínio.
    //Também ajuda no principio da responsabilidade única. 
    //Cada método ou classe de validação tem uma única responsabilidade.
    //E isso facilita a manutenção e a evolução do código.
    //E também cumpre a regra do LODID de Open/Closed Principle.

}
