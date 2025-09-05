namespace Restaurante.Shared.Models
{
    public class Pedido
    {
        public int PedidoID { get; set; }
        public int ClienteID { get; set; }
        public Cliente Cliente { get; set; }
        public DateTime DataPedido { get; set; } = DateTime.Now;
        public string Status { get; set; } = "Pendente";
        public List<ItemPedido> Itens { get; set; } = new();
    }
}
