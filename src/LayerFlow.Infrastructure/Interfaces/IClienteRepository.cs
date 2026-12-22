using LayerFlow.Infrastructure.Interfaces;

namespace LayerFlow.Infrastructure;

public interface IClienteRepository
{
  public Task RegistrarAsync(CadastroClienteDTO dto);
  public Task deletarAsync(int id);
  public Task<CadastroClienteDTO> procurarAsync(int id);
  public Task<CadastroClienteDTO> atualizarAsync(int id, TCadastroDTO dto);
}
