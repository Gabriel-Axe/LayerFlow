namespace LayerFlow.UnitTests.Domain;

using LayerFlow.Domain.Entities;
using Status = LayerFlow.Domain.Enums.StatusPedido;

// WARN: Talvez remover isto

public static class PedidoFactory
{
  private static Pedido pedidoPadrao = new Pedido();

  public static Pedido CriarPedido()
  {
    return new Pedido();
  }

  public static Pedido CriarPedidoComStatus(Status status)
  {
    var pedido = new Pedido();
    pedido.Status = status;
    return pedido;
  }
}
