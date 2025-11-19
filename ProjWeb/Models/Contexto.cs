using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace ProjWeb.Models
{
    public class Contexto : DbContext
    {

        public Contexto(DbContextOptions<Contexto> options) : base(options)
        {
        }

        public DbSet<Personagem> Personagens { get; set; }
        public DbSet<Item> Itens { get; set; }
        public DbSet<Profissao> Profissaos { get; set; }
        public DbSet<Universo> Universos { get; set; }


    }
}
