using DemoApplication.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DemoApplication.DomainService
{
    public interface IPersonDomainService
    {
        PersonDomain AddPerson(PersonDomain person);
        IEnumerable<PersonDomain> GetAllPersons();
        PersonDomain GetPersonById(int personId);
        PersonDomain UpdatePerson(PersonDomain person);
        void DeletePerson(int personId);
    }
}
