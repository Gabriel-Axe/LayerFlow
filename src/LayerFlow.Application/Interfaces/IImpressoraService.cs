namespace LayerFlow.Application.Interfaces;

public static class ImpressoraService
{
  // WARN: Nao faz muito sentido retornar o dto, mas tambem
  // nao faz muito sentido retornar um bool...?
  public EstadoImpressoraDto? AlternarEstado(EstadoImpressoraDto dto);

  // WARN: Copiado de IClienteRepository.cs
  public List<Impressora> ListarComPaginacaoImpressoras();
  public Impressora BuscarImpressoraPorId(int id);
  public void AtualizarImpressora(int id, ImpressoraSimplesDto dto); // WARN: Talvez precise retoranr algum dado
  public void RemoverImpressora(int id);
}
