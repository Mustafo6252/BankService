namespace Domain.Models;

public class CustomerAccount
{
    public string CustomerName { get; set; }
    public string AccountNumber { get; set; }
    public string AccountType { get; set; }
    public decimal Balance { get; set; }
}