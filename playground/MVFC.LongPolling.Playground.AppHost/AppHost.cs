var builder = DistributedApplication.CreateBuilder(args);

var redis = builder.AddRedis("longpolling-redis");

var api = builder.AddDotnetProject("api", "../MVFC.LongPolling.Playground.Api/MVFC.LongPolling.Playground.Api.csproj")                
                 .WaitFor(redis)
                 .WithReference(redis);

api.WithEnvironment("PaymentApi__BaseUrl", api.GetEndpoint("http"));

await builder.Build().RunAsync().ConfigureAwait(false);
