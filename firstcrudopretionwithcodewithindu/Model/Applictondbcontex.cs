using Microsoft.EntityFrameworkCore;

namespace firstcrudopretionwithcodewithindu.Model
{
    public class Applictondbcontex : DbContext
    {
        public Applictondbcontex(DbContextOptions<Applictondbcontex> options)
           : base(options)
        {
        }
        public DbSet<User> Users { get; set; }

        public DbSet<Userproflie> Userproflie { get; set; }

        public DbSet<product> Products { get; set; }
    }
}
