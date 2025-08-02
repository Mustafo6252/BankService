
using Domain.Models;
using Infrastructure.Services;

public interface IAccountService
{
    Task<CustomerAccount> CreateAccountAsync(CustomerAccount customerAccount);

    Task<List<CustomerAccount>> GetAllAccountAsync();
    
    Task<CustomerAccount> GetAccountAsync(string accountNumber);
    
    Task<CustomerAccount> UpdateAccountAsync(CustomerAccount account);
    
    Task<string> DeleteAccountAsync(string accountNumber);
}