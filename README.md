# VisonClosed-MVP

基于 **IRayple MVP 机器视觉平台 C# SDK** 的视觉检测上位机（WinForms）。
程序加载 MVP 的 `.job` 流程文件，执行图像采集 → 定位 → 找点/找线 → 计算偏移，读取流程输出的
OK/NG 判定结果与偏移量，并在界面上做 OK/NG 计数、偏移曲线记录与结果图显示。

- 语言 / 框架：C# / .NET Framework 4.8（WinForms，**x64**）
- 依赖的视觉平台：IRayple MVP `1.0.0.84cb0eb`
- 解决方案：`RRD-Vision.1.0/RRD-Vision.1.0.sln`

---

## 1. 依赖与版本（重要）

### 1.1 运行环境

| 项目 | 版本 / 要求 |
|---|---|
| 操作系统 | Windows 10 / 11 x64 |
| .NET Framework | **4.8**（`TargetFrameworkVersion = v4.8`，`App.config` 中 `sku=".NETFramework,Version=v4.8"`） |
| 平台目标 | **x64**（`<PlatformTarget>x64</PlatformTarget>`） |
| 开发环境 | Visual Studio 2022（17.14.37216.2）或更高，含 .NET Framework 4.8 开发包 |
| 机器视觉平台 | **IRayple MVP 1.0.0.84cb0eb**（必须安装，SDK DLL 由安装目录提供，不随仓库分发） |

### 1.2 MVP C# SDK（由 MVP 安装包提供）

SDK 目录（随 MVP 安装生成）：

```
<MVP 安装目录>\Application\win64\Project\C#COM2.0\MvpComponentSample\MvpSdk
```

| 程序集 | 程序集版本 | 用途 |
|---|---|---|
| `Mvp.Csharp.Core.dll` | 1.0.0.0 | 工程 / 模块 / 工具核心（`MvpProject`、`MvpModule`） |
| `Mvp.Csharp.Param.dll` | 1.0.0.0 | 参数模型（`Point2DF` 等） |
| `Mvp.Csharp.Tools.dll` | 1.0.0.0 | 算子库（ImageSource / PatternMatch / FindTip / ShowResult / SendData …） |
| `Mvp.Csharp.Ui.Controls.dll` | 1.0.0.0 | 显示控件（`MvpImageView`） |
| `Mvp.Csharp.Sdk.dll` | 1.0.9671.17926 | SDK 扩展 |
| `Mvp.Csharp.Ui.dll` | 1.0.0.0 | UI 基础库 |
| `Mvp.Csharp.Util.dll` | 1.0.0.0 | 工具方法 |

SDK 的传递依赖（同样在 `MvpSdk` 目录，`App.config` 已配置 bindingRedirect）：

| 程序集 | 版本 |
|---|---|
| `Autofac.dll` | 6.2.0.0 |
| `Microsoft.Bcl.AsyncInterfaces.dll` | 5.0.0.0 |
| `System.Memory.dll` | 4.0.1.1 |
| `System.Threading.Tasks.Extensions.dll` | 4.2.0.1 |
| `System.Buffers.dll` / `System.Numerics.Vectors.dll` / `System.Diagnostics.DiagnosticSource.dll` | 随 SDK 提供 |

### 1.3 NuGet 包

| 包 | 版本 | 目标框架 |
|---|---|---|
| `NModbus4` | **2.1.0** | net40（工程 net48 引用） |

> 还原：在解决方案目录执行 `nuget restore`，或在 VS 中右键解决方案 → 还原 NuGet 包。
> `packages/` 目录已加入 `.gitignore`，不入库。

### 1.4 框架引用

`System`、`System.Core`、`System.Data`、`System.Drawing`、`System.Windows.Forms`、`System.Xml`、
`System.Xaml`、`System.Net.Http`、`WindowsBase`、`PresentationCore`、`PresentationFramework`、`Microsoft.CSharp`。

---

## 2. 目录结构

```
VisonClosed-MVP/
├─ README.md
├─ .gitignore
├─ job/
│  └─ 03.job                     # 当前产线在用的 MVP 流程文件（存档）
└─ RRD-Vision.1.0/
   ├─ RRD-Vision.1.0.sln
   └─ RRD-Vision.1.0/            # 工程源码
      ├─ Form1.cs                # 主界面：job 加载、OK/NG 计数、信号分发
      ├─ WorkJobs.cs             # MVP 工程封装：打开 job、取 out_result / 偏移量
      ├─ Sharedvar.cs            # 全局变量、日志、config.ini 读写
      ├─ GetOffSetPoint.cs       # 偏移滤波类（当前未接入调用链，见 §4.3）
      ├─ EditorForm.cs           # 编辑/辅助界面
      ├─ UserControl_Log.cs      # 日志控件
      ├─ Properties/             # AssemblyInfo / 资源
      └─ Resources/              # 界面资源
```

---

## 3. 编译与运行

1. 安装 **IRayple MVP 1.0.0.84cb0eb**。
2. 确认 SDK 路径与 `RRD-Vision.1.0.csproj` 中 `HintPath` 一致。工程内同时存在两套 SDK 引用路径：
   - `C:\Program Files\IRayple\MVP\Application\win64\Project\C#COM2.0\MvpComponentSample\MvpSdk`
   - `D:\Install\MVP\Application\win64\Project\C#COM2.0\MvpComponentSample\MvpSdk`

   按本机实际安装路径改掉不匹配的那一套即可。
3. `nuget restore` 还原 `NModbus4 2.1.0`。
4. 以 **x64** 配置生成（Debug 或 Release）。
5. 部署 job：把 `job/03.job` 复制为 `<输出目录>\Data\03.job`，例如
   `bin\x64\Release\Data\03.job`。
6. 运行 `RRD-Vision.1.0.exe`。

---

## 4. Job 与判定逻辑

### 4.1 job 加载路径（硬编码）

`Form1.cs:79`：

```csharp
workJobs.InitMvpProject(mvpImageView1, $"./Data/03.job", comboBox1.SelectedIndex);
// 按下拉框选择 job 的写法已注释：Data/jobs/{comboBox1.Text}
```

即运行时**只加载 exe 同级 `Data\03.job`**。仓库中 `job/03.job` 是这份文件的存档，
`jobs/` 目录下的历史样本不入库。

### 4.2 判定链路

| 环节 | 实现 |
|---|---|
| 判定算子 | job 内节点 49 `计算`（`ToolID="CSharpScript"`），脚本 `49_CSharpScript/20260826_143002_674.cs` |
| 相关输入 | `in_point` ← 边与边交点、`in_basePoint` ← 找顶点、`in_StandardX/Y` ← StandardX/StandardY（**-5 / -61**）、`in_pointnum` ← 采样数量（**5**） |
| 判定条件 | `|Δx| < 10 && |Δy| < 10`（单位：**像素**，阈值硬编码在脚本内） |
| 结果读取 | `WorkJobs.cs:105` `mainTool.Output.GetOutputBool("out_result")` |
| 结果去向 | 界面 OK/NG 计数、结果显示算子、OutEngineNode；`out_send` 经分支节点 61 门控「发送数据」 |

### 4.3 已知待改进项

- 判定使用**原始单帧偏移**，未使用滤波均值 `out_offsetAveragePoint`；角度 `out_angle` 不参与判定。
- 阈值 `10`（像素）、去极值比例 `30%`、标准值均不可从界面配置，换型需改脚本重存 job。
- 去极值按「到标准点的距离」排序剔除，真实漂移会被当作野值丢弃。
- 无「无效/测量失败」三态，无连续帧去抖；脚本异常时沿用上一帧结果（fail-open）。
- `GetOffSetPoint.cs` 中的滤波类**未被任何代码调用**，仅为待接入版本；实际滤波跑在 job 脚本内。
- `Data\config.ini` 中的 `StandardX / StandardY` 当前不生效（`WorkJobs.SetParams()` 无调用点）。

---

## 5. 说明

- 仓库不包含任何 MVP 平台 DLL、相机驱动或授权文件，均需由 MVP 安装包提供。
- `job/03.job` 内含 C# 脚本与模板匹配模板文件，属于产线配置，修改前请先备份。
