using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration.AzureAppConfiguration;
using Microsoft.Extensions.Options;
using RestApi;

var builder = WebApplication.CreateBuilder(args);

builder.Configuration.AddAzureAppConfiguration(o =>
{
    var appConfigurationConnectionString = builder.Configuration.GetConnectionString("AppConfiguration");
    o
        .Connect(appConfigurationConnectionString)
        .Select("RestApi:RemoteConfig:*", LabelFilter.Null)
        .ConfigureRefresh(r => r.RegisterAll());
});

builder.Services
    .AddAzureAppConfiguration()
    .Configure<RemoteConfig>(builder.Configuration.GetSection("RestApi:RemoteConfig"));

var app = builder.Build();

app .MapGet("", (
    [FromServices] IOptionsSnapshot<RemoteConfig> options) => 
    "Hello World!\nValue is " + options.Value.Foo);

app
    .UseHttpsRedirection()
    .UseAzureAppConfiguration();

await app.RunAsync();
