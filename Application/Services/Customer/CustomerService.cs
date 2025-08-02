using Dapper;
using Domain.Models;
using Npgsql;

namespace Infrastructure.Services;

public class CustomerService : ICustomerService
{
    private const string connectionString =
        "Host=localhost;Port=5432;Database=Bank_db;Username=postgres;Password=1111";

    public async Task<Customer> CreateCustomerAsync(Customer customer)
    {
            using var connection = new NpgsqlConnection(connectionString);
            string createSql =
                """
                Insert into Customer(name, email, phone, location, picture)
                Values(@Name, @Email, @Phone, @Location, @Picture);
                """;
            await connection.ExecuteAsync(createSql, customer);
            return customer;
        
    }

    public async Task<List<Customer>> GetAllCustomersAsync()
    {
        using var connection = new NpgsqlConnection(connectionString);
        string selectSql = "select * from Customer";
        var result = await connection.QueryAsync<Customer>(selectSql);
        return result.ToList();
    }

    public async Task<Customer> GetCustomerByNameAsync(string name)
    {
            using var connection = new NpgsqlConnection(connectionString);
            string selectSql = "select * from Customer where name = @name";
            var result = await connection.QuerySingleOrDefaultAsync<Customer>(selectSql, new { name });
            return result;
        
    }

    public async Task<Customer> UpdateCustomerAsync(Customer customer)
    {
        using var connection = new NpgsqlConnection(connectionString);
        string updateSql =
            """
            Update Customer
            Set email = @Email, phone = @Phone, location = @Location, picture = @Picture
            Where name = @Name
            """;
        await connection.ExecuteAsync(updateSql, customer);
        return customer;
    }

    public async Task<string> DeleteCustomerAsync(string name)
    {
        using var connection = new NpgsqlConnection(connectionString);
        string deleteSql = "delete from Customer where name = @name";
        await connection.ExecuteAsync(deleteSql, new { name });
        return "Customer has been deleted";
    }
}
