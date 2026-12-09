using Dapper;
using Uniaraxa.Domain.Entities;
using Uniaraxa.Domain.Interfaces;
using Uniaraxa.Infra.Context;

namespace Uniaraxa.Infra.Repositories;

public class VeiculoRepository(DbContext context) : IVeiculoRepository
{
    public IEnumerable<Veiculo> ListarTodos()
    {
        using var con = context.CreateConnection();
        return con.Query<Veiculo>("SELECT * FROM Veiculo").ToList();
    }

    public Veiculo? ObterPorId(int id)
    {
        using var con = context.CreateConnection();
        return con.QueryFirstOrDefault<Veiculo>(
            "SELECT * FROM Veiculo WHERE Id = @id", new { id });
    }

    public Veiculo? ObterPorMarca(string marca)
    {
        using var con = context.CreateConnection();
        return con.QueryFirstOrDefault<Veiculo>(
            "SELECT * FROM Veiculo WHERE Marca = @marca", new { marca });
    }
    
    public int Cadastrar(Veiculo Veiculo)
    {
        using var con = context.CreateConnection();
        return con.QuerySingle<int> (@"
            INSERT INTO Veiculo (Placa, Marca, Modelo, Ano, ValorDiaria, Disponivel)
            VALUES (@Placa, @Marca, @Modelo, @Ano, @ValorDiaria, @Disponivel);
            SELECT last_insert_rowid()", Veiculo);
    }
    
    public bool Atualizar (Veiculo Veiculo)
    {
        using var con = context.CreateConnection();
        return con.Execute(@"
            UPDATE Veiculo
            SET Titulo = @Placa, @Marca = Marca, @Modelo = Modelo, @Ano = Ano, @ValorDiaria = ValorDiaria, @Disponivel =  Disponivel
            WHERE Id = @Id", Veiculo) > 0;
    }

    public bool Excluir (int id)
    {
        using var con = context.CreateConnection();
        return con.Execute(@"DELETE FROM Veiculo WHERE Id = @id", new { id }) > 0;
    }
}