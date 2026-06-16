using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Deltas;
using Microsoft.AspNetCore.OData.Query;
using Microsoft.AspNetCore.OData.Results;
using Microsoft.AspNetCore.OData.Routing.Controllers;
using Odata_Implementation.Context;
using Odata_Implementation.Model;

public class CustomerODataController : ODataController
{
    private readonly ApiDbContext _context;

    public CustomerODataController(ApiDbContext context)
    {
        _context = context;
    }

    [EnableQuery]
    public IQueryable<Customer> Get()
    {
        return _context.Customer;
    }

    [EnableQuery]
    public SingleResult<Customer> Get(int key)
    {
        return SingleResult.Create(
            _context.Customer.Where(c => c.Id == key)
        );
    }

    public async Task<IActionResult> Patch(
        int key,
        [FromBody] Delta<Customer> delta)
    {
        var customer = await _context.Customer.FindAsync(key);

        if (customer == null)
            return NotFound();

        delta.Patch(customer);

        await _context.SaveChangesAsync();

        return Updated(customer);
    }
}