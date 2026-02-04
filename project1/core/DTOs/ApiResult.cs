// Models/DTOs/ApiResult.cs ：全局统一接口响应类
// 所有接口返回结果都用这个类包装，前端统一解析Code/Message/Data
using Microsoft.AspNetCore.Authorization; // 新增：支持[Authorize]/[AllowAnonymous]权限特性

namespace TrackPlatformBackend.Models.Dtos;

/// <summary>
/// 全局统一响应模型（泛型版，带业务数据返回）
/// </summary>
/// <typeparam name="T">响应数据类型（任意实体/集合/基础类型）</typeparam>
public class ApiResult<T>
{
    /// <summary>
    /// 响应状态码（200=成功，400=参数错误，401=未登录，403=无权限，500=服务器错误）
    /// </summary>
    public int Code { get; set; } = 200;

    /// <summary>
    /// 响应消息（成功时为"操作成功"，失败时为具体错误信息）
    /// </summary>
    public string Message { get; set; } = "操作成功";

    /// <summary>
    /// 响应数据（成功时返回具体业务数据，失败时为null）
    /// </summary>
    public T? Data { get; set; }

    // 快捷创建成功响应的方法
    public static ApiResult<T> Success(T data) => new() { Data = data };
    public static ApiResult<T> Success(string message, T data) => new() { Message = message, Data = data };

    // 快捷创建失败响应的方法
    public static ApiResult<T> Fail(string message) => new() { Code = 400, Message = message };
    public static ApiResult<T> Fail(int code, string message) => new() { Code = code, Message = message };
}

/// <summary>
/// 全局统一响应模型（非泛型版，无业务数据返回，如删除/修改操作）
/// </summary>
public class ApiResult
{
    /// <summary>
    /// 响应状态码（200=成功，400=参数错误，401=未登录，403=无权限，500=服务器错误）
    /// </summary>
    public int Code { get; set; } = 200;

    /// <summary>
    /// 响应消息（成功时为"操作成功"，失败时为具体错误信息）
    /// </summary>
    public string Message { get; set; } = "操作成功";

    // 快捷创建成功响应的方法
    public static ApiResult Success() => new();
    public static ApiResult Success(string message) => new() { Message = message };

    // 快捷创建失败响应的方法
    public static ApiResult Fail(string message) => new() { Code = 400, Message = message };
    public static ApiResult Fail(int code, string message) => new() { Code = code, Message = message };
}