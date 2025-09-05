using Microsoft.EntityFrameworkCore;
using Restaurante.Shared.Data;
using Restaurante.Shared;

var builder = WebApplication.CreateBuilder(args);

// Conexão com MSSQL Server
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Adiciona suporte a controllers com views
builder.Services.AddControllersWithViews();

// Adiciona suporte a sessão (para login de cliente)
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30); // Tempo de expiração da sessão
    options.Cookie.HttpOnly = true; // Protege contra scripts
    options.Cookie.IsEssential = true; // Necessário mesmo se o usuário não aceitar cookies
});

var app = builder.Build();

// Ativa arquivos estáticos (css, js, imagens)
app.UseStaticFiles();

// Habilita roteamento
app.UseRouting();

// Ativa a sessão antes de mapear rotas
app.UseSession();

// Rotas padrão
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

// Executa seed inicial para popular banco
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    DbSeeder.Seed(db);
}

// Executa a aplicação
app.Run();
