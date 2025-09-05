using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Restaurante.Shared.Data;
using Restaurante.Shared.Models;

namespace Restaurante.ClienteApp.Controllers
{
    public class AccountController : Controller
    {
        private readonly AppDbContext _context;

        public AccountController(AppDbContext context)
        {
            _context = context;
        }

        // =============================
        // 1) LOGIN
        // =============================

        // GET: Login
        public IActionResult Login()
        {
            return View();
        }

        // POST: Login
        [HttpPost]
        public async Task<IActionResult> Login(string email, string senha)
        {
            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(senha))
            {
                ViewBag.Erro = "Email e senha são obrigatórios.";
                return View();
            }

            var cliente = await _context.Clientes.FirstOrDefaultAsync(c => c.Email == email);

            if (cliente == null || !BCrypt.Net.BCrypt.Verify(senha, cliente.SenhaHash))
            {
                ViewBag.Erro = "Email ou senha inválidos.";
                return View();
            }

            // Salvar o cliente logado em sessão
            HttpContext.Session.SetInt32("ClienteID", cliente.ClienteID);
            HttpContext.Session.SetString("ClienteNome", cliente.Nome);

            return RedirectToAction("Index", "Home");
        }

        // =============================
        // 2) REGISTER / CADASTRO
        // =============================

        // GET: Register
        public IActionResult Register()
        {
            return View();
        }

        // POST: Register
        [HttpPost]
        public async Task<IActionResult> Register(string nome, string email, string telefone, string senha)
        {
            // Validação de campos
            if (string.IsNullOrEmpty(nome) || string.IsNullOrEmpty(email) || string.IsNullOrEmpty(senha))
            {
                ViewBag.Erro = "Preencha todos os campos obrigatórios.";
                return View();
            }

            // Verifica se já existe cliente com esse email
            if (await _context.Clientes.AnyAsync(c => c.Email == email))
            {
                ViewBag.Erro = "Já existe um cliente com esse email.";
                return View();
            }

            // Cria novo cliente com senha hash
            var cliente = new Cliente
            {
                Nome = nome,
                Email = email,
                Telefone = telefone,
                SenhaHash = BCrypt.Net.BCrypt.HashPassword(senha)
            };

            _context.Clientes.Add(cliente);
            await _context.SaveChangesAsync();

            // Login automático após cadastro
            HttpContext.Session.SetInt32("ClienteID", cliente.ClienteID);
            HttpContext.Session.SetString("ClienteNome", cliente.Nome);

            return RedirectToAction("Index", "Home");
        }

        // =============================
        // 3) LOGOUT
        // =============================

        // GET: Logout
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index", "Home");
        }
    }
}
