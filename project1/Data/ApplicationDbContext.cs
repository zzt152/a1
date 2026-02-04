using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using TrackPlatformBackend.Models.Entities;

namespace TrackPlatformBackend.Data;

/// <summary>
/// 项目数据库上下文核心类
/// 整合ASP.NET Core Identity + 自定义权限实体，适配MySQL数据库
/// </summary>
public class ApplicationDbContext : IdentityDbContext<ApplicationUser, ApplicationRole, string>
{
    /// <summary>
    /// 构造函数注入EF Core配置
    /// </summary>
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

    // 注册自定义权限实体
    public DbSet<Permission> Permissions { get; set; } = null!;
    public DbSet<RolePermission> RolePermissions { get; set; } = null!;

    // 显式注册Identity泛型实体，解决引用错误
    public DbSet<IdentityUserClaim<string>> IdentityUserClaims { get; set; } = null!;
    public DbSet<IdentityUserRole<string>> IdentityUserRoles { get; set; } = null!;
    public DbSet<IdentityRoleClaim<string>> IdentityRoleClaims { get; set; } = null!;
    public DbSet<IdentityUserLogin<string>> IdentityUserLogins { get; set; } = null!;
    public DbSet<IdentityUserToken<string>> IdentityUserTokens { get; set; } = null!;

    /// <summary>
    /// 配置表结构/主键/外键/表名/默认值
    /// </summary>
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder); // 初始化Identity基础表，核心步骤

        // 1. 配置角色-权限关联表的复合主键
        modelBuilder.Entity<RolePermission>()
            .HasKey(rp => new { rp.RoleId, rp.PermissionId });

        // 2. 配置外键关联 + 级联删除
        modelBuilder.Entity<RolePermission>()
            .HasOne(rp => rp.Role)
            .WithMany()
            .HasForeignKey(rp => rp.RoleId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<RolePermission>()
            .HasOne(rp => rp.Permission)
            .WithMany(p => p.RolePermissions)
            .HasForeignKey(rp => rp.PermissionId)
            .OnDelete(DeleteBehavior.Cascade);

        // 3. 重命名Identity默认表为sys_前缀（适配MySQL命名规范）
        modelBuilder.Entity<ApplicationUser>().ToTable("sys_user");
        modelBuilder.Entity<ApplicationRole>().ToTable("sys_role");
        modelBuilder.Entity<IdentityUserClaim<string>>().ToTable("sys_user_claim");
        modelBuilder.Entity<IdentityUserRole<string>>().ToTable("sys_user_role");
        modelBuilder.Entity<IdentityRoleClaim<string>>().ToTable("sys_role_claim");
        modelBuilder.Entity<IdentityUserLogin<string>>().ToTable("sys_user_login");
        modelBuilder.Entity<IdentityUserToken<string>>().ToTable("sys_user_token");

        // 4. 自定义权限表名
        modelBuilder.Entity<Permission>().ToTable("sys_permission");
        modelBuilder.Entity<RolePermission>().ToTable("sys_role_permission");

        // 5. 配置创建时间默认值（MySQL NOW()）
        modelBuilder.Entity<ApplicationUser>()
            .Property(u => u.CreateTime)
            .HasColumnType("datetime")
            .HasDefaultValueSql("NOW()");
        modelBuilder.Entity<ApplicationRole>()
            .Property(r => r.CreateTime)
            .HasColumnType("datetime")
            .HasDefaultValueSql("NOW()");
    }
}