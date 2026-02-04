using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using TrackPlatformBackend.Models.Entities;
using TrackPlatformBackend.Models.Dtos;

namespace TrackPlatformBackend.Controllers.System;

[ApiController]
[Route("api/[controller]/[action]")]
[AllowAnonymous] // 登录接口无需认证，所有人可访问
public class LoginController : ControllerBase
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IConfiguration _configuration;

    public LoginController(UserManager<ApplicationUser> userManager, IConfiguration configuration)
    {
        _userManager = userManager;
        _configuration = configuration;
    }

    /// <summary>
    /// 用户登录接口：验证账号密码，返回JWT Token
    /// </summary>
    [HttpPost]
    public async Task<TrackPlatformBackend.Common.ApiResult<object>> Login([FromBody] LoginDto dto)
    {
        // 1. 基础入参校验
        if (string.IsNullOrWhiteSpace(dto.UserName) || string.IsNullOrWhiteSpace(dto.Password))
        {
            return TrackPlatformBackend.Common.ApiResult<object>.Fail(400, "用户名和密码不能为空");
        }

        // 2. 根据用户名查找用户
        var user = await _userManager.FindByNameAsync(dto.UserName);
        if (user == null || user.IsDisabled)
        {
            return TrackPlatformBackend.Common.ApiResult<object>.Fail(401, "用户名不存在或账号已禁用");
        }

        // 3. 验证密码正确性
        var isPwdValid = await _userManager.CheckPasswordAsync(user, dto.Password);
        if (!isPwdValid)
        {
            return TrackPlatformBackend.Common.ApiResult<object>.Fail(401, "密码错误");
        }

        // 4. 获取用户所属角色
        var userRoles = await _userManager.GetRolesAsync(user);

        // 5. 构建JWT Claim（身份信息）
        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id),
            new Claim(ClaimTypes.Name, user.UserName ?? string.Empty),
            new Claim("NickName", user.NickName ?? string.Empty)
        };
        // 角色信息加入Claim
        if (userRoles.Any())
        {
            claims.AddRange(userRoles.Select(role => new Claim(ClaimTypes.Role, role)));
        }

        // 6. 生成JWT Token
        var jwtKey = _configuration.GetValue<string>("Jwt:Key") ?? "MyJwtSecretKey_20260203!@#$%^&*()";
        // 修复??运算符错误：用GetValue默认值参数替代
        var expiresHours = _configuration.GetValue<double>("Jwt:ExpiresHours", 2.0);
        var key = Encoding.UTF8.GetBytes(jwtKey);
        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(claims),
            Expires = DateTime.UtcNow.AddHours(expiresHours),
            SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
        };
        var tokenHandler = new JwtSecurityTokenHandler();
        var securityToken = tokenHandler.CreateToken(tokenDescriptor);
        var token = tokenHandler.WriteToken(securityToken);

        // 7. 构造返回结果
        var resultData = new
        {
            Token = token,
            UserId = user.Id,
            UserName = user.UserName,
            NickName = user.NickName,
            Roles = userRoles
        };
        return TrackPlatformBackend.Common.ApiResult<object>.Success(resultData, "登录成功");
    }
}

// 登录请求DTO：接收前端传入的账号密码
public class LoginDto
{
    public string UserName { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}