using WarehouseApp.Data;
using WarehouseApp.Services;

var builder = WebApplication.CreateBuilder(args);

var dataFilePath = Path.Combine(builder.Environment.ContentRootPath, "warehouse-data.json");
builder.Services.AddSingleton(new WarehouseStore(dataFilePath, seedOnInit: true));
builder.Services.AddScoped<ISupplierService, SupplierService>();
builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddScoped<IWarehouseZoneService, WarehouseZoneService>();
builder.Services.AddScoped<IStockShipmentService, StockShipmentService>();

builder.Services.AddControllers();
builder.Services.AddRazorPages();

var app = builder.Build();

app.UseStaticFiles();
app.UseRouting();
app.MapControllers();
app.MapRazorPages();

app.Run();

public partial class Program { }
