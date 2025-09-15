var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/", () =>
{
    var banner = Environment.GetEnvironmentVariable("BANNER_MESSAGE") ?? "My C# for credit task";
    return Results.Content($@"
        <!doctype html>
        <html lang=""en"">
        <head>
            <meta charset=""utf-8"">
            <title>Azure Deployment - .NET 8 Minimal API</title>
            <style>
                body {{ font-family: Arial, sans-serif; background:#f9f9f9; color:#333; padding:2rem; }}
                h1 {{ color:#0078d4; }}
                .card {{ background:#fff; border:1px solid #ddd; border-radius:8px; padding:1rem 1.5rem; margin-bottom:1rem; box-shadow:0 2px 4px rgba(0,0,0,0.1); }}
                a {{ color:#0078d4; text-decoration:none; font-weight:bold; }}
                a:hover {{ text-decoration:underline; }}
            </style>
        </head>
        <body>
            <h1>Azure Deployment — .NET 8 Minimal API (Windows)</h1>
            <div class=""card"">
                <p><strong>Student ID:</strong> 103806201</p>
                <p><strong>Banner:</strong> {banner}</p>
            </div>
            <div class=""card"">
                <p>Try the endpoints:</p>
                <ul>
                    <li><a href=""/whoami"">/whoami</a> — JSON identity endpoint</li>
                    <li><a href=""/healthz"">/healthz</a> — Health check</li>
                </ul>
            </div>
        </body>
        </html>
    ", "text/html");
});

app.MapGet("/whoami", () => Results.Json(new
{
    studentId = "103806201",
    banner = Environment.GetEnvironmentVariable("BANNER_MESSAGE") ?? "My C# for credit task",
    framework = System.Runtime.InteropServices.RuntimeInformation.FrameworkDescription,
    timeUtc = DateTime.UtcNow
}));

app.MapGet("/healthz", () => Results.Ok(new { status = "ok", timeUtc = DateTime.UtcNow }));

app.Run();
