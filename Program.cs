using System.Text.Json.Serialization;
using Microsoft.AspNetCore.OData;
using Microsoft.EntityFrameworkCore;
using Microsoft.OData.Edm;
using Microsoft.OData.ModelBuilder;
using Odata_Implementation.Context;
using Odata_Implementation.Model;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddDbContext<ApiDbContext>(options =>
options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));


builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.ReferenceHandler =
            ReferenceHandler.IgnoreCycles;
    });

builder.Services.AddControllers().AddOData(opt =>
opt.Select().Expand().Filter().OrderBy().Count().SetMaxTop(100)
.AddRouteComponents("odata",GetEdmModel()));

static IEdmModel GetEdmModel()
{
    var builder = new ODataConventionModelBuilder();
    var customers= builder.EntitySet<Customer>("Customer");
    customers.EntityType.HasKey(c => c.Id);
    return builder.GetEdmModel();
}


var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

// CRUCIAL LINES FOR WWWROOT STATIC FILES:
app.UseDefaultFiles(); // Automatically looks for index.html when you hit the base URL
app.UseStaticFiles();  // Allows the backend to serve static html/js/css files

app.UseAuthorization();

app.MapControllers();

app.Run();
