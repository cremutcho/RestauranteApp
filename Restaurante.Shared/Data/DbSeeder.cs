using Restaurante.Shared.Data;
using Restaurante.Shared.Models;

namespace Restaurante.Shared
{
    public static class DbSeeder
    {
        public static void Seed(AppDbContext context)
        {
            context.Database.EnsureCreated();

            if (!context.Produtos.Any())
            {
                context.Produtos.AddRange(
                    new Produto { Nome = "Hambúrguer", Preco = 20.0m },
                    new Produto { Nome = "Pizza", Preco = 35.0m },
                    new Produto { Nome = "Refrigerante", Preco = 5.0m }
                );
            }

            if (!context.Clientes.Any())
            {
                context.Clientes.Add(
                    new Cliente
                    {
                        Nome = "Cliente Teste",
                        Email = "cliente@restaurante.com", // corrigido
                        Telefone = "1111-1111",
                        SenhaHash = BCrypt.Net.BCrypt.HashPassword("123456") // senha inicial
                    }
                );
            }

            context.SaveChanges();

        }
    }
}
