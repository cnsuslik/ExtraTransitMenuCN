namespace ExtraTransitMenu;

public sealed record CnRegion(string Key, string DisplayName, IReadOnlyList<string> Servers);

/// <summary>
/// The four original Chinese data centers. The game list after the merge is a
/// flat 28-server list, so this mapping is only used for the filter experiment.
/// </summary>
public static class CnServerCatalog
{
    /// <summary>
    /// The order shown by WorldTravelSelect after the 2026 CN data-center
    /// merge. Item 0 is the "其他服务器" header; items 1..28 are these worlds.
    /// </summary>
    public static IReadOnlyList<string> GameWorldOrder { get; } =
    [
        "伊修加德",
        "太阳海岸",
        "宇宙和音",
        "幻影群岛",
        "延夏",
        "拂晓之间",
        "拉诺西亚",
        "摩杜纳",
        "旅人栈桥",
        "晨曦王座",
        "柔风海湾",
        "梦羽宝境",
        "水晶塔",
        "沃仙曦染",
        "海猫茶屋",
        "潮风亭",
        "琥珀原",
        "白金幻象",
        "白银乡",
        "神意之地",
        "神拳痕",
        "紫水栈桥",
        "红玉海",
        "红茶川",
        "萌芽池",
        "银泪湖",
        "静语庄园",
        "龙巢神殿",
    ];

    public static IReadOnlyList<CnRegion> Regions { get; } =
    [
        new("niaoye", "陆行鸟",
        [
            "宇宙和音",
            "幻影群岛",
            "拉诺西亚",
            "晨曦王座",
            "沃仙曦染",
            "神意之地",
            "红玉海",
            "萌芽池",
        ]),
        new("maoye", "猫小胖",
        [
            "紫水栈桥",
            "静语庄园",
            "海猫茶屋",
            "柔风海湾",
            "琥珀原",
            "摩杜纳",
            "延夏",
        ]),
        new("zhuye", "莫古力",
        [
            "白金幻象",
            "旅人栈桥",
            "拂晓之间",
            "龙巢神殿",
            "梦羽宝境",
            "潮风亭",
            "神拳痕",
            "白银乡",
        ]),
        new("gouye", "豆豆柴",
        [
            "水晶塔",
            "银泪湖",
            "太阳海岸",
            "伊修加德",
            "红茶川",
        ]),
    ];

    public static CnRegion? FindRegion(string? regionKeyOrName)
    {
        if (string.IsNullOrWhiteSpace(regionKeyOrName))
        {
            return null;
        }

        var value = regionKeyOrName.Trim();
        return Regions.FirstOrDefault(region =>
            string.Equals(region.Key, value, StringComparison.OrdinalIgnoreCase)
            || string.Equals(region.DisplayName, value, StringComparison.Ordinal));
    }

    public static CnRegion? FindRegionByWorld(string? world)
    {
        if (string.IsNullOrWhiteSpace(world))
        {
            return null;
        }

        var value = world.Trim();
        return Regions.FirstOrDefault(region =>
            region.Servers.Any(server => string.Equals(server, value, StringComparison.OrdinalIgnoreCase)));
    }
}
