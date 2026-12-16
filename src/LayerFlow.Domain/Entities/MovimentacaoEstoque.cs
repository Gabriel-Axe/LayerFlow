namespace LayerFlow.Domain.Entities;

public class MovimentacaoEstoque
{
    public int Id { get; set; }
    public int MaterialId { get; set; }
    public string Motivo { get; set; }
    public string DocumentoReferencia { get; set; }

    // WARN: Revisar tipo correto
    // public decimal QuantidadeGramas { get; set; }
    // public decimal SaldoApos { get; set; }
    // public DateTime Data { get; set; }

    // WARN: Falta Tipo, Material
}
