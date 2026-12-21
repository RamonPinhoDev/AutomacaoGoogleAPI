using AutomacaoGoogleAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace AutomacaoGoogleAPI.Data
{
    public class AppDbContext : DbContext
    {


        public AppDbContext()
        {
        }

        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }



        public DbSet<Empresas> Empresas { get; set; }
        public DbSet<BigsTechs> BigsTechs { get; set; }
        public DbSet<EmpresasTechsSalvador> EmpresasTechsSalvador { get; set; }

        public DbSet<TecRecruteLinkedin> TecRecruteLinkedin { get; set; }
        public DbSet<NaoEntregue> NaoEntregue { get; set; }


        





    }
}
