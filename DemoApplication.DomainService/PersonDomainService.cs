using DemoApplication.Domain;
using DemoApplication.Repo;

namespace DemoApplication.DomainService
{
    public class PersonDomainService : IPersonDomainService
    {
        private readonly IPersonRepo _personRepo;
        PersonDomainService(IPersonRepo personRepo)
        {
            _personRepo = personRepo;   
        }
        public PersonDomain AddPerson(PersonDomain person)
        {
            var response = _personRepo.SavePerson(person);
            return response;
        }
    }
}
