using Dapper;

namespace Uniaraxa.Infra.Context;

public sealed class DatabaseInitializer(DbContext context)
{
    public void Initialize()
    {
        using var connection = context.CreateConnection();
        connection.Open();

        connection.Execute(@"
            CREATE TABLE IF NOT EXISTS Jogo (
            Id INTEGER PRIMARY KEY AUTOINCREMENT,
            Placa TEXT NOT NULL ,
            Marca TEXT NOT NULL,
            Modelo TEXT NOT NULL,
            Ano INTEGER NOT NULL,
            ValorDiaria REAL NOT NULL,
            Disponivel BIT NOT NULL
            );
        ");
    }
}
