var builder = DistributedApplication.CreateBuilder(args);

var apiService = builder.AddProject<Projects.aspire13net9_ApiService>("apiservice")
    .WithHttpHealthCheck("/health");

builder.AddProject<Projects.aspire13net9_Web>("webfrontend")
    .WithExternalHttpEndpoints()
    .WithHttpHealthCheck("/health")
    .WithReference(apiService)
    .WaitFor(apiService);


var mauiapp = builder.AddMauiProject("mauiapp", @"../TestMauiApp/TestMauiApp.csproj");
mauiapp.AddWindowsDevice();

builder.Build().Run();
