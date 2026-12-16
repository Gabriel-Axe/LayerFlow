namespace LayerFlow.Domain.Entities;

public class Impressora
{
    public int Id { get; set; }
    public string Nome { get; set; }
    public string Modelo { get; set; }
    public bool Ativa { get; set; }

    // WARN: Algo semelhante, ver implemetnacaocorreta
    // public ICollection<OrdemProducao> OrdensProducao { get; set; }

    // WARN: Falta: Tecnologia, Status
}
