using ITIG3.Models;
using Microsoft.EntityFrameworkCore;

namespace ITIG3.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext()
        {
        }

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {

        }
        public DbSet<Patient> Paitent { get; set; }

        //protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        //{
        //    //optionsBuilder.UseSqlServer("Server=.;Database=ITIG3;MultipleActiveResultSets=true;Integrated Security=True;TrustServerCertificate=True;");
        //    optionsBuilder.UseSqlServer("data source=.;initial catalog=ITIG3;MultipleActiveResultSets=true;Integrated Security=True;TrustServerCertificate=True;");


        //    base.OnConfiguring(optionsBuilder);
        //}


    }
}
