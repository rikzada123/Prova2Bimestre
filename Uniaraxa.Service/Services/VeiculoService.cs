using Uniaraxa.Domain.Entities;
using Uniaraxa.Domain.Interfaces;

namespace Uniaraxa.Service.Services;

public class VeiculoService(IVeiculoRepository repository) : IVeiculoService
{
    public IEnumerable<Veiculo> ListarTodos() => repository.ListarTodos();

    public Veiculo? ObterPorId(int id) => repository.ObterPorId(id);

    public Veiculo? ObterPorMarca(string marca) => repository.ObterPorMarca(marca);


    public Veiculo Cadastrar(Veiculo veiculo)
    {
        var existente = repository.ObterPorMarca(veiculo.Marca);
        if (existente is not null)
            throw new InvalidOperationException("Já existe um Veiculo com esse título.");

        veiculo.Id = repository.Cadastrar(veiculo);
        return veiculo;
    }

    public bool Atualizar(int id, Veiculo Veiculo)
    {
        if (repository.ObterPorId(id) is null)
            return false;

        var existente = repository.ObterPorMarca(Veiculo.Marca);
        if (existente is not null && existente.Id != id)
            throw new InvalidOperationException("Já existe outro Veiculo com essa marca.");

        Veiculo.Id = id;
        return repository.Atualizar(Veiculo);
    }

    public bool Excluir(int id) => repository.Excluir(id);
}