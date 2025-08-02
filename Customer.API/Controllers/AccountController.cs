using Domain.Models;
using Infrastructure.Services;
using Microsoft.AspNetCore.Mvc;


namespace API.Controllers
{
    [ApiController]
    [Route("api/account")]
    public class AccountController: ControllerBase
    {
        private readonly IAccountService accountService;

        public AccountController(IAccountService accountService)
        {
            this.accountService = accountService;
        }

        [HttpPost]
        public async Task<ActionResult<CustomerAccount>> PostAccountAsync(CustomerAccount customer)
        {
            try
            {
                var addedCustomer = await this.accountService.CreateAccountAsync(customer);
                return Ok(addedCustomer);
            }
            catch (Exception ex)
            {
                return BadRequest($"The error occured with creating Account: {ex.Message}");
            }
        }

        [HttpGet]
        public async Task<ActionResult<List<CustomerAccount>>> GetAllAccountsAsync()
        {
            try
            {
                var allAccounts = await this.accountService.GetAllAccountAsync();
                return Ok(allAccounts);
            }
            catch (Exception ex)
            {
                return BadRequest($"The error occured with finding Accounts: {ex.Message}");
            }
        }

        [HttpGet("accountNumber")]
        public async Task<ActionResult<CustomerAccount>> GetAccountByIdAsync(string accountNumber)
        {
            try
            {
                var account = await this.accountService.GetAccountAsync(accountNumber);
                return Ok(account);
            }

            catch (Exception ex)
            {
                return BadRequest($"The error occured with finding Account by Account Number: {ex.Message}");
            }
        }

        [HttpPut]
        public async Task<ActionResult<CustomerAccount>> PutAccountAsync(CustomerAccount account)
        {
            try
            {
                var updatedAccount = await this.accountService.UpdateAccountAsync(account);
                return Ok(updatedAccount);
            }
            catch (Exception ex)
            {
                return BadRequest($"The error occured with updating Account: {ex.Message}");
            }
        }

        [HttpDelete("{accountNumber}")]
        public async Task<ActionResult<CustomerAccount>> DeleteAccountAsync(string accountNumber)
        {
            try
            {
                var deletedAccount = await this.accountService.DeleteAccountAsync(accountNumber);
                return Ok(deletedAccount);
            }
            catch (Exception ex)
            {
                return BadRequest($"The error occured with deleting Account: {ex.Message}");
            }
        }
    }
}
