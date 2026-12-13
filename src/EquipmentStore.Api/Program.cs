using EquipmentStore.Api.Extensions;
using EquipmentStore.Api.Middleware;
using EquipmentStore.Api.Services;
using EquipmentStore.Core;
using EquipmentStore.Core.Interfaces.Providers;
using EquipmentStore.Infrastructure;
using EquipmentStore.Shared.Validators.Auth;
using FluentValidation;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

string webRootPath = builder.Environment.WebRootPath
    ?? Path.Combine(builder.Environment.ContentRootPath, "wwwroot");

builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<ICurrentUserService, CurrentUserService>();

builder.Services.AddCore();
builder.Services.AddInfrastructure(builder.Configuration, webRootPath);
builder.Services.AddValidatorsFromAssemblyContaining<RegisterRequestValidator>();

builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();

builder.Services.AddJwtAuthentication(builder.Configuration);
builder.Services.AddSwaggerDocumentation();

WebApplication app = builder.Build();

app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseCors();

app.UseAuthentication();
app.UseAuthorization();

app.MapApiEndpoints();

await app.Services.InitializeDatabaseAsync();

app.Run();