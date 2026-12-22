// TODO: Remover isto, contrario de cliente nao eh necessario,
// apenas utilizando no momento pois eh conveniente usar o mesmo "workflow"
// que clientes em repositorios

using LayerFlow.Domain.Entities;

public record ImpressoraSimplesDTO( int Id, string Nome, string Modelo, bool Ativa);
