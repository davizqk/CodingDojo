using Herois.WebAPI.BdContextHerois;
using Herois.WebAPI.Interfaces;
using Herois.WebAPI.Models;

namespace Herois.WebAPI.Repositories;

public class MissaoRepository : IMissaoRepository
{
    private readonly HeroisContext _context;
    public MissaoRepository(HeroisContext context)
    {
        _context = context;
    }

    public void Atualizar(Guid id, Missao missao)
    {
        var missaoBuscado = _context.Missaos.Find(id)!;

        if (missaoBuscado != null)
        {
            missaoBuscado.Descricao = String.IsNullOrWhiteSpace(missao.Descricao) ?
                missaoBuscado.Descricao : missao.Descricao;
            missaoBuscado.Titulo = String.IsNullOrWhiteSpace(missao.Titulo) ?
                missaoBuscado.Titulo : missao.Titulo;

            _context.Missaos.Update(missaoBuscado);
            _context.SaveChanges();
        }
    }

    public Missao BuscarPorID(Guid id)
    {
        return _context.Missaos.Find(id)!;
    }

    public void Cadastrar(Missao missao)
    {
        _context.Missaos.Add(missao);
        _context.SaveChanges();
    }

    public void Deletar(Guid id)
    {
        var missaoBuscado = _context.Missaos.Find(id);

        if (missaoBuscado != null)
        {
            _context.Missaos.Remove(missaoBuscado);
            _context.SaveChanges();
        }
    }

    public List<Missao> Listar()
    {
        return _context.Missaos.OrderBy(missao => missao.Titulo).ToList();
    }
}
