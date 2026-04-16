var builder = DistributedApplication.CreateBuilder(args);

builder.AddProject<Projects.SoftManage_Web>("softmanage-web");

builder.Build().Run();
