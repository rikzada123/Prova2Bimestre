using Microsoft.AspNetCore.Mvc;
using Uniaraxa.Domain.Entities;
using Uniaraxa.Domain.Interfaces;

namespace Uniaraxa.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class VeiculoController(IVeiculoService service) : ControllerBase
{
    [HttpGet]
    public IActionResult ListarTodos() => Ok(service.ListarTodos());


    [HttpGet("marca/{marca}")]
    public IActionResult ObterPorMarca(string marca) => Ok(service. ObterPorMarca(marca));

    [HttpGet("{id:int}")]
    public IActionResult ObterPorId(int id)
    {
        var veiculo = service.ObterPorId(id);
        return veiculo is null ? NotFound() : Ok(veiculo);
    }

    [HttpPost]
    public IActionResult Cadastrar(Veiculo veiculo)
    {
        try
        {
            var criado = service.Cadastrar(veiculo);
            return CreatedAtAction(nameof(ObterPorId), new { id = criado.Id }, criado);
        }

        catch (InvalidOperationException ex)
        {
            return Conflict(new { erro = ex.Message });
        }
    }

    [HttpPut("{id:int}")]
    public IActionResult Atualizar(int id, Veiculo veiculo)
    {
        try
        {
            return service.Atualizar(id, veiculo) ? NoContent() : NotFound();
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { erro = ex.Message });
        }
    }

    [HttpDelete("{id:int}")]
    public IActionResult Excluir(int id) => service.Excluir(id) ? NoContent() : NotFound();
}