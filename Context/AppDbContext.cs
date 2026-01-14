using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using minimal.Model;

namespace minimal.Context
{
    public class AppDbContext : DbContext
    {

        private readonly IConfiguration connectionSettings; //variável que recebe as informações da conexão no appsettings

        public AppDbContext(IConfiguration _connectionSettings) //construtor para realizar a injeção automática na variável connectionSettings
        {
            this.connectionSettings = _connectionSettings;
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder) //Realizando conexão manualmente
        {
            if (!optionsBuilder.IsConfigured) //Se as configurações não forem executas na classe Program será executado
            {
                var conn = this.connectionSettings.GetConnectionString("mysql")?.ToString();

                if (!string.IsNullOrEmpty(conn))
                {
                    optionsBuilder.UseMySql(conn, ServerVersion.AutoDetect(conn)); //Método que realiza a conexão
                }

            }
        }


        /*****************************************TABELAS**********************************************/

        public DbSet<Usuario> usuarios { get; set; } = default!; //Objeto que recebe dados da tabela Usuarios;

        public DbSet<Veiculo> veiculos { get; set; } = default!; //Objeto que recebe dados da tabela Usuarios;

        /*************************************** MÉTODOS ***********************************************/

        protected override void OnModelCreating(ModelBuilder modelBuilder) // Método para realizar insert na tabela
        {
            modelBuilder.Entity<Usuario>().HasData(
                new Usuario
                {
                    Id  = 2,
                    Nome = "leaN",
                    Idade = 25,
                    Email = "teste@email.com",
                    Senha = "1234"
                }
            );
        }
    }
}
