using System.Text.Json.Serialization;
using CTMEDTECH.api.Common;
using CTMEDTECH.api.Configuration;
using CTMEDTECH.api.Data;
using CTMEDTECH.api.Repositories;
using CTMEDTECH.api.Repositories.Interfaces;
using CTMEDTECH.api.Services;
using CTMEDTECH.api.Services.Interfaces;
using CTMEDTECH.api.Services.Mapping;
using Microsoft.EntityFrameworkCore;

EnvLoader.LoadFromAncestor();

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
    });

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddAutoMapper(typeof(LabMappingProfile));

var corsOriginsRaw = Environment.GetEnvironmentVariable("CORS_ALLOWED_ORIGINS");
var corsOrigins = string.IsNullOrWhiteSpace(corsOriginsRaw)
    ? ["http://localhost:5173", "http://127.0.0.1:5173"]
    : corsOriginsRaw.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

builder.Services.AddCors(options =>
{
    options.AddPolicy("FrontendPolicy", policy =>
    {
        policy.WithOrigins(corsOrigins)
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

var connectionString = EnvLoader.BuildPostgresConnectionString(builder.Configuration);

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(connectionString));

builder.Services.AddScoped<IClientRepository, ClientRepository>();
builder.Services.AddScoped<ILabBatchRepository, LabBatchRepository>();
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped<ILabBatchService, LabBatchService>();

var app = builder.Build();

if (!EF.IsDesignTime)
{
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.Migrate();
}

app.UseExceptionHandler(errorApp =>
{
    errorApp.Run(async context =>
    {
        context.Response.StatusCode = StatusCodes.Status500InternalServerError;
        context.Response.ContentType = "application/json; charset=utf-8";
        await context.Response.WriteAsJsonAsync(
            ApiResponse.Fail("Đã xảy ra lỗi hệ thống khi xử lý yêu cầu."));
    });
});

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseDefaultFiles();
app.UseStaticFiles();

app.UseCors("FrontendPolicy");

app.UseAuthorization();

app.MapControllers();
app.Map("/api/{**catchAll}", () =>
    Results.NotFound(ApiResponse.Fail("API endpoint không tồn tại.")));
app.MapFallbackToFile("index.html");

app.Run();
