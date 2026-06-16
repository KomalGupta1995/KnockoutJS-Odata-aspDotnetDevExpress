using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Deltas;
using Microsoft.AspNetCore.OData.Query;
using Microsoft.EntityFrameworkCore;
using Odata_Implementation.Context;
using Odata_Implementation.Model;
using Odata_Implementation.Model.DTO;

namespace Odata_Implementation.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CustomerController : ControllerBase
    {
        private ApiDbContext _context;
        public CustomerController(ApiDbContext context)
        {
            _context = context;
        }

        //[EnableQuery( MaxTop = 50)]
        //public IQueryable<Customer> Get()
        //{
        //    return _context.Customer;
        //}

        [HttpGet]
        [EnableQuery]
        public async Task<IActionResult> Get()
        {
            var data = await _context.Customer
                .Include(x => x.Departments)
                .Select(x => new CustomerGridDto
                {
                    Id = x.Id,
                    Name = x.Name,
                    Email = x.Email,
                    Address = x.Address,
                    DepartmentNames = string.Join(", ",
                        x.Departments.Select(d => d.Name)),
                    DepartmentIds = x.Departments
                    .Select(d => d.Id)
                    .ToList()
                })
            .ToListAsync();

            return Ok(data);
        }

         [HttpPost]
        public async Task<IActionResult> Post([FromBody] CustomerDto dto)
        {
            var departments = await _context.Department
            .Where(x => dto.DepartmentIds.Contains(x.Id))
            .ToListAsync();

            var customer = new Customer
            {
                Name = dto.Name,
                Email = dto.Email,
                Address = dto.Address,
                Departments = departments
            };

            _context.Customer.Add(customer);
            _context.SaveChanges();

            return Ok(new
            {
                customer.Id,
                customer.Name,
                customer.Email,
                customer.Address
            });
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, [FromBody] CustomerDto dto)
        {
            //var existingCustomer = _context.Customer.Find(id);

            var existingCustomer = await _context.Customer
               .Include(x => x.Departments)
               .FirstOrDefaultAsync(x => x.Id == id);

            if (existingCustomer == null)
                return NotFound();

            existingCustomer.Name = dto.Name;
            existingCustomer.Email = dto.Email;
            existingCustomer.Address = dto.Address;

            var departments = await _context.Department
       .Where(x => dto.DepartmentIds.Contains(x.Id))
       .ToListAsync();

            existingCustomer.Departments = departments;

            await _context.SaveChangesAsync();

            return Ok();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            //var customer = _context.Customer.Find(id);
            var customer = await _context.Customer
       .Include(c => c.Departments)
       .FirstOrDefaultAsync(c => c.Id == id);

            if (customer == null)
                return NotFound();

            customer.Departments.Clear();

            _context.Customer.Remove(customer);

            _context.SaveChanges();

            return Ok("Customer deleted successfully");
        }

        [HttpGet("customer-department-view")]
        public IActionResult GetCustomerDepartmentView()
        {
            return Ok(
                _context.CustomerDepartmentViews
                .ToList());

        }

        [HttpGet("department/{id}")]
        public IActionResult GetCustomersByDepartment(
        int id)
        {
            var customers =
                _context.Customer
                .FromSqlRaw(
                "EXEC GetCustomersByDepartment @DepartmentId={0}",
                id)
                .ToList();

            return Ok(customers);
        }
    }
}
