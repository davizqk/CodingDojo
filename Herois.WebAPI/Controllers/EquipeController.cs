using Herois.WebAPI.DTO;
using Herois.WebAPI.Interfaces;
using Herois.WebAPI.Models;
using Herois.WebAPI.Repositories;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Herois.WebAPI.Controllers;

[Route("api/[controller]")]
[ApiController]
public class EquipeController : ControllerBase
{
    private IEquipeRepository _equipeRepository;

    public EquipeController(IEquipeRepository equipeRepository)
    {
        _equipeRepository = equipeRepository;
    }

    [HttpGet]
    public IActionResult Listar()
    {
        try
        {
            return Ok(_equipeRepository.Listar());
        }
        catch (Exception erro)
        {
            return BadRequest(erro.Message);
        }
    }
    [HttpGet("{id}")]
    public IActionResult BuscarPorId(Guid id)
    {
        try
        {
            return Ok(_equipeRepository.BuscarPorID(id));
        }
        catch (Exception erro)
        {
            return BadRequest(erro.Message);
        }
    }

    [HttpPost]
    public IActionResult Cadastrar(EquipeDTO equipe)
    {
        try
        {
            var novaEquipe = new Equipe
            {
                Nome = equipe.Nome!,
                Descricao = equipe.Descricao!,
            };

            _equipeRepository.Cadastrar(novaEquipe);

            return StatusCode(201, novaEquipe);
        }
        catch (Exception erro)
        {
            return BadRequest(erro.Message);
        }
    }

    [HttpPut("{id}")]
    public IActionResult Atualizar(Guid id, EquipeDTO equipe)
    {
        try
        {
            var equipeAtualizada = new Equipe
            {
                Nome = equipe.Nome!,
                Descricao = equipe.Descricao!,
            };

            _equipeRepository.Atualizar(id, equipeAtualizada);

            return StatusCode(204, equipe);
        }
        catch (Exception erro)
        {
            return BadRequest(erro.Message);
        }
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(Guid id)
    {
        try
        {
            _equipeRepository.Deletar(id);

            return NoContent();
        }
        catch (Exception erro)
        {
            return BadRequest(erro.Message);
        }
    }
}
