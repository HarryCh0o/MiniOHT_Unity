# MiniOHT — 半导体搬运天车（OHT）数字孪生仿真 Demo

> A lightweight 3D semiconductor Overhead Hoist Transport (OHT) digital twin simulation built with **Unity 6.7 LTS (URP)** and **C#**.

本项目是一个面向**半导体晶圆厂空中搬运天车（OHT, Overhead Hoist Transport）**场景的迷你 3D 数字孪生仿真演示工程，实现了天车沿屋顶环形轨道巡航、机台上方垂直吊装抓取/放货以及实时仿真监控看板功能，用于验证和演示天车搬运流程与后续调度算法可视化基础。

---

## 核心功能

- **3D 迷你半导体厂房场景**
  - 包含厂房地面（`Floor`）、双晶圆机台（`MachineA` 取货站 / `MachineB` 放货站）、屋顶闭环轨道（`Track`）、搬运天车（`OHT_Vehicle`）与晶圆盒（`WaferBox`）。
- **天车巡航与垂直吊装仿真（`OHTMover.cs`）**
  - 天车沿屋顶 6 节点闭环轨道平滑行驶与拐角自动转向；
  - 到达 `MachineA` 正上方自动停站，程序化生成吊装钢索（`LineRenderer`）下放抓取晶圆盒并升起；
  - 载货行驶至 `MachineB` 正上方平稳下放晶圆盒，收回吊爪并自动统计搬运次数，随后空车返航循环接单。
- **实时可视化监控台（`OHTDashboard.cs`）**
  - 实时显示天车当前工作状态、累计完成搬运次数、仿真倍速与行驶速度；
  - 支持滑块实时调节天车速度（`1 ~ 12 m/s`）；
  - 支持 **暂停 / 继续**、**1x / 3x / 5x 仿真倍速切换**、**清空搬运计数** 与 **一键退出仿真**。

---

## 环境与技术栈

- **引擎版本**：Unity 6.7 LTS（`6000.7.0f1`）
- **渲染管线**：Universal Render Pipeline（URP）
- **开发语言**：C#
- **目标平台**：Windows x86_64

---

## 项目结构

```text
MiniOHT/
├── Assets/
│   ├── Materials/          # 机台、天车、轨道、晶圆盒材质
│   ├── Scenes/
│   │   └── SampleScene.unity   # 主仿真场景
│   └── Scripts/
│       ├── OHTMover.cs         # 天车轨道巡航、转向与吊装状态机
│       └── OHTDashboard.cs     # 左上角中文监控看板与交互控制
├── Packages/               # Unity 包依赖清单
└── ProjectSettings/        # 工程与打包配置
```

---

## 快速运行

### 方式一：通过 Unity 编辑器运行（开发者）
1. 克隆本仓库到本地（注意路径中不要包含中文）：
   ```bash
   git clone https://github.com/<your-username>/MiniOHT.git
   ```
2. 打开 **Unity Hub**，点击 **Add → Add project from disk**，选择项目根目录。
3. 使用 **Unity 6.7 LTS（`6000.7.0f1`）** 打开项目。
4. 在 `Project` 窗口中打开 `Assets/Scenes/SampleScene.unity`，点击顶部 **Play（▶）** 即可运行。

### 方式二：直接运行 Windows 可执行程序（免装 Unity）
1. 前往本仓库右侧的 **Releases** 页面下载最新 Windows 压缩包并**完整解压**。
2. 双击运行解压目录中的 `MiniOHT.exe` 即可体验。
3. 点击左上角面板的 **「退出仿真」** 按钮（或按 `Alt + F4`）即可退出程序。

---

## 后续扩展方向（Roadmap）

- [ ] 扩展多台天车同轨运行，加入前车测距防追尾与路口防死锁交通管制
- [ ] 支持从 JSON/CSV 配置文件动态生成大规模半导体厂房轨道拓扑与机台布局
- [ ] 接入自由鼠标漫游相机与单车追踪视角
- [ ] 提供 Socket / HTTP 外部通信接口，对接 Python 传统运筹优化与 AI 强化学习调度算法
