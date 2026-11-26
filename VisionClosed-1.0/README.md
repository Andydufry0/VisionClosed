# VisionClosed-1.0

工业机器视觉偏移检测 / SPC 上位机。C# WinForms，.NET 8.0-windows (x64)。

## 当前状态（2026-11-11）

`docs/` 下文档写于不同时间，以下为本次会话后的实际状态。冲突明细见 `docs/00-项目总档.md` §0。

| 主题 | 当前实际 |
|---|---|
| CommTool 引用 | 删除 `ProjectReference`，改用 `libs/` 下 8 个 DLL 的 `HintPath` 引用，Debug/Release 同一份 |
| 解析格式 UI | 三个框：X前缀 / 分隔符 / 后缀（不再有 Y 前缀） |
| 数据解析 | 三层兜底：`Tokens` → `AutoTokens` → 正则提取数字；后缀只从尾部剥离 |
| 补偿方法 | 4 种：一阶滞后 / 限幅平均 / 中位值平均 / 递推平均 |
| 限幅半径 | 仅限幅平均使用 |
| 编译 | Debug 0 警告 0 错误；Release x64 需先关闭运行中的程序，否则 MSB3021 |

## 功能

- TCP / Modbus / 串口 / UDP 收数，解析为 X/Y 偏移坐标
- 6 种图表：散点图、CPK 直方图、距离趋势、分量柱状、I-MR 控制图、产品 CPK 统计表
- 4 种补偿滤波，OK/NG 判定与统计持久化
- CSV 日志 `Data\log\`，参数 `Data\config.ini`，通讯状态灯同步

## 构建

```
dotnet build VisionClosed-1.0.csproj -c Release -p:Platform=x64 --nologo
```

唯一产物路径：`bin\x64\Release\net8.0-windows`

`libs/` 内 DLL 是编译依赖，不属于构建产物，随源码入库。CommTool 升级需手动替换。

## 目录

| 路径 | 内容 |
|---|---|
| 根目录 `*.cs` / `*.resx` / `*.csproj` | 项目源码 |
| `libs/` | 8 个本地引用 DLL |
| `docs/` | 整理后的全部技术文档 |

## 文档索引

| 文件 | 内容 |
|---|---|
| `docs/00-项目总档.md` | 时效性与冲突说明、本次改动汇总、收录清单（已去除重复原文） |
| `docs/项目说明.md` | 项目总说明：六种图表、常量、性能、CPK / I-MR 算法（部分内容已过时，见 00） |
| `docs/交接文档.md` | 交接索引、快速入门、核心功能、重要约定 |
| `docs/01-状态灯同步修复.md` | 通讯灯四态统一、状态聚合规则 |
| `docs/02-帧尾句点解析修复.md` | 帧尾句点导致整帧丢弃的解析修复 |
| `docs/03-VS编译报错修复.md` | VS 解析到旧 DLL、唯一路径约束 |
| `docs/04-通讯类库解耦.md` | CommTool 与 UI 解耦 |
| `docs/05-解析格式参数化.md` | ParseFormat 模型、预设、UI、持久化 |
| `docs/06-全角标点归一化.md` | 全角转半角 |
| `docs/07-构建配置与路径.md` | 唯一产物路径、禁止操作 |
| `docs/08-代码风格约定.md` | GDI+ 释放、跨线程、事件具名订阅 |
| `docs/09-关键文件清单.md` | 两个项目的核心文件与产物 |
| `docs/10-功能定义与数据流.md` | 功能口径、7 段数据流、关键参数/事件/线程 |

## 约束

- **通讯链路冻结（用户明确要求）**：接收数据的解析方式、发送数据的报文方式一律不改，只允许在其外围做清理。具体包括：
  - 收包/切帧：`MainForm` 的接收回调、`Normalize` / `ParseFormat.SplitFrames`（帧尾只从尾部剥离）
  - 数字提取：`ParseFormat.Tokens` / `AutoTokens` 与 `MainForm.Numbers` 正则兜底，三层顺序不变
  - 段数降级：7 段（X1,Y1,A1,X2,Y2,A2,标志）→ 6 → 5 → 4 → 2~3，优先级与判据不变
  - 发送：报文 `X1,Y1,0,X2,Y2,0;`、`_sendDecimals` 小数位、`_sendEnderText` 结束符、发送限速与失败日志口径
  - 数值解析统一入口 `NumParse.Try`（`InvariantCulture`，拒 NaN/Infinity），不得改成其它 culture 或改成 `TryParse` 另一种重载
  - 通讯状态灯聚合 `MergeStatus` 的判定来源
- 不改用户手拖的 VS Designer 布局；改 `MainForm.Designer.cs` 前先重读最新内容
- 代码简洁高效，及时释放 GDI+ 资源，跨线程用 `BeginInvoke` + 缓存委托，事件具名订阅
