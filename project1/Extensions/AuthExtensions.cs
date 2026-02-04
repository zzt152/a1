using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.IdentityModel.Tokens;
using TrackPlatformBackend.Data;
using TrackPlatformBackend.Models.Entities;
using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;

namespace TrackPlatformBackend.Extensions;

public static class AuthExtensions
{
    /// <summary>
    /// 注册ASP.NET Core Identity（自定义用户/角色，适配MySQL）
    /// </summary>
    public static IServiceCollection AddAppIdentity(this IServiceCollection services)
    {
        services.AddIdentity<ApplicationUser, ApplicationRole>(options =>
        {
            // 密码规则：宽松模式（开发环境）
            options.Password.RequireDigit = false;
            options.Password.RequireLowercase = false;
            options.Password.RequireUppercase = false;
            options.Password.RequireNonAlphanumeric = false;
            options.Password.RequiredLength = 6;

            // 用户配置：邮箱唯一
            options.User.RequireUniqueEmail = true;
            options.User.AllowedUserNameCharacters = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789_";

            // 账户锁定：关闭（开发环境）
            options.Lockout.AllowedForNewUsers = false;

            // 登录验证：跳过邮箱/手机号验证
            options.SignIn.RequireConfirmedEmail = false;
            options.SignIn.RequireConfirmedPhoneNumber = false;
        })
        .AddEntityFrameworkStores<ApplicationDbContext>() // 关联EF Core数据库上下文
        .AddDefaultTokenProviders(); // 添加默认令牌提供器（用于密码重置等）

        return services;
    }

    /// <summary>
    /// 注册JWT认证 + 自定义权限策略
    /// </summary>
    public static IServiceCollection AddAppJwt(this IServiceCollection services, IConfiguration config)
    {
        // JWT配置：从配置文件读取，无则用默认值
        var jwtKey = config.GetValue<string>("Jwt:Key") ?? "MyJwtSecretKey_20260203!@#$%^&*()";
        var jwtIssuer = config.GetValue<string>("Jwt:Issuer") ?? "TrackPlatformBackend";
        var jwtAudience = config.GetValue<string>("Jwt:Audience") ?? "TrackPlatformClient";
        var key = Encoding.UTF8.GetBytes(jwtKey);

        // 注册JWT认证
        services.AddAuthentication(options =>
        {
            options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
            options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
        })
        .AddJwtBearer(options =>
        {
            options.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuer = true, // 验证发行方
                ValidateAudience = true, // 验证受众
                ValidateLifetime = true, // 验证令牌有效期
                ValidateIssuerSigningKey = true, // 验证签名密钥
                ValidIssuer = jwtIssuer, // 有效发行方
                ValidAudience = jwtAudience, // 有效受众
                IssuerSigningKey = new SymmetricSecurityKey(key), // 签名密钥
                ClockSkew = TimeSpan.FromSeconds(30), // 令牌有效期偏移（允许30秒误差）
                RequireExpirationTime = true // 要求令牌包含有效期
            };

            // JWT验证事件：自定义异常返回
            options.Events = new JwtBearerEvents
            {
                // 认证失败事件
                OnAuthenticationFailed = context =>
                {
                    // 令牌过期单独提示
                    if (context.Exception is SecurityTokenExpiredException)
                    {
                        context.Response.Headers.Append("X-Token-Expired", "true");
                    }
                    return Task.CompletedTask;
                },
                // 挑战事件（未登录/令牌无效）
                OnChallenge = context =>
                {
                    context.HandleResponse(); // 阻止默认返回，自定义响应格式
                    context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                    context.Response.ContentType = "application/json;charset=utf-8";
                    // 修复空值分配错误：用default(object)替代null
                    var result = JsonSerializer.Serialize(new
                    {
                        Code = 401,
                        Message = "未登录或令牌已失效/过期",
                        Data = default(object)
                    });
                    return context.Response.WriteAsync(result);
                }
            };
        });

        // 注册自定义权限策略：Permission
        services.AddAuthorization(options =>
        {
            options.AddPolicy("Permission", policy =>
            {
                policy.RequireAuthenticatedUser(); // 要求用户已登录
                policy.RequireAssertion(context =>
                {
                    // 超级管理员（Admin角色）拥有所有权限
                    var isAdmin = context.User.Claims.Any(c =>
                        c.Type == ClaimTypes.Role &&
                        c.Value.Equals("Admin", StringComparison.OrdinalIgnoreCase));
                    if (isAdmin) return true;

                    // 普通用户：匹配Claim中的权限编码
                    var userPermissions = context.User.Claims
                        .Where(c => c.Type == "Permission")
                        .Select(c => c.Value)
                        .ToList();
                    var requiredPerm = context.Resource?.ToString();
                    // 无要求权限/用户拥有对应权限，均返回true
                    return string.IsNullOrEmpty(requiredPerm)
                        ? true
                        : userPermissions.Contains(requiredPerm, StringComparer.OrdinalIgnoreCase);
                });
            });
        });

        return services;
    }
}