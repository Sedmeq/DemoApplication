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
        IEnumerable<PersonDto> GetAll();
        PersonDto GetById(int personId);
        void Update(int personId, PersonDto personDto);
        void Delete(int personId);
    }
}
