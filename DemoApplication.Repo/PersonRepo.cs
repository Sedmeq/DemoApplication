using DemoApplication.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DemoApplication.Repo
{
    public class PersonRepo : IPersonRepo
    {
        public PersonDomain SavePerson(PersonDomain person)
        {
            return person;
        }
    }
}
