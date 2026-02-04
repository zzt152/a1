var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi(); // 原OpenAPI服务配置，支持Swagger文档

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi(); // 开发环境启用OpenAPI（Swagger），访问地址：http://localhost:5276/swagger
}

app.UseHttpsRedirection(); // HTTPS重定向（若后续配置HTTPS可正常生效，当前警告不影响测试）

// 步骤1：新增【测试路由】- 根路由（/），验证服务能接收并处理请求
// 访问地址：http://localhost:5276，会返回"ASP.NET Core 空模板测试通过！"
app.MapGet("/", () => 
{
    // 返回简单文本，直观验证路由是否生效
    return "ASP.NET Core 空模板测试通过！\n当前服务监听地址：http://localhost:5276\n可访问 /weatherforecast 查看天气示例接口";
})
.WithName("TestRootRoute") // 路由命名，便于接口文档识别
.WithOpenApi(); // 为测试路由添加OpenAPI文档支持（开发环境Swagger中可看到该接口）;

// 原有天气预测示例接口（保留，可作为接口功能参考）
var summaries = new[]
{
    "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
};

app.MapGet("/weatherforecast", () =>
{
    var forecast =  Enumerable.Range(1, 5).Select(index =>
        new WeatherForecast
        (
            DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
            Random.Shared.Next(-20, 55),
            summaries[Random.Shared.Next(summaries.Length)]
        ))
        .ToArray();
    return forecast;
})
.WithName("GetWeatherForecast")
.WithOpenApi(); // 为天气接口添加OpenAPI文档支持

app.Run();

// 天气预测实体类（原有代码，保持不变）
record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}