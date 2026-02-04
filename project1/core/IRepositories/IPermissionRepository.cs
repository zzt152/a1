// 权限仓储接口（暂空，仅保证编译通过，后续扩展权限数据访问逻辑时补充）
// 仓储层：负责权限表的基础数据库操作，后续由PermissionRepository实现该接口
namespace TrackPlatformBackend.Data.Repositories;

/// <summary>
/// 权限数据访问核心接口
/// 后续可扩展：权限增删改查、根据角色查权限等基础数据操作方法
/// </summary>
public interface IPermissionRepository
{
    // 暂空，无接口方法
    // 后续扩展时可添加：Task<Permission> GetByCodeAsync(string permCode)、Task AddAsync(Permission perm)等方法
}