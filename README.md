# MechJebAscentPresets

KSP 1.12.5 中文轻量插件：**MechJeb2 上升引导预设管理器**。一键切换「不滚转火箭 / 90° 滚转航天飞机 / Classic / PVG / 轨道倾角」，支持从当前飞船随时保存自定义预设。

## 功能特点
- **一键套用预设**（在 VAB、SPH 和飞行场景均可使用）：点击右侧工具栏 `MJP` 图标打开。
- **顶部实时快捷条**：
  - `滚转: 开 / 关`（一键切换 `ForceRoll`）
  - `倾角 0°` / `倾角 50°`
  - `Classic` / `PVG`
- **内置 5 套 JNSQ 2.7× 预设**：
  1. `常规火箭 (不滚转 / Classic)` — 150 km 圆轨，自动圆轨
  2. `常规火箭 (不滚转 / PVG)` — 150 km PVG 闭环入轨
  3. `OV-100 航天飞机 (PVG / 90°滚转)` — `270°→180°@200m`，固推后切 PVG，`50×150 km` MECO，自动分级停在 `#3`
  4. `OV-100 空间站任务 (50°倾角 / PVG)` — `50×300 km`，倾角 `50°`
  5. `重型载人火箭 (低动压 / 不滚转)` — 更晚重力转弯降低 Max-Q
- **自定义预设管理**：输入名称点 `保存当前MJ设置` 即可抓取当前飞船完整 MJ 上升参数写入 `GameData/MechJebAscentPresets/Presets.cfg`，随时删除或重置默认。
- **高分屏缩放**：顶部自带 `[-] 1.35x [+]` 实时界面缩放按钮（记忆上次缩放和窗口位置）。

## 依赖
- MechJeb2（2.15+）

## 安装
将 `GameData/MechJebAscentPresets` 复制到 KSP 安装目录的 `GameData/` 下即可。

## 许可证
[STARM Noncommercial License 1.0](LICENSE)（仅覆盖本仓库原创代码与配置；MechJeb2 保留其原有许可证）。
