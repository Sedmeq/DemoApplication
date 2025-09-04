using DemoApplication.Domain;
using DemoApplication.Repo;

namespace DemoApplication.DomainService
{
    public class PersonDomainService : IPersonDomainService
    {
        private readonly IPersonRepo _personRepo;

        // Konstruktoru 'public' etməyi unutmayın
        public PersonDomainService(IPersonRepo personRepo)
        {
            _personRepo = personRepo;
        }

        public PersonDomain AddPerson(PersonDomain person)
        {
            // Gələcəkdə burada biznes məntiqi ola bilər (məsələn, eyni adda ikinci şəxs olmasın)
            return _personRepo.AddPerson(person);
        }

        public IEnumerable<PersonDomain> GetAllPersons()
        {
            return _personRepo.GetAllPersons();
        }

        public PersonDomain GetPersonById(int personId)
        {
            return _personRepo.GetPersonById(personId);
        }

        public PersonDomain UpdatePerson(PersonDomain person)
        {
            return _personRepo.UpdatePerson(person);
        }

        public void DeletePerson(int personId)
        {
            _personRepo.DeletePerson(personId);
        }
    }
}
