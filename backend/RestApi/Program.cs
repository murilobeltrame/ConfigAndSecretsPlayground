using Azure.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration.AzureAppConfiguration;
using Microsoft.Extensions.Options;
using Microsoft.FeatureManagement;
using RestApi;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();

var kvAddress = builder.Configuration.GetConnectionString("key-vault") ??
                throw new InvalidOperationException("Key Vault address cannot be empty");
var appConfigAddress = builder.Configuration.GetConnectionString("app-configuration") ?? 
                throw new InvalidOperationException("App Configuration address cannot be empty");

var kvUri = new Uri(kvAddress);
var appConfigUri = new Uri(appConfigAddress);

var defaultCredential = new DefaultAzureCredential();

builder.Configuration.AddAzureKeyVault(kvUri, defaultCredential);

builder.Configuration.AddAzureAppConfiguration(o =>
{
    var appConfigurationConnectionString = builder
        .Configuration
        .GetConnectionString("app-configuration");
    o.Connect(appConfigUri, defaultCredential)
        .Select("RestApi:RemoteConfig:*")
        .ConfigureRefresh(r => r.RegisterAll());
    o.UseFeatureFlags();
    o.ConfigureKeyVault(k => k
        .SetCredential(defaultCredential));
});

builder.Services
    .AddAzureAppConfiguration()
    .AddFeatureManagement();
builder.Services
    .Configure<RemoteConfig>(builder.Configuration.GetSection("RestApi:RemoteConfig"));

var app = builder.Build();

app.MapGet("", async (
        [FromServices] IVariantFeatureManager featureManager,
        [FromServices] IOptionsSnapshot<RemoteConfig> options) =>
    (await featureManager.IsEnabledAsync("v2")
        ? "New Hello World!\nStill with the value "
        : "Hello World!\nValue is ") + 
    options.Value.Foo +
    "\nBtw, secret value is " +
    options.Value.Secret
);

app
    .UseHttpsRedirection()
    .UseAzureAppConfiguration();

await app.RunAsync();
