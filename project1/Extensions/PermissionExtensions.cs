using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System;

namespace TrackPlatformBackend.Extensions;

/// <summary>
/// 自定义权限特性（替代[Authorize(Policy="Permission")]，更简洁）
/// 用法：[RequirePermission("sys:user:list")]
/// 修复：CS0828空值分配 + CS8602空引用解引用
/// </summary>
[AttributeUsage(AttributeTargets.Method | AttributeTargets.Class, AllowMultiple = true)]
public class RequirePermissionAttribute : AuthorizeAttribute, IAuthorizationFilter
{
    /// <summary>
    /// 自定义属性存储权限编码
    /// </summary>
    public string PermissionCode { get; }

    /// <summary>
    /// 构造函数接收权限编码
    /// </summary>
    public RequirePermissionAttribute(string permissionCode)
    {
        Policy = "Permission";
        PermissionCode = permissionCode ?? throw new ArgumentNullException(nameof(permissionCode), "权限编码不能为空");
    }

    /// <summary>
    /// 权限验证失败处理（返回自定义403结果）
    /// </summary>
    public void OnAuthorization(AuthorizationFilterContext context)
    {
        // 修复CS8602：全量空值校验，避免解引用空引用
        if (context == null || context.HttpContext == null || context.HttpContext.User == null)
        {
            // 修复CS0828：匿名类型属性赋值null→改为default(object)
            context.Result = new ObjectResult(new
            {
                Code = 401,
                Message = "请求上下文异常",
                Data = default(object)
            }) { StatusCode = StatusCodes.Status401Unauthorized };
            return;
        }

        // 修复CS8602：先判断Identity是否为null，再用IsAuthenticated
        if (context.HttpContext.User.Identity == null || !context.HttpContext.User.Identity.IsAuthenticated)
        {
            return;
        }

        // 已登录但无权限：返回自定义403结果
        if (context.Result is ForbidResult)
        {
            // 修复CS0828：匿名类型属性赋值null→改为default(object)
            context.Result = new ObjectResult(new
            {
                Code = 403,
                Message = "无此操作权限，需权限：" + PermissionCode,
                Data = default(object)
            })
            {
                StatusCode = StatusCodes.Status403Forbidden
            };
        }
    }
}