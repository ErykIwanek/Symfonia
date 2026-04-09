using SymfoniaApplication.Application;
using SymfoniaApplication.Infrastructure;
using System.Diagnostics;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();

builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

var app = builder.Build();

if (app.Environment.IsDevelopment())
    app.MapOpenApi();

app.UseDefaultFiles();
app.UseStaticFiles();

app.UseAuthorization();
app.MapControllers();

async Task OpenBrowserAsync()
{
    await Task.Delay(1000);

    var url = app.Urls.FirstOrDefault() ?? "http://localhost:7236";
    Process.Start(new ProcessStartInfo
    {
        FileName = url,
        UseShellExecute = true
    });
}

_ = OpenBrowserAsync();

app.Run();