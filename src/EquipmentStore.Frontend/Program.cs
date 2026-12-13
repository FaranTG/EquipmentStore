using EquipmentStore.Frontend;
using EquipmentStore.Frontend.Auth;
using EquipmentStore.Frontend.Extensions;
using EquipmentStore.Frontend.FormModels.Validators;
using EquipmentStore.Frontend.Services;
using EquipmentStore.Shared.Validators.Auth;
using FluentValidation;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;

WebAssemblyHostBuilder builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

builder
    .AddEquipmentAuth()
    .AddApiClients();

builder.Services.AddSingleton<AppStateService>();

builder.Services.AddValidatorsFromAssemblyContaining<RegisterRequestValidator>();
builder.Services.AddValidatorsFromAssemblyContaining<LoginFormValidator>();

WebAssemblyHost host = builder.Build();

EquipmentAuthStateProvider authStateProvider = host.Services.GetRequiredService<EquipmentAuthStateProvider>();
await authStateProvider.InitializeAsync();

await host.RunAsync();