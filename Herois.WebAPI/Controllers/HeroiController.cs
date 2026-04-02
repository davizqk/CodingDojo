using Herois.WebAPI.DTO;
using Herois.WebAPI.Interfaces;
using Herois.WebAPI.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Herois.WebAPI.Controllers;

[Route("api/[controller]")]
[ApiController]
public class HeroiController : ControllerBase
{
    private IHeroiRepository _heroiRepository;

    public HeroiController(IHeroiRepository heroiRepository)
    {
        _heroiRepository = heroiRepository;
    }

    [HttpGet]
    public IActionResult Listar()
    {
        try
        {
            return Ok(_heroiRepository.Listar());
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
            return Ok(_heroiRepository.BuscarPorID(id));
        }
        catch (Exception erro)
        {
            return BadRequest(erro.Message);
        }
    }

    [HttpPost]
    public IActionResult Cadastrar(HeroiDTO heroi)
    {
        try
        {
            var novoHeroi = new Heroi
            {
                Nome = heroi.Nome!,
                Poder = heroi.Poder!,
            };

            _heroiRepository.Cadastrar(novoHeroi);

            return StatusCode(201, novoHeroi);
        }
        catch (Exception erro)
        {
            return BadRequest(erro.Message);
        }
    }

    [HttpPut("{id}")]
    public IActionResult Atualizar(Guid id, HeroiDTO heroi)
    {
        try
        {
            var heroiAtualizado = new Heroi
            {
                Nome = heroi.Nome!,
                Poder = heroi.Poder!,
                IdEquipe = heroi.IdEquipe!
            };

            _heroiRepository.Atualizar(id, heroiAtualizado);

            return StatusCode(204, heroi);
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
            _heroiRepository.Deletar(id);

            return NoContent();
        }
        catch (Exception erro)
        {
            return BadRequest(erro.Message);
        }
    }
}
