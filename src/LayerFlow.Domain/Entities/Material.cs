using LayerFlow.Domain.Enums;

namespace LayerFlow.Domain.Entities;

// TODO: Colocar metodo para adicionar material ao estoque
// WARN: Talvez eu deveria deixar explicito no metodo o armazenamento usa gramas
// WARN: Faria sentido colocar funcoes de set (ou parametros computados) para estoque minimo
// e outros?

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

    public bool EstoqueBaixo => EstoqueGramas <= EstoqueMinimoGramas;

    // WARN: Verificar regras de negocio
    // public decimal CustoPorKg { get; set; }
    // public decimal EstoqueGramas { get; set; }
    // public decimal EstoqueMinimoGramas { get; set; }

    // WARN: Verificar meio correto
    // public ICollection<ItemPedido> ItensPedido { get; set; }
    // public ICollection<MovimentacaoEstoque> MovimentacoesEstoque { get; set; }

    public Material() {}
    public Material(int id, string sku, string nome, string cor, string marca, bool ativo)
    {
      Id = id;
      Sku = sku;
      Nome = nome;
      Cor = cor;
      Marca = marca;
      Ativo = ativo;
    }
}
