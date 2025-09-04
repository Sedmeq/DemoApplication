using DemoApplication.Domain;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DemoApplication.Repo
{
    public class PersonRepo : IPersonRepo
    {
        private readonly DBContext _context;

        public PersonRepo(DBContext context)
        {
            _context = context;
        }

        public PersonDomain AddPerson(PersonDomain person)
        {
            _context.Persons.Add(person);
            _context.SaveChanges();
            return person;
        }

        public IEnumerable<PersonDomain> GetAllPersons()
        {
            return _context.Persons.ToList();
        }

        public PersonDomain GetPersonById(int personId)
        {
            return _context.Persons.Find(personId);
        }

        public PersonDomain UpdatePerson(PersonDomain person)
        {
            _context.Entry(person).State = EntityState.Modified;
            _context.SaveChanges();
            return person;
        }

        public void DeletePerson(int personId)
        {
            var person = _context.Persons.Find(personId);
            if (person != null)
            {
                _context.Persons.Remove(person);
                _context.SaveChanges();
            }
        }
    }
}
