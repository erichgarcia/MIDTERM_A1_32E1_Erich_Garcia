using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

namespace MIDTERM_A1_BasicAuth_Garcia.Data
{
    public class BasicAuthDBContext : DbContext
    {
        public BasicAuthDBContext(DbContextOptions<BasicAuthDBContext> options) : base(options)
        {
        }
        public DbSet<User> Users { get; set; }
    }
}
