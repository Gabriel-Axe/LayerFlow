using LayerFlow.Domain.Enums;

namespace LayerFlow.Domain.Entities;

public class Orcamento
{
    public int Id { get; set; }
    public int PedidoId { get; set; }

    public string MotivoRecusa { get; set; }

    public StatusOrcamento Status { get; set; }

    // WARN: Verificar tipo e regras de negocio
    // public decimal CustoMaterial { get; set; }
    // public decimal CustoEnergia { get; set; }
    // public decimal CustoMaquina { get; set; }
    // public decimal CustoMaoDeObra { get; set; }
    // public decimal CustoTotal { get; set; }
    // public decimal ValorPecas { get; set; }
    // public decimal ValorFrete { get; set; }
    // public decimal ValorTotal { get; set; }
    // public DateTime DataGeracao { get; set; }
    // public DateTime DataValidade { get; set; }

    // WARN: Verificar implementacao correta
    // public Pedido Pedido { get; set; }
}
