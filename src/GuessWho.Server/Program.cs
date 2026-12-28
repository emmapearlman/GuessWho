var builder = WebApplication.CreateBuilder(args);

var app = builder.Build();

app.UseHttpsRedirection();

app.UseBlazorFrameworkFiles();
app.UseStaticFiles();

app.MapGet("/api/health", () =>
    Results.Ok(new
    {
        Status = "Healthy",
        Framework = ".NET 11"
    }));

app.MapFallbackToFile("index.html");

app.Run();

public partial class Program { }