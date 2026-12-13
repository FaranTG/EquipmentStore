using EquipmentStore.Api.Extensions;
using EquipmentStore.Core;
using EquipmentStore.Infrastructure;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

string webRootPath = builder.Environment.WebRootPath
    ?? Path.Combine(builder.Environment.ContentRootPath, "wwwroot");

builder.Services
    .AddCore()
    .AddInfrastructure(builder.Configuration, webRootPath)
    .AddApiServices()
    .AddJwtAuthentication(builder.Configuration)
    .AddSwaggerDocumentation();

WebApplication app = builder.Build();

app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseStaticFiles();
app.UseCors();

app.UseAuthentication();
app.UseAuthorization();

app.MapApiEndpoints();

await app.Services.InitializeDatabaseAsync();

app.Run();