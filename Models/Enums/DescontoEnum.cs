using System.ComponentModel;

namespace ControleDePedidos.Models.Enums;

public enum DescontoEnum
{
    [Description("Sanduiche + Batata Frita + Refrigerante = 20% de Desconto")]
    DescontoVinte = 1,

    [Description("Sanduiche + Refrigerante = 15% de Desconto")]
    DescontoQuinze = 2,

    [Description("Sanduiche + Batata Frita = 10% de Desconto")]
    DescontoDez = 3,
}
