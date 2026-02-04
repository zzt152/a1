// 权限类型枚举（暂定义基础类型，保证编译通过，后续可根据业务扩展）
// 枚举：规范权限的分类，如菜单权限、按钮权限、接口权限等
namespace TrackPlatformBackend.Models.Enums;

/// <summary>
/// 系统权限类型枚举
/// 用于区分不同类型的权限，便于权限管理和前端展示
/// </summary>
public enum PermissionTypeEnum
{
    /// <summary>
    /// 接口权限（后端接口访问权限，如sys:user:list）
    /// </summary>
    Api = 1,

    /// <summary>
    /// 菜单权限（前端菜单展示权限）
    /// </summary>
    Menu = 2,

    /// <summary>
    /// 按钮权限（前端页面按钮操作权限）
    /// </summary>
    Button = 3
}