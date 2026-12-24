namespace LayerFlow.Application.Interfaces;

using LayerFlow.Api.DTOs;

public interface IMaterialService
{
  // WARN: Primeiro que, em termos de MaterialSimplesDto nao temos MaterialSimplesDto, segundo que
  // MovimentacaoEstoque faz parte da camada de dominio, portanto... sla
  public Task<MaterialAjusteSimplesDto> RealizarAjusteEmInventario(MaterialAjusteDto dto);
  public Task<List<MaterialSimplesDto>> MateriaisEstoqueBaixo();
  public Task<List<MovimentacaoEstoque> ObterExtratoMovimentacoesDoMaterial(MaterialSimplesDto dto);
}
