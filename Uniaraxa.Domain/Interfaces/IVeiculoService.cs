using Uniaraxa.Domain.Entities;

namespace Uniaraxa.Domain.Interfaces;

public interface IVeiculoService
{
    IEnumerable<Veiculo> ListarTodos();
    Veiculo? ObterPorId(int id);
    Veiculo? ObterPorMarca(string marca);
    Veiculo Cadastrar(Veiculo veiculo);
    bool Atualizar(int id, Veiculo veiculo);
    bool Excluir(int id);
}
