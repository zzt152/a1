// 权限仓储实现类（暂空，仅保证编译通过，后续扩展时实现IPermissionRepository接口）
// 仓储层：处理权限表的基础数据库操作，对接ApplicationDbContext
namespace TrackPlatformBackend.Data.Repositories;

using TrackPlatformBackend.Data;
using Microsoft.EntityFrameworkCore;

/// <summary>
/// 权限数据访问实现类
/// 实现IPermissionRepository接口，后续补充权限增删改查等数据库操作逻辑
/// </summary>
public class PermissionRepository : IPermissionRepository
{
    // 预留数据库上下文注入（后续扩展时使用）
    private readonly ApplicationDbContext _dbContext;

    /// <summary>
    /// 构造函数注入数据库上下文
    /// </summary>
    public PermissionRepository(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    // 暂空，后续实现IPermissionRepository中定义的接口方法
}