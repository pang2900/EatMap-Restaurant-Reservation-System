using EatMapBackend.Common;
using EatMapBackend.Extensions;
using EatMapBackend.Middleware;
using EatMapBackend.Models;
using EatMapBackend.Services.MapTilerApi;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Serilog;
using Serilog.Events;
using Serilog.Formatting.Elasticsearch;
using Serilog.Sinks.Elasticsearch;
using System.Security.Claims;
using System.Text;

var builder = WebApplication.CreateBuilder(args);
Console.WriteLine($"ENV = {builder.Environment.EnvironmentName}");
Console.WriteLine($"Google ClientId = {builder.Configuration["GoogleAuthSettings:ClientId"]}");

// ─────── Serilog 設定 ───────
builder.Host.UseSerilog((context, services, cfg) =>
{
    // 確保 temp_buffers 目錄存在
    var tempBufferDir = Path.Combine(Directory.GetCurrentDirectory(), "temp_buffers");
    if (!Directory.Exists(tempBufferDir))
    {
        Directory.CreateDirectory(tempBufferDir);
    }

    // 完全禁用 Elasticsearch 日誌功能
    var elasticsearchEnabled = context.Configuration.GetValue<bool>("Elasticsearch:Enabled", false);
    
    cfg.MinimumLevel.Debug()
       .MinimumLevel.Override("Microsoft.AspNetCore.Authentication", LogEventLevel.Debug)
       .MinimumLevel.Override("Microsoft.AspNetCore.Authorization", LogEventLevel.Debug)
       .ReadFrom.Configuration(context.Configuration)
       .ReadFrom.Services(services)
       .Enrich.FromLogContext()
       .Enrich.WithMachineName()
       .Enrich.WithProcessId()
       .Enrich.WithThreadId()
       .WriteTo.Console()
       .WriteTo.File(
           path: "logs/log-.txt",
           rollingInterval: RollingInterval.Day,
           outputTemplate: "{Timestamp:yyyy-MM-dd HH:mm:ss.fff zzz} [{Level:u3}] {Message:lj}{NewLine}{Exception}",
           restrictedToMinimumLevel: LogEventLevel.Information)
       .WriteTo.Async(a => a.File(
           path: "logs/async-log-.txt",
           rollingInterval: RollingInterval.Day,
           outputTemplate: "{Timestamp:yyyy-MM-dd HH:mm:ss.fff zzz} [{Level:u3}] {Message:lj}{NewLine}{Exception}",
           restrictedToMinimumLevel: LogEventLevel.Information));

    // 只有在明確啟用 Elasticsearch 時才添加 Elasticsearch sink
    if (elasticsearchEnabled)
    {
        var elasticsearchUrl = context.Configuration["Elasticsearch:Url"];
        if (!string.IsNullOrEmpty(elasticsearchUrl))
        {
            Console.WriteLine($"Elasticsearch logging enabled, connecting to {elasticsearchUrl}");
            cfg.WriteTo.Elasticsearch(new ElasticsearchSinkOptions(new Uri(elasticsearchUrl))
            {
                AutoRegisterTemplate = true,
                OverwriteTemplate = true,
                DetectElasticsearchVersion = true,
                MinimumLogEventLevel = LogEventLevel.Information,
                IndexFormat = "eatmap-logs-{0:yyyy.MM.dd}",
                BatchPostingLimit = 50,
                Period = TimeSpan.FromSeconds(5),
                CustomFormatter = new ExceptionAsObjectJsonFormatter(),
                BufferBaseFilename = "./temp_buffers/buffer",
                TypeName = null,
                // 添加錯誤處理，避免因 Elasticsearch 連接失敗而影響應用程式
                FailureCallback = (e, ex) => Console.WriteLine($"Unable to submit event batch to Elasticsearch: {e.MessageTemplate}"),
                EmitEventFailure = EmitEventFailureHandling.WriteToSelfLog
            });
        }
        else
        {
            Console.WriteLine("Elasticsearch logging is enabled but URL is not configured");
        }
    }
});
// ────────────────────────────

// ─────── Service 註冊 ───────
builder.Services.AddDbContextFactory<EatMapV2Context>(opt =>
    opt.UseSqlServer(builder.Configuration.GetConnectionString("EatMapV2")));
builder.Services.AddDbContext<EatMapV2Context>(opt =>
    opt.UseSqlServer(builder.Configuration.GetConnectionString("EatMapV2"), opt => opt.CommandTimeout(10)));

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
        policy.WithOrigins("http://localhost:3000", "http://localhost:3001", "https://localhost:3000")
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials());
});

var jwt = builder.Configuration.GetSection("JwtSettings");
builder.Services.AddAuthentication(opt =>
{
    opt.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    opt.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(opt =>
{
    opt.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = jwt["Issuer"],
        ValidAudience = jwt["Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt["SecretKey"]!)),
        RoleClaimType = ClaimTypes.Role,
        ClockSkew = TimeSpan.Zero // 添加這一行，將時鐘偏差設定為零
    };
})
.AddGoogle(options =>
{
    Console.WriteLine($"Validation SecretKey: {jwt["SecretKey"]}"); // 將 Console.WriteLine 移到這裡
    options.ClientId = builder.Configuration["GoogleAuthSettings:ClientId"];
    options.ClientSecret = builder.Configuration["GoogleAuthSettings:ClientSecret"];
});

builder.Services.AddApiVersioning(v =>
{
    v.ReportApiVersions = true;
    v.AssumeDefaultVersionWhenUnspecified = true;
    v.DefaultApiVersion = new Microsoft.AspNetCore.Mvc.ApiVersion(1, 0);
});

// Register specialized controllers for dependency injection (for proxy pattern)
builder.Services.AddScoped<EatMapBackend.Controllers.Member.MemberAuthController>();
builder.Services.AddScoped<EatMapBackend.Controllers.Member.MemberRegistrationController>();
builder.Services.AddScoped<EatMapBackend.Controllers.Member.MemberVerificationController>();
builder.Services.AddScoped<EatMapBackend.Controllers.Member.MemberProfileController>();

// Register services
builder.Services.AddScoped<EatMapBackend.Services.Interfaces.IDataMigrationService, EatMapBackend.Services.DataMigrationService>();
builder.Services.AddScoped<EatMapBackend.Services.ReservationValidationService>();
builder.Services.AddScoped<EatMapBackend.Services.INotificationService, EatMapBackend.Services.NotificationService>();
builder.Services.AddScoped<EatMapBackend.Services.Interfaces.IMemberActionLogService, EatMapBackend.Services.MemberActionLogService>();
builder.Services.AddScoped<EatMapBackend.Services.MenuService>();
builder.Services.AddSessionServices();

// Register new standardized services
builder.Services.AddScoped<EatMapBackend.Services.Interfaces.IMemberService, EatMapBackend.Services.MemberService>();

// Register file upload service
builder.Services.AddScoped<EatMapBackend.Services.IFileUploadService, EatMapBackend.Services.FileUploadService>();

// Register weather archive service
builder.Services.AddScoped<EatMapBackend.Services.WeatherArchiveService>();

// Register image analysis service
builder.Services.AddHttpClient();
builder.Services.AddScoped<EatMapBackend.Services.IImageAnalysisService, EatMapBackend.Services.ImageAnalysisService>();
builder.Services.AddScoped<EatMapBackend.Services.ITextAnalysisService, EatMapBackend.Services.TextAnalysisService>();
builder.Services.AddScoped<EatMapBackend.Services.ICommentAiAnalysisService, EatMapBackend.Services.CommentAiAnalysisService>();

// Register background services
builder.Services.AddHostedService<EatMapBackend.Services.BufferCleanupService>();
// 移除背景服務，改為智能觸發模式
// builder.Services.AddHostedService<EatMapBackend.Services.WeatherDataArchiveService>();

builder.Services.AddControllers()
                .AddJsonOptions(options =>
                {
                    options.JsonSerializerOptions.ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
                    options.JsonSerializerOptions.Converters.Add(new System.Text.Json.Serialization.JsonStringEnumConverter());
                    
                    options.JsonSerializerOptions.WriteIndented = true; // 為了可讀性，在開發環境下啟用縮排
                    options.JsonSerializerOptions.PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase;
                    options.JsonSerializerOptions.DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull;
                });

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddApiDocumentation();

// 地址轉經緯度
builder.Services.AddHttpClient();
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<GeoService>();
// ────────────────────────────

// ─────── Middleware pipeline ───────
var app = builder.Build();

// 全域異常處理中介軟體 - 必須放在最前面
app.UseGlobalExceptionHandling();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseRouting();                      // ← 先建 Routing

app.UseStaticFiles();

app.UseCustomApiVersioning();          // ← API 版本控制中介軟體
app.UseSerilogRequestLogging();        // ← 在 Routing 之後、CORS／Auth 之前
app.UseCors("AllowFrontend");          // ← 單一呼叫就夠

app.UseAuthentication();
app.UseSessionManagement();
app.UseAuthorization();

app.UseStaticFiles(); // 啟用 wwwroot 資料夾的靜態檔案服務
app.MapGet("/", () => "API is running");

app.MapControllers();
// ────────────────────────────

// ─────── App 啟動 & 例外處理 ───────
try
{
    Log.Information("Starting web host");
    app.Run();
}
catch (Exception ex)
{
    Log.Fatal(ex, "Host terminated unexpectedly");
}
finally
{
    Log.CloseAndFlush();
}
