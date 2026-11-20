# TCP 收发通道分工

## 需求（用户口径）

> 接收的时候用 TCP/IP 服务器，接收本机上一个软件的信息；发送的话用 TCP/IP 客户端，
> 发送给连接在本机上的机械手臂。

## 现场拓扑

```
┌────────────┐  TCP 连入   ┌──────────────────────────────┐   TCP 主动连出   ┌──────────┐
│ 视觉软件    │ ─────────▶ │ VisionClosed                  │ ──────────────▶ │ 机械手臂  │
│ (本机)     │            │  · TCP服务器页：监听，收偏移   │                 │ (本机所连) │
└────────────┘            │  · TCP客户端页：下发补偿值     │                 └──────────┘
                          └──────────────────────────────┘
```

- **接收 = TCP 服务器页**：VisionClosed 监听端口，视觉软件作为客户端连进来推偏移数据
- **发送 = TCP 客户端页**：VisionClosed 主动连接机械手臂（机械手臂侧开服务），
  下发 `"X1,Y1,0,X2,Y2,0;"`（角度位固定 0；不需要补偿的那一路三个字段全写 0，见 `12-双点位改造.md`）
- CommTool 的多页可以同时运行（TCP服务器 + TCP客户端 并存），互不影响

## 为什么必须按名字路由（原逻辑的坑）

`CommRegistry` 只保存**一个** ActiveSender，`Register()` 后注册的顶掉先注册的：

| 操作顺序 | ActiveSender | 原逻辑后果 |
|---|---|---|
| 先启服务器页、再连客户端页 | TCP客户端 | 巧合正确 |
| 先连客户端页，后**重启**服务器页 | **TCP服务器** | **补偿值被广播回视觉软件** |

## 修改内容（全部在 VisionClosed 侧，不动 CommTool.dll）

`MainForm.cs`：

1. 新增 `RobotSender()`：取 `CommRegistry.ActiveSender`，**仅当 `Name == "TCP客户端"` 才返回**，否则 null。
2. `FeedOffsetCore()` 发送补偿：只经 `RobotSender()` 下发；通道不在 → `_sendFails++`，
   日志提示一次（`_robotHintShown` 防刷屏）：「补偿未下发：机械手臂通道（TCP客户端）未连接…」。
3. `ChkSendComp_CheckedChanged()` 勾选校验：改为检查 TCP客户端 通道，没连就弹窗引导
   （去通讯设置 TCP客户端 页连接），并取消勾选。
4. `UpdateSourceState()` 标题栏：新增「下发:TCP客户端 / 下发:未连接」状态字。
5. `OnCommData()` 加分工注释：收数来自 TCP服务器页；机械手臂回传数据解析不出坐标只会记
   解析失败日志，不会污染图表。

## 文档同步

- `docs/10-功能定义与数据流.md`：新增「0. 收发通道分工」，数据流第 4 段改 `RobotSender()`
- `VisionClosed.md`：下发定义、数据流④、处理流程⑤、4.5 节勾选校验，共 4 处改为 TCP客户端 口径

## 注意事项

- `CommTool.dll` 源码：**正确源码在 `E:\CommTool`**（git 73e655e 起，含 `GetShared`/`EnsureAutoStarted`）。
  2026-11-18 改动「**面板隐藏（关窗=Hide）时不刷收包 UI**」：机制集中在
  `Services/UiHelper.cs` 新增的 `UiIfVisible(Control, Action)`（调用线程先快速过滤隐藏态、
  UI 线程内二次确认防竞态），`Pages/TcpServerPage.cs` / `Pages/TcpClientPage.cs` 的
  `OnDataReceived` UI 回调已改用它。面板开着（调试中）就正常刷日志；隐藏时整段跳过。
  改后重编 Release 并把 `bin\Release\net8.0-windows\CommTool.dll` 覆盖到 VisionClosed `libs\`。
  **别用 `E:\VisionDiscovery_1.0\CommTool` 那份旧源码**（无 `GetShared`/`EnsureAutoStarted`，重编会把 VisionClosed 编挂）
- 面板隐藏只省日志 UI 开销；数据分发走 `CommRegistry.NotifyReceived`，与面板可见与否无关，主界面照常收数（实测 5 帧全进）
- 机械手臂侧需开启 TCP 服务并让 VisionClosed 的 TCP客户端 页能连上（IP + 端口）
- 若 TCP客户端 断开重连（自动重连成功后会重新 Register），无需在 VisionClosed 侧做任何操作
