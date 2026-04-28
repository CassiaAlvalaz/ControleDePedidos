using ControleDePedidos.Models.Enums;

namespace ControleDePedidos.Dtos;

public class PedidoDto
{
    public SanduicheEnum ItemSanduiche { get; set; }
    public bool AcompanhaBatataFrita { get; set; }
    public bool AcompanhamentoRefrigerante { get; set; }
}
