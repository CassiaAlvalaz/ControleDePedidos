using ControleDePedidos.Models.Enums;
using ControleDePedidos.Services;
using Microsoft.AspNetCore.Mvc;

namespace ControleDePedidos.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CardapioController : ControllerBase
{
    private readonly CardapioService _service;
    private static readonly string[] sourceArray = ["Batata Frita", "Refrigerante"];

    public CardapioController(CardapioService service)
    {
        _service = service;
    }

    [HttpGet]
    public IActionResult ListarCardapio()
    {
        try
        {
            var sanduiches = Enum.GetValues(typeof(SanduicheEnum))
           .Cast<SanduicheEnum>()
           .Select(s => new
           {
               Nome = s.ToString(),
               Preco = _service.CardapioSanduiche(s)
           });

            var acompanhamentos = sourceArray.Select(a => new
            {
                Nome = a,
                Preco = _service.CardapioAcompanhamento(a)
            });

            var cardapio = new
            {
                Sanduiches = sanduiches,
                Acompanhamentos = acompanhamentos
            };

            return Ok(cardapio);
        }
        catch (Exception ex)
        {
            return BadRequest($"Erro ao listar cardápio! {ex}");
        }
    }
}
