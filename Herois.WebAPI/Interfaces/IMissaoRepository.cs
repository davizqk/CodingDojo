using Herois.WebAPI.Models;

namespace Herois.WebAPI.Interfaces;

public interface IMissaoRepository
{

    List<Missao> Listar();
    void Cadastrar(Missao missao);
    void Atualizar(Guid id, Missao missao);
    void Deletar(Guid id);
    Missao BuscarPorID(Guid id);
}
