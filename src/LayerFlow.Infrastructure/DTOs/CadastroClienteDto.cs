// WARN: Isto nao pertence a camada de Infra, eu acho, pelo menos dizem
// WARN: Certamente possui daados errados
// WARN: De acordo com o Chat Gepeto, isto pertence a camada de aplicacao, no entanto
// nao tenho experiencia o bastante para discordar, e o documento diz que DTOs eh algo
// que faz parte da camada de infra
// > Tambem estou mantendo interfaces na infra por enquanto

using LayerFlow.Domain.Entities;

public record CadastroClienteDTO(
    string Nome,
    string Email,
    string Telefone,
    string Cep,
    string Logradouro,
    string Numero,
    string Complemento,
    string Bairro,
    string Cidade,
    string Uf)
{
  public Cliente ParaCliente()
  {
    // TODO: I prefer to break dance in a bus ceiling then to
    // infer how to implmenet this without breaking layer
    // and architecture rules
    throw new NotImplementedException();
  }
};
