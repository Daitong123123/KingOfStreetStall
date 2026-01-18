# 街头美食王 - 游戏验证文档

## 1. 验证目标

本文档旨在指导如何搭建一个基本的游戏验证场景，用于验证街头美食王游戏的核心流程：
- 游戏启动后能正常显示主菜单
- 点击开始游戏后能进入游戏界面
- 游戏状态能正确切换
- 各系统能正常协同工作

## 2. 场景搭建要求

### 2.1 必要的Manager对象

| Manager名称 | 用途 | 状态 |
| --- | --- | --- |
| GameManager | 游戏核心管理器，负责全局状态管理 | 必须 |
| EventManager | 事件驱动的通信系统 | 必须 |
| UIManager | UI管理器，负责面板的显示和隐藏 | 必须 |
| TimeManager | 时间系统，管理游戏内时间 | 必须 |
| BusinessManager | 经营系统，管理摊位经营和经济逻辑 | 必须 |
| EconomySystem | 经济系统，管理金币和收支 | 必须 |
| CustomerManager | 顾客系统，管理顾客生成和行为 | 可选 |
| CookingManager | 烹饪系统，管理食材和烹饪操作 | 可选 |
| IngredientManager | 食材系统，管理食材生成和属性 | 可选 |
| ToolManager | 厨具系统，管理厨具的使用和升级 | 可选 |

### 2.2 必要的UI面板

| 面板名称 | 用途 | 状态 |
| --- | --- | --- |
| MainMenuPanel | 主菜单，包含开始游戏、加载游戏、设置等按钮 | 必须 |
| GamePanel | 游戏界面，显示金币、时间、顾客队列等信息 | 必须 |
| SettingsPanel | 设置面板，用于游戏设置 | 可选 |
| SettlementPanel | 结算面板，显示每日收入和支出 | 可选 |
| ShopPanel | 商店面板，用于购买食材和工具 | 可选 |
| UpgradePanel | 升级面板，用于升级摊位和工具 | 可选 |

### 2.3 最少资源素材

| 资源类型 | 数量 | 用途 | 备注 |
| --- | --- | --- | --- |
| UI Canvas | 1 | 承载所有UI元素 | 使用Unity默认Canvas |
| Button | 3 | 开始游戏、加载游戏、设置按钮 | 使用Unity默认Button |
| Text | 3 | 金币、时间、顾客队列显示 | 使用Unity默认Text |
| Panel | 2 | 主菜单面板、游戏面板 | 使用Unity默认Panel |
| 摊位模型 | 1 | 游戏中的摊位对象 | 可使用简单的3D模型或2D精灵 |
| 顾客模型 | 1 | 游戏中的顾客对象 | 可使用简单的3D模型或2D精灵 |
| 食材模型 | 1 | 游戏中的食材对象 | 可使用简单的3D模型或2D精灵 |

## 3. 场景搭建步骤

### 3.1 场景创建与设置

1. **创建验证场景**
   - 打开Unity编辑器
   - 选择`File > New Scene`创建新场景
   - 选择`File > Save Scene`保存场景为`GameVerificationScene.unity`

2. **设置场景基本环境**
   - 添加一个`Directional Light`到场景中，确保场景有基本光照
   - 设置`Main Camera`的位置和旋转，确保能看到整个游戏区域
   - 添加一个`Plane`作为地面，设置合适的大小和位置

### 3.2 添加Manager对象

1. **创建Manager容器**
   - 在Hierarchy窗口中创建一个空GameObject，命名为`Managers`

2. **添加必要的Manager组件**
   - 选择`Managers`对象，点击`Add Component`
   - 添加以下组件：
     - `GameManager`
     - `EventManager`
     - `UIManager`
     - `TimeManager`
     - `BusinessManager`
     - `EconomySystem`
   - （可选）添加其他系统Manager组件

### 3.3 添加UI Canvas和面板

1. **创建UI Canvas**
   - 在Hierarchy窗口中创建一个UI Canvas对象，命名为`UICanvas`
   - 设置Canvas的Render Mode为`Screen Space - Overlay`
   - 添加一个`Event System`到场景中

2. **创建MainMenuPanel**
   - 在Canvas下创建一个UI Panel，命名为`MainMenuPanel`
   - 添加以下UI元素：
     - `Text`对象，命名为`TitleText`，设置文本为"街头美食王"，调整字体大小和位置
     - `Button`对象，命名为`StartGameButton`，设置文本为"开始游戏"
     - `Button`对象，命名为`LoadGameButton`，设置文本为"加载游戏"
     - `Button`对象，命名为`SettingsButton`，设置文本为"设置"
   - 选择`MainMenuPanel`，点击`Add Component`，添加`MainMenuPanel`脚本

3. **创建GamePanel**
   - 在Canvas下创建一个UI Panel，命名为`GamePanel`
   - 添加以下UI元素：
     - `Text`对象，命名为`GoldText`，设置文本为"金币: 0"，调整位置
     - `Text`对象，命名为`TimeText`，设置文本为"时间: 00:00"，调整位置
     - `Text`对象，命名为`CustomerQueueText`，设置文本为"顾客队列: 0"，调整位置
     - `Button`对象，命名为`PauseButton`，设置文本为"暂停"
   - 选择`GamePanel`，点击`Add Component`，添加`GamePanel`脚本
   - 将对应的UI元素拖拽到GamePanel脚本的Inspector面板中：
     - `GoldText`拖拽到`_goldText`字段
     - `TimeText`拖拽到`_timeText`字段
     - `CustomerQueueText`拖拽到`_customerQueueText`字段
     - `PauseButton`拖拽到`_pauseButton`字段

4. **创建其他可选面板**
   - 按照同样的方法创建`SettingsPanel`、`SettlementPanel`等可选面板
   - 确保每个面板都添加了对应的脚本组件

### 3.4 添加基本游戏对象

1. **创建摊位对象**
   - 在Hierarchy窗口中创建一个空GameObject，命名为`Stall`
   - 添加一个简单的3D模型或2D精灵作为摊位的外观
   - 设置合适的位置和缩放

2. **创建顾客对象（可选）**
   - 在Hierarchy窗口中创建一个空GameObject，命名为`Customer`
   - 添加一个简单的3D模型或2D精灵作为顾客的外观
   - 添加`Customer`组件

3. **创建食材对象（可选）**
   - 在Hierarchy窗口中创建一个空GameObject，命名为`Ingredient`
   - 添加一个简单的3D模型或2D精灵作为食材的外观
   - 添加`Ingredient`组件

### 3.5 配置面板显示顺序

1. **设置默认显示的面板**
   - 选择`MainMenuPanel`，在Inspector面板中勾选`Is Active By Default`选项
   - 选择`GamePanel`和其他面板，取消勾选`Is Active By Default`选项

2. **配置UIManager**
   - 确保UIManager组件已添加到Managers对象上
   - UIManager会自动识别并管理所有UIPanel组件

## 4. 游戏验证流程

### 4.1 启动验证

1. **启动游戏**
   - 点击Unity编辑器的Play按钮
   - 观察游戏启动过程，确保没有报错

2. **验证主菜单显示**
   - 确认主菜单面板正常显示
   - 检查"开始游戏"、"加载游戏"、"设置"按钮是否可见且可点击
   - 检查游戏标题是否正确显示

### 4.2 开始游戏流程验证

1. **点击开始游戏按钮**
   - 点击主菜单的"开始游戏"按钮
   - 观察控制台输出，确认`MainMenuPanel: OnStartGame clicked`日志
   - 确认游戏状态变化日志：`Game state changed from MainMenu to GamePlaying`

2. **验证游戏界面显示**
   - 确认主菜单面板隐藏，游戏面板显示
   - 检查游戏面板中的金币、时间、顾客队列文本是否正常显示
   - 检查暂停按钮是否可见且可点击

3. **验证游戏状态切换**
   - 观察GameManager的CurrentState是否为GamePlaying
   - 观察EventManager是否触发了GameStateChangedEvent事件
   - 观察各系统是否正确响应游戏状态变化

### 4.3 游戏进行中验证

1. **验证时间系统**
   - 观察游戏时间是否正常流逝
   - 检查TimeManager是否触发了TimeChangedEvent事件
   - 确认游戏面板中的时间显示是否更新

2. **验证经济系统**
   - 观察初始金币数量是否正确
   - 确认EconomySystem的CurrentBalance是否为初始值
   - （可选）模拟顾客支付，验证金币数量是否增加

3. **验证事件系统**
   - 观察EventManager的事件触发情况
   - 确认各系统能正确订阅和处理事件
   - （可选）使用EventManager的Debug方法查看当前注册的事件类型和监听器数量

### 4.4 游戏结束验证

1. **验证暂停功能**
   - 点击游戏面板的"暂停"按钮
   - 观察控制台输出，确认游戏状态变化日志：`Game state changed from GamePlaying to Paused`
   - 验证游戏时间是否暂停

2. **验证游戏流程测试脚本**
   - 在Inspector面板中，将`GameFlowTest`脚本添加到任意GameObject上
   - 点击Play按钮启动游戏
   - 观察控制台输出，确认游戏流程测试正常执行
   - 检查测试结果日志，确认所有测试步骤都通过

## 5. 常见问题排查

### 5.1 主菜单不显示

**可能原因：**
- MainMenuPanel的`Is Active By Default`选项未勾选
- UIManager未正确初始化
- MainMenuPanel脚本未正确添加

**解决方案：**
- 检查MainMenuPanel的Inspector面板，确保`Is Active By Default`选项已勾选
- 确认Managers对象已添加UIManager组件
- 确认MainMenuPanel对象已添加MainMenuPanel脚本

### 5.2 点击开始游戏无反应

**可能原因：**
- StartGameButton的OnClick事件未正确绑定
- GameManager未正确初始化
- EventManager未正确初始化

**解决方案：**
- 检查StartGameButton的OnClick事件，确保已绑定到MainMenuPanel的OnStartGame方法
- 确认Managers对象已添加GameManager组件
- 确认Managers对象已添加EventManager组件

### 5.3 游戏面板不显示

**可能原因：**
- GamePanel的`Is Active By Default`选项未取消勾选
- UIManager未正确管理面板显示
- GameStateChangedEvent事件未被正确处理

**解决方案：**
- 检查GamePanel的Inspector面板，确保`Is Active By Default`选项已取消勾选
- 检查UIManager的代码，确认它能正确响应GameStateChangedEvent事件
- 观察控制台输出，确认GameStateChangedEvent事件是否被触发

### 5.4 测试脚本报错

**可能原因：**
- GameFlowTest脚本未正确添加
- 缺少必要的Manager组件
- 事件监听器注册失败

**解决方案：**
- 确认GameFlowTest脚本已添加到场景中的GameObject上
- 检查Managers对象是否添加了所有必要的Manager组件
- 观察控制台输出，确认事件监听器是否成功注册

## 6. 验证结果记录

| 验证项 | 预期结果 | 实际结果 | 状态 | 备注 |
| --- | --- | --- | --- | --- |
| 游戏启动 | 无报错，主菜单显示 | | | |
| 主菜单面板 | 正确显示标题和按钮 | | | |
| 开始游戏按钮 | 点击后切换到游戏状态 | | | |
| 游戏面板 | 正确显示金币、时间、顾客队列 | | | |
| 游戏状态切换 | 从MainMenu到GamePlaying | | | |
| 事件触发 | GameStateChangedEvent事件被触发 | | | |
| 时间系统 | 游戏时间正常流逝 | | | |
| 经济系统 | 金币数量正确显示 | | | |
| 测试脚本 | 游戏流程测试通过 | | | |

## 7. 后续优化建议

1. **添加更多游戏对象**
   - 添加更多的顾客、食材和厨具模型
   - 实现基本的顾客生成和订单系统
   - 实现基本的烹饪操作和食材处理

2. **完善UI面板**
   - 添加更多的UI元素和交互功能
   - 实现商店、升级和结算面板的功能
   - 添加音效和动画效果

3. **优化测试脚本**
   - 添加更多的测试用例
   - 实现自动化测试
   - 添加性能测试和压力测试

4. **完善游戏机制**
   - 实现完整的每日流程系统
   - 实现顾客情绪和评价系统
   - 实现食材新鲜度和变质机制

## 8. 结论

通过本验证文档的指导，您可以搭建一个基本的游戏验证场景，用于验证街头美食王游戏的核心流程。验证完成后，您可以根据实际需求进一步完善游戏功能和内容。

**验证成功的标志：**
- 游戏能正常启动并显示主菜单
- 点击开始游戏按钮能进入游戏界面
- 游戏状态能正确切换
- 各系统能正常协同工作
- 游戏流程测试脚本能正常执行并通过所有测试步骤

祝您验证顺利！