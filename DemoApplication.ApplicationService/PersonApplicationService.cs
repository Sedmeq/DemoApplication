using DemoApplication.Domain;
using DemoApplication.DomainService;

namespace DemoApplication.ApplicationService
{
    public class PersonApplicationService : IPersonApplicationService
    {
        private readonly IPersonDomainService _personDomainService;

        PersonApplicationService(IPersonDomainService personDomainService)
        {
            _personDomainService = personDomainService;
        }
        public PersonDto Add(PersonDto person)
        {
            var personDomain = new PersonDomain
            {
                FirstName = person.FirstName,
                LastName = person.LastName
            };

            var response = _personDomainService.AddPerson(personDomain);

            return person;
        }
    }
}
