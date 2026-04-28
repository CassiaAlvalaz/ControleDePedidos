using ControleDePedidos.Models.Enums;

namespace ControleDePedidos.Services;

public class CardapioService
{
    public decimal CardapioSanduiche(SanduicheEnum sanduiche)
    {
        return sanduiche switch
        {
            SanduicheEnum.XBacon => 7,
            SanduicheEnum.XEgg => 4.5m,
            SanduicheEnum.XBurguer => 5,
            _ => 0
        };
    }

    public decimal CardapioAcompanhamento(string acompanhamento)
    {
        return acompanhamento switch
        {
            "Batata Frita" => 2,
            "Refrigerante" => 2.5m,
            _ => 0
        };
    }

    public decimal DescontoCombos(DescontoEnum desconto)
    {
        return desconto switch
        {
            DescontoEnum.DescontoDez => 0.10m,
            DescontoEnum.DescontoQuinze => 0.15m,
            DescontoEnum.DescontoVinte => 0.2m,
            _ => 0
        };
    }
}
