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
    }
}
