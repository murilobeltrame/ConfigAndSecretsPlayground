using Azure.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration.AzureAppConfiguration;
using Microsoft.Extensions.Options;
using Microsoft.FeatureManagement;
using RestApi;

var builder = WebApplication.CreateBuilder(args);

builder.Configuration.AddAzureAppConfiguration(o =>
{
    var appConfigurationConnectionString = builder.Configuration.GetConnectionString("AppConfiguration");
    o
        .Connect(appConfigurationConnectionString)
        .Select("RestApi:RemoteConfig:*", LabelFilter.Null)
        .ConfigureRefresh(r => r.RegisterAll());
    o.UseFeatureFlags();
    o.ConfigureKeyVault(k=>k.SetCredential(new DefaultAzureCredential()));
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
