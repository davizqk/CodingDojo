using Herois.WebAPI.DTO;
using Herois.WebAPI.Interfaces;
using Herois.WebAPI.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Herois.WebAPI.Controllers;

[Route("api/[controller]")]
[ApiController]
public class MissaoController : ControllerBase
{
    private IMissaoRepository _missaoRepository;

    public MissaoController(IMissaoRepository missaoRepository)
    {
        _missaoRepository = missaoRepository;
    }

    [HttpGet]
    public IActionResult Listar()
    {
        try
        {
            return Ok(_missaoRepository.Listar());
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
            return Ok(_missaoRepository.BuscarPorID(id));
        }
        catch (Exception erro)
        {
            return BadRequest(erro.Message);
        }
    }
    [HttpPost]
    public IActionResult Cadastrar(MissaoDTO missao)
    {
        try
        {
            var novoMissao = new Missao
            {
                Titulo = missao.Titulo!,
                Descricao = missao.Descricao!,
            };

            _missaoRepository.Cadastrar(novoMissao);

            return StatusCode(201, novoMissao);
        }
        catch (Exception erro)
        {
            return BadRequest(erro.Message);
        }
    }

    [HttpPut("{id}")]
    public IActionResult Atualizar(Guid id, MissaoDTO missao)
    {
        try
        {
            var missaoAtualizada = new Missao
            {
                Titulo = missao.Titulo!,
                Descricao = missao.Descricao!,
            };

            _missaoRepository.Atualizar(id, missaoAtualizada);

            return StatusCode(204, missao);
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
            _missaoRepository.Deletar(id);

            return NoContent();
        }
        catch (Exception erro)
        {
            return BadRequest(erro.Message);
        }
    }
}
