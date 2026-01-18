# 街头小摊之王 - 游戏系统设计文档

## 1. 核心模块架构设计

### 1.1 模块划分

| 模块名称 | 主要职责 | 核心类/脚本 | 依赖关系 |
|---------|---------|------------|---------|
| **GameCore** | 游戏核心框架，管理全局状态 | GameManager, EventManager, SaveManager | 无依赖，被所有模块依赖 |
| **FoodSystem** | 食材、烹饪、食谱管理 | FoodBase, Ingredient, RecipeManager | 依赖GameCore |
| **CookingSystem** | 烹饪操作、工具管理 | ToolBase, CookingOperation, OperationManager | 依赖FoodSystem, GameCore |
| **CustomerSystem** | 顾客生成、订单管理 | Customer, Order, OrderManager | 依赖FoodSystem, GameCore |
| **BusinessSystem** | 经营管理、金钱系统 | BusinessManager, MoneySystem | 依赖GameCore, CustomerSystem |
| **VehicleSystem** | 小摊车、载重管理 | Vehicle, VehicleManager, LoadSystem | 依赖GameCore, FoodSystem |
| **TimeSystem** | 游戏时间、日期管理 | TimeManager, DayNightCycle | 依赖GameCore |
| **MapSystem** | 地图、场所、探索系统 | MapManager, Location, ExplorationSystem | 依赖GameCore |
| **UISystem** | UI界面、交互管理 | UIManager, MenuSystem, HUD | 依赖所有模块，单向依赖 |
| **DataSystem** | 数据持久化、配置管理 | DataManager, ConfigLoader | 依赖GameCore |

### 1.2 模块间通信机制
- 采用事件驱动架构，通过`EventManager`实现模块间通信
- 核心数据通过单例管理器访问
- 禁止模块间直接依赖，所有通信通过事件或共享数据接口

## 2. 详细需求分解

### 2.1 主界面与交互系统

| 需求ID | 需求描述 | 美术资源 | 功能性脚本 | 依赖关系 |
|-------|---------|---------|------------|---------|
| UI-001 | 主桌布背景显示 | 桌布Sprite | MainSceneManager | GameCore |
| UI-002 | 厨具摆放系统 | 各种厨具Sprite, 动画 | ToolPlacer, ToolInteraction | CookingSystem |
| UI-003 | 拖拽交互系统 | 无特定资源，依赖现有Sprite | DraggableItem, DragManager | UISystem |
| UI-004 | 操作选择UI | 按钮Sprite, 文字 | OperationSelector, ButtonManager | CookingSystem, UISystem |
| UI-005 | 手机界面系统 | 手机UI面板, 图标 | PhoneUI, PhoneManager | UISystem |
| UI-006 | 物品悬浮信息 | 信息面板UI | HoverInfoSystem | UISystem, FoodSystem |

### 2.2 顾客与订单系统

| 需求ID | 需求描述 | 美术资源 | 功能性脚本 | 依赖关系 |
|-------|---------|---------|------------|---------|
| CS-001 | 顾客生成系统 | 多个顾客Sprite, 动画 | CustomerSpawner, CustomerAnimator | CustomerSystem |
| CS-002 | 订单显示系统 | 订单UI面板, 食物图标 | OrderDisplay, OrderUI | CustomerSystem, UISystem |
| CS-003 | 排队系统 | 排队指示器UI | QueueManager, QueueDisplay | CustomerSystem, UISystem |
| CS-004 | 顾客满意度系统 | 表情图标, 评分UI | SatisfactionSystem | CustomerSystem |
| CS-005 | 上菜顺序管理 | 无特定资源 | ServingManager | CustomerSystem |
| CS-006 | 支付与评价系统 | 金币动画, 评价UI | PaymentSystem, FeedbackSystem | BusinessSystem, CustomerSystem |

### 2.3 沙盒式做菜系统

| 需求ID | 需求描述 | 美术资源 | 功能性脚本 | 依赖关系 |
|-------|---------|---------|------------|---------|
| CO-001 | 食材状态转换系统 | 不同状态食材Sprite | FoodStateManager, StateTransition | FoodSystem |
| CO-002 | 多操作支持系统 | 操作图标, 音效 | CookingOperation, OperationProcessor | CookingSystem |
| CO-003 | 调料影响系统 | 调料瓶Sprite, 效果粒子 | SeasoningSystem, EffectManager | CookingSystem, FoodSystem |
| CO-004 | 组合烹饪系统 | 组合效果图标 | CombinationSystem | CookingSystem |
| CO-005 | 操作反馈系统 | 操作音效, 粒子效果 | FeedbackSystem | UISystem, CookingSystem |
| CO-006 | 烹饪时间系统 | 倒计时UI | CookingTimer | CookingSystem, TimeSystem |

### 2.4 食谱与食材系统

| 需求ID | 需求描述 | 美术资源 | 功能性脚本 | 依赖关系 |
|-------|---------|---------|------------|---------|
| FS-001 | 食材属性系统 | 食材Sprite, 图标 | Ingredient, IngredientManager | FoodSystem |
| FS-002 | 食谱解锁系统 | 食谱卡片UI, 解锁动画 | RecipeManager, RecipeUnlocker | FoodSystem, BusinessSystem |
| FS-003 | 食谱查询系统 | 食谱书UI | RecipeBook, RecipeDisplay | UISystem, FoodSystem |
| FS-004 | 食材重量系统 | 无特定资源 | WeightSystem | FoodSystem, VehicleSystem |
| FS-005 | 食材获取系统 | 商店UI, 钓鱼系统UI | IngredientAcquisition, ShopSystem | MapSystem, BusinessSystem |
| FS-006 | 新鲜度系统 | 新鲜度指示器 | FreshnessSystem | FoodSystem, TimeSystem |

### 2.5 小摊车与载重系统

| 需求ID | 需求描述 | 美术资源 | 功能性脚本 | 依赖关系 |
|-------|---------|---------|------------|---------|
| VS-001 | 小摊车购买系统 | 多种小摊车Sprite, 商店UI | VehicleShop, VehicleUnlocker | BusinessSystem, MapSystem |
| VS-002 | 载重计算系统 | 载重指示器UI | LoadCalculator, WeightSystem | VehicleSystem, FoodSystem |
| VS-003 | 厨具搭载系统 | 厨具安装UI | EquipmentManager | VehicleSystem, CookingSystem |
| VS-004 | 车辆切换系统 | 车辆选择UI | VehicleSelector | UISystem, VehicleSystem |
| VS-005 | 车辆属性系统 | 车辆属性面板 | VehicleStats, StatsDisplay | VehicleSystem, UISystem |

### 2.6 时间与经营系统

| 需求ID | 需求描述 | 美术资源 | 功能性脚本 | 依赖关系 |
|-------|---------|---------|------------|---------|
| TS-001 | 游戏时间流逝 | 时钟UI, 日夜背景 | TimeManager, DayNightCycle | TimeSystem |
| TS-002 | 收摊系统 | 收摊按钮UI, 结算面板 | ClosingSystem, SettlementSystem | BusinessSystem, TimeSystem |
| TS-003 | 营业时间管理 | 时间范围指示器 | BusinessHoursManager | TimeSystem, BusinessSystem |
| TS-004 | 历史流水记录 | 折线图UI, 记录面板 | SalesHistory, ChartSystem | BusinessSystem, UISystem |
| TS-005 | 经营等级系统 | 等级UI, 升级动画 | LevelSystem, UpgradeManager | BusinessSystem |

### 2.7 地图与场所系统

| 需求ID | 需求描述 | 美术资源 | 功能性脚本 | 依赖关系 |
|-------|---------|---------|------------|---------|
| MS-001 | 世界地图系统 | 地图Sprite, 地点图标 | WorldMap, MapDisplay | MapSystem |
| MS-002 | 场所切换系统 | 场景切换动画 | SceneTransition, LocationManager | MapSystem, GameCore |
| MS-003 | 商店系统 | 商店UI, 商品图标 | ShopSystem, Merchant | MapSystem, BusinessSystem |
| MS-004 | 钓鱼系统 | 钓鱼UI, 鱼的Sprite | FishingSystem, FishManager | MapSystem, FoodSystem |
| MS-005 | 家系统 | 家场景, 交互物品 | HomeSystem, HomeInteraction | MapSystem |
| MS-006 | 场所交互系统 | 交互指示器, 对话UI | InteractionSystem, DialogueManager | MapSystem, UISystem |

### 2.8 UI与数据管理系统

| 需求ID | 需求描述 | 美术资源 | 功能性脚本 | 依赖关系 |
|-------|---------|---------|------------|---------|
| DS-001 | 数据持久化系统 | 无特定资源 | SaveManager, DataSerializer | GameCore |
| DS-002 | 配置文件管理 | 配置JSON文件 | ConfigLoader, DataManager | GameCore |
| DS-003 | 游戏设置系统 | 设置UI面板 | SettingsManager, OptionSystem | UISystem |
| DS-004 | 成就系统 | 成就UI, 成就图标 | AchievementSystem | GameCore, UISystem |
| DS-005 | 教程系统 | 教程UI, 指引箭头 | TutorialSystem, GuideManager | UISystem, GameCore |

## 3. 沙盒式做菜系统详细设计

### 3.1 食材状态模型

每个食材具有以下属性：
- **基础属性**：名称、ID、重量、基础价值、新鲜度
- **物理状态**：生/熟、固态/液态/气态、完整/切碎/搅拌
- **化学状态**：pH值、温度、湿度
- **调味状态**：盐度、甜度、辣度、酸度等

### 3.2 操作影响模型

| 操作类型 | 影响属性 | 所需工具 | 时间消耗 |
|---------|---------|---------|---------|
| 切 | 物理状态(完整→切碎) | 菜刀、砧板 | 1-3秒 |
| 搅拌 | 物理状态(固态→液态/混合) | 搅拌器、碗 | 2-4秒 |
| 煮 | 温度↑、熟度↑ | 锅、炉灶 | 5-10秒 |
| 煎 | 温度↑、熟度↑、色泽↑ | 平底锅、炉灶 | 3-7秒 |
| 炸 | 温度↑、熟度↑、酥脆度↑ | 炸锅、油 | 4-8秒 |
| 蒸 | 熟度↑、湿度↑ | 蒸笼、炉灶 | 6-12秒 |
| 烤 | 温度↑、熟度↑、色泽↑、干燥度↑ | 烤箱 | 8-15秒 |
| 调味 | 调味属性变化 | 调料瓶 | 0.5-1秒 |

### 3.3 组合规则

- 相同食材的不同状态可组合（如生肉+熟肉=混合肉）
- 不同食材可组合产生新菜品（如米饭+熟肉=盖饭）
- 调料可叠加影响（如盐+糖=甜咸味）
- 操作顺序影响最终结果（如肉先切后煮 vs 先煮后切）

### 3.4 食谱匹配机制

- 宽松匹配：只要最终状态符合食谱要求即可（如熟肉块+调料=红烧肉）
- 精确匹配：需要特定操作顺序和调料比例（如特定食谱要求先切后煮）
- 创意奖励：未在食谱中的组合可获得额外奖励

## 4. 美术资源需求清单

### 4.1 2D Sprite资源

| 资源类型 | 具体内容 | 数量 |
|---------|---------|------|
| **食材** | 生肉、生肉块、熟肉、熟肉块、番茄、番茄块、鸡蛋、鸡蛋液、米饭等 | 50+ |
| **厨具** | 菜刀、砧板、平底锅、锅、烤箱、蒸笼、炸锅、调料瓶等 | 20+ |
| **车辆** | 基础小摊车、升级小摊车、豪华小摊车等 | 10+ |
| **顾客** | 不同外观、表情的顾客 | 15+ |
| **UI元素** | 按钮、面板、图标、指示器等 | 100+ |
| **地图** | 世界地图、各场所背景 | 10+ |

### 4.2 动画资源

| 资源类型 | 具体内容 | 数量 |
|---------|---------|------|
| **食材动画** | 烹饪过程动画、状态转换动画 | 30+ |
| **厨具动画** | 操作动画、使用动画 | 20+ |
| **顾客动画** | 等待、开心、生气、离开动画 | 15+ |
| **UI动画** | 面板切换、按钮点击、数值变化 | 50+ |

### 4.3 音效资源

| 资源类型 | 具体内容 | 数量 |
|---------|---------|------|
| **操作音效** | 切菜声、炒菜声、油炸声、蒸饭声等 | 20+ |
| **环境音效** | 街头背景、商店背景、家庭背景等 | 10+ |
| **UI音效** | 按钮点击、提示音、成就解锁等 | 30+ |

## 5. 技术实现要点

### 5.1 扩展性设计

- **组件化架构**：所有功能通过组件实现，支持动态添加/移除
- **配置驱动**：所有游戏数据通过配置文件管理，无需修改代码即可扩展
- **事件系统**：模块间通过事件通信，支持热插拔
- **接口抽象**：核心功能定义接口，支持多种实现

### 5.2 性能优化

- **对象池**：频繁创建的对象（如食材、顾客）使用对象池
- **LOD系统**：远处对象使用低精度资源
- **异步加载**：场景和资源异步加载，避免卡顿
- **优化渲染**：使用批处理、图集等技术优化渲染性能

### 5.3 测试策略

- **单元测试**：核心逻辑进行单元测试
- **集成测试**：模块间交互进行集成测试
- **性能测试**：模拟大量顾客和食材场景测试性能
- **玩家测试**：邀请玩家测试游戏体验和平衡性

## 6. 开发优先级

### 6.1 第一阶段：核心玩法实现
1. GameCore框架搭建
2. 基本食材与烹饪系统
3. 简单顾客与订单系统
4. 主界面与基本交互
5. 数据保存系统

### 6.2 第二阶段：游戏深度扩展
1. 完整的沙盒式做菜系统
2. 小摊车与载重系统
3. 时间与经营系统
4. 地图与场所系统
5. 成就与教程系统

### 6.3 第三阶段：游戏体验优化
1. 音效与动画完善
2. 平衡调整与优化
3. 性能优化
4. 多语言支持
5. 发布前测试

## 7. 预期效果

- 高度自由的沙盒式烹饪体验
- 丰富的经营管理玩法
- 多样化的地图探索内容
- 流畅的游戏体验
- 良好的扩展性，支持后续内容更新

## 8. 风险评估

| 风险点 | 影响程度 | 应对措施 |
|-------|---------|---------|
| 沙盒系统复杂度高 | 中 | 分阶段实现，先基础后扩展 |
| 性能优化挑战大 | 高 | 早期就考虑性能问题，使用性能分析工具 |
| 内容制作量大 | 中 | 优先制作核心内容，后续逐步扩展 |
| 平衡性调整困难 | 中 | 建立数据驱动的平衡系统，支持快速调整 |

---

**文档版本**：v1.0  
**完成日期**：2026-01-17  
**设计人员**：AI助手