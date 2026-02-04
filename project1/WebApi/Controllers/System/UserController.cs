// Controllers/System/UserController.cs ：用户管理控制器
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization; // 补充Authorize特性的核心using
using TrackPlatformBackend.Extensions; // 替换占位符为实际项目名
using TrackPlatformBackend.Models.Dtos; // 修正DTO命名空间（极简版无需多层子文件夹）
using TrackPlatformBackend.Services.Interfaces; // 替换占位符为实际项目名

// 命名空间替换为项目实际名称，与文件夹结构一致
namespace TrackPlatformBackend.Controllers.System;

[ApiController]
[Route("api/[controller]/[action]")]
[Authorize] // 所有接口必须登录，需Microsoft.AspNetCore.Authorization
public class UserController : ControllerBase
{
    private readonly IUserService _userService;

    // 构造函数注入服务，无语法错误
    public UserController(IUserService userService)
    {
        _userService = userService;
    }

    /// <summary>
    /// 创建用户（需要sys:user:add权限）
    /// </summary>
    [HttpPost]
    [RequirePermission("sys:user:add")] // 自定义权限特性，由Extensions中PermissionExtensions提供
    public async Task<IActionResult> Create([FromBody] CreateUserDto dto)
    {
        var result = await _userService.CreateUserAsync(dto);
        return Ok(result);
    }

    /// <summary>
    /// 给用户分配角色（需要sys:user:assignRole权限）
    /// </summary>
    [HttpPost]
    [RequirePermission("sys:user:assignRole")]
    public async Task<IActionResult> AssignRole([FromQuery] string userId, [FromQuery] string roleId)
    {
        var result = await _userService.AssignRoleToUserAsync(userId, roleId);
        return Ok(result);
    }

    /// <summary>
    /// 获取用户列表（需要sys:user:list权限）
    /// </summary>
    [HttpGet]
    [RequirePermission("sys:user:list")]
    public async Task<IActionResult> GetList()
    {
        var result = await _userService.GetUserListAsync();
        return Ok(result);
    }
}