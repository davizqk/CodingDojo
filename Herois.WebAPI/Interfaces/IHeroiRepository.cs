using Herois.WebAPI.Models;

namespace Herois.WebAPI.Interfaces;

public interface IHeroiRepository
{
    List<Heroi> Listar();
    void Cadastrar(Heroi heroi);
    void Atualizar(Guid id, Heroi heroi);
    void Deletar(Guid id);
    Heroi BuscarPorID(Guid id);

}
