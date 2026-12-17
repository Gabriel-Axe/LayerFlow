namespace LayerFlow.Domain.Entities;

public class Material
{
    public int Id { get; set; }
    public string Sku { get; set; }
    public string Nome { get; set; }
    public string Cor { get; set; }
    public string Marca { get; set; }
    public bool Ativo { get; set; }


    // WARN: Realmente, isto EH implementado por meio de enum?
    // Eh mesmo isto que eh pedido?
    public TipoMaterial Tipo { get; set; }

    // WARN: Verificar regras de negocio
    // public decimal CustoPorKg { get; set; }
    // public decimal EstoqueGramas { get; set; }
    // public decimal EstoqueMinimoGramas { get; set; }

    // WARN: Verificar meio correto
    // public ICollection<ItemPedido> ItensPedido { get; set; }
    // public ICollection<MovimentacaoEstoque> MovimentacoesEstoque { get; set; }
}
