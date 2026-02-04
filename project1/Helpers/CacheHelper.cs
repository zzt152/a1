// 缓存工具类（暂空，仅保证编译通过，后续扩展Redis/内存缓存逻辑时补充）
// 工具类：提供通用的缓存增删改查方法，对接appsettings.json中的Redis配置
namespace TrackPlatformBackend.Helpers;

/// <summary>
/// 全局缓存操作工具类
/// 后续可扩展：Redis缓存、内存缓存的Set/Get/Remove等通用方法
/// </summary>
public static class CacheHelper
{
    // 暂空，无缓存操作方法
    // 后续扩展时可添加：public static void Set(string key, object value, int expireSeconds) {} 等方法
}