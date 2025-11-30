using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Orders.Server;
using Orders.Server.Application.Features;
using Orders.Server.Infrastructure.Services.Files;
using Orders.Server.Infrastructure.Services.Orders;
using Orders.Server.Persistence;
using System.IO.IsolatedStorage;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

builder.Services.AddApiVersioning(options =>
{
    options.DefaultApiVersion = new ApiVersion(1, 0);
    options.ReportApiVersions = true;
});
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddRouting(options => options.LowercaseUrls = true);
builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddCors();
builder.Services.AddResponseCaching();

builder.Services.AddOrderDbContext(builder.Configuration);

builder.Services.AddOrderFileStorage(IsolatedStorageFile.GetUserStoreForAssembly());
builder.Services.AddOrderServices();

builder.Services.AddCqrsHandlers();

var app = builder.Build();

app.UseResponseCaching();
app.UseDefaultFiles();
app.MapStaticAssets();

if (app.Environment.IsDevelopment())
{
    // TODO: Move cors settings to appsettings.
    app.UseCors(config => config
        .SetIsOriginAllowed((uri) =>
            new Uri(uri, UriKind.Absolute).Host.Equals("localhost", StringComparison.OrdinalIgnoreCase))
        .AllowAnyHeader()
        .AllowAnyMethod());
    app.MapOpenApi();

    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<OrdersContext>();
    db.Database.Migrate();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.UseExceptionHandler();

app.MapGroup("api/v{version:apiVersion}")
    .MapControllers();

app.MapFallbackToFile("/index.html");

app.Run();
