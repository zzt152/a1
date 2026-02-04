using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using TrackPlatformBackend.Data;
using TrackPlatformBackend.Models.Entities;
using TrackPlatformBackend.Models.Dtos;
using TrackPlatformBackend.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TrackPlatformBackend.Services.Implementations;

/// <summary>
/// 用户服务实现类
/// 实现IUserService接口，修复所有语法错误，与接口类型完全匹配
/// </summary>
public class UserService : IUserService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly RoleManager<ApplicationRole> _roleManager;
    private readonly ApplicationDbContext _dbContext;

    public UserService(UserManager<ApplicationUser> userManager,
                       RoleManager<ApplicationRole> roleManager,
                       ApplicationDbContext dbContext)
    {
        _userManager = userManager;
        _roleManager = roleManager;
        _dbContext = dbContext;
    }

    public async Task<TrackPlatformBackend.Common.ApiResult<ApplicationUser>> CreateUserAsync(CreateUserDto dto)
    {
        var user = new ApplicationUser
        {
            UserName = dto.UserName,
            Email = dto.Email,
            NickName = dto.NickName,
            EmailConfirmed = true,
            IsDisabled = false,
            CreateTime = DateTime.Now
        };

        var result = await _userManager.CreateAsync(user, dto.Password);
        if (result.Succeeded)
        {
            return TrackPlatformBackend.Common.ApiResult<ApplicationUser>.Success(user, "创建用户成功");
        }

        var error = string.Join("；", result.Errors.Select(e => e.Description));
        return TrackPlatformBackend.Common.ApiResult<ApplicationUser>.Fail(error);
    }

    public async Task<TrackPlatformBackend.Common.ApiResult<bool>> AssignRoleToUserAsync(string userId, string roleId)
    {
        if (string.IsNullOrWhiteSpace(userId) || string.IsNullOrWhiteSpace(roleId))
        {
            return TrackPlatformBackend.Common.ApiResult<bool>.Fail(400, "用户ID和角色ID不能为空");
        }

        var user = await _userManager.FindByIdAsync(userId);
        var role = await _roleManager.FindByIdAsync(roleId);
        if (user == null || role == null || string.IsNullOrEmpty(role.Name))
        {
            return TrackPlatformBackend.Common.ApiResult<bool>.Fail(404, "用户或角色不存在");
        }

        var oldRoles = await _userManager.GetRolesAsync(user);
        if (oldRoles.Any())
        {
            await _userManager.RemoveFromRolesAsync(user, oldRoles);
        }

        var assignResult = await _userManager.AddToRoleAsync(user, role.Name);
        return assignResult.Succeeded
            ? TrackPlatformBackend.Common.ApiResult<bool>.Success(true, "角色分配成功")
            : TrackPlatformBackend.Common.ApiResult<bool>.Fail("分配失败：" + string.Join("；", assignResult.Errors.Select(e => e.Description)));
    }

    public async Task<TrackPlatformBackend.Common.ApiResult<List<ApplicationUser>>> GetUserListAsync()
    {
        var list = await _userManager.Users
            .Where(u => !u.IsDisabled)
            .ToListAsync();
        return TrackPlatformBackend.Common.ApiResult<List<ApplicationUser>>.Success(list);
    }

    public async Task<bool> CheckUserHasPermissionAsync(string userId, string permCode)
    {
        if (string.IsNullOrWhiteSpace(userId) || string.IsNullOrWhiteSpace(permCode))
            return false;

        var user = await _userManager.FindByIdAsync(userId);
        if (user == null || user.IsDisabled)
            return false;

        var roles = await _userManager.GetRolesAsync(user);
        if (!roles.Any())
            return false;

        // 修复Contains重载：用Any替代实现忽略大小写判断
        if (roles.Any(r => r.Equals("Admin", StringComparison.OrdinalIgnoreCase)))
            return true;

        var roleNames = roles.Select(r => r).ToList();
        var hasPerm = await _dbContext.Roles
            // 修复Contains重载：用Any替代实现忽略大小写匹配
            .Where(r => roleNames.Any(rn => rn.Equals(r.Name ?? string.Empty, StringComparison.OrdinalIgnoreCase)))
            // 显式指定泛型参数：修复CS0411泛型推断错误
            .Join<ApplicationRole, RolePermission, string, string>(
                _dbContext.RolePermissions,
                role => role.Id,
                rp => rp.RoleId,
                (role, rp) => rp.PermissionId
            )
            // 显式指定泛型参数：修复CS0411泛型推断错误
            .Join<string, Permission, string, string>(
                _dbContext.Permissions,
                pid => pid,
                perm => perm.Id,
                (pid, perm) => perm.Code
            )
            .AnyAsync(c => c.Equals(permCode, StringComparison.OrdinalIgnoreCase));

        return hasPerm;
    }
}