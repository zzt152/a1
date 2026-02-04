// 角色管理控制器（暂空，仅保证编译通过，后续扩展角色相关接口时再补充逻辑）
namespace TrackPlatformBackend.Controllers.System;

using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

/// <summary>
/// 角色管理核心控制器
/// 后续可扩展：创建角色、分配权限、获取角色列表等接口
/// </summary>
[ApiController]
[Route("api/[controller]/[action]")]
[Authorize] // 角色管理接口需登录后访问
public class RoleController : ControllerBase
{
    // 暂空，无业务逻辑和依赖注入
    // 后续扩展时可注入IRoleService，添加对应接口方法
}