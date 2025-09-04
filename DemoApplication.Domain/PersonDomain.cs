using System.ComponentModel.DataAnnotations;

namespace DemoApplication.Domain
{
    public class PersonDomain
    {
        [Key]
        public int PersonId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }

    }
}
