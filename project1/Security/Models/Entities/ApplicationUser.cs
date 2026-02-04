using Microsoft.AspNetCore.Identity;
using System;

namespace TrackPlatformBackend.Models.Entities;

/// <summary>
/// 自定义用户实体：继承IdentityUser
/// </summary>
public class ApplicationUser : IdentityUser
{
    /// <summary>
    /// 昵称
    /// </summary>
    public string? NickName { get; set; }

    /// <summary>
    /// 是否禁用
    /// </summary>
    public bool IsDisabled { get; set; } = false;

    /// <summary>
    /// 创建时间
    /// </summary>
    public DateTime CreateTime { get; set; } = DateTime.Now;
}