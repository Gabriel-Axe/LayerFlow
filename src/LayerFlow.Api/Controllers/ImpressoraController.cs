namespace LayerFlow.Api.Controllers;

using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("/api/impressoras")]
public class ImpressoraController : ControllerBase
{

  private IImpressoraService _service;
  public ImpressoraController(IImpresoraService service)
  {
    _service = service;
  }

  // WARN: Implementacao teorica, nao implementar EstadoImpressoraDto
  public void AlternarEstadoImpressora([FromBody] EstadoImpressoraDto dto)
  {
    // TODO: Se falhar por conta da impressora estar imprimindo, esta rota deve
    // retornar 409
    _service.AlternarEstado(dto);
  }

// WARN: Copiado de ClienteController
// WARN: Falta o IActionResult

  [HttpGet]
  public List<Impressora> ListarImpressoras() => _service.ListarComPaginacaoClientes();

  [HttpGet("{id}")]
  public Impressora BuscarImpressoraPorId(int id) => _service.BuscarClientePorId(id);

[HttpPut("{id}")]
public IActionResult Atualizar(int id, [FromBody] ImpressoraSimplesDto dto)
{
    _service.AtualizarImpressora(id, dto);
    return NoContent();
}

[HttpDelete("{id}")]
public IActionResult RemoverImpressora(int id)
{
    _service.RemoverImpressora(id);
    return NoContent();
}
}
