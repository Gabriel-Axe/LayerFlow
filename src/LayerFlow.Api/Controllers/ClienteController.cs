using Microsoft.AspNetCore.Mvc;

namespace LayerFlow.Api.Controllers;

using LayerFlow.Application.Interfaces;
using LayerFlow.Application.Services;

[ApiController]
[Route("/api/clientes")]
public class ClienteController : ControllerBase
{

  private IClienteService _service;
  public ClienteController(IClienteService service)
  {
    _service = service;
  }

  [HttpGet]
  public List<Cliente> ListarClientes() => _service.ListarComPaginacaoClientes();

  [HttpGet("{id}")]
  public Cliente BuscarClientePorId(int id) => _service.BuscarClientePorId(id);

[HttpPut("{id}")]
public IActionResult Atualizar(int id, [FromBody] ClienteSimplesDto dto)
{
    _service.AtualizarCliente(id, dto);
    return NoContent();
}

[HttpDelete("{id}")]
public IActionResult RemoverCliente(int id)
{
    _service.RemoverCliente(id);
    return NoContent();
}
}
