using ControleDePedidos.Dtos;
using ControleDePedidos.Models;
using ControleDePedidos.Services;
using Microsoft.AspNetCore.Mvc;

namespace ControleDePedidos.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PedidoController : ControllerBase
{
    private readonly PedidoService _pedido;

    public PedidoController(PedidoService pedido)
    {
        _pedido = pedido;
    }

    [HttpPost]
    public async Task<IActionResult> CriarPedido([FromBody] PedidoDto dto)
    {
        try
        {
            PedidoModel pedido = await _pedido.CriarPedido(dto);

            return Ok(pedido);
        }
        catch (Exception ex)
        {
            return BadRequest($"Erro ao criar pedido! {ex}");
        }
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> AlterarPedido([FromBody] PedidoDto dto, int id)
    {
        try
        {
            PedidoModel pedido = await _pedido.AlterarPedido(dto, id);

            return Ok(pedido);
        }
        catch (Exception ex)
        {
            return BadRequest($"Erro ao alterar pedido! {ex}");
        }
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeletarPedido(int id)
    {
        try
        {
            PedidoModel pedido = await _pedido.DeletarPedido(id);

            return Ok(pedido);
        }
        catch (Exception ex)
        {
            return BadRequest($"Erro ao deletar pedido! {ex}");
        }
    }

    [HttpGet]
    public async Task<IActionResult> ListarPedidos()
    {
        try
        {
            List<PedidoModel> pedidos = await _pedido.ListarPedidos();

            return Ok(pedidos);
        }
        catch (Exception ex)
        {
            return BadRequest($"Erro ao listar pedidos! {ex}");
        }
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> BuscarPedido(int id)
    {
        try
        {
            PedidoModel pedido = await _pedido.BuscarPedido(id);

            return Ok(pedido);
        }
        catch (Exception ex)
        {
            return BadRequest($"Erro ao buscar pedido por id! {ex}");
        }
    }
}

