using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DemoApplication.ApplicationService
{
    public interface IPersonApplicationService
    {
        PersonDto Add(PersonDto person);
    }
}
