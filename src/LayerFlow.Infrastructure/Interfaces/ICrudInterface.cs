namespace LayerFlow.Infrastructure.Interfaces;

public interface ICrudRepository<TCadastroDTO>
{
  // WARN: Isto nao esta implementado mas estou mantendo no momento por
  // duvidas aonde manter dtos (e como comunicacao entre camadas funciona)
  public Task RegistrarAsync(TCadastroDTO dto);
  public Task deletarAsync(int id);
  public Task<TCadastroDTO> procurarAsync(int id);
  public Task<TCadastroDTO> atualizarAsync(int id, TCadastroDTO dto);
}
