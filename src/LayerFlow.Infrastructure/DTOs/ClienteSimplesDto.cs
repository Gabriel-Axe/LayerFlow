// WARN: Colocar os dados nao implementados ainda no cliente aqui
// WARN: Possivelmente renomeado

using LayerFlow.Domain.Entities;

public record ClienteSimplesDTO(string Nome, string Email)
{
  public ClienteSimplesDTO(Cliente cliente)
  {
    Nome = cliente.Nome;
    Email = cliente.Email;
  }
};
