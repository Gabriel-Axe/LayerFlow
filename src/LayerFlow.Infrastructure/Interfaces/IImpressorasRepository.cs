using LayerFlow.Infrastructure.Interfaces;

namespace LayerFlow.Infrastructure;

public interface IImpressoraRepository : ICrudRepository<CadastroImpressoraDTO> 
{
  public Task RegistrarAsync(CadastroClienteDTO dto);
  public Task deletarAsync(int id);
  public Task<CadastroImpressoraDTO> procurarAsync(int id);
  public Task<CadastroImpressoraDTO> atualizarAsync(int id, CadastroImpressoraDTO dto);
}
