namespace LayerFlow.Service;

public static class ImpressoraService
{
  // WARN: Nao faz muito sentido retornar o dto, mas tambem
  // nao faz muito sentido retornar um bool...?
  public EstadoImpressoraDto? AlternarEstado(EstadoImpressoraDto dto)
  {
    var impressora = BuscarImpressoraPorId(dto.ImpressoraId);
    if (impressora.Estado == Imprimindo) throw new Exception("Não é possivel alterar estado de impressora enquanto uma impressão esta sendo realizada");
      // WARN: Retornar null ou throw uma exceção?
  }

  // WARN: Copiado de IClienteRepository.cs
  public List<Impressora> ListarComPaginacaoImpressoras();
  public Impressora BuscarImpressoraPorId(int id);
  public void AtualizarImpressora(int id, ImpressoraSimplesDto dto); // WARN: Talvez precise retoranr algum dado
  public void RemoverImpressora(int id)
  {
    var impressora = BuscarImpressoraPorId(id);
    if (impressora.Estado == Imprimindo) throw new Exception("Não é possivel remover uma impressora enquanto uma impressão esta sendo realizada");
      // WARN: Retornar null ou throw uma exceção?
  }
}
