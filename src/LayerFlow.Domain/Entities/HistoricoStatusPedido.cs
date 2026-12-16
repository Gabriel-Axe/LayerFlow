namespace LayerFlow.Domain.Entities;

public class HistoricoStatusPedido
{
    public int Id { get; set; }
    public int PedidoId { get; set; }
    public DateTime Data { get; set; }
    public string Usuario { get; set; }
    public string Observacao { get; set; }

    // WARN: Falta: StatusAnterior, StatusNovo

    // WARN: Implementar de forma correta
    // public Pedido Pedido { get; set; }
}
