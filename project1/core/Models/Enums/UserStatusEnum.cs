// 用户状态枚举（贴合业务实际，规范用户启用/禁用状态，保证编译通过）
// 枚举：与ApplicationUser的IsDisabled字段联动，统一用户状态判断标准
namespace TrackPlatformBackend.Models.Enums;

/// <summary>
/// 系统用户状态枚举
/// 与sys_user表的IsDisabled字段对应，规范用户启用/禁用逻辑
/// </summary>
public enum UserStatusEnum
{
    /// <summary>
    /// 启用（正常登录、操作系统）
    /// </summary>
    Enabled = 0,

    /// <summary>
    /// 禁用（无法登录，后台手动限制）
    /// </summary>
    Disabled = 1
}