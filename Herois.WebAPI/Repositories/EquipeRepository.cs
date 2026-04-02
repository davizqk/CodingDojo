using Herois.WebAPI.BdContextHerois;
using Herois.WebAPI.Interfaces;
using Herois.WebAPI.Models;

namespace Herois.WebAPI.Repositories;

public class EquipeRepository : IEquipeRepository
{

    private readonly HeroisContext _context;
    public EquipeRepository(HeroisContext context)
    {
        _context = context;
    }

    public void Atualizar(Guid id, Equipe equipe)
    {
        var equipeBuscado = _context.Equipes.Find(id)!;

        if (equipeBuscado != null)
        {
            equipeBuscado.Descricao = String.IsNullOrWhiteSpace(equipe.Descricao) ?
                equipeBuscado.Descricao : equipe.Descricao;
            equipeBuscado.Nome = String.IsNullOrWhiteSpace(equipe.Nome) ?
                equipeBuscado.Nome : equipe.Nome;

            _context.Equipes.Update(equipeBuscado);
            _context.SaveChanges();
        }
    }

    public Equipe BuscarPorID(Guid id)
    {
        return _context.Equipes.Find(id)!;
    }

    public void Cadastrar(Equipe equipe)
    {
        _context.Equipes.Add(equipe);
        _context.SaveChanges();
    }

    public void Deletar(Guid id)
    {
        var equipeBuscada = _context.Equipes.Find(id);

        if (equipeBuscada != null)
        {
            _context.Equipes.Remove(equipeBuscada);
            _context.SaveChanges();
        }
    }

    public List<Equipe> Listar()
    {
        return _context.Equipes.OrderBy(equipe => equipe.Nome).ToList();
    }
}
