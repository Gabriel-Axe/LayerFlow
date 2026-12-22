namespace LayerFlow.Application.Interfaces;

public interface IClienteService
{
  // TODO: Existem alguns dados que sao obrigatorios (em cadastro e atualização, ou a
  // depender em apenas um dos casos a depender do dado) para cadastrar o cliente:
  // >
  // 1. Email, em formato valido e unico
  // 2. CEP, número e complemento (logradouro, bairro, cidade e UF
  // preenchidos automaticamente pelo ViaCEP (RF17), 
  // TODO: Remover permissão para deletar clientes com pedidos ativos (retornar 409)
  public List<Cliente> ListarComPaginacaoClientes();
  public Cliente BuscarClientePorId(int id);
  public void AtualizarCliente(int id, ClienteSimplesDto dto); // WARN: Talvez precise retoranr algum dado
  public void RemoverCliente(int id);
}
