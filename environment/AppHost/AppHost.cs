using Projects;

var builder = DistributedApplication.CreateBuilder(args);

var keyVault = builder.AddAzureKeyVault("key-vault");

var appConfig = builder.AddAzureAppConfiguration("app-configuration") ;

builder.AddProject<RestApi>("rest-api")
    .WithReference(keyVault)
    .WithReference(appConfig);

await builder.Build().RunAsync();
