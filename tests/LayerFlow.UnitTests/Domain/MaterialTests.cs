namespace LayerFlow.UnitTests.Domain;

public class MaterialTests
{
  // WARN: Eu utilizo quantidade muito baixas aqui, talvez erros escondam em quantidades enormes

  // NOTE: Testes a realizar:
  // 1. Saldo de material nunca fica negativo (feito)
  // 2. Toda operacao gera um MovimentacaoEstoque com SaldoApos sendo o total apos a operacao (feito)
  // 3. Material eh considerado "estoque baixo" quando EstoqueGramas <= EstoqueMinimoGramas (feito)
  // 4. "Nao é necessário implementar reserva de estoque: a validacao de saldo ocorre ao iniciar a impressao e a baixa ocorre na conclusao." nao entendi

  [Fact]
  public void EstoqueMaterial_NuncFicaNegativado()
  {
    // WARN: Nao sei se isto se traduz em um bom workflow/algoritmo/codigo...
    // WARN: Talvez esteja realizando um erro de logica
    // WARN: Tenho acesso a um SaldoApos e QuantidadeGramas em MovimentacaoEstoque

    const decimal adicionado = 25;
    const decimal removido = 35;

    var material = MaterialFactory.MaterialComQuantidadeEmGramas(adicionado);
    var retirado = material.RetirarMaterial(removido);
    Assert.False(retirado. < 0);
    Assert.Equal(0, retirado.QuantidadeGramas);
    Assert.Equal(adicionado, material.EstoqueGramas);
  }

  [Fact]
  public void AlteracaoSaldo_Gera_MovimentacaoEstoqueCorretamente()
  {
    const decimal adicionado = 25;
    const decimal removido = 5;
    const decimal saldoApos = adicionado - removido;

    var material = MaterialFactory.MaterialComQuantidadeEmGramas(adicionado);
    var movimentacao = material.RetirarMaterial(removido);

    Assert.Equal(saldoApos, movimentacao.QuantidadeGramas);
  }

  [Fact]
  public void Material_ConsideradoEstoqueBaixo_QuandoQuantidadeAbaixoDoMinimo()
  {
    // TODO: Nomear este teste melhor
    const decimal adicionado = 25;
    const decimal minimo = 20;
    const decimal removido = 10;

    var material = MaterialFactory.MaterialComQuantidadeComEstoqueMinimo(adicionado, minimo);
    material.RetirarMaterial(removido);

    Assert.True(material.EstoqueBaixo);
  }
}
