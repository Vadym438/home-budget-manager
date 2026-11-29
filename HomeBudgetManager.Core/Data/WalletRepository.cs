using HomeBudgetManager.Core.Common;
using HomeBudgetManager.Core.Models;
using Microsoft.Data.Sqlite;

namespace HomeBudgetManager.Core.Data;

/// <summary>Repozytorium portfeli (rachunków).</summary>
public sealed class WalletRepository : Repository<Wallet>
{
    /// <summary>Tworzy repozytorium portfeli.</summary>
    public WalletRepository(SqliteDatabase database)
        : base(database)
    {
    }

    /// <inheritdoc />
    protected override string TableName => "wallets";

    /// <inheritdoc />
    protected override string InsertSql => """
        INSERT INTO wallets (name, balance, type)
        VALUES (@name, @balance, @type);
        """;

    /// <inheritdoc />
    protected override string UpdateSql => """
        UPDATE wallets
           SET name = @name,
               balance = @balance,
               type = @type
         WHERE id = @id;
        """;

    /// <inheritdoc />
    protected override void BindInsert(SqliteCommand command, Wallet entity)
    {
        command.Parameters.AddWithValue("@name", entity.Name);
        command.Parameters.AddWithValue("@balance", (double)entity.Balance.Value);
        command.Parameters.AddWithValue("@type", entity.Type.ToString());
    }

    /// <inheritdoc />
    protected override void BindUpdate(SqliteCommand command, Wallet entity)
    {
        BindInsert(command, entity);
        command.Parameters.AddWithValue("@id", entity.Id);
    }

    /// <inheritdoc />
    protected override Wallet MapRow(SqliteDataReader reader)
    {
        var wallet = new Wallet(reader.GetText("name"))
        {
            Id = reader.GetInt32("id"),
            Balance = Money.Of(reader.GetDecimal("balance"))
        };

        if (Enum.TryParse<WalletType>(reader.GetText("type"), out var type))
        {
            wallet.Type = type;
        }

        return wallet;
    }

    /// <inheritdoc />
    protected override void SetId(Wallet entity, int id) => entity.Id = id;

    /// <inheritdoc />
    protected override int GetId(Wallet entity) => entity.Id;
}
