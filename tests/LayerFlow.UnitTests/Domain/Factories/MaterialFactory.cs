namespace LayerFlow.UnitTests.Domain;

using LayerFlow.Domain.Entities;

// WARN: Talvez remover isto

public static class MaterialFactory
{
  public static Material CriarMaterial()
  {
    return new Material();
  }

  public static Material MaterialComQuantidadeEmGramas(decimal quantidade)
  {
    var material = new Material();
    material.AdicionarEstoque(quantidade);
    return material;
  }

  public static Material MaterialComQuantidadeComEstoqueMinimo(decimal quantidade, decimal estoqueMinimo)
  {
    // TODO: Renomear isto para algo melhor
    var material = new Material();
    material.AdicionarEstoque(quantidade);
    material.EstoqueMinimo = estoqueMinimo;
    return material;
  }
}

