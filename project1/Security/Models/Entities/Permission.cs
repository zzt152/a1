using System.Collections.Generic;

namespace TrackPlatformBackend.Models.Entities;

/// <summary>
/// 权限实体
/// </summary>
public class Permission
{
    /// <summary>
    /// 权限ID
    /// </summary>
    public string Id { get; set; } = Guid.NewGuid().ToString();

    /// <summary>
    /// 权限编码（如sys:user:list）
    /// </summary>
    public string Code { get; set; } = string.Empty;

    /// <summary>
    /// 权限名称
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// 权限描述
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// 父权限ID
    /// </summary>
    public string? ParentId { get; set; }

    /// <summary>
    /// 角色-权限关联集合
    /// </summary>
    public List<RolePermission> RolePermissions { get; set; } = new List<RolePermission>();
}