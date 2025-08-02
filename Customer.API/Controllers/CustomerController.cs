using Domain.Models;
using Infrastructure.Services;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [ApiController]
    [Route("api/customer")]
    public class CustomerController : ControllerBase
    {
        private readonly ICustomerService customerService;

        public CustomerController(ICustomerService customerService)
        {
            this.customerService = customerService;
        }

        [HttpPost]
        public async Task<ActionResult<Customer>> PostCustomerAsync(Customer customer)
        {
            try
            {
                var addedCustomer = await this.customerService.CreateCustomerAsync(customer);
                return Ok(addedCustomer);
            }
            catch (Exception ex)
            {
                return BadRequest($"The error occured with creating Customer: {ex.Message}");
            }
        }

        [HttpGet]
        public async Task<ActionResult<List<Customer>>> GetCustomersAsync()
        {
            try
            {
                var getCustomers = await this.customerService.GetAllCustomersAsync();
                return Ok(getCustomers);
            }
            catch (Exception ex)
            {
                return BadRequest($"The error occured with finding Customers: {ex.Message}");
            }
        }

        [HttpGet("name")]
        public async Task<ActionResult<Customer>> GetCustomerByNameAsync(string name)
        {
            try
            {
                var getByIDCustomers=await this.customerService.GetCustomerByNameAsync(name);
                return Ok(getByIDCustomers);
            }
            catch (Exception ex)
            {
                return BadRequest($"The error occured with finding Customer by Name: {ex.Message}");
            }
        }

        [HttpPut]
        public async Task<ActionResult<Customer>> PutCustomerAsync(Customer customer)
        {
            try
            {
                var updatedCustomer = await this.customerService.UpdateCustomerAsync(customer);
                return Ok(updatedCustomer);
            }
            catch (Exception ex)
            {
                return BadRequest($"The error occured with updating Customer: {ex.Message}");
            }
        }

        [HttpDelete]
        public async Task<ActionResult<Customer>> DeleteCustomerAsync(string name)
        {
            try
            {
                var deletedCustomer = await this.customerService.DeleteCustomerAsync(name);
                return Ok(deletedCustomer);
            }
            catch (Exception ex)
            {
                return BadRequest($"The error occured with deleting Customer: {ex.Message}");
            }
        }
    }
}