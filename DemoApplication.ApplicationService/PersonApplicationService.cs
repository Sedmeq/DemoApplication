using DemoApplication.Domain;
using DemoApplication.DomainService;
using System;
using System.Collections.Generic;
using System.Linq;

namespace DemoApplication.ApplicationService
{
    public class PersonApplicationService : IPersonApplicationService
    {
        private readonly IPersonDomainService _personDomainService;

        // Konstruktoru 'public' etməyi unutmayın
        public PersonApplicationService(IPersonDomainService personDomainService)
        {
            _personDomainService = personDomainService;
        }

        public PersonDto Add(PersonDto personDto)
        {
            var personDomain = new PersonDomain
            {
                FirstName = personDto.FirstName,
                LastName = personDto.LastName
            };

            var savedPerson = _personDomainService.AddPerson(personDomain);

            return new PersonDto
            {
                PersonId = savedPerson.PersonId,
                FirstName = savedPerson.FirstName,
                LastName = savedPerson.LastName
            };
        }

        public IEnumerable<PersonDto> GetAll()
        {
            return _personDomainService.GetAllPersons()
                .Select(p => new PersonDto
                {
                    PersonId = p.PersonId,
                    FirstName = p.FirstName,
                    LastName = p.LastName
                });
        }

        public PersonDto GetById(int personId)
        {
            var person = _personDomainService.GetPersonById(personId);
            if (person == null) return null;

            return new PersonDto
            {
                PersonId = person.PersonId,
                FirstName = person.FirstName,
                LastName = person.LastName
            };
        }

        public void Update(int personId, PersonDto personDto)
        {
            var existingPerson = _personDomainService.GetPersonById(personId);
            if (existingPerson == null)
            {
                // Və ya Exception ata bilərsiniz
                return;
            }

            existingPerson.FirstName = personDto.FirstName;
            existingPerson.LastName = personDto.LastName;

            _personDomainService.UpdatePerson(existingPerson);
        }

        public void Delete(int personId)
        {
            _personDomainService.DeletePerson(personId);
        }
    }
}
