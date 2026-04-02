using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using RestApi;

var builder = WebApplication.CreateBuilder(args);

var appConfigurationConnectionString = builder.Configuration.GetConnectionString("AppConfiguration");
builder.Configuration.AddAzureAppConfiguration(appConfigurationConnectionString);

builder.Services.Configure<RemoteConfig>(builder.Configuration.GetSection("RestApi:RemoteConfig"));

var app = builder.Build();

app .MapGet("", (
    [FromServices] IOptionsSnapshot<RemoteConfig> options) => 
    "Hello World!\nValue is " + options.Value.Foo);

app.UseHttpsRedirection();

await app.RunAsync();
