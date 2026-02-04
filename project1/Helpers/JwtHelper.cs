// JWT工具类（暂空，仅保证编译通过，后续扩展JWT解析/校验逻辑时补充）
// 工具类：提供JWT令牌的解析、权限Claim提取等通用方法，对接项目JWT配置
namespace TrackPlatformBackend.Helpers;

using System.Security.Claims;

/// <summary>
/// JWT令牌操作工具类
/// 后续可扩展：解析Token获取用户信息、提取角色/权限Claim、验证Token有效性等方法
/// </summary>
public static class JwtHelper
{
    // 暂空，无JWT操作方法
    // 后续扩展时可添加：public static string? GetUserIdFromToken(string token) {} 等方法
}