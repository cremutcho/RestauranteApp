using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Restaurante.Shared.Data;
using Restaurante.Shared.Models;
using Restaurante.ClienteApp.Models;

namespace Restaurante.ClienteApp.Controllers
{
    public class PedidoController : Controller
    {
        private readonly AppDbContext _context;

        public PedidoController(AppDbContext context)
        {
            _context = context;
        }

        // GET: Carrinho
        public async Task<IActionResult> Carrinho()
        {
            var clienteId = HttpContext.Session.GetInt32("ClienteID");
            if (clienteId == null)
                return RedirectToAction("Login", "Account");

            // Monta lista de produtos no formato CarrinhoViewModel
            var produtos = await _context.Produtos
                .Select(p => new CarrinhoViewModel
                {
                    ProdutoID = p.ProdutoID,
                    Nome = p.Nome,
                    Preco = p.Preco,
                    Quantidade = 0
                })
                .ToListAsync();

            ViewBag.ClienteId = clienteId.Value;

            return View(produtos);
        }

        // POST: Finalizar Pedido
        [HttpPost]
        public async Task<IActionResult> FinalizarPedido(List<CarrinhoViewModel> itens)
        {
            var clienteId = HttpContext.Session.GetInt32("ClienteID");
            if (clienteId == null)
                return RedirectToAction("Login", "Account");

            if (itens == null || !itens.Any())
                return BadRequest("Nenhum item no pedido.");

            var pedido = new Pedido
            {
                ClienteID = clienteId.Value,
                DataPedido = DateTime.Now,
                Status = "Pendente",
                Itens = new List<ItemPedido>()
            };

            foreach (var item in itens)
            {
                if (item.Quantidade > 0)
                {
                    pedido.Itens.Add(new ItemPedido
                    {
                        ProdutoID = item.ProdutoID,
                        Quantidade = item.Quantidade,
                        ValorUnitario = item.Preco
                    });
                }
            }

            if (!pedido.Itens.Any())
                return BadRequest("Nenhum item selecionado.");

            _context.Pedidos.Add(pedido);
            await _context.SaveChangesAsync();

            return RedirectToAction("Confirmacao", new { id = pedido.PedidoID });
        }

        // GET: Confirmacao
        public async Task<IActionResult> Confirmacao(int id)
        {
            var pedido = await _context.Pedidos
                .Include(p => p.Itens)
                .ThenInclude(i => i.Produto)
                .Include(p => p.Cliente)
                .FirstOrDefaultAsync(p => p.PedidoID == id);

            if (pedido == null) return NotFound();

            return View(pedido);
        }

        // GET: MeusPedidos
        public async Task<IActionResult> MeusPedidos()
        {
            var clienteId = HttpContext.Session.GetInt32("ClienteID");
            if (clienteId == null)
                return RedirectToAction("Login", "Account");

            var pedidos = await _context.Pedidos
                .Where(p => p.ClienteID == clienteId.Value)
                .Include(p => p.Itens)
                .ThenInclude(i => i.Produto)
                .OrderByDescending(p => p.DataPedido)
                .ToListAsync();

            return View(pedidos);
        }
    }
}
