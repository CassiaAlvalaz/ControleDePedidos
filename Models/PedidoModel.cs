using ControleDePedidos.Models.Enums;
using System.ComponentModel.DataAnnotations;

namespace ControleDePedidos.Models;

public class PedidoModel
{
    [Key]
    public int Id { get; set; }
    public SanduicheEnum ItemSanduiche { get; set; }
    public bool AcompanhaBatataFrita { get; set; }
    public bool AcompanhamentoRefrigerante { get; set; }
    public decimal Valor { get; set; }
    public decimal Desconto { get; set; }
    public decimal ValorAPagar { get; set; }
}
