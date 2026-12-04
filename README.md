# Extra Transit Menu

在跨界传送窗口左侧挂载带过滤的可交互服务器列表。

## 功能

- 在原生跨界传送窗口左侧显示额外服务器列表
- 默认包含四个原大区预设：原陆行鸟、原猫小胖、原莫古力、原豆豆柴
- 默认预设可以隐藏
- 支持自定义预设；每个预设可单独勾选服务器
- 服务器勾选表按 4 列 × 7 行排布
- 自定义预设支持展开、上移、下移和删除
- 额外窗口支持 X/Y 位置补正，适配不同分辨率
- 服务器较多时，额外窗口内部可以滚动
- 点击服务器会转交原生列表处理，不会修改游戏服务器数据

## 安装

在 Dalamud 的自定义插件仓库设置中填入：

```text
https://raw.githubusercontent.com/cnsuslik/DalamudPlugins/main/pluginmaster.json
```

保存后打开插件安装器，搜索 `Extra Transit Menu` 并安装。

如果之前安装过 `BetterTransitMenu`，请先卸载旧插件，避免两个额外窗口同时显示。

## 使用

```text
/etm                  打开/关闭设置
/etm overlay          开关额外窗口
/etm overlay on
/etm overlay off
/etm save
```

打开跨界传送窗口后，左侧会显示当前预设的服务器列表。顶部下拉可以切换预设。

在设置里可以：

- 开关额外窗口；
- 调整 X/Y 偏移；
- 选择是否显示四个默认大区预设；
- 添加、编辑、排序和删除自定义预设。

## 源码说明

本插件源码完全由 Agent 编写。
