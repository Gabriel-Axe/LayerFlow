using LayerFlow.Api.DTOs;
using LayerFlow.Application.Interfaces;

namespace LayerFlow.Application.Services;

public class MaterialService : IMaterialService
{
    
    private IMaterialRepository _repository;

    public Task<List<MovimentacaoEstoque>> ObterExtratoMovimentacoesDoMaterial(MaterialSimplesDto dto)
    {
      var historico = _repository.ObterHistoricoMovimentacao(dto.MaterialId);
      return historico;
    }

    public async Task<List<MaterialSimplesDto>> MateriaisEstoqueBaixo()
    {
      var listaMateriais = await _repository.TodosAsync();
      var estoqueBaixo = await listaMateriais
                            .Where(m => m.Quantidade < m.QuantidadeMinima)
                            .Where(m => m.Ativo = true)
                            .ToListAsync();

      return estoqueBaixo;
    }

    public async Task<MaterialAjusteSimplesDto> RealizarAjusteEmInventario(MaterialAjusteDto dto)
    {
      // WARN: Ha espaco para utilizar cache aqui, mas ha o problema de corrida
      // > Talvez vale a pena ler sobre locks
      if (dto.Quantidade == 0) throw new ArgumentException("Movimentos devem mudar a quantidade no estoque");
      if (string.IsNullOrWhiteSpace(dto.Motivo)) throw new ArgumentException("Movimentos no estoque devem ser justificados");
      var material = _repository.ObterMaterial(dto.IdMaterial);
      if (material.Quantidade < MaterialAjusteDto.Quantidade) throw new InvalidOperationException("Não é possivel tirar mais material do que há disponível");
      // WARN: Provavelmente exception errada

      var resposta = await _repository.AjustarInventario(dto.IdMaterial, dto.Quantidade, dto.Motivo);
      return resposta;
    }
}
