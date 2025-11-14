using Friday.Models;
using Microsoft.EntityFrameworkCore;

namespace Friday.Data
{
    public class MyDbcontext:DbContext
    {
        public MyDbcontext(DbContextOptions<MyDbcontext> options) : base(options) { }
        public DbSet<User> Users { get; set; }  
    }
}
