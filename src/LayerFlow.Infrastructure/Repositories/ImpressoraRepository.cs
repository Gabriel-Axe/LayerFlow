using LayerFlow.Domain.Entities;
using LayerFlow.Infrastructure;
using Microsoft.EntityFrameworkCore;

public class ImpresoraRepository : IImpressoraRepository
{
    private AppDbContext _context;
    public ImpresoraRepository(AppDbContext context)
    {
      _context = context;
    }

    // WARN: Nada diz nas regras de negocio que preciso retornar um DTO com os 
    // dados atualizados do cliente (ate porque nem sei quais dados retornar
    // alguns podem ser sensiveis a depender do contexto)
    public async Task<CadastroImpressoraDTO> AtualizarImpresoraAsync(int id, CadastroImpressoraDTO dto)
    {
      var impressora = await _context.Impressoras.Where(c => c.Id == id).FirstAsync();
      // WARN: Isto eh estupido e eu preciso encontar uma maneira melhor
      // de realizar isto
      impressora.Atualizar(dto.Nome);
    }

    // WARN: Using inlines until further notice
    public async Task deletarAsync(int id) 
    {
      // TODO: Vale a pena botar um ObterImpresoraPorIdAsync hein...
      var cliente = await _context.Impressoras.Where(c => c.Id == id).FirstAsync();
      if (cliente is null) return;
      _context.Impressoras.Remove(cliente);
    }

    public async Task<ImpressoraSimplesDTO> procurarAsync(int id)
    {
      var impressora = await _context.Impressoras
        .Where(c => c.Id == id)
        .FirstAsync();

      var dto = new ImpressoraSimplesDTO(impressora);
      return dto;
    }

    public async Task RegistrarAsync(CadastroImpresoraDTO dto)
    {
      await _context.AddAsync(dto.ParaImpresora());
    }
}
