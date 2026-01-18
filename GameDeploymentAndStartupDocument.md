# 《街头美食王》游戏部署启动文档

## 一、项目概述

| 项目信息 | 详情 |
|----------|------|
| 游戏名称 | 《街头美食王》 |
| 项目类型 | 2D休闲模拟经营+烹饪游戏 |
| 开发引擎 | Unity 2022.3.46f1c1 |
| 开发语言 | C# |
| 项目路径 | e:\UnityWorkspace\KingOfStreetStall |
| 版本控制 | Git |

## 二、环境要求

### 1. 开发环境

| 软件/工具 | 版本/要求 | 用途 |
|-----------|-----------|------|
| Unity | 2022.3.46f1c1 | 游戏开发和构建 |
| Visual Studio | 2019或更高版本 | 代码编写和调试 |
| Git | 2.0或更高版本 | 版本控制 |
| .NET SDK | 4.7.2或更高版本 | 编译C#代码 |

### 2. 运行环境

#### PC端

| 配置项 | 最低配置 | 推荐配置 |
|--------|----------|----------|
| 操作系统 | Windows 7 SP1+ (64位) | Windows 10/11 (64位) |
| 处理器 | Intel i3或同等性能AMD处理器 | Intel i5或同等性能AMD处理器 |
| 内存 | 4 GB RAM | 8 GB RAM |
| 显卡 | 集成显卡，支持DirectX 11 | NVIDIA GeForce GTX 1050或同等性能AMD显卡 |
| 存储 | 2 GB可用空间 | 5 GB可用空间 |
| 分辨率 | 1280x720 | 1920x1080 |

#### 移动端（预留）

| 配置项 | 最低配置 | 推荐配置 |
|--------|----------|----------|
| 操作系统 | Android 8.0或iOS 13.0 | Android 10.0或iOS 15.0 |
| 处理器 | 骁龙660或A11 | 骁龙865或A14 |
| 内存 | 4 GB RAM | 6 GB RAM |
| 存储 | 2 GB可用空间 | 5 GB可用空间 |
| 分辨率 | 720x1280 | 1080x1920 |

## 三、项目结构

```
KingOfStreetStall/
├── Assets/                    # Unity资源文件夹
│   ├── Animation/            # 动画系统脚本和资源
│   ├── Audio/                # 音效系统脚本和资源
│   ├── Core/                 # 核心框架层脚本
│   ├── Data/                 # 数据层脚本和配置文件
│   ├── Input/                # 输入系统脚本
│   ├── Resources/            # 游戏资源（图片、音效等）
│   │   ├── pngs/            # 图片资源
│   │   └── Sounds/          # 音效资源
│   ├── Scenes/               # Unity场景文件
│   ├── Scripts/              # 游戏脚本
│   ├── Systems/              # 游戏逻辑层脚本
│   │   ├── BusinessSystem/   # 经营系统
│   │   ├── CookingSystem/    # 烹饪系统
│   │   ├── CustomerSystem/   # 顾客系统
│   │   ├── DragControlSystem/ # 拖拽控制系统
│   │   ├── EvaluationSystem/  # 评价系统
│   │   ├── IngredientSystem/  # 食材系统
│   │   └── ToolSystem/        # 厨具系统
│   ├── Tests/                # 测试脚本
│   └── UI/                   # UI系统脚本和资源
├── Packages/                 # Unity包管理
├── ProjectSettings/          # Unity项目设置
├── UserSettings/             # Unity用户设置
├── GameDesignDocument.md     # 游戏设计文档
├── DetailedRequirementsDocument.md # 详细需求文档
├── GameArchitectureDocument.md # 架构文档
├── AIDevProgressDocument.md  # AI开发进度文档
├── AIToDoListDocument.md     # 待办清单文档
└── GameFlowDocument.md       # 游戏流程文档
```

## 四、开发环境部署

### 1. Unity安装

1. 访问Unity官网（https://unity3d.com/）下载Unity Hub
2. 安装Unity Hub并登录Unity账号
3. 在Unity Hub中点击"Installs"标签页，然后点击"Add"
4. 选择Unity 2022.3.46f1c1版本进行安装
5. 在安装选项中，确保勾选以下组件：
   - Microsoft Visual Studio Community 2019/2022
   - Windows Build Support
   - Android Build Support（如需移动端构建）
   - iOS Build Support（如需移动端构建）
6. 等待安装完成

### 2. 项目导入

1. 打开Unity Hub
2. 点击"Projects"标签页，然后点击"Add"
3. 浏览到项目路径（e:\UnityWorkspace\KingOfStreetStall）并选择该文件夹
4. 点击"Add Project"将项目添加到Unity Hub
5. 点击项目名称打开项目
6. Unity会自动导入项目资源和设置，等待导入完成

### 3. 开发工具配置

#### Visual Studio配置

1. 打开Unity项目
2. 点击"Edit" → "Preferences" → "External Tools"
3. 在"External Script Editor"下拉菜单中选择"Visual Studio 2019/2022"
4. 确保勾选"Editor Attaching"选项
5. 点击"Apply"保存设置

#### Git配置

1. 确保已安装Git
2. 打开命令行工具，导航到项目路径
3. 运行`git status`检查Git仓库状态
4. 确保所有重要文件都已添加到Git（通过`.gitignore`文件排除不必要的文件）

## 五、游戏构建与部署

### 1. PC端构建

#### 构建步骤

1. 打开Unity项目
2. 点击"File" → "Build Settings"
3. 在"Platform"列表中选择"PC, Mac & Linux Standalone"
4. 点击"Switch Platform"（如果尚未切换）
5. 在"Target Platform"下拉菜单中选择"Windows"
6. 在"Architecture"下拉菜单中选择"x86_64"
7. 点击"Player Settings"进行构建配置：
   - 在"Player"选项卡中：
     - 设置"Product Name"为"街头美食王"
     - 设置"Company Name"为您的公司名称
     - 设置"Version"为游戏版本号
     - 在"Resolution and Presentation"中：
       - 设置"Default Screen Width"为1280
       - 设置"Default Screen Height"为720
       - 勾选"Fullscreen Mode"为"Windowed"
   - 在"Publishing Settings"中：
     - 勾选"Create Visual Studio Solution"（如需）
8. 点击"Build Settings"窗口中的"Add Open Scenes"添加当前打开的场景
9. 点击"Build"按钮
10. 选择构建输出目录（建议创建一个"Builds"文件夹）
11. 等待构建完成

#### 部署步骤

1. 将构建输出文件夹（包含游戏可执行文件和相关资源）复制到目标计算机
2. 确保目标计算机满足运行环境要求
3. 双击游戏可执行文件（街头美食王.exe）启动游戏

### 2. 移动端构建（预留）

#### Android构建

1. 打开Unity项目
2. 点击"File" → "Build Settings"
3. 在"Platform"列表中选择"Android"
4. 点击"Switch Platform"（如果尚未切换）
5. 点击"Player Settings"进行构建配置：
   - 设置"Product Name"、"Company Name"和"Version"
   - 在"Other Settings"中：
     - 设置"Minimum API Level"为Android 8.0
     - 设置"Target API Level"为最新稳定版
     - 设置"Scripting Backend"为"IL2CPP"
   - 在"Publishing Settings"中：
     - 设置"Keystore"和"Key Alias"用于签名
6. 连接Android设备到计算机，启用USB调试
7. 点击"Build and Run"按钮，选择输出APK文件路径
8. Unity会自动构建APK并安装到设备上

#### iOS构建

1. 打开Unity项目
2. 点击"File" → "Build Settings"
3. 在"Platform"列表中选择"iOS"
4. 点击"Switch Platform"（如果尚未切换）
5. 点击"Player Settings"进行构建配置：
   - 设置"Product Name"、"Company Name"和"Version"
   - 在"Other Settings"中：
     - 设置"Minimum iOS Version"为13.0
   - 在"Publishing Settings"中：
     - 设置"Team ID"和其他必要的证书信息
6. 点击"Build"按钮，选择输出Xcode项目路径
7. 在Mac计算机上打开生成的Xcode项目
8. 配置Xcode项目的签名和其他设置
9. 连接iOS设备到Mac，选择设备作为运行目标
10. 点击Xcode的"Run"按钮，构建并安装到设备上

## 六、游戏启动与运行

### 1. 从Unity编辑器启动

1. 打开Unity项目
2. 在"Project"窗口中导航到"Assets/Scenes"文件夹
3. 双击主场景文件（通常是"MainMenu.unity"）打开场景
4. 点击Unity编辑器顶部的播放按钮（▶）启动游戏
5. 游戏将在编辑器的Game视图中运行
6. 点击播放按钮（⏹）停止游戏

### 2. 从可执行文件启动

#### PC端

1. 导航到游戏构建输出目录
2. 双击"街头美食王.exe"文件
3. 游戏启动，显示主菜单
4. 点击"开始游戏"或"加载游戏"开始游戏

#### 移动端

1. 在设备主屏幕上找到游戏图标
2. 点击图标启动游戏
3. 游戏启动，显示主菜单
4. 点击"开始游戏"或"加载游戏"开始游戏

## 七、游戏测试

### 1. 单元测试

1. 打开Unity项目
2. 点击"Window" → "General" → "Test Runner"
3. 在Test Runner窗口中，选择"Play Mode"或"Edit Mode"
4. 点击"Run All"运行所有测试
5. 查看测试结果，确保所有测试通过
6. 如果有测试失败，查看错误信息并修复问题

### 2. 集成测试

1. 从Unity编辑器或可执行文件启动游戏
2. 按照"GameFlowDocument.md"中的游戏流程进行测试：
   - 测试游戏启动和主菜单功能
   - 测试每日游戏流程（采购、准备、营业、结算）
   - 测试烹饪操作（拖拽食材、烹饪处理、上菜）
   - 测试经营管理（升级、经济系统）
   - 测试存档和加载功能
3. 记录测试过程中发现的问题
4. 修复问题并重新测试

### 3. 性能测试

1. 从Unity编辑器启动游戏
2. 点击"Window" → "Analysis" → "Profiler"
3. 点击Profiler窗口中的"Record"按钮开始记录性能数据
4. 进行各种游戏操作，特别是高负载操作（如多个顾客同时生成、复杂烹饪操作）
5. 查看性能数据，重点关注：
   - CPU使用率
   - 内存使用情况
   - GPU使用率
   - 帧率（FPS）
6. 识别性能瓶颈并进行优化
7. 重复测试，确保优化效果

## 八、常见问题与解决方案

| 问题 | 可能原因 | 解决方案 |
|------|----------|----------|
| Unity编辑器无法打开项目 | Unity版本不匹配 | 确保使用Unity 2022.3.46f1c1版本 |
| 游戏构建失败 | 缺少必要的资源或配置错误 | 检查构建日志，修复错误配置或缺失资源 |
| 游戏启动后黑屏 | 场景加载失败或资源缺失 | 检查场景配置，确保所有必要资源已正确添加 |
| 游戏运行卡顿 | 性能问题 | 使用Profiler分析性能，优化代码和资源 |
| 烹饪操作无响应 | 拖拽系统或烹饪系统错误 | 检查拖拽控制系统和烹饪系统代码，修复逻辑错误 |
| 存档失败 | 文件权限问题或代码错误 | 检查存档系统代码，确保有足够的文件写入权限 |
| 音效不播放 | 音效系统配置错误或资源缺失 | 检查音效系统代码，确保音效资源正确加载 |

## 九、维护与更新

### 1. 代码维护

- 遵循C#命名规范和代码风格
- 定期更新文档，确保与代码一致
- 使用Git进行版本控制，定期提交代码
- 编写单元测试，确保代码质量

### 2. 资源更新

- 按照统一的资源命名和格式规范添加新资源
- 将资源添加到正确的Resources文件夹中
- 更新资源配置文件
- 测试新资源在游戏中的表现

### 3. 版本更新

- 每次更新前备份当前版本
- 更新版本号
- 记录更新内容和修复的问题
- 进行全面测试，确保新功能正常工作且不破坏现有功能
- 发布更新说明

## 十、开发团队协作

### 1. 代码协作

- 使用Git进行版本控制
- 遵循Git工作流（如Git Flow）
- 定期拉取和推送代码
- 提交代码前进行本地测试
- 编写清晰的提交信息

### 2. 资源协作

- 建立统一的资源命名和格式规范
- 使用资源管理工具（如Unity Asset Store或自定义工具）管理资源
- 定期更新资源库
- 确保资源的版权和许可合法

### 3. 文档协作

- 使用Markdown格式编写文档
- 定期更新文档，确保与代码和设计一致
- 存储文档在项目根目录，便于访问
- 建立文档审查机制

## 十一、安全注意事项

1. **数据安全**：
   - 确保游戏存档文件的安全性，防止被篡改
   - 如需联网功能，使用安全的网络通信协议

2. **资源安全**：
   - 保护游戏资源的版权，防止被盗用
   - 考虑使用资源加密技术保护重要资源

3. **代码安全**：
   - 防止代码被反编译和篡改
   - 使用代码混淆技术保护核心算法

4. **用户隐私**：
   - 如需收集用户数据，遵循相关隐私法规
   - 明确告知用户数据收集和使用方式

## 十二、总结

本部署启动文档详细描述了《街头美食王》游戏的开发环境配置、项目结构、构建部署流程、游戏启动运行、测试方法以及常见问题解决方案。通过遵循本文档的指导，可以确保游戏项目的顺利开发、构建和部署，同时为后续的维护和更新提供了参考。

开发团队应严格遵循文档中的规范和流程，确保代码质量和游戏性能，为玩家提供良好的游戏体验。