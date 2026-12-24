using LayerFlow.Domain.Enums;

namespace LayerFlow.Domain.Entities;

// TODO: Colocar metodo para alterar status

public class Pedido
{
    public int Id { get; set; }
    public string Codigo { get; set; }
    public string CodigoExterno { get; set; }
    public int ClienteId { get; set; }
    public string Observacoes { get; set; }
    public string MotivoCancelamento { get; set; }

    public OrigemPedido Origem { get; set; }
    public StatusPedido Status { get; set; }
    public TipoEntrega TipoEntrega { get; set; }

    // WARN: Verificar tipo correto
    // public DateTime DataCriacao { get; set; }
    // public DateTime DataAtualizacao { get; set; }


    // WARN: Verificar implementacao correta
    // public ICollection<ItemPedido> Itens { get; set; }
    // public ICollection<HistoricoStatusPedido> HistoricoStatus { get; set; }
    // >
    // public Cliente Cliente { get; set; }
    // public Orcamento Orcamento { get; set; }
    // public Entrega Entrega { get; set; }

    public Pedido() {}

    // TODO: Organizar melhor isto
    public Pedido(
      int id,
      string codigo,
      string codigoExterno,
      int clienteId,
      string observacoes,
      string motivoCancelamento,
      OrigemPedido origem,
      StatusPedido status,
      TipoEntrega tipoEntrega) 
    {
    Id = id;
    Codigo = codigo;
    CodigoExterno = codigoExterno;
    ClienteId = clienteId;
    Observacoes = observacoes;
    MotivoCancelamento = motivoCancelamento;
    Origem = origem;
    Status = status;
    TipoEntrega = tipoEntrega;
    }
}
