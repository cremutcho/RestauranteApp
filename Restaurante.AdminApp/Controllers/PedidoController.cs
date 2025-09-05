using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Restaurante.Shared.Data;
using Restaurante.Shared.Models;
using System.Threading.Tasks;

namespace Restaurante.AdminApp.Controllers
{
    public class PedidoController : Controller
    {
        private readonly AppDbContext _context;

        public PedidoController(AppDbContext context)
        {
            _context = context;
        }

        // GET: Pedido
        public async Task<IActionResult> Index()
        {
            var pedidos = await _context.Pedidos
                .Include(p => p.Cliente)
                .Include(p => p.Itens)
                    .ThenInclude(i => i.Produto)
                .ToListAsync();

            return View(pedidos);
        }

        // GET: Pedido/AlterarStatus/5
        public async Task<IActionResult> AlterarStatus(int id, string novoStatus)
        {
            var pedido = await _context.Pedidos.FindAsync(id);
            if (pedido == null) return NotFound();

            pedido.Status = novoStatus;
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }
    }
}
