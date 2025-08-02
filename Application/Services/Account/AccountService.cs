using Dapper;
using Domain.Models;
using Npgsql;

using Infrastructure.Services;

public class AccountService : IAccountService
{
    private const string connectionString =
        "Host=localhost;Port=5432;Database=Bank_db;Username=postgres;Password=1111";

    public async Task<CustomerAccount> CreateAccountAsync(CustomerAccount account)
    {
        using var connection = new NpgsqlConnection(connectionString);
        string createAccount =
            """
            Insert into Account(customerName,accountNumber,accountType,balance)
            Values (@CustomerName,@AccountNumber,@AccountType,@Balance)
            """;
        await connection.ExecuteAsync(createAccount, account);
        return account;
    }

    public async Task<List<CustomerAccount>> GetAllAccountAsync()
    {
        using var connection = new NpgsqlConnection(connectionString);
        string getAllAccount = "Select * From Account";
        var result = await connection.QueryAsync<CustomerAccount>(getAllAccount);
        return result.ToList();
    }

    public async Task<CustomerAccount> GetAccountAsync(string accountNumber)
    {
        using var connection = new NpgsqlConnection(connectionString);
        string getAccount = "Select * From Account Where accountNumber = @AccountNumber";
        var result = await connection.QuerySingleOrDefaultAsync<CustomerAccount>(getAccount, new { AccountNumber = accountNumber });
        return result;
    }

    public async Task<CustomerAccount> UpdateAccountAsync(CustomerAccount account)
    {
        using var connection = new NpgsqlConnection(connectionString);
        string updateAccount =
            """
            Update Account
            Set AccountNumber = @AccountNumber,AccountType = @AccountType,Balance = @Balance
            where accountNumber = @account.AccountNumber
            """;
       await connection.ExecuteAsync(updateAccount, account);
       return account;
    }

    public async Task<string> DeleteAccountAsync(string accountNumber)
    {
        using var connection = new NpgsqlConnection(connectionString);
        string deleteAccount = "Delete From Account where AccountNumber = @AccountNumber";
        await connection.ExecuteAsync(deleteAccount, new { accountNumber });
        return $"Account deleted which Account's Number: {accountNumber}";
        
    }

}