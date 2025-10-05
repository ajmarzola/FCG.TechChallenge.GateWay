using Serilog;
using Yarp.ReverseProxy;

var builder = WebApplication.CreateBuilder(args);

// ========== Serilog ==========
builder.Host.UseSerilog((ctx, lc) => lc
    .ReadFrom.Configuration(ctx.Configuration)
    .Enrich.FromLogContext()
    .WriteTo.Console()
    .WriteTo.File("Logs/log.txt", rollingInterval: RollingInterval.Day));

// ========== Swagger ==========
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// ========== YARP Proxy ==========
builder.Services.AddReverseProxy()
    .LoadFromConfig(builder.Configuration.GetSection("ReverseProxy"));

// ========== Controllers ==========
builder.Services.AddControllers();

// ========== App ==========
var app = builder.Build();

// ========== Middleware ==========
if (app.Environment.IsDevelopment() || app.Environment.IsStaging() || app.Environment.IsProduction())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseSerilogRequestLogging(); // Loga requisições HTTP automaticamente

app.UseHttpsRedirection();
app.UseAuthorization();

// ========== Routes ==========
app.MapControllers();
app.MapReverseProxy();

app.Run();
