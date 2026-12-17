using LayerFlow.Domain.Enums;

namespace LayerFlow.Domain.Entities;

public class HistoricoStatusPedido
{
    public int Id { get; set; }
    public int PedidoId { get; set; }
    public DateTime Data { get; set; }
    public string Usuario { get; set; }
    public string Observacao { get; set; }

    public StatusPedido StatusAnterior { get; set; }
    public StatusPedido StatusNovo { get; set; }

    // WARN: Implementar de forma correta
    // public Pedido Pedido { get; set; }
}
