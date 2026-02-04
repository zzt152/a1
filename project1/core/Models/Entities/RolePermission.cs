namespace TrackPlatformBackend.Models.Entities;

/// <summary>
/// 角色-权限关联实体（复合主键）
/// </summary>
public class RolePermission
{
    /// <summary>
    /// 角色ID
    /// </summary>
    public string RoleId { get; set; } = string.Empty;

    /// <summary>
    /// 权限ID
    /// </summary>
    public string PermissionId { get; set; } = string.Empty;

    /// <summary>
    /// 关联的角色
    /// </summary>
    public ApplicationRole Role { get; set; } = null!;

    /// <summary>
    /// 关联的权限
    /// </summary>
    public Permission Permission { get; set; } = null!;
}