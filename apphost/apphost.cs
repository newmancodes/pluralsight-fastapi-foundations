#:package Aspire.Hosting.AppHost@17.0.0
#:package Aspire.Hosting.Dotnet@17.0.0
#:package Aspire.Hosting.PostgreSQL@17.0.0
#:package Aspire.Hosting.Python@17.0.0

var builder = DistributedApplication.CreateBuilder(args);

var postgres = builder.AddPostgres("postgres")
    .WithPgWeb()
    .WithDataVolume(isReadOnly: false);
var postgresdb = postgres.AddDatabase("carsharing");

builder.AddUvicornApp("carsharing-api", "../carsharing-api", "carsharing_api.carsharing:app")
    .WithUv()
    .WithHttpEndpoint(env: "UVICORN_PORT")
    .WithHttpHealthCheck("/")
    .WithReference(postgresdb);

builder.Build().Run();
