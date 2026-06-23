using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using LHpet.Models;
using Lhpet.Models;

namespace LHpet.Controllers;

public class HomeController : Controller
{
    public IActionResult Index()
    {
        // Criando instâncias de clientes
        Cliente cliente1= new Cliente(1, "João", "123.456.789-00", "joao@email.com", "Buddy");
        Cliente cliente2= new Cliente(2, "Maria", "987.654.321-00", "maria@email.com", "Luna"); 
        Cliente cliente3= new Cliente(3, "Pedro", "456.789.123-00", "pedro@email.com", "Max"); 
        Cliente cliente4= new Cliente(4, "Ana", "321.654.987-00", "ana@email.com", "Bella"); 
        Cliente cliente5= new Cliente(5, "Lucas", "789.123.456-00", "lucas@email.com", "Charlie");

        List<Cliente> clientes = new List<Cliente>
        {
            cliente1,
            cliente2,
            cliente3,
            cliente4,
            cliente5
        };

        ViewBag.listaClientes = clientes;


        // Criando instâncias de fornecedores
        Fornecedor fornecedor1= new Fornecedor(1, "Fornecedor A", "12.345.678/0001-00", "fornecedorA@email.com");
        Fornecedor fornecedor2= new Fornecedor(2, "Fornecedor B", "98.765.432/0001-00", "fornecedorB@email.com");
        Fornecedor fornecedor3= new Fornecedor(3, "Fornecedor C", "45.678.912/0001-00", "fornecedorC@email.com");

        List<Fornecedor> fornecedores = new List<Fornecedor>
        {
            fornecedor1,
            fornecedor2,
            fornecedor3
        };

        ViewBag.listaFornecedores = fornecedores;

        return View();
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
