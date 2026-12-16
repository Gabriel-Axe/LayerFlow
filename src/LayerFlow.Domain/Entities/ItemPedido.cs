namespace LayerFlow.Domain.Entities;

public class ItemPedido
{
    public int Id { get; set; }
    public int PedidoId { get; set; }
    public string NomePeca { get; set; }
    public string ArquivoModelo { get; set; }
    public int MaterialId { get; set; }
    public int Quantidade { get; set; }
    public int TempoMinutos { get; set; }
    public int AcabamentoMinutos { get; set; }

    // WARN: Verificar regras de negocio (e tipo)
    // public decimal PesoGramas { get; set; }
    // public decimal CustoUnitario { get; set; }
    // public decimal PrecoUnitario { get; set; }

    // WARN: Verificar implementacao correta
    // public Pedido Pedido { get; set; }
    // public Material Material { get; set; }
    // public OrdemProducao OrdemProducao { get; set; }
}
