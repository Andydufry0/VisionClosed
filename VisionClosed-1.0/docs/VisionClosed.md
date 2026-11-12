# VisionClosed-1.0 项目总档

> 生成：2026-11-11 17:11
> 内容：① 本次对话主要信息总结 → ② 旧文档与当前状态的冲突说明 → ③ 已读取的全部项目 md 原文
> 收录范围：`F:\program\VisionClosed-1.0\` 下 12 份 md + 工作区日志 `2026-11-11.md`，共 13 份，原文全文附于第 3 节。
> 身份类模板文件（SOUL / IDENTITY / USER / BOOTSTRAP）与本项目无关，未收录。

---

## 0. 时效性与冲突说明（先读这个）

旧文档写于不同时间，下面几条**已被本次会话的改动覆盖**，别照旧文档改代码。

| 旧文档 | 旧说法 | 当前实际 |
|---|---|---|
| `07-构建配置与路径.md`、`09-关键文件清单.md`、`caveman`、`README` | CommTool 通过 `<ProjectReference Include="..\CommTool\CommTool.csproj" />` 引用 | **已删除 ProjectReference**，改为项目内 `libs\` 下 8 个 DLL 的 `<Reference HintPath>` 文件引用；Debug/Release 走同一份，运行时不再依赖 `F:\program\CommTool` |
| `05-解析格式参数化.md` | UI 四个框：X前缀 / 分隔符 / Y前缀 / 后缀 | 当前 UI 只有**三个框**：X前缀(`textBox1`)、分隔符(`textBox2` ComboBox)、后缀(`textBox3` ComboBox)；`_parse.YPrefix` 恒为空 |
| `05`、`02`、`10` | `ParseLine` 只做按格式切分 + 帧尾 Trim | 现为**三层兜底**：`_parse.Tokens` → `AutoTokens` → 正则 `[-+]?\d*\.?\d+` 直接提数字；`Suffix` 只从**尾部剥离**，不再全文 Replace |
| `05` | ini 键 `解析Y前缀` | 统一为 `解析X前缀` / `解析分隔符` / `解析后缀`；旧值 `（无）` 或空则回落逗号 |
| `caveman` | 补偿算法 2 种（指数平滑 / 限幅平均） | **4 种**：一阶滞后滤波、限幅平均滤波、中位值平均滤波、递推平均滤波 |
| `10-功能定义与数据流.md` | `LimitRadius` 所有方法共用 | 只有**限幅平均**用限幅半径；一阶滞后用平滑系数；其余两种无参数 |
| `09` | 关键文件清单 | 新增 `UserControl_Log.cs/.Designer.cs`、`OffsetChart.Modes.cs`、`CompMethod.cs`、`libs\` 目录 |
| 工作日志中段 | 切换图表时 log 输出 4 行 XY 说明 | **已删除**（见 §1.7），log 现在只出通讯数据 |
| 工作日志前段 | CPK 左上角有「频数」轴名、Y 轴标 0 | **两者都已移除**：前者让位给大图顶部简介，后者避免左下角「00」 |

**仍然生效的约束**：
- 唯一交付路径 `F:\program\VisionClosed-1.0\bin\x64\Release\net8.0-windows`
- 编译 `dotnet build VisionClosed-1.0.csproj -c Release -p:Platform=x64 --nologo`
- 不改用户手拖的 UI 结构；改 `MainForm.Designer.cs` 前必须重读最新内容
- 程序运行时编译会报文件占用（apphost.exe 被锁），先关程序

---

## 1. 本次对话主要信息

### 1.1 项目基线（对话开始时已具备）

C# / WinForms / .NET 8.0-windows (x64)，工业机器视觉偏移补偿工具。左侧大图 + 右侧 6 个小预览图 + 参数区，六种图表、四种补偿方法、TCP/Modbus 收数、CSV 日志、`Data\config.ini` 参数持久化。

此前已完成：补偿方法参数联动与方法说明、`UserControl_Log` 通讯日志控件集成（右下参数区）、分隔符/后缀改为可编辑 ComboBox、TCP 收到但图表空白的修复（帧尾控制字符 `0x04` 粘在 Y 值尾部 → 正则兜底）、补偿方法下拉框被布局压成 1px 的修复。用户多次强调 VS Designer 布局是手拖的，不要删改。

### 1.2 CPK 图表 XY 轴修正

**结论**：不是"要不要加刻度"，而是原 Y 轴语义错了。CPK 的 X 是偏移距离 `d=√(dx²+dy²)`，Y 是**样本频数**，原来画的是偏移距离刻度（0、27）。

改动 `OffsetChart.Modes.cs`：
- `DrawCartBg(..., bool showYLabels = true)`，false 时同时关掉按距离算的横向网格和刻度
- `DrawCpkMode` 传 false；`maxCnt` / `hScale` 提到绘制前，网格/柱子/正态曲线/Y 刻度共用同一比例
- 新增 `DrawCpkYTicks()`（频数刻度，绘图区外侧）、`DrawCpkGrid()`（竖线对齐 X 刻度、横线对齐频数刻度，画在柱子底下）、`PickCpkStep()`（1/2/5×10ⁿ，约 60px 一档，解决 `hi` 非整数导致 `PickNiceStep` 退化成只剩 0 和 hi 两个标签）
- Y 轴不画 0（原点已有 X 轴 0，两个 0 挤成「00」）

**像素级核对**（用户截图 912×1033）：X 标签中心 33.5/95.5/…/839.5 → 31px 每单位；红色 USL 虚线 x=809 → (809−33.5)/31 = 25.0，与 USL 25 精确吻合。Y 标签行 227/423/619/813 对应频数 4/3/2/1；柱顶 228(4)/619(2)/815(1) → hScale=196、基线 1011；柱高求和 = 21 = n=21。数字本身全对，错的是网格线落在 4.5/9/13.5/18/22.5 与刻度错位，已修。

### 1.3 工业惯例问答（结论）

- **画法**：直方图 + 正态拟合 + 规格线 + Cpk，是 Minitab / Q-DAS 能力分析的标准骨架；单边规格 `Cpk=(USL−μ)/3σ`、门槛 1.33 通行。
- **算法前提**：`d=√(dx²+dy²)` 不是正态量（dx/dy 独立零均值 → Rayleigh，有偏置 → Rice），右偏且下界 0 截断，直接套 3σ 会算错尾部 PPM。更规范：X/Y 分量各自做双边 Cpk，或圆公差带直接报合格率/PPM，非正态走 Box-Cox/Johnson 变换。`n≥21` 这类小样本 Cpk 置信区间过宽，不能签判定。
- **刻度标注**：X 等距原值、Y 频数整数、规格线标数值，是标准；差在缺轴标题与单位、Y 轴应标 0、频数轴要注明是 Frequency 还是 Percent。

### 1.4 切换图表的介绍（加 → 撤）

先按需求在 log 里输出 4 行（标题 / X 轴 / Y 轴 / 显示逻辑），新增 `ModeAxisX[]` / `ModeAxisY[]` / `ModeLogic[]` + `LogChartInfo()`。后来用户改要求在大图上方放一行简介，随即**把 log 输出整套删掉**：删方法、`OnShown` 与 `SetChartMode` 两处调用、三个数组、`changed` 变量。

最终保留：
- `OffsetChart.HintText` 属性 + `DrawHintTop()`，在绘图区上方 30px 空白带画一行（`!_compact`，NoWrap 单行），不动 Form 布局
- `MainForm.ModeBrief[6]`（图表名 + XY 含义 + 怎么看），`SetChartMode()` 里赋值
- 顶部避让：删 CPK 左上角「频数」小字；`DrawLegendXy()` 的 X/Y 图例从 `r.Left+10` 移到 `r.Right-100`
- `txtLog` 只保留通讯日志（收到字节 / 解析失败）

### 1.5 CommTool 引用链：从源码联动改为本地 DLL

一天内 CommTool 的公共 API 反复变动，导致 VisionClosed 反复编译失败：

1. **15:55~16:05** CommTool 把 `MainForm` 从静态单例 `Form` 改成可嵌入 `UserControl`（新增 `AppForm` 壳，删除 `GetShared` / `ShutdownShared` / 静态 `EnsureAutoStarted`）→ VisionClosed 7 处调用全断。曾适配成 `new CommTool.MainForm()` + 宿主 Form + `StartRuntime()`。
2. **16:17** CommTool 改回旧的静态单例 Form API → VisionClosed 通讯宿主调用全部回退。
3. 同时修了 `F:\program\CommTool\CommTool.csproj` 两处（保留）：`<Compile Remove="app-shell/**/*.cs" />` 避免备用壳文件被 SDK 递归编进库；`ApplicationHighDpiMode` 加 `Condition="'$(OutputType)' == 'WinExe'"` 规避 WFAC001。
4. **16:19 用户报** `CommTool\bin\Debug\net8.0-windows\CommTool.dll` 找不到：ProjectReference 会按当前配置解析被引用项目输出，VS 用 Debug → 找 Debug 目录，而那边只编过 Release x64。
5. **16:24 最终方案**：`F:\program\VisionClosed-1.0\libs\` 放 8 个 DLL（CommTool + FluentModbus / HslCommunication / Microsoft.Extensions.Logging.Abstractions / MQTTnet / Newtonsoft.Json / Sharp7 / System.IO.Ports），csproj 删除 ProjectReference，改 8 条 `<Reference><HintPath>libs\...dll</HintPath><Private>true</Private></Reference>`。HintPath 与配置/平台无关，Debug/Release 都走同一份；`Private=true` 拷进自己 bin，运行时不碰 `F:\program\CommTool`。
   - 验证：`dotnet list reference` 无项目引用；Release x64 与 Debug(AnyCPU) 均 0 警告 0 错误；Debug 输出 9 个 DLL 齐全；deps.json 含全部 8 个本地库条目。
   - 代价：CommTool 升级后需手动替换 `libs\` 里的 DLL。

### 1.6 补偿方法 / 参数设置区布局

- **压缩**：两组参数互斥显示（idx0 平滑系数 / idx1 限幅半径 / idx2,3 无），原来各占一行永远空一行；`tableLayoutPanel1` 第 3 行 `Percent 100F` 又吃满 240px。改为两组参数共用同一 cell、`RowCount 3→2`、省下的空间给右下角日志。
- `UpdateParamVisibility()`：idx2/3 复用 `lblSmoothAlpha` 显示「该方法无需额外参数」并 `SetColumnSpan(2)`，四种方法都有内容、行高稳定。
- **显示不全修复**（用户截图反馈）：`tlpFilterParams` `RowCount=2` 却被 VS Designer 写出 **3 个 RowStyle**（48F / Percent100 / Absolute20F），容器 65px，参数行被挤成 1px → 两个 Label 的 Size 变成 `157×1`、TextBox 下半被 GroupBox 裁掉。修正为只留 `52F` + `Percent 100F`，`tlpFilterParams.Size=326×104`、`groupBox2.Size=332×130`、`tableLayoutPanel6.Size=340×176`、`tlpBottom` 日志行 `244F`，Label `157×52`、TextBox `y=64, h=27`。
- **注意**：别再在 VS Designer 里拖这个 TableLayoutPanel，VS 会重新写出多余 RowStyle。

### 1.7 编译与验证

- Debug：`0 警告 0 错误`（最后一次验证 17:09）。
- Release x64 的 C# 编译通过，但 `VisionClosed.exe` 被运行中的进程占用，apphost 复制报 MSB3021/3027；关掉程序重新生成即可。
- `dotnet list reference` 无项目引用。

### 1.8 未决 / 注意事项

- 用户尚未确认最后一次全链路修复后，TCP 坐标是否在所有图表中显示、日志位置、补偿方法下拉框与四种算法联动。
- `config.ini` 里仍可能残留旧键 `解析Y前缀`，代码已不依赖它。
- 小预览图 Compact 模式按设计不画任何文字。
- 右侧参数区高度依赖 `tlpBottom` 日志行 `244F` 与 `tableLayoutPanel1` 第 3 行 `Percent 100F` 的配合，改窗口尺寸/行高时要重新核对。

---

## 2. 收录文件清单

| # | 文件 | 说明 |
|---|---|---|
| 1 | `caveman -VisionClosed-1.0.md` | 项目总说明、六种图表、四种补偿（旧版只有 2 种）、常量、性能、CPK/I-MR 算法、注意事项 |
| 2 | `VisionClosed-md\README.md` | 交接文档索引、快速入门、核心功能、重要约定 |
| 3 | `01-状态灯同步修复.md` | 通讯灯四态统一、StatusColor、CommState、聚合规则 |
| 4 | `02-帧尾句点解析修复.md` | 帧尾句点导致整帧丢弃、TrimEnd 修复、收包诊断 |
| 5 | `03-VS编译报错修复.md` | VS 解析到旧 DLL、唯一路径约束 |
| 6 | `04-通讯类库解耦.md` | CommTool 不认识 UI 控件、转换放 UI 层 |
| 7 | `05-解析格式参数化.md` | ParseFormat 模型、预设、UI、持久化 |
| 8 | `06-全角标点归一化.md` | Normalize 全角转半角 |
| 9 | `07-构建配置与路径.md` | 唯一产物路径、禁止操作、VS 报错处理 |
| 10 | `08-代码风格约定.md` | 简洁高效、GDI+ 释放、跨线程、事件具名订阅、命名约定 |
| 11 | `09-关键文件清单.md` | 两个项目的核心文件与产物 |
| 12 | `10-功能定义与数据流.md` | 功能口径、7 段数据流、关键参数/事件/线程 |
| 13 | `.workbuddy\memory\2026-11-11.md` | 当日工作日志（本次会话全部改动的原始记录） |

---

## 3. 收录 md 原文

> 以下为各文件原文，未作改动；其中与当前状态冲突之处见 §0。


---

### 3.1 caveman -VisionClosed-1.0.md

> 来源：`F:/program/VisionClosed-1.0\caveman -VisionClosed-1.0.md`

# VisionClosed-1.0 项目说明

## 项目概述
WinForms 偏移显示项目，用于工业机器视觉的偏移检测和统计过程控制（SPC）。

**技术栈：**
- .NET 8.0-windows (x64)
- C# WinForms
- 引用项目：`..\CommTool\CommTool.csproj`（通讯模块）
- 日志存储：`Data\log\` 目录（每天一个 CSV 文件）
- 参数存储：`Data\config.ini`

## 核心功能

### 1. 数据接收与处理
- 通过 TCP 接收偏移数据（X/Y 坐标）
- 支持演示模式和实际数据模式
- 数据缓存：最多 240 个点（`OffsetData.Capacity = 240`）

### 2. 补偿算法
- **指数平滑**（Exponential Smoothing）：参数 α（平滑系数）
- **限幅平均**（Limit Average）：参数 r（限幅半径）
- 采样数量：攒够 N 个点后计算一次补偿值

### 3. 判定逻辑
- 判定半径（Tolerance）：到中心距离 ≤ 判定半径算 OK
- OK/NG 统计：只统计 TCP 接收的实际数据，演示模式不计入
- 统计数据持久化：保存到 `config.ini`，重启恢复

### 4. 图表系统（6 种）

| 序号 | 图表名称 | 功能说明 |
|------|----------|----------|
| 0 | 散点图 | X/Y 落点在平面上的位置分布，配判定圆，看偏移偏向哪边、哪些点超差 |
| 1 | CPK | 偏移距离直方图 + 正态拟合曲线 + 规格线（USL=判定半径），显示 n/Mean/σ/Cpk，目标 1.33 |
| 2 | 距离趋势 | 偏移大小（不管方向）随时间变化，加容差线，直接判断有没有接近超差 |
| 3 | 分量柱状 | 最近 12 帧的 X/Y 偏差柱子，抓偶发的单帧跳动 |
| 4 | I-MR 控制图 | SPC 标准工具：I 图（每个点的偏移距离 + 控制限）+ MR 图（移动极差 + 控制限），判断过程是否受控 |
| 5 | 分布热力 | 50×50 网格热力图，看长时间累积的落点密度，哪个区域偏差最集中 |

**图表配置：**
- 显示范围（±）：默认 100
- 网格步长：每 10 一格（`GridStep = 10`）
- 刻度位置：所有图表的 X/Y 轴刻度都在绘图区内侧
- 小预览图：6 个图表同时显示在右侧面板，Compact 模式（不画文字）

### 5. 布局结构

**右侧面板（TableLayoutPanel）：**
- 顶部：X/Y 坐标、补偿值、OK/NG 判定
- 下方分左右：
  - 左边：6 个小预览图（竖排一列，Fill 填充，大小统一）
  - 右边：参数区（判定半径、显示范围、采样数量、图表形式、补偿方法等）

**左侧大图：**
- Dock.Fill 最大化显示
- 通过"图表形式"下拉框切换显示哪种图表

## 关键文件

| 文件 | 职责 |
|------|------|
| `MainForm.cs` | 主窗体逻辑，数据接收、统计、参数管理 |
| `OffsetChart.cs` | 图表控件，6 种图表的绘制逻辑 |
| `OffsetChart.Modes.cs` | 图表的 5 种扩展画法（CPK、距离趋势、柱状、I-MR、热力） |
| `OffsetData.cs` | 数据缓存，环形缓冲，最多 240 个点 |
| `OffsetFilter.cs` | 补偿算法（指数平滑、限幅平均） |
| `ParamFile.cs` | 参数文件读写（`Data\config.ini`） |
| `CsvLogger.cs` | CSV 日志记录（`Data\log\offset_log_yyyyMMdd.csv`） |

## 重要常量

```csharp
// OffsetChart.cs
private const int ScatterShown = 20;    // 散点只画最近 20 个
private const int TrendShown = 60;      // 趋势画最近 60 帧
private const int BarShown = 12;        // 柱状画最近 12 帧
private const int HeatCells = 50;       // 热力网格 50×50
private const double GridStep = 10.0;   // 散点图每 10 一格

// OffsetData.cs
public const int Capacity = 240;        // 历史长度
private const int AvgCapacity = 10;     // 均值标记上限（已移除均值点显示）
```

## 最近的修改历史

### 2026-11-09
1. **日志路径**：从 `exe\logs\` 改为 `exe\Data\log\`，和 `config.ini` 放一起
2. **图表系统重构**：
   - 去掉"趋势图"（和分量柱状重复），换成 **CPK**（偏移距离直方图 + 正态拟合 + 过程能力指数）
   - 去掉"极坐标"（和散点图重复），换成 **I-MR 控制图**（SPC 标准工具）
   - 现在的 6 种图表：散点图、CPK、距离趋势、分量柱状、I-MR 控制图、分布热力
3. **刻度位置统一**：所有图表的 X/Y 轴刻度都在绘图区内侧（和散点图一致）
4. **热力图优化**：网格从 24×24 改为 50×50，更细腻
5. **移除均值空心圈**：散点图不再显示均值点（看不出先后顺序）
6. **CPK 图 X 轴刻度**：添加偏移距离数值标注，放在绘图区内部底部

## 技术要点

### 性能优化
- 6 个小图共用同一个 `OffsetData`，数据只存一份
- 网格线用缓存 Bitmap（`_gridBmp`），散点图不用每帧重画
- 跨线程用 `BeginInvoke` + 缓存委托，不每帧 new 对象
- 25fps 抓帧时，6 个图全部重绘一次大约 1-3 毫秒，CPU 占用 < 3%

### 内存占用
- `OffsetData`：240 个点 ≈ 5KB
- 热力图数组：50×50×4 = 10KB
- 预生成笔刷/颜色：约 120 个对象 ≈ 几十 KB
- 6 个小图的双缓冲 Bitmap：每个约 160KB，共 ≈ 1MB
- **总计 < 2MB**

### CPK 算法
- 特性值 = 偏移距离（单边规格：LSL=0，USL=判定半径）
- Cpk = (USL − Mean) / 3σ
- 目标 Cpk ≥ 1.33（良率 > 99.99%）
- 基于缓存全部样本计算（最多 240 个），样本越多越准

### I-MR 控制图算法
- **I 图**：每个点的偏移距离，中心线=Mean，控制限 UCL/LCL=Mean±2.66×MR̄
- **MR 图**：相邻两点的移动极差，中心线=MR̄，上控制限 UCL=3.267×MR̄
- 控制限用红色虚线，中心线用绿色实线
- 超出控制限 = 过程异常

## 注意事项

1. **不要擅自修改代码**：用户只问可行性时，给结论即可，不要动手改代码
2. **布局修改**：用户会用 VS 设计器改 `MainForm.Designer.cs`，改前必须重读最新内容
3. **编译命令**：`dotnet build -c Release -p:Platform=x64`
4. **输出目录**：`bin\x64\Release\net8.0-windows\`
5. **程序运行时**：编译会报文件占用错误，需要先关掉程序再编译

## 参考文档
- 雨进 CPK 报告模板：`bin\X3483 914-14349-01 CPK Data_Yujin.xlsm`
  - 19 个尺寸，每个 32 件样本，CMM 测量
  - 所有尺寸 Cpk ≥ 1.33，过程能力合格
  - 模板版本：Rev 3.3（2015/10/20）

---

### 3.2 VisionClosed-md/README.md

> 来源：`F:/program/VisionClosed-1.0\VisionClosed-md\README.md`

# VisionClosed-1.0 项目交接文档

本文件夹包含 VisionClosed-1.0 和 CommTool 项目的重要技术文档，方便新任务读取。

## 文档清单

1. **01-状态灯同步修复.md** - 主界面通讯灯与导航灯状态/颜色同步
2. **02-帧尾句点解析修复.md** - 帧尾句点导致整帧丢弃的解析 Bug
3. **03-VS编译报错修复.md** - VS 编译报错：CommRegistry 未包含 OnStatusChanged 的定义
4. **04-通讯类库解耦.md** - 通讯类库与 UI 解耦
5. **05-解析格式参数化.md** - 解析格式参数化功能
6. **06-全角标点归一化.md** - 全角标点归一化
7. **07-构建配置与路径.md** - 构建配置与唯一路径
8. **08-代码风格约定.md** - 代码风格约定
9. **09-关键文件清单.md** - 关键文件清单
10. **10-功能定义与数据流.md** - 功能定义与数据流

## 快速入门

### 编译项目
```bash
cd F:\program\VisionClosed-1.0
dotnet build VisionClosed-1.0.csproj -c Release -p:Platform=x64 --nologo
```

### 运行程序
```bash
F:\program\VisionClosed-1.0\bin\x64\Release\net8.0-windows\VisionClosed.exe
```

### 唯一产物路径
```
F:\program\VisionClosed-1.0\bin\x64\Release\net8.0-windows
```

## 核心功能
- TCP/Modbus/串口/UDP 收数
- 数据解析成 X/Y 坐标
- 六种图表显示（散点图/CPK/距离趋势/分量柱状/I-MR 控制图/分布热力）
- 四种补偿方法（一阶滞后滤波/限幅平均滤波/中位值平均滤波/递推平均滤波）
- CSV 日志记录
- 通讯状态实时监控

## 重要约定
- 唯一路径：`F:\program\VisionClosed-1.0\bin\x64\Release\net8.0-windows`
- 通讯类库与 UI 解耦：CommTool 不依赖 VisionClosed 的 UI 控件
- 代码风格：简洁高效、内存管理好、跨线程安全

## 联系方式
如有问题，请查看各文档的详细说明。

---

### 3.3 VisionClosed-md/01-状态灯同步修复.md

> 来源：`F:/program/VisionClosed-1.0\VisionClosed-md\01-状态灯同步修复.md`

# 主界面通讯灯与导航灯状态/颜色同步

## 问题描述
通讯设置里是黄色灯（已启动等待连接），主界面应该是黄色，但显示的是绿色，颜色没对应上。

## 根因分析
1. **数据源不一致**：主界面只看 `CommRegistry.RegisteredNames`（二值：已注册/未注册），导航灯看四态 `StatusChanged`
2. **配色两套**：主界面用 `CommOnColor`/`CommOffColor`，导航灯用 `ColorRunning`/`ColorConnected`/`ColorError`/`ColorStopped`

## 修复方案

### 1. StatusNavList.cs - 统一颜色出口
新增静态方法 `StatusColor(CommStatus)`，作为四态灯唯一颜色出口：
```csharp
public static Color StatusColor(CommStatus status) => status switch
{
    CommStatus.Running   => ColorRunning,   // 黄色
    CommStatus.Connected => ColorConnected, // 绿色
    CommStatus.Error     => ColorError,     // 红色
    _                    => ColorStopped    // 灰色
};
```

### 2. CommRegistry.cs - 新增四态状态管理
删除 `using CommTool.Controls`，新增纯通讯语义的 `CommState` 枚举：
```csharp
public enum CommState
{
    Stopped, Running, Connected, Error
}

private static readonly Dictionary<string, CommState> _states = new();

public static KeyValuePair<string, CommState>[] Statuses
{
    get { lock (_lock) { return _states.ToArray(); } }
}

public static event Action? OnStatusChanged;

public static void SetStatus(string name, CommState state)
{
    bool changed;
    lock (_lock)
    {
        if (state == CommState.Stopped)
            changed = _states.Remove(name);
        else
        {
            changed = !_states.TryGetValue(name, out var old) || old != state;
            _states[name] = state;
        }
    }
    if (changed) OnStatusChanged?.Invoke();
}
```

### 3. CommTool MainForm.cs - UI 枚举转通讯枚举
```csharp
private static CommState ToCommState(StatusNavList.CommStatus s) => s switch
{
    StatusNavList.CommStatus.Running   => CommState.Running,
    StatusNavList.CommStatus.Connected => CommState.Connected,
    StatusNavList.CommStatus.Error     => CommState.Error,
    _                                  => CommState.Stopped
};

private void SubscribePageStatus(UserControl page)
{
    var type = page.GetType();
    Action<StatusNavList.CommStatus> apply = status =>
    {
        lstNav.SetStatusByType(type, status);
        CommRegistry.SetStatus(type.Name, ToCommState(status));
    };
    // ... 13 个 else if 分支统一用 apply
}
```

### 4. VisionClosed MainForm.cs - 通讯枚举转灯状态 + 聚合
```csharp
private static StatusNavList.CommStatus ToNavStatus(CommTool.Services.CommState s) => s switch
{
    CommTool.Services.CommState.Running   => StatusNavList.CommStatus.Running,
    CommTool.Services.CommState.Connected => StatusNavList.CommStatus.Connected,
    CommTool.Services.CommState.Error     => StatusNavList.CommStatus.Error,
    _                                     => StatusNavList.CommStatus.Stopped
};

// 聚合规则：Error > Running > Connected > Stopped
private static StatusNavList.CommStatus MergeStatus(StatusNavList.CommStatus a, StatusNavList.CommStatus b)
{
    if (a == StatusNavList.CommStatus.Error || b == StatusNavList.CommStatus.Error) return StatusNavList.CommStatus.Error;
    if (a == StatusNavList.CommStatus.Running || b == StatusNavList.CommStatus.Running) return StatusNavList.CommStatus.Running;
    if (a == StatusNavList.CommStatus.Connected || b == StatusNavList.CommStatus.Connected) return StatusNavList.CommStatus.Connected;
    return StatusNavList.CommStatus.Stopped;
}

private void UpdateCommStatusLabels()
{
    var states = CommTool.Services.CommRegistry.Statuses;
    var tcp = StatusNavList.CommStatus.Stopped;
    var modbus = StatusNavList.CommStatus.Stopped;
    for (int i = 0; i < states.Length; i++)
    {
        string name = states[i].Key;
        var s = ToNavStatus(states[i].Value);
        if (name.StartsWith("Tcp", StringComparison.Ordinal)) tcp = MergeStatus(tcp, s);
        else if (name.StartsWith("Modbus", StringComparison.Ordinal)) modbus = MergeStatus(modbus, s);
    }
    SetStatusColor(lblTcpStatus, tcp);
    SetStatusColor(lblModbusStatus, modbus);
}

private static void SetStatusColor(Label lbl, StatusNavList.CommStatus status)
{
    Color c = StatusNavList.StatusColor(status);
    if (lbl.BackColor.ToArgb() != c.ToArgb()) lbl.BackColor = c;
    // 黄/绿底上白字看不清，亮底自动切深色字
    Color fg = (c.R * 299 + c.G * 587 + c.B * 114) / 1000 > 150
        ? Color.FromArgb(40, 40, 40) : Color.White;
    if (lbl.ForeColor.ToArgb() != fg.ToArgb()) lbl.ForeColor = fg;
}
```

## 涉及文件
- `F:\program\CommTool\Controls\StatusNavList.cs` - 新增 `StatusColor()` 静态方法
- `F:\program\CommTool\Services\CommRegistry.cs` - 新增 `CommState` 枚举、`Statuses`、`SetStatus()`、`OnStatusChanged`
- `F:\program\CommTool\MainForm.cs` - 新增 `ToCommState()`、统一 `SubscribePageStatus`
- `F:\program\VisionClosed-1.0\MainForm.cs` - 新增 `ToNavStatus()`、`MergeStatus()`、`SetStatusColor()`、订阅 `OnStatusChanged`

## 状态聚合规则
- TCP 页面状态 → 主界面「视觉连接」灯
- Modbus 页面状态 → 主界面「机器人连接」灯
- 聚合优先级：Error > Running > Connected > Stopped

---

### 3.4 VisionClosed-md/02-帧尾句点解析修复.md

> 来源：`F:/program/VisionClosed-1.0\VisionClosed-md\02-帧尾句点解析修复.md`

# 帧尾句点导致整帧丢弃的解析 Bug

## 问题描述
用户发送 `12.702,13.571.`（末尾带句点），界面显示「已收 1 包 / 0 帧」，图表不显示任何数据。

## 根因分析
`ParseLine` 的半包保护逻辑：
```csharp
// 旧代码
if (last.EndsWith(".")) n--;  // 整段丢弃最后一个 token
```

当数据是 `12.702,13.571.` 时：
- 切分后 `parts = ["12.702", "13.571."]`
- `parts[1].EndsWith(".")` 为 true → `n--` → `n = 1`
- 循环 `for (int i = 0; i + 1 < n; i += 2)` 不执行（`0 + 1 < 1` 为 false）
- 结果：0 帧，界面毫无反应

## 修复方案
只去掉末尾标点，保留数字本身：
```csharp
// 新代码
if (n > 0) parts[n - 1] = parts[n - 1].TrimEnd('.', ',', ';');
```

这样 `13.571.` 变成 `13.571`，正常解析为浮点数。

## 教训
排查接收问题必须按用户日志里的字节数和原文原样发包，不能想当然。

## 涉及文件
- `F:\program\VisionClosed-1.0\MainForm.cs` - `ParseLine()` 方法

## 相关诊断功能
同时添加了收包诊断显示：
```csharp
private int _rxPackets;        // 收到的原始包数（含解析失败的）
private volatile string _rxLast = "";       // 最近一包原文片段
private volatile int _rxLastPoints;         // 最近一包解出的帧数

// OnCommData 里更新
_rxPackets++;
_rxLastPoints = points.Count;
_rxLast = (text.Length > 48 ? text.Substring(0, 48) : text)
          .Replace('\r', ' ').Replace('\n', ' ').Trim();
RefreshSourceState();

// UpdateSourceState 里显示
string text = bad
    ? "解析失败: " + _rxLast
    : (_demoOn ? "演示中" : "等待连接...") + "  已收 " + _rxPackets + " 包 / " + _rxFrames + " 帧";
```

---

### 3.5 VisionClosed-md/03-VS编译报错修复.md

> 来源：`F:/program/VisionClosed-1.0\VisionClosed-md\03-VS编译报错修复.md`

# VS 编译报错：CommRegistry 未包含 OnStatusChanged 的定义

## 问题描述
在 VS 中编译时报错：
```
"CommRegistry"未包含"OnStatusChanged"的定义
"CommRegistry"未包含"Statuses"的定义
"CommRegistry"未包含"SetStatus"的定义
```

## 根因分析
- 只有 `x64|Release` 配置下的 `CommTool.dll` 包含新增的成员
- VS 默认用 `Debug|AnyCPU` 或其他配置，解析到的是旧版 DLL
- 其他 13 处路径（Debug/默认平台/x64\Debug/obj/ref/refint 等）仍是旧版

## 解决方案

### 方案 A：VS 侧重新生成（推荐）
在 VS 中切换到 `x64|Release` 配置，重新生成解决方案。

### 方案 B：手工复制 DLL（已废弃）
从 `F:\program\VisionClosed-1.0\bin\x64\Release\net8.0-windows\CommTool.dll` 复制到其他 13 处路径。

**用户已明确禁止此方案**：「F:\program\VisionClosed-1.0\bin\x64\Release\net8.0-windows 这是唯一路径，你不要再更新到其他路径中了」

## 唯一路径约束
**本对话任务中始终生效**：
- 编译：`dotnet build VisionClosed-1.0.csproj -c Release -p:Platform=x64 --nologo`
- 产物目录：`F:\program\VisionClosed-1.0\bin\x64\Release\net8.0-windows`
- 禁止向 `F:\program\CommTool\bin\...`、任何 Debug / 默认平台 / x64\Debug / obj / ref / refint / net48 / win-x64 / 备份目录手工复制、同步、替换 `CommTool.dll`

## 涉及文件
- `F:\program\VisionClosed-1.0\bin\x64\Release\net8.0-windows\CommTool.dll` - 唯一认可的产物路径

---

### 3.6 VisionClosed-md/04-通讯类库解耦.md

> 来源：`F:/program/VisionClosed-1.0\VisionClosed-md\04-通讯类库解耦.md`

# 通讯类库与 UI 解耦

## 问题描述
用户反馈：「通讯类那边其实要保持独立，要保持一个要是可通用的这种类，有些就说是转换计算不能在那边做」

## 解耦原则
- **CommTool 类库**：只负责通讯（TCP/Modbus/串口等），不认识 UI 控件，不认识业务逻辑
- **UI 层**：负责把通讯状态转换成界面显示（颜色、文字、聚合规则）

## 实现方式

### 1. CommRegistry.cs - 纯通讯语义
删除 `using CommTool.Controls`，新增独立的 `CommState` 枚举：
```csharp
namespace CommTool.Services
{
    public enum CommState
    {
        Stopped, Running, Connected, Error
    }
    
    public static class CommRegistry
    {
        // 状态管理
        private static readonly Dictionary<string, CommState> _states = new();
        
        public static KeyValuePair<string, CommState>[] Statuses { get; }
        public static event Action? OnStatusChanged;
        public static void SetStatus(string name, CommState state);
    }
}
```

### 2. CommTool MainForm.cs - UI 枚举转通讯枚举
```csharp
using CommTool.Services;

private static CommState ToCommState(StatusNavList.CommStatus s) => s switch
{
    StatusNavList.CommStatus.Running   => CommState.Running,
    StatusNavList.CommStatus.Connected => CommState.Connected,
    StatusNavList.CommStatus.Error     => CommState.Error,
    _                                  => CommState.Stopped
};

private void SubscribePageStatus(UserControl page)
{
    var type = page.GetType();
    Action<StatusNavList.CommStatus> apply = status =>
    {
        lstNav.SetStatusByType(type, status);
        CommRegistry.SetStatus(type.Name, ToCommState(status));  // 转换在 UI 层做
    };
    // ...
}
```

### 3. VisionClosed MainForm.cs - 通讯枚举转灯状态
```csharp
private static StatusNavList.CommStatus ToNavStatus(CommTool.Services.CommState s) => s switch
{
    CommTool.Services.CommState.Running   => StatusNavList.CommStatus.Running,
    CommTool.Services.CommState.Connected => StatusNavList.CommStatus.Connected,
    CommTool.Services.CommState.Error     => StatusNavList.CommStatus.Error,
    _                                     => StatusNavList.CommStatus.Stopped
};

private void UpdateCommStatusLabels()
{
    var states = CommTool.Services.CommRegistry.Statuses;
    // 聚合规则在 UI 层做，CommRegistry 不知道什么叫「TCP 页面」
    var tcp = StatusNavList.CommStatus.Stopped;
    var modbus = StatusNavList.CommStatus.Stopped;
    for (int i = 0; i < states.Length; i++)
    {
        string name = states[i].Key;
        var s = ToNavStatus(states[i].Value);
        if (name.StartsWith("Tcp", StringComparison.Ordinal)) tcp = MergeStatus(tcp, s);
        else if (name.StartsWith("Modbus", StringComparison.Ordinal)) modbus = MergeStatus(modbus, s);
    }
    SetStatusColor(lblTcpStatus, tcp);
    SetStatusColor(lblModbusStatus, modbus);
}
```

## 涉及文件
- `F:\program\CommTool\Services\CommRegistry.cs` - 删除 `using CommTool.Controls`，新增 `CommState`
- `F:\program\CommTool\MainForm.cs` - 新增 `ToCommState()`
- `F:\program\VisionClosed-1.0\MainForm.cs` - 新增 `ToNavStatus()`、`MergeStatus()`

## 解耦效果
- CommTool 类库可以独立用于其他项目，不依赖 VisionClosed 的 UI 控件
- VisionClosed 可以自由选择如何显示通讯状态（颜色、文字、聚合规则）
- 两边通过 `CommState` 枚举通信，语义清晰

---

### 3.7 VisionClosed-md/05-解析格式参数化.md

> 来源：`F:/program/VisionClosed-1.0\VisionClosed-md\05-解析格式参数化.md`

# 解析格式参数化功能

## 需求描述
在右侧参数区添加「数据解析」组，包含：
- X 前缀、分隔符（下拉，可选逗号/空格/分号/斜杠/空等）、Y 前缀、后缀
- 支持预设和自定义
- 即时生效，不用点保存

## 实现方案

### 1. ParseFormat.cs - 数据解析格式模型
```csharp
public sealed class ParseFormat
{
    private static readonly char[] AutoSeps =
    { ',', ';', ' ', '\t', ':', '=', '(', ')', '[', ']', 'X', 'x', 'Y', 'y' };

    public string XPrefix = "";
    public string Sep = "";
    public string YPrefix = "";
    public string Suffix = "";

    public bool IsAuto => XPrefix.Length == 0 && Sep.Length == 0 && YPrefix.Length == 0 && Suffix.Length == 0;

    public string[] Tokens(string line)
    {
        string s = line;
        if (XPrefix.Length > 0) s = s.Replace(XPrefix, "", StringComparison.OrdinalIgnoreCase);
        if (YPrefix.Length > 0) s = s.Replace(YPrefix, "", StringComparison.OrdinalIgnoreCase);
        if (Suffix.Length > 0) s = s.Replace(Suffix, "", StringComparison.OrdinalIgnoreCase);

        return Sep.Length > 0
            ? s.Split(new[] { Sep }, StringSplitOptions.RemoveEmptyEntries)
            : s.Split(AutoSeps, StringSplitOptions.RemoveEmptyEntries);
    }

    public string Sample()
    {
        if (IsAuto) return "自动：12.702,13.571 或 12.702 13.571";
        return "示例：" + XPrefix + "12.702" + Sep + YPrefix + "13.571" + Suffix;
    }
}
```

### 2. MainForm.Designer.cs - 添加 grpParse 控件组
新增字段：
- `grpParse` - GroupBox
- `tlpParse` - TableLayoutPanel（4×4 布局）
- `cboParsePreset` - 预设下拉框（跨 4 列）
- `txtParseXPrefix` - X 前缀文本框
- `cboParseSep` - 分隔符下拉（DropDown 模式，可自定义输入）
- `txtParseYPrefix` - Y 前缀文本框
- `cboParseSuffix` - 后缀下拉（DropDown 模式，可自定义输入）
- `lblParseSample` - 示例标签（跨 4 列）

布局：
- `tlpParams` 行号从 12 改为 13
- `grpParse` 插入在 row 1（高 158F）
- 其他控件行号顺延

### 3. MainForm.cs - 解析格式 UI 逻辑
```csharp
private readonly ParseFormat _parse = new ParseFormat();

private void InitParseUi()
{
    cboParseSep.Items.Clear();
    cboParseSep.Items.AddRange(new object[] { "（无）", ",", ";", "/", "|", ":", "（空格）", "（Tab）" });
    cboParseSuffix.Items.Clear();
    cboParseSuffix.Items.AddRange(new object[] { "（无）", "/", ";", "|", ":", "（空格）" });

    cboParsePreset.Items.Clear();
    for (int i = 0; i < ParsePresets.Length; i++) cboParsePreset.Items.Add(ParsePresets[i].Name);
    cboParsePreset.SelectedIndex = 0;      // 默认自动识别
}

// 预设表：Name + 四项；四项为 null 的「自定义」表示保留用户当前输入
private static readonly (string Name, string X, string Sep, string Y, string Suf)[] ParsePresets =
{
    ("自动识别（任意分隔符）", "", "", "", ""),
    ("逗号   12.7,13.5", "", ",", "", ""),
    ("空格   12.7 13.5", "", " ", "", ""),
    ("分号   12.7;13.5", "", ";", "", ""),
    ("斜杠   12.7/13.5", "", "/", "", ""),
    ("标签   X:12.7,Y:13.5", "X:", ",", "Y:", ""),
    ("自定义（自己填下面四项）", null, null, null, null)
};

private void cboParsePreset_SelectedIndexChanged(object sender, EventArgs e)
{
    int i = cboParsePreset.SelectedIndex;
    if (i < 0 || i >= ParsePresets.Length) return;

    var p = ParsePresets[i];
    if (p.X == null) return;      // 自定义：不动用户填的

    txtParseXPrefix.Text = p.X;
    cboParseSep.Text = ParseText(p.Sep);
    txtParseYPrefix.Text = p.Y;
    cboParseSuffix.Text = ParseText(p.Suf);
    ApplyParseFormat();
}

private void ParseFormat_Changed(object sender, EventArgs e) => ApplyParseFormat();

private void ApplyParseFormat()
{
    _parse.XPrefix = txtParseXPrefix.Text;
    _parse.Sep = ParseValue(cboParseSep.Text);
    _parse.YPrefix = txtParseYPrefix.Text;
    _parse.Suffix = ParseValue(cboParseSuffix.Text);
    lblParseSample.Text = _parse.Sample();
}

// 界面文字 ↔ 真实字符：空格 / Tab 在下拉和 ini 里都看不见，用文字代替
private static string ParseValue(string text)
{
    if (text == "（无）") return "";
    if (text == "（空格）") return " ";
    if (text == "（Tab）") return "\t";
    return text;
}

private static string ParseText(string value)
{
    if (value.Length == 0) return "（无）";
    if (value == " ") return "（空格）";
    if (value == "\t") return "（Tab）";
    return value;
}
```

### 4. ParseLine 改用 _parse.Tokens
```csharp
private void ParseLine(string line, List<Point2Df> points)
{
    if (string.IsNullOrEmpty(line)) return;

    string[] parts = _parse.Tokens(Normalize(line));
    int n = parts.Length;
    if (n > 0) parts[n - 1] = parts[n - 1].TrimEnd('.', ',', ';');

    for (int i = 0; i + 1 < n; i += 2)
    {
        float x, y;
        if (!TryParseNum(parts[i], out x)) break;
        if (!TryParseNum(parts[i + 1], out y)) break;
        points.Add(new Point2Df(x, y));
    }
}
```

### 5. SaveParams / LoadParams - 持久化解析格式
```csharp
private bool SaveParams()
{
    var kv = new Dictionary<string, string>();
    // ... 其他参数
    kv["解析X前缀"] = _parse.XPrefix;
    kv["解析分隔符"] = ParseText(_parse.Sep);      // 存界面文字，空格/Tab 才不会被 ini 的 Trim 吃掉
    kv["解析Y前缀"] = _parse.YPrefix;
    kv["解析后缀"] = ParseText(_parse.Suffix);
    // ...
    return ParamFile.Save(kv);
}

private void LoadParams()
{
    var kv = ParamFile.Load();
    if (kv.Count == 0) return;
    
    // ... 其他参数
    
    // 解析格式：读到就恢复界面，读不到保持自动识别
    if (kv.TryGetValue("解析X前缀", out mv)) txtParseXPrefix.Text = mv;
    if (kv.TryGetValue("解析分隔符", out mv)) cboParseSep.Text = mv;
    if (kv.TryGetValue("解析Y前缀", out mv)) txtParseYPrefix.Text = mv;
    if (kv.TryGetValue("解析后缀", out mv)) cboParseSuffix.Text = mv;
    ApplyParseFormat();
}
```

## 涉及文件
- `F:\program\VisionClosed-1.0\ParseFormat.cs` - 新建
- `F:\program\VisionClosed-1.0\MainForm.Designer.cs` - 添加 `grpParse` 控件组
- `F:\program\VisionClosed-1.0\MainForm.cs` - 添加解析格式 UI 逻辑、持久化

## 使用示例
- **自动识别**：`12.702,13.571` 或 `12.702 13.571` 或 `X:12.702,Y:13.571`
- **逗号分隔**：`12.702,13.571`
- **标签格式**：`X:12.702,Y:13.571`
- **自定义**：X 前缀填 `X:`，分隔符填 `,`，Y 前缀填 `Y:`，后缀填 `;` → 解析 `X:12.702,Y:13.571;`

---

### 3.8 VisionClosed-md/06-全角标点归一化.md

> 来源：`F:/program/VisionClosed-1.0\VisionClosed-md\06-全角标点归一化.md`

# 全角标点归一化

## 问题描述
从调试助手里粘过来的数据可能包含中文标点（全角），导致解析失败。

## 解决方案
在 `ParseLine` 之前调用 `Normalize` 把全角标点转成半角：

```csharp
private static string Normalize(string line)
    => line.Replace('，', ',').Replace('；', ';').Replace('：', ':')
           .Replace('＝', '=').Replace('（', '(').Replace('）', ')');

private void OnCommData(byte[] data)
{
    // ...
    string[] lines = text.Split(LineSeps, StringSplitOptions.RemoveEmptyEntries);
    for (int i = 0; i < lines.Length; i++) ParseLine(Normalize(lines[i]), points);
    // ...
}
```

## 支持的归一化
- `，` → `,`
- `；` → `;`
- `：` → `:`
- `＝` → `=`
- `（` → `(`
- `）` → `)`

## 涉及文件
- `F:\program\VisionClosed-1.0\MainForm.cs` - `Normalize()` 方法

---

### 3.9 VisionClosed-md/07-构建配置与路径.md

> 来源：`F:/program/VisionClosed-1.0\VisionClosed-md\07-构建配置与路径.md`

# 构建配置与唯一路径

## 唯一允许更新、核对、交付的目录
```
F:\program\VisionClosed-1.0\bin\x64\Release\net8.0-windows
```

用户 2026-11-10 明确原话：「这是唯一路径，你不要再更新到其他路径中了，在这个对话任务中始终生效」。

## 编译命令
```bash
dotnet build VisionClosed-1.0.csproj -c Release -p:Platform=x64 --nologo
```

## 产物清单
- `VisionClosed.exe` - 主程序
- `VisionClosed.dll` - 主程序集
- `CommTool.dll` - 通讯类库
- `VisionClosed.runtimeconfig.json` - 运行时配置
- `VisionClosed.deps.json` - 依赖清单
- `Data\log\*.csv` - 日志文件

## 禁止操作
- 禁止向 `F:\program\CommTool\bin\...`、任何 Debug / 默认平台 / x64\Debug / obj / ref / refint / net48 / win-x64 / 备份目录手工复制、同步、替换 `CommTool.dll`
- 不要回滚这类副本（回滚同样要写那些路径）
- 上一轮为排查 VS 报错同步出去的 13 处副本不再维护

## 编译器行为
- 编译器依 ProjectReference 机制自身写到 CommTool 项目输出目录属于构建行为，不额外手工维护
- 核对与交付只认唯一路径

## VS 报错处理
- VS 若在别的配置下报「未包含 XXX 的定义」，由 VS 侧重新生成解决
- 我不再往那些目录写库

## CommTool 是 ProjectReference 的类库
改完必须重新生成并确认唯一路径里的 `CommTool.dll` 已更新。

---

### 3.10 VisionClosed-md/08-代码风格约定.md

> 来源：`F:/program/VisionClosed-1.0\VisionClosed-md\08-代码风格约定.md`

# 代码风格约定

## 总体原则
- **简洁高效**：直线实现，不过度设计
- **内存管理好**：及时释放资源，避免高频路径上的重复分配
- **工业级 C#/WinForms**：跨线程安全，事件订阅用具名方法

## 具体约定

### 1. GDI+ 资源管理
- 及时释放 `Image`/`Bitmap` 等 GDI+ 对象
- 复用缓冲/委托，防止 GC 抖动

### 2. 跨线程 UI 更新
```csharp
// 正确：缓存委托，避免每次 new
private Action<Point2Df> _feedOffsetCached;

public void FeedOffset(Point2Df offset)
{
    if (InvokeRequired)
    {
        if (IsDisposed || !IsHandleCreated) return;
        if (_feedOffsetCached == null) _feedOffsetCached = FeedOffset;
        BeginInvoke(_feedOffsetCached, offset);
        return;
    }
    FeedOffsetCore(offset);
}
```

### 3. 事件订阅
```csharp
// 正确：用具名方法，便于反订阅
CommRegistry.OnReceived -= OnCommData;
CommRegistry.OnReceived += OnCommData;

// 错误：lambda 无法配对反订阅，会泄漏
CommRegistry.OnReceived += (data) => { /* ... */ };
```

### 4. 静态字段
- 避免在高频路径上分配
- 用 `static readonly` 代替 `const`（除非真的是编译期常量）

### 5. 注释风格
- 中文注释，简洁直接
- 关键逻辑必须注释「为什么这么做」，不只是「做了什么」
- XML 文档注释用于公共 API

### 6. 命名约定
- 私有字段：`_camelCase`
- 私有静态：`_camelCase` 或 `PascalCase`（常量）
- 公共属性/方法：`PascalCase`
- 参数/局部变量：`camelCase`

### 7. 异常处理
- 不要吞掉异常，至少 `Debug.WriteLine`
- 关键路径（如 CSV 日志初始化失败）不影响主程序运行

### 8. 配置持久化
- 用 `ParamFile.Save/Load` 读写 ini
- 空格/Tab 等不可见字符用文字代替（如「（空格）」「（Tab）」）

## 涉及文件
- 所有项目文件

---

### 3.11 VisionClosed-md/09-关键文件清单.md

> 来源：`F:/program/VisionClosed-1.0\VisionClosed-md\09-关键文件清单.md`

# 关键文件清单

## VisionClosed-1.0 项目

### 核心文件
- `F:\program\VisionClosed-1.0\MainForm.cs` - 主窗体逻辑
- `F:\program\VisionClosed-1.0\MainForm.Designer.cs` - 主窗体设计器
- `F:\program\VisionClosed-1.0\ParseFormat.cs` - 数据解析格式模型
- `F:\program\VisionClosed-1.0\OffsetData.cs` - 偏差数据管理
- `F:\program\VisionClosed-1.0\OffsetChart.cs` - 图表控件
- `F:\program\VisionClosed-1.0\OffsetFilter.cs` - 补偿滤波器
- `F:\program\VisionClosed-1.0\CsvLogger.cs` - CSV 日志记录器
- `F:\program\VisionClosed-1.0\ParamFile.cs` - 参数文件读写
- `F:\program\VisionClosed-1.0\Point2Df.cs` - 二维浮点坐标

### 构建产物
- `F:\program\VisionClosed-1.0\bin\x64\Release\net8.0-windows\VisionClosed.exe`
- `F:\program\VisionClosed-1.0\bin\x64\Release\net8.0-windows\VisionClosed.dll`
- `F:\program\VisionClosed-1.0\bin\x64\Release\net8.0-windows\CommTool.dll`
- `F:\program\VisionClosed-1.0\bin\x64\Release\net8.0-windows\Data\log\*.csv`

## CommTool 项目

### 核心文件
- `F:\program\CommTool\MainForm.cs` - 通讯工具主窗体
- `F:\program\CommTool\Services\CommRegistry.cs` - 通讯注册表（静态类）
- `F:\program\CommTool\Controls\StatusNavList.cs` - 状态导航列表控件
- `F:\program\CommTool\Pages\TcpServerPage.cs` - TCP 服务器页面
- `F:\program\CommTool\Pages\TcpClientPage.cs` - TCP 客户端页面
- `F:\program\CommTool\Pages\ModbusTcpPage.cs` - Modbus TCP 页面
- `F:\program\CommTool\Pages\ModbusRtuPage.cs` - Modbus RTU 页面
- `F:\program\CommTool\Pages\SerialPortPage.cs` - 串口页面
- `F:\program\CommTool\Pages\UdpPage.cs` - UDP 页面

### 构建产物
- `F:\program\CommTool\bin\x64\Release\net8.0-windows\CommTool.dll`

## 项目关系
- VisionClosed-1.0 通过 ProjectReference 引用 CommTool
- CommTool 是独立的通讯类库，不依赖 VisionClosed 的 UI 控件
- 两边通过 `CommRegistry` 静态事件通信

---

### 3.12 VisionClosed-md/10-功能定义与数据流.md

> 来源：`F:/program/VisionClosed-1.0\VisionClosed-md\10-功能定义与数据流.md`

# 功能定义与数据流

## 功能定义（用户口径）
TCP 收数 → 解析成 X/Y → 先显示到各图表（点右侧小图，左侧出对应大图）→ 再开数值补偿。

补偿共四种方法，按设置的「采样数量」攒够一批算一次（批次语义，不是滑动窗口），依据判定半径剔除异常点。

## 数据流

### 1. 通讯接收
```
TCP/Modbus/串口/UDP
    ↓
CommRegistry.OnReceived(byte[] data)
    ↓
VisionClosed.MainForm.OnCommData(byte[] data)
```

### 2. 数据解析
```
byte[] data
    ↓
UTF8.GetString → string text
    ↓
Split('\r', '\n') → string[] lines
    ↓
Normalize(line) → 全角标点归一化
    ↓
_parse.Tokens(line) → 按解析格式切分
    ↓
TrimEnd('.', ',', ';') → 去掉帧尾标点
    ↓
TryParseNum → float x, y
    ↓
Point2Df(x, y)
```

### 3. 数据投递
```
List<Point2Df> points
    ↓
points.ToArray() → Point2Df[] batch
    ↓
BeginInvoke(FeedOffsetBatch, batch)
    ↓
for each Point2Df: FeedOffsetCore(offset)
```

### 4. 补偿计算
```
Point2Df offset
    ↓
_filter.TryAdd(offset, _samples, out comp)
    ↓
if (windowReady)
    _data.AddAverage(comp.x, comp.y)
    _csvLogger.Log(offset.x, offset.y, true, comp.x, comp.y)
    if (chkSendComp.Checked)
        sender.SendString(comp.x + "," + comp.y)
else
    _data.Add(offset.x, offset.y)
    _csvLogger.Log(offset.x, offset.y, false, 0, 0)
```

### 5. 判定统计
```
bool ok = (offset.x² + offset.y²) <= _tolerance²

if (!_demoOn)
    _totalCount++
    if (ok) _okCount++ else _ngCount++
```

### 6. 界面更新
```
UpdateLabels(offset, comp, windowReady, ok)
    ↓
lblX.Text = "X: " + offset.x.ToString("F3")
lblY.Text = "Y: " + offset.y.ToString("F3")
lblAvg.Text = "补偿: (" + comp.x + ", " + comp.y + ")" 或 "补偿: 采集中 N/M"
lblResult.Text = ok ? "OK" : "NG"
lblResult.BackColor = ok ? 绿色 : 红色
lblOkCount.Text = "OK: " + _okCount
lblNgCount.Text = "NG: " + _ngCount
lblTotalCount.Text = "总数: " + _totalCount
```

### 7. 图表更新
```
_data.Add(x, y) → 触发 Changed 事件
    ↓
offsetChart.OnDataSourceChanged() → 重绘大图
_previews[i].OnDataSourceChanged() → 重绘小图
```

## 关键参数
- `_samples` - 采样数量（窗口大小）
- `_tolerance` - 判定半径
- `_range` - 卡尺显示范围（±range）
- `_mode` - 图表模式（散点图/CPK/距离趋势/分量柱状/I-MR 控制图/分布热力）
- `_filter.Method` - 补偿方法（一阶滞后滤波/限幅平均滤波/中位值平均滤波/递推平均滤波）
- `_filter.SmoothAlpha` - 平滑系数（一阶滞后滤波）
- `_filter.LimitRadius` - 限幅半径（所有方法共用）

## 关键事件
- `CommRegistry.OnReceived` - 通讯数据接收
- `CommRegistry.OnSenderChanged` - 发送器注册变化
- `CommRegistry.OnStatusChanged` - 通讯状态变化
- `OffsetData.Changed` - 数据变化，图表重绘

## 关键线程
- UI 线程 - 界面更新、图表绘制
- 通讯接收线程 - TCP/Modbus/串口/UDP 收数
- 演示定时器 - 本地模拟数据（300ms 间隔）

---

### 3.13 .workbuddy/memory/2026-11-11.md

> 来源：`F:/Buddy/2026-11-10-10-17-25/.workbuddy/memory/2026-11-11.md`

# 2026-11-11 VisionClosed-1.0

## 日志控件集成
- 从 `F:\program\VisionClosed\RRD-Vision.1.0\RRD-Vision.1.0\UserControl_Log` 复制 `.cs` + `.Designer.cs` 到
  `F:\program\VisionClosed-1.0\`，命名空间改为 `VisionClosed`，替换 MainForm 右下角 txtLog。
- `OnCommData` 调 `txtLog.LogMsg(msg, color, saveFile:false)` 显示通讯数据。
- SDK 风格 csproj 自动包含 .cs，无需手动改项目文件。

## 全链路审查：TCP 收到数据但图表空白（根因）
日志显示 `Sep=[] Auto=False`、解析失败 0 个点。图表刷新链路本身是通的
（`_data.Add` → `OffsetData.Changed` → `OffsetChart.Invalidate`），问题在解析。

真正根因：**帧尾单个控制字符（非 \r/\n，日志里显示成 ♦）粘在 Y 值尾部**，
`LineSeps = {'\r','\n'}` 切不掉，`float.TryParse("13.571"+0x04)` 返回 False → 0 个点。
已验证：Trim 后直接 TryParse = False；正则提数字后 TryParse = True。

### 修复（全部在 F:\program\VisionClosed-1.0）
1. `ParseFormat.cs`：`Suffix` 改为**只从尾部剥离**，不再全文 Replace
   （否则后缀设 `.` 会把 `12.702` 变成 `12702`）；新增 `AutoTokens()`。
2. `MainForm.ParseLine` 三层兜底：按配置切 → AutoTokens → 正则
   `[-+]?\d*\.?\d+` 直接提数字（绕过任何控制字符）。
3. 参数键名错位：`SaveParams` 存 `解析Y前缀`（YPrefix 从未赋值），
   `LoadParams` 却把它读进 textBox3（后缀框）→ 后缀被清空。
   统一改为 `解析后缀` / `解析分隔符` / `解析X前缀`；YPrefix 明确置空。
4. `ToText()` 把 `\r\n` 等转成可见文本再写 ini，避免真实换行破坏文件格式。
5. `ToVisible()` 日志里把控制字符显示成 `<0x04>`，便于定位帧尾格式。
6. `UpdateSourceState` 原来算了字符串却不显示 → 改放窗口标题栏（不动 UI 布局）。
7. `InitParseUi` 分隔符默认 `,`（原来是"（无）"）；LoadParams 遇旧值"（无）"回落逗号。

## 编译
`dotnet build VisionClosed-1.0.csproj -c Release -p:Platform=x64 --nologo` → 0 警告 0 错误。
产物 `F:\program\VisionClosed-1.0\bin\x64\Release\net8.0-windows`。

## 图表 XY 数值补齐（OffsetChart.Modes.cs）
- 距离趋势 / 分量柱状 / I-MR：新增 `DrawSeqXTicks()` 补 X 轴绝对帧号。
- I-MR：新增 `DrawImrYTicks()` 给 I 图、MR 图各画 Y 轴刻度；补实际数据折线
  （I 图=偏移距离，MR 图=相邻移动极差）。
- Compact 小预览图仍不画文字（设计如此）。
- **CPK 轴语义修正**：原 `DrawCartBg` 把 Y 轴当偏移距离刻度画（0、27），
  但 CPK 是直方图，Y 必须是**样本频数**；且 `hi` 非整数导致
  `PickNiceStep` 退化成 X 轴只剩 0 和 hi 两个标签。
  改动：
  1. `DrawCartBg(..., bool showYLabels = true)`，false 时同时关掉横向网格和距离刻度。
  2. `DrawCpkMode` 传 false；`maxCnt` / `hScale` 提到外层，供刻度复用。
  3. 新增 `DrawCpkYTicks()`：按柱高同一比例在绘图区外侧标频数 0..maxCnt，加"频数"轴名。
  4. 新增 `PickCpkStep()`（1/2/5×10ⁿ，约 60px 一档），X 轴铺开一整排距离数值。
- 编译验证：0 警告 0 错误。

### CPK 截图像素级核对（用户截图）
原图 912×1033。实测：X 标签中心 33.5 / 95.5 / … / 839.5，31px/单位；
红色 USL 虚线 x=809 → (809−33.5)/31 = 25.0，与 USL 25 完全吻合。
Y 标签行 227/423/619/813 对应频数 4/3/2/1；柱顶 228(count4)/619(count2)/815(count1)，
推得 hScale=196、r.Bottom=1011，刻度与柱高对齐；柱高求和=21=n。
→ **数字本身全对**，但发现两处不一致并修复：
1. 通用 `DrawCartBg` 的 5 条竖网格按 1/6 宽等分，落在 4.5/9/13.5/18/22.5，
   与 X 刻度 0/2/4… 错位。改为 CPK 用 `vGrid=false` + 新增 `DrawCpkGrid()`：
   竖线每隔 2 个刻度（4/8/12/16/20/24），横线按频数 1..maxCnt，画在柱子底下。
2. 左下角 Y 轴 "0" 与 X 轴 "0" 挤成「00」。`DrawCpkYTicks` 从 c=step 开始，不画 0。
3. 直方图统计提到绘制前，网格/柱子/曲线/Y 刻度共用同一 `hScale`。
编译 0 警告 0 错误。

## 切换图表时日志输出 XY 轴说明（MainForm.cs）
- 新增 `ModeAxisX[]` / `ModeAxisY[]` / `ModeLogic[]`（各 6 条，对应 6 种图表）。
- `SetChartMode()` 里只在真正切换（`_mode != mode`）且非构造期（`!_loading`）时
  `LogChartInfo()`；`OnShown` 里以「当前图表」标题输出一次。
- 每次输出 4 行：标题 / X 轴 / Y 轴 / 显示逻辑，`saveFile:false` 只显示不落盘。

## 引用方式改为本地 DLL（重要架构变更）
- 原 `VisionClosed-1.0.csproj` 用 `<ProjectReference Include="..\CommTool\CommTool.csproj" />`：
  1) VS 用 Debug 配置时会去 `CommTool\bin\Debug\net8.0-windows\CommTool.dll` 找，
     而那边只编过 Release → MSB3030 找不到文件；
  2) CommTool 的公共 API 一天内反复改（Form 静态单例 ↔ UserControl），
     VisionClosed 编译跟着一起断。
- 改为**项目内本地副本**：`F:\program\VisionClosed-1.0\libs\` 放 8 个 DLL
  （CommTool + FluentModbus / HslCommunication / Microsoft.Extensions.Logging.Abstractions /
  MQTTnet / Newtonsoft.Json / Sharp7 / System.IO.Ports），
  csproj 用 8 条 `<Reference><HintPath>libs\...dll</HintPath><Private>true</Private></Reference>`，
  删除 ProjectReference。Debug/Release 都走同一份，运行时从自己的 bin 加载。
- 验证：`dotnet list reference` 显示无项目引用；Release x64 与 Debug(AnyCPU) 均 0 警告 0 错误；
  Debug 输出目录 9 个 DLL 齐全，deps.json 含全部 8 个本地库条目。
- **代价**：CommTool 升级后需手动替换 `libs\CommTool.dll`（及依赖）。
## 压缩「补偿方法 / 参数设置」区域（MainForm.Designer.cs + MainForm.cs）
- 空白根因：`tlpFilterParams` 3 行，但两组参数互斥显示（idx0 平滑系数 / idx1 限幅半径 /
  idx2,3 全隐藏），永远空一行；`tableLayoutPanel1` 第 3 行是 `Percent 100F` 吃满剩余 240px。
- 改动（只调数值与行结构，不删控件）：
  - 两组参数合并到 `tlpFilterParams` 同一行 (0,1)/(1,1)，RowCount 3→2，
    行高 48F（方法说明，最长 30 字约 2 行）+ Percent 100F（参数行 36px）。
  - `groupBox2.Size` 190→110，`tableLayoutPanel6.Size` 240→156，
    `tlpFilterParams.Size` 224→84，四个参数控件位置/尺寸同步，`AutoSize` 改 false。
  - 省下的 84px 给右下角日志：`tlpBottom` 行 1 由 `Absolute 180F`→`Absolute 264F`，
    使 `tableLayoutPanel1` 变矮、其 Percent 行正好落到 156，保留 Percent 行吸收缩放误差、不留底部空白。
- `UpdateParamVisibility()`：idx2/3 无参数时复用 `lblSmoothAlpha` 显示「该方法无需额外参数」
  并 `SetColumnSpan(2)`，四种方法都有内容、行高稳定；idx0 显示平滑系数，idx1 显示限幅半径。
- 编译：Debug 0 警告 0 错误；Release 的 C# 编译通过但 apphost.exe 被运行中的
  VisionClosed 进程锁定（MSB3021/3027），关程序重新生成即可。
## 大图顶部一行图表简介
- 不动 Form 布局：`OffsetChart` 新增 `HintText` 属性 + `DrawHintTop()`，
  在 `OnPaint` 各模式画完后、绘图区上方空白带（`MakeCartRect` 顶边留 30px）画一行，
  `!_compact` 才画；`NoWrap` 单行。
- `MainForm.cs` 新增 `ModeBrief[6]`（图表名 + XY 含义 + 怎么看），
  `SetChartMode()` 里 `offsetChart.HintText = ModeBrief[i]`，切换自动刷新；
  log 里的 4 行详细 XY 说明保留，两者并存。
- 顶部避让：删掉 CPK 左上角「频数」小字（简介已含 Y:样本频数）；
  `DrawLegendXy()` 的 X/Y 图例从 `r.Left+10` 移到 `r.Right-100`，让出左侧给简介。
- 编译 Debug 0 警告 0 错误；Release exe 被运行中的 VisionClosed 进程锁住时 apphost 复制失败，
  关程序重新生成即可（或先跑 Debug 版看效果）。
## 参数设置区显示不全（Designer 行结构被写坏）
- 现象：切换「限幅平均滤波」后，说明文字两行完整，但「限幅半径」和输入框 `50`
  被 GroupBox 底边水平裁掉一半。
- 根因：`F:\program\VisionClosed-1.0\MainForm.Designer.cs` 里 `tlpFilterParams`
  `RowCount = 2` 却 Add 了 **3 个 RowStyle**（48F / Percent100 / Absolute20F），
  且 `Size = 326x65`；多出的一行把参数行挤到 ~1px →
  `lblSmoothAlpha.Size` / `lblLimitRadius.Size` 都变成 `157x1`、
  两个 TextBox 的 Location 全挤在 y=48，输入框下半超出 GroupBox 客户区被裁。
  （用户在 VS Designer 里拖拽后 VS 自动写出的错值。）
- 修正：删掉多余 RowStyle，只留 `52F` + `Percent 100F` 两行；
  `tlpFilterParams.Size` 65→104、`groupBox2.Size` 91→130、
  `tableLayoutPanel6.Size` 142→176、`tlpBottom` 日志行 236→244（让参数区实际拿到 176）；
  两个 label 恢复 `157x52`、两个 TextBox `y=64, h=27` 居中、`lblMethodDesc` 320x52。
  说明两行约 40px 放 52px，参数行 52px 放 27px 输入框，都有余量。
- 编译 Debug 0 警告 0 错误。
- **注意**：别再在 VS Designer 里拖这个 TableLayoutPanel，VS 会重新写出多余的 RowStyle。
## 取消图表切换的 log 输出（用户：大图顶部已有简介，log 不需要）
- 删除 `LogChartInfo()` 方法、`OnShown` 与 `SetChartMode` 两处调用、
  只为它存在的 `ModeAxisX[]` / `ModeAxisY[]` / `ModeLogic[]` 和 `changed` 变量。
- 保留 `ModeBrief[]`（大图顶部一行简介）、`ModeNames[]`（小预览标题）、
  `txtLog` 的通讯数据日志（`OnCommData` 收到字节 / 解析失败）。
- 注意：`_loading` 在 `ApplySettings` 等处仍有用，保留。
- 编译 Debug 0 警告 0 错误。
- 期间还动过 `F:\program\CommTool\CommTool.csproj` 两处（保留）：
  `<Compile Remove="app-shell/**/*.cs" />` 排除备用壳文件被 SDK 递归编进库、
  `ApplicationHighDpiMode` 加 `Condition="'$(OutputType)' == 'WinExe'"` 规避 WFAC001。
  现在 VisionClosed 已不依赖它，但库模式单独编译仍需要这两条。
