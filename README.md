# VisionClosed

视觉检测上位机（.NET 8 WinForms）：相机通讯、双点位偏移计算与补偿下发、偏移数据 CSV 记录、多形式偏移图表与 CPK 统计。

## 分支模型

| 分支 | 说明 |
|---|---|
| `VisionClosed-1.0` | **唯一维护主线**（仓库默认分支），功能开发与修复都在这里提交 |
| 其他分支 | 无。历史分支已归档，不再保留废弃分支 |

历史版本不靠分支保留，统一用 **标签（Tags）** 归档，选版本请见 [版本记录.md](版本记录.md)。
最早的 MVP 原型（单点位）已归档为标签 `VisionClosed-MVP`，对应代码为原 MVP 分支的最终状态。

## 目录结构

```
VisionClosed.sln              解决方案
VisionClosed-1.0/             主程序源码
  MainForm.cs / *.Designer.cs 主界面（界面一律在设计器里搭，业务代码只写逻辑）
  OffsetChart*.cs             偏移图表（趋势 / 柱状 / 散点 / CPK / 能力直方图 / CPK 统计表 等）
  PointPanel.cs               点位面板（每个点位一套图表与参数）
  CsvLogger.cs                偏移数据 CSV 落盘
  CompMethod.cs               补偿量计算
VisionClosed.md               技术文档（架构、通讯协议、算法口径）
图表与补偿速查表.md            图表与补偿的速查说明
版本记录.md                    版本 / 标签清单与切换方法
操作手册.html                  现场操作手册
```

## 编译与运行

- 需要 .NET 8 SDK（Windows Desktop Runtime 见仓库内 `windowsdesktop-runtime-8.0.34-win-x64.exe`）
- 编译：`dotnet build`
- 运行：`dotnet run --project VisionClosed-1.0`，或直接运行 `bin/Debug/net8.0-windows/VisionClosed.exe`
- 配置文件：运行目录下 `Data/config.ini`（相机/机器人通讯、点位参数、图表形式、演示模式等）

## 版本规范

- 版本号形如 `v主.次.修订`，每次可交付的改动打一个附注标签（annotated tag），标签说明写清改动内容；
- 标签只增不改：发现打错了就删掉重打，不在原标签上挪动；
- 需要看/取某个版本：GitHub `Tags` 页面选择后 `Download ZIP`，或本地 `git checkout v1.5.2`。
