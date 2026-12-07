var builder = DistributedApplication.CreateBuilder(args);

var service = builder.AddDotnetProject(
    "library-service",
    "../Library.Service/Library.Service.csproj");

builder.AddDotnetProject(
    "library-api",
    "../Library.Api/Library.Api.csproj")
    .WithReference(service)
    .WithEnvironment(
        "GrpcServices__LibraryAnalytics__Address",
        service.GetEndpoint("https"))
    .WaitFor(service);

builder.Build().Run();
