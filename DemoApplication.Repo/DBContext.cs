using DemoApplication.Domain;
using Microsoft.EntityFrameworkCore;

namespace DemoApplication.Repo
{
    public class DBContext : DbContext
    {
        public DBContext(DbContextOptions<DBContext> options) : base(options)
        {
        }

        public DbSet<PersonDomain> Persons { get; set; }
    }
}
