namespace Restaurante.ClienteApp.Models
{
    public class CarrinhoViewModel
    {
        public int ProdutoID { get; set; }
        public string Nome { get; set; } = string.Empty;
        public decimal Preco { get; set; }
        public int Quantidade { get; set; }

        public decimal Total => Preco * Quantidade;
    }
}
