using ControleDePedidos.Data;
using ControleDePedidos.Dtos;
using ControleDePedidos.Models;
using ControleDePedidos.Models.Enums;
using Microsoft.EntityFrameworkCore;

namespace ControleDePedidos.Services;

public class PedidoService
{
    private readonly AppDbContext _context;
    private readonly CardapioService _cardapioService;

    public PedidoService(AppDbContext context, CardapioService cardapioService)
    {
        _context = context;
        _cardapioService = cardapioService;
    }

    public async Task<PedidoModel> CriarPedido(PedidoDto pedidoDto)
    {

        if (pedidoDto.ItemSanduiche == 0 && !pedidoDto.AcompanhaBatataFrita
            && !pedidoDto.AcompanhamentoRefrigerante)
            throw new Exception("É preciso adicionar um item no pedido!");

        var (valor, desconto, valorAPagar) = RecebeValorFinal(pedidoDto);

        PedidoModel pedido = new()
        {
            ItemSanduiche = pedidoDto.ItemSanduiche,
            AcompanhaBatataFrita = pedidoDto.AcompanhaBatataFrita,
            AcompanhamentoRefrigerante = pedidoDto.AcompanhamentoRefrigerante,
            Valor = valor,
            Desconto = desconto,
            ValorAPagar = valorAPagar
        };

        _context.Pedidos.Add(pedido);
        await _context.SaveChangesAsync();

        return pedido;
    }
    public async Task<PedidoModel> AlterarPedido(PedidoDto pedidoDto, int id)
    {
        PedidoModel pedidoAlteracao = await _context.Pedidos.FirstOrDefaultAsync(p
            => p.Id == id) ?? throw new Exception("Pedido não localizado!");

        var (valor, desconto, valorAPagar) = RecebeValorFinal(pedidoDto);

        pedidoAlteracao.ItemSanduiche = pedidoDto.ItemSanduiche;
        pedidoAlteracao.AcompanhaBatataFrita = pedidoDto.AcompanhaBatataFrita;
        pedidoAlteracao.AcompanhamentoRefrigerante = pedidoDto.AcompanhamentoRefrigerante;
        pedidoAlteracao.Valor = valor;
        pedidoAlteracao.Desconto = desconto;
        pedidoAlteracao.ValorAPagar = valorAPagar;

        await _context.SaveChangesAsync();

        return pedidoAlteracao;
    }
    public async Task<PedidoModel> DeletarPedido(int id)
    {
        PedidoModel pedidoExclusao = await _context.Pedidos.FirstOrDefaultAsync(p
            => p.Id == id) ?? throw new Exception("Pedido não localizado!");

        _context.Remove(pedidoExclusao);
        await _context.SaveChangesAsync();

        return pedidoExclusao;
    }
    public async Task<List<PedidoModel>> ListarPedidos()
    {
        List<PedidoModel> resposta = await _context.Pedidos.ToListAsync();

        return resposta;
    }
    public async Task<PedidoModel> BuscarPedido(int id)
    {
        PedidoModel buscarPedido = await _context.Pedidos.FirstOrDefaultAsync(p
            => p.Id == id) ?? throw new Exception("Pedido não localizado!");

        return buscarPedido;
    }

    public (decimal valor, decimal desconto, decimal valorAPagar) RecebeValorFinal(PedidoDto pedidDto)
    {
        decimal valor = 0;
        decimal desconto = 0;

        if (pedidDto.ItemSanduiche != 0)
            valor = _cardapioService.CardapioSanduiche(pedidDto.ItemSanduiche);

        if (pedidDto.AcompanhaBatataFrita)
            valor += _cardapioService.CardapioAcompanhamento("Batata Frita");

        if (pedidDto.AcompanhamentoRefrigerante)
            valor += _cardapioService.CardapioAcompanhamento("Refrigerante");

        if (pedidDto.ItemSanduiche != 0 && pedidDto.AcompanhaBatataFrita && pedidDto.AcompanhamentoRefrigerante)
            desconto = _cardapioService.DescontoCombos(DescontoEnum.DescontoVinte);

        if (pedidDto.ItemSanduiche != 0 && pedidDto.AcompanhamentoRefrigerante && !pedidDto.AcompanhaBatataFrita)
            desconto = _cardapioService.DescontoCombos(DescontoEnum.DescontoQuinze);

        if (pedidDto.ItemSanduiche != 0 && pedidDto.AcompanhaBatataFrita && !pedidDto.AcompanhamentoRefrigerante)
            desconto = _cardapioService.DescontoCombos(DescontoEnum.DescontoDez);

        decimal valorAPagar = Math.Round(valor - valor * desconto);

        return (valor, desconto, valorAPagar);
    }
}
