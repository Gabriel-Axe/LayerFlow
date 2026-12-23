using LayerFlow.Domain.Enums;

namespace LayerFlow.Domain.Entities;

public class Impressora
{
    public int Id { get; set; }
    public string Nome { get; set; }
    public string Modelo { get; set; }
    public bool Ativa { get; set; }

    public Tecnologia Tecnologia { get; set; }
    public StatusImpressora Status { get; set; }

    // WARN: Algo semelhante, ver implemetnacaocorreta
    // public ICollection<OrdemProducao> OrdensProducao { get; set; }

    public void Atualizar(string nome)
    {
      Nome = nome;
    }
}
