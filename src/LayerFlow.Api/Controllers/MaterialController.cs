namespace LayerFlow.Api.Controllers;

using LayerFlow.Api.DTOs;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("/api/materiais")]
public class MaterialController : ControllerBase
{

  private IMaterialService _service;
  public MaterialController(IMaterialService service)
  {
    _service = service;
  }

  [HttpPost("{id}/movimentacoes")]
  public async Task<IActionResult<List<MaterialSimplesDto>>> MateriaisEstoqueBaixo() 
  {

    var materiaisEstoqueBaixo = await _service.ObterRelatorioBaixoEstoque();
    return materiaisEstoqueBaixo;
  }

  [HttpPost("{id}/movimentacoes")]
  public Task<IActionResult<MaterialAjusteSimplesDto>> AjustarEstoque(int id, [FromBody] MaterialAjusteDto dto)
  {
    // TODO: Esqueci de colocar neste, e em todos os outros controles, IActionResult
    // TODO: Esqueci de tornar este, e em todos os outros controles, metodos assincronos
    // WARN: Ainda nao entendo o bastante das regras de negocio, mas o documento diz que
    // deve utilizar id, pra registrar uma compra? deve ser a um material especifico
    // WARN: Denovo, estou em uma situação em que, uma camada superior precisa de uma forma
    // de receber um dado, e repassar tal dado para baixo, fazendo com que a camada inferior
    // tenha dependencias na superior (isto eh ilegal)
    var simplesDto = async _service.AjustarEstoque(dto);
    return Created(simplesDto);
  }
}
