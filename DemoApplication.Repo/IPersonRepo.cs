using DemoApplication.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DemoApplication.Repo
{
    public interface IPersonRepo
    {
        PersonDomain SavePerson(PersonDomain person);
    }
}
