using Microsoft.EntityFrameworkCore;
using System;

namespace Portfolio_4
{
    public class EscolaContext : DbContext
    {
        public DbSet<Aluno> Alunos { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder options)
        {
            var connectionString = "Server=localhost;Database=escola;Uid=root;Pwd=admin;";

            options.UseMySql(
                connectionString,
                ServerVersion.AutoDetect(connectionString)
            );
        }
    }
}