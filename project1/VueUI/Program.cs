using Microsoft.EntityFrameworkCore;
using TrackPlatformBackend.Data;
using TrackPlatformBackend.Extensions;
using TrackPlatformBackend.Services.Interfaces;
using TrackPlatformBackend.Services.Implementations;
using Swashbuckle.AspNetCore.SwaggerGen;
using Microsoft.OpenApi.Models;
using StackExchange.Redis; // Redis核心命名空间
using Serilog; // 日志框架命名空间

var builder = WebApplication.CreateBuilder(args);

// ========== 1. 配置Serilog日志（适配appsettings.json中的Serilog配置） ==========
builder.Host.UseSerilog((context, configuration) =>
    configuration.ReadFrom.Configuration(context.Configuration));

// ========== 2. 添加核心服务 ==========
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

// ========== 3. 注册Redis（适配新Redis配置） ==========
builder.Services.AddSingleton<IConnectionMultiplexer>(sp =>
{
    var redisConfig = builder.Configuration.GetSection("Redis");
    var connectionString = redisConfig["ConnectionString"] ?? "127.0.0.1:6379,password=redis123,abortConnect=false";
    return ConnectionMultiplexer.Connect(connectionString);
});

// ========== 4. 注册EF Core：适配新MySQL配置（3307端口、自定义密码） ==========
builder.Services.AddDbContext<ApplicationDbContext>(options =>
{
    var mysqlConfig = builder.Configuration.GetSection("MySql");
    var connStr = mysqlConfig["ConnectionString"] ?? "server=127.0.0.1;port=3307;database=track_platform;user=root;password=656339453;AllowUserVariables=true;CharSet=utf8mb4;SslMode=None";
    options.UseMySql(connStr, ServerVersion.AutoDetect(connStr))
           .EnableSensitiveDataLogging(false) // 生产环境关闭敏感日志
           .EnableDetailedErrors(false); // 生产环境关闭详细错误
});

// ========== 5. 注册自定义Identity（用户/角色） ==========
builder.Services.AddAppIdentity();

// ========== 6. 注册JWT认证 + 自定义权限策略（适配新JWT配置） ==========
builder.Services.AddAppJwt(builder.Configuration);

// ========== 7. 注册业务服务：依赖注入 ==========
builder.Services.AddScoped<IUserService, UserService>();

// ========== 8. 配置Swagger（适配JWT，支持MQTT/TCP/UDP接口文档扩展） ==========
builder.Services.AddSwaggerGen(options =>
{
    // 配置Swagger文档信息
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "TrackPlatform API",
        Version = "v1",
        Description = "基于ASP.NET Core + Identity + JWT + MySQL + Redis的物联网平台接口文档（含MQTT/TCP/UDP服务）"
    });

    // 配置JWT授权：Swagger中可输入Token
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "请输入JWT令牌，格式：Bearer {Token}（注意Bearer后加空格）"
    });
    // 所有接口启用JWT授权
    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            new string[] { }
        }
    });
});

var app = builder.Build();

// ========== 启动前置日志（移至app.Run前，有效执行） ==========
app.Logger.LogInformation("TrackPlatform服务启动中...");
app.Logger.LogInformation($"MySQL连接字符串：{builder.Configuration.GetSection("MySql")["ConnectionString"]}");
app.Logger.LogInformation($"Redis连接字符串：{builder.Configuration.GetSection("Redis")["ConnectionString"]}");
app.Logger.LogInformation($"MQTT服务端口：{builder.Configuration.GetSection("MqttServer")["Port"]}");
app.Logger.LogInformation($"TCP服务端口：{builder.Configuration.GetSection("TcpServer")["Port"]}");
app.Logger.LogInformation($"UDP服务端口：{builder.Configuration.GetSection("UdpServer")["Port"]}");

// ========== 中间件管道配置 ==========
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
// 认证中间件（必须在授权之前）
app.UseAuthentication();
// 授权中间件
app.UseAuthorization();
// 路由映射
app.MapControllers();

// ========== 启动服务（核心入口，后续代码不执行） ==========
app.Run();