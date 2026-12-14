# scrcpyInWinform

把 scrcpy 的原生 SDL 窗口**嵌入 WinForms** 宿主，用 [AntdUI](https://github.com/antdv/AntdUI) 做启动面板和侧边工具栏的壳程序。

> 不重新发明投屏——scrcpy 该怎么跑就怎么跑，这里只是给它换一个更顺手的容器。

## 核心思路

scrcpy 启动后会有一个独立的 SDL 窗口（HWND）。程序启动时：

1. 后台起 `cmd.exe /c scrcpy.exe ...`
2. 轮询 `Process.MainWindowHandle` 拿到 SDL 窗口句柄
3. 通过 `SetParent` + `SetWindowLong` 把它挂到 WinForms 的 Panel 里
4. 去掉原窗口标题栏、边框、菜单，保留 `WS_POPUP`（**关键**：SDL 对 `WS_CHILD` 会关闭 Alt/MOD 键的快捷键分发）
5. 窗口尺寸跟随 Panel Resize 自动同步

## 功能

- **启动面板**：USB / 无线（TCP/IP）两种连接方式，自定义 scrcpy 参数，自动保存 `config.json` 下次回填
- **侧边工具栏**（可收起）：
  - Home / Back / 最近任务 / Menu 键（`adb shell input keyevent`）
  - 音量+ / 音量- / 电源键
  - 息屏、展开通知栏（PostMessage `Alt+O` / `Alt+N` 到 scrcpy 窗口）
  - 复制 / 剪切 / 粘贴（PostMessage `Alt+C/X/V`）
  - **剪贴板图片 → 手机**：电脑剪贴板图片 → 临时 PNG → `adb push` 到 `/sdcard/0_scrcpyTempPictures/`
- **DPI V2 感知**：`SetProcessDpiAwarenessContext(DPI_AWARENESS_CONTEXT_PER_MONITOR_AWARE_V2)`，高分屏下物理像素一致
- **看门狗**：后台线程每秒检查 scrcpy 进程和 SDL 窗口，任一消失 → 自动关闭宿主

## 技术栈

| 组件 | 版本 | 说明 |
|---|---|---|
| .NET Framework | 4.8 | WinForms 宿主 |
| AntdUI | 2.4.24 | 深色主题 UI 控件库 |
| scrcpy | ≥ v5.0.1（建议） | 实际投屏引擎，外部依赖 |

## 目录结构

```
scrcpyInWinform/
├── Program.cs          // 入口：DPI V2 + AntdUI 深色主题
├── LoadForm.cs         // 启动面板：读 config、起 scrcpy、等窗口
├── MainForm.cs         // 主窗口：SetParent 嵌入 + 工具栏动作 + Win32 封装
├── config.json         // 运行时保存的连接配置（ip/port/args）
└── Properties/
```

## 运行前提

1. 安装 .NET Framework 4.8（Win10/11 一般自带）
2. 下载 [scrcpy](https://github.com/Genymobile/scrcpy/releases)（Windows 版自带 adb.exe）
3. 把 scrcpy 解压到以下任一位置：
   - 可执行文件同级目录下的 `scrcpy-win64-v5.0.1/scrcpy.exe`
   - 或改 `LoadForm.cs` 里的硬编码路径 `D:\APP\scrcpy-win64-v5.0.1\scrcpy.exe`（用于开发环境 fallback）
4. USB 连接手机（需开启 USB 调试），或无线调试已配对好

## 编译

用 Visual Studio 打开 `scrcpyInWinform.slnx` 直接编译即可，NuGet 会自动还原 AntdUI。

或者命令行：

```powershell
# 还原 + 编译
msbuild scrcpyInWinform.slnx -t:Restore,Build -p:Configuration=Release
```

## 已知限制

- `WS_POPUP` 保持顶级窗口身份 → scrcpy 窗口仍会出现在 Alt+Tab 里（但被 Panel 遮住视觉上不明显）。要彻底隐藏需要加 `WS_EX_TOOLWINDOW` + 过滤 Alt+Tab，目前已经加了 `WS_EX_TOOLWINDOW`，但某些系统下仍可能显示
- PostMessage 模拟的 `Alt+X` 等组合键，依赖 scrcpy 的键盘处理逻辑；如果 scrcpy 升级后改了快捷键，这里也要同步改
- 剪贴板图片传输走的是 `adb push`，不是 scrcpy 原生通道，延迟取决于 adb 连接质量

## License

MIT
