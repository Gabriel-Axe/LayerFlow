namespace LayerFlow.UnitTests.Domain;

using LayerFlow.Domain.Entities;
using Status = LayerFlow.Domain.Enums.StatusPedido;

public class PedidoTests
{
  // NOTE: Testes a realizar:
  // 1. Teste de ciclo de vida do pedido 
  // 1.1. transiciona entre estados (feito)
  // 1.2. transiciona para estados validos (feito)
  // 1.3. nao transiciona de estados fora dos previstos por regras de negocio
  // 1.4. transiciona nao linearmente de forma correta em casos previstos e permitidos

  [Fact]
  public void Pedido_TransicionaEntreEstados()
  {
    // NOTE: Talvez seja interessante utilizar builder pattern?
    // TODO: Adicionar um metodo para colocar diretamente o proximo status
    var pedido = new Pedido();
    pedido.ColocarEstado(Status.Orcado);
    Assert.Equal(Status.Orcado, pedido.Status);
  }

  [Theory]
  [InlineData(Status.Recebido, Status.Orcado)]
  // NOTE: Caso durante orcamento
  [InlineData(Status.Orcado, Status.Orcado)]
  [InlineData(Status.Orcado, Status.Aprovado)]
  [InlineData(Status.Orcado, Status.Recusado)]
  // NOTE: Casos pos orcamento
  [InlineData(Status.Aprovado, Status.EmProducao)]
  [InlineData(Status.EmProducao, Status.Pronto)]
  [InlineData(Status.Pronto, Status.Enviado)]
  [InlineData(Status.Enviado, Status.Entregue)]
  // NOTE: Casos de cancelamento
  [InlineData(Status.Recebido, Status.Cancelado)]
  [InlineData(Status.Orcado, Status.Cancelado)]
  [InlineData(Status.Aprovado, Status.Cancelado)]
  public void Pedido_TransicionaCorretamente_EstadosValidosCicloVida(
      Status statusAtual,
      Status proximoStatus)
  {
    var pedido = PedidoFactory.CriarPedidoComStatus(statusAtual);
    // WARN: Existe casos em que este tipo de transicao nao eh adequada, seja como implementacao
    // ou como nomeacao, como nos casos em que um pedido pode ir para diferentes estados de um so,
    // como na implementacao do state pattern

    pedido.AvancarStatus();
    Assert.Equal(proximoStatus, pedido.Status);
  }

  // TODO: Um pouco mais complexo que os casos validos
  // > A nao ser que encontre uma forma de testar todo caso para todo
  // sem perder a insanidade, fica a fazer mais tarde
  // 
  // [Theory]
  // [InlineData()]
  // public void PedidoNaoTransicionaCasosInvalidosCicloVida(
  //     Status statusAtual,
  //     Status proximoStatus)
  // {
  // }
}
