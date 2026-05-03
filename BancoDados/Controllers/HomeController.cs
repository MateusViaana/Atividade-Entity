using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using BancoDados.Models;
using BancoDados.Data;
using Microsoft.EntityFrameworkCore;

namespace BancoDados.Controllers;

public class HomeController : Controller
{
    private readonly AppDbContext _context;

    public HomeController(AppDbContext context)
    {
        _context = context;
    }

    public IActionResult Index()
    {
        try
        {
            var canConnect = _context.Database.CanConnect();

            TesteGet();
            ViewBag.StatusBanco = canConnect ? "Conectado com sucesso!" : "Falha na conexão.";
        }
        catch (Exception ex)
        {
            ViewBag.StatusBanco = $"Erro ao conectar: {ex.Message}";
        }

        return View();
    }

    public IActionResult TesteGet()
    {
        // 1. Garante que o banco e as tabelas existam (Equivalente ao CREATE TABLE IF NOT EXISTS)
        _context.Database.EnsureCreated();
        
        // 2. Adiciona um usuário de teste usando EF
        var novoUsuario = new Usuario { Nome = "Teste", Email = "teste@email.com" };
        
        // Verifica se já existe para evitar erro de Unique no teste
        if (!_context.Usuarios.Any(u => u.Email == novoUsuario.Email))
        {
            _context.Usuarios.Add(novoUsuario);
            _context.SaveChanges();
        }

        // 3. Faz o Select para testar
        var totalRegistros = _context.Usuarios.Count();

        return Ok(new { Mensagem = "Tabela verificada via EF", Total = totalRegistros });
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}