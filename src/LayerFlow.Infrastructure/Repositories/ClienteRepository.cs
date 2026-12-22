using LayerFlow.Domain.Entities;
using LayerFlow.Infrastructure;
using Microsoft.EntityFrameworkCore;

public class ClienteRepository : IClienteRepository
{
    private AppDbContext _context;
    public ClienteRepository(AppDbContext context)
    {
      _context = context;
    }

    // WARN: Nada diz nas regras de negocio que preciso retornar um DTO com os 
    // dados atualizados do cliente (ate porque nem sei quais dados retornar
    // alguns podem ser sensiveis a depender do contexto)
    public async Task<CadastroClienteDTO> AtualizarClienteAsync(int id, CadastroClienteDTO dto)
    {
      // var cliente = await _context.FindAsync(typeof(Cliente), id);
      // var cliente = await _context.Clientes.FindAsync(id);
      var cliente = await _context.Clientes.Where(c => c.Id == id).FirstAsync();
      // WARN: Isto eh estupido e eu preciso encontar uma maneira melhor
      // de realizar isto
      cliente.Atualizar(
          dto.Nome,
          dto.Email,
          dto.Telefone,
          dto.Cep,
          dto.Logradouro,
          dto.Numero,
          dto.Complemento,
          dto.Bairro,
          dto.Cidade,
          dto.Uf);
    }

    // WARN: Using inlines until further notice
    public async Task deletarAsync(int id) 
    {
      // TODO: Vale a pena botar um ObterClientePorIdAsync hein...
      var cliente = await _context.Clientes.Where(c => c.Id == id).FirstAsync();
      if (cliente is null) return;
      _context.Clientes.Remove(cliente);
    }

    public async Task<ClienteSimplesDTO> procurarAsync(int id)
    {
      var cliente = await _context.Clientes
        .Where(c => c.Id == id)
        .FirstAsync();

      var dto = new ClienteSimplesDTO(cliente);
      return dto;
    }

    public async Task RegistrarAsync(CadastroClienteDTO dto)
    {
      await _context.AddAsync(dto.ParaCliente());
    }
}
