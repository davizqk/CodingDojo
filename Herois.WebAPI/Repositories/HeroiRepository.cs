using Herois.WebAPI.BdContextHerois;
using Herois.WebAPI.Interfaces;
using Herois.WebAPI.Models;

namespace Herois.WebAPI.Repositories;

public class HeroiRepository : IHeroiRepository
{
    private readonly HeroisContext _context;
    public HeroiRepository(HeroisContext context)
    {
        _context = context;
    }

    public void Atualizar(Guid id, Heroi heroi)
    {
        var heroiBuscado = _context.Herois.Find(id)!;

        if (heroiBuscado != null)
        {
            heroiBuscado.Poder = String.IsNullOrWhiteSpace(heroi.Poder) ?
                heroiBuscado.Poder : heroi.Poder;
            heroiBuscado.Nome = String.IsNullOrWhiteSpace(heroi.Nome) ?
                heroiBuscado.Nome : heroi.Nome;

            _context.Herois.Update(heroiBuscado);
            _context.SaveChanges();
        }
    }

    public Heroi BuscarPorID(Guid id)
    {
        return _context.Herois.Find(id)!;
    }

    public void Cadastrar(Heroi heroi)
    {
        _context.Herois.Add(heroi);
        _context.SaveChanges();
    }

    public void Deletar(Guid id)
    {
        var heroiBuscado = _context.Herois.Find(id);

        if (heroiBuscado != null)
        {
            _context.Herois.Remove(heroiBuscado);
            _context.SaveChanges();
        }
    }

    public List<Heroi> Listar()
    {
        return _context.Herois.OrderBy(heroi => heroi.Nome).ToList();
    }
}
