using LayerFlow.Domain.Enums;

namespace LayerFlow.Domain.Entities;

public class OrdemProducao
{
    public int Id { get; set; }
    public int ItemPedidoId { get; set; }
    public int ImpressoraId { get; set; }
    public StatusOrdemProducao Status { get; set; }

    // WARN: Verificar tipo e regras de negocio
    // public decimal GramasConsumidas { get; set; }
    // public DateTime? DataInicio { get; set; }
    // public DateTime? DataConclusao { get; set; }

    // WARN: Verificar implementacao correta
    // public ItemPedido ItemPedido { get; set; }
    // public Impressora Impressora { get; set; }
}
