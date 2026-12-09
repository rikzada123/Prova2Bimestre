using Uniaraxa.Domain.Entities;

namespace Uniaraxa.Domain.Interfaces;

public interface IVeiculoRepository
{
    IEnumerable<Veiculo> ListarTodos();
    Veiculo? ObterPorId(int id);
    Veiculo? ObterPorMarca(string marca);
    int Cadastrar(Veiculo veiculo);
    bool Atualizar(Veiculo veiculo);
    bool Excluir(int id);
}