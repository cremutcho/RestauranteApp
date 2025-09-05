namespace Restaurante.Shared.Models
{
    public class Cliente
    {
        public int ClienteID { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Telefone { get; set; } = string.Empty;
        public string SenhaHash { get; set; } = string.Empty; // senha protegida
        public List<Pedido> Pedidos { get; set; } = new();
    }
}

