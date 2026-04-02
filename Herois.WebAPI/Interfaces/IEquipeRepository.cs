using Herois.WebAPI.Models;

namespace Herois.WebAPI.Interfaces;

public interface IEquipeRepository
{
    List<Equipe> Listar();
    void Cadastrar(Equipe equipe);
    void Atualizar(Guid id, Equipe equipe);
    void Deletar(Guid id);
    Equipe BuscarPorID(Guid id);
}
