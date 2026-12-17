using LayerFlow.Domain.Enums;

namespace LayerFlow.Domain.Entities;

public class Entrega
{
    public int Id { get; set; }
    public int PedidoId { get; set; }
    public string Cep { get; set; }
    public string EnderecoCompleto { get; set; }
    public string CodigoRastreio { get; set; }
    public string RecebidoPor { get; set; }

    public TipoEntrega Tipo { get; set; }

    // WARN: Verificar tipo e regras de negocio
    // public decimal ValorFrete { get; set; }
    // public DateTime? DataEnvio { get; set; }
    // public DateTime? DataEntrega { get; set; }

    // WARN: Verificar implementacao correta
    public Pedido Pedido { get; set; }
}
