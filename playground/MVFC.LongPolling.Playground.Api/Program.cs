var builder = WebApplication.CreateBuilder(args);

var redis = builder.Configuration.GetConnectionString("longpolling-redis")!;

builder.Services.AddLongPolling(redis, cfg =>
{
    cfg.DefaultTimeout = TimeSpan.FromSeconds(5);
    cfg.KeyPrefix = "poll";
});

builder.Services.AddRefitGeneratedClient<IPaymentApiServices>(new RefitSettings
{
    ContentSerializer = new SystemTextJsonContentSerializer(new JsonSerializerOptions(JsonSerializerDefaults.Web)
    {
        TypeInfoResolver = new DefaultJsonTypeInfoResolver(),
        Converters =
        {
            new JsonStringEnumConverter(JsonNamingPolicy.CamelCase),
        },
    }),
}).ConfigureHttpClient(c => c.BaseAddress = new Uri(builder.Configuration["PaymentApi:BaseUrl"]!));

var app = builder.Build();

app.MapDefaultEndpoints();
app.MapOrdersEndpoints();
app.MapPaymentsEndpoints();

await app.RunAsync().ConfigureAwait(false);
