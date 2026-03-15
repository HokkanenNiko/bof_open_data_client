using BofApi.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddHttpClient<IBanknoteService, BanknoteService>(client =>
{
    client.BaseAddress = new Uri("https://api.boffsaopendata.fi/v4/");
});

builder.Services.AddHttpClient<IExchangeRateService, ExchangeRateService>(client =>
{
    client.BaseAddress = new Uri("https://api.boffsaopendata.fi/referencerates/v2/");
});

var app = builder.Build();

app.MapControllers();

app.Run();
