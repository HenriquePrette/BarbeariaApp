using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BarbeariaApp.Models;
using Microsoft.EntityFrameworkCore;

namespace BarbeariaApp.Data
{
    public class BarbeariaContext : DbContext
    {
        public DbSet<Agendamento> Agendamento { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(
            "Server=(localdb)\\mssqllocaldb;Database=BarbeariaDB;Trusted_Connection=True;");
        }
    }
}
