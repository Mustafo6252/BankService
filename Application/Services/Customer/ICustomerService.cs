using Domain.Models;

namespace Infrastructure.Services;

public interface ICustomerService
{
    Task<Customer> CreateCustomerAsync(Customer customer);
    
    Task<List<Customer>> GetAllCustomersAsync();
    
    Task<Customer> GetCustomerByNameAsync(string name);
    
    Task<Customer> UpdateCustomerAsync(Customer customer);
    
    Task<string> DeleteCustomerAsync(string name);
}