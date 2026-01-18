# 《街头美食王》UI面板使用指南

## 一、概述

本文档介绍如何在Unity项目中使用已实现的UI面板，包括面板的搭建、脚本挂载和调用方法。

## 二、UI面板列表

| 面板名称 | 脚本名称 | 用途 |
|----------|----------|------|
| 商店面板 | ShopPanel | 用于玩家购买食材和厨具 |
| 升级面板 | UpgradePanel | 用于玩家升级摊位和厨具 |
| 结算面板 | SettlementPanel | 显示每日营业结束后的收入、支出、利润等信息 |
| 设置面板 | SettingsPanel | 用于游戏设置，如音效、音乐音量调节等 |
| 操作选择UI | ActionSelectionUI | 用于玩家选择烹饪操作方式 |
| 物品悬浮信息 | ItemTooltipUI | 用于显示物品的详细信息 |

## 三、UI面板使用步骤

### 1. 准备工作

1. **创建Canvas**：在Unity场景中创建一个Canvas作为UI的根节点
2. **设置Canvas参数**：
   - Render Mode: Screen Space - Camera
   - UI Scale Mode: Scale With Screen Size
   - Reference Resolution: 1920 x 1080

### 2. 搭建UI面板

#### 2.1 面板基础结构

为每个UI面板创建一个空的GameObject作为面板根节点，并将其作为Canvas的子节点。

#### 2.2 挂载脚本组件

1. 选中面板根节点
2. 在Inspector面板中点击"Add Component"
3. 搜索并添加对应的脚本组件（如ShopPanel、UpgradePanel等）

#### 2.3 设置面板参数

在Inspector面板中设置脚本组件的参数：

| 面板名称 | 必要参数设置 |
|----------|--------------|
| 商店面板 | _closeButton、_ingredientListParent、_toolListParent、_goldText |
| 升级面板 | _closeButton、_stallUpgradeButton、_toolUpgradeButton、_upgradeItemListParent、_goldText、_upgradeInfoText |
| 结算面板 | _nextDayButton、_incomeText、_expenseText、_profitText、_reputationText、_dayText |
| 设置面板 | _closeButton、_musicVolumeSlider、_soundEffectVolumeSlider、_musicToggle、_soundEffectToggle |
| 操作选择UI | _actionButtonParent、_actionButtonPrefab |
| 物品悬浮信息 | _itemNameText、_itemDescriptionText、_itemPropertiesText |

### 3. 在游戏中调用UI面板

#### 3.1 使用UIManager调用面板

所有UI面板都通过UIManager进行管理，使用以下方法调用：

```csharp
// 打开面板
UIManager.Instance.OpenPanel("ShopPanel");

// 关闭面板
UIManager.Instance.ClosePanel("SettingsPanel");

// 更新面板数据
UIManager.Instance.UpdatePanel("SettlementPanel", settlementData);
```

#### 3.2 具体面板调用示例

##### 3.2.1 商店面板

```csharp
// 打开商店面板
UIManager.Instance.OpenPanel("ShopPanel");

// 更新金币显示
ShopPanel shopPanel = // 获取ShopPanel实例
shopPanel.UpdateGold(currentGold);

// 显示食材列表
List<object> ingredients = // 获取食材数据列表
shopPanel.DisplayIngredients(ingredients);

// 显示厨具列表
List<object> tools = // 获取厨具数据列表
shopPanel.DisplayTools(tools);
```

##### 3.2.2 升级面板

```csharp
// 打开升级面板
UIManager.Instance.OpenPanel("UpgradePanel");

// 更新金币显示
UpgradePanel upgradePanel = // 获取UpgradePanel实例
upgradePanel.UpdateGold(currentGold);

// 显示升级信息
upgradePanel.UpdateUpgradeInfo("摊位升级需要100金币");
```

##### 3.2.3 结算面板

```csharp
// 打开结算面板
UIManager.Instance.OpenPanel("SettlementPanel");

// 更新结算信息
SettlementPanel settlementPanel = // 获取SettlementPanel实例
settlementPanel.UpdateSettlementInfo(
    totalIncome,   // 总收入
    totalExpense,  // 总支出
    profit,        // 利润
    reputation,    // 声誉值
    currentDay     // 当前天数
);
```

##### 3.2.4 设置面板

```csharp
// 打开设置面板
UIManager.Instance.OpenPanel("SettingsPanel");

// 初始化设置
SettingsPanel settingsPanel = // 获取SettingsPanel实例
settingsPanel.InitializeSettings();
```

##### 3.2.5 操作选择UI

```csharp
// 获取操作选择UI实例
ActionSelectionUI actionSelectionUI = // 获取ActionSelectionUI实例

// 显示操作选择UI
List<string> availableActions = new List<string> { "cut", "fry", "stirfry", "boil" };
Vector3 showPosition = // 计算显示位置
actionSelectionUI.ShowActionSelection(
    showPosition,             // 显示位置
    availableActions,         // 可用操作列表
    OnActionSelectedCallback  // 操作选择回调
);

// 操作选择回调方法
private void OnActionSelectedCallback(string selectedAction)
{
    Debug.Log($"玩家选择了操作: {selectedAction}");
    // 处理选择的操作
}
```

##### 3.2.6 物品悬浮信息

```csharp
// 获取物品悬浮信息实例
ItemTooltipUI itemTooltipUI = // 获取ItemTooltipUI实例

// 创建物品数据
UI.ItemData itemData = new UI.ItemData();
itemData.Name = "番茄";
itemData.Description = "新鲜的番茄，适合烹饪";
itemData.Properties = new Dictionary<string, string>
{
    { "新鲜度", "100%" },
    { "类型", "蔬菜" },
    { "价格", "5" }
};

// 显示物品悬浮信息
Vector3 showPosition = // 计算显示位置
itemTooltipUI.ShowItemTooltip(showPosition, itemData);

// 隐藏物品悬浮信息
itemTooltipUI.HideItemTooltip();
```

## 四、UIManager调用机制

UIManager是UI系统的核心管理器，负责面板的注册、打开、关闭和更新。所有面板在Awake()方法中自动注册到UIManager中，然后通过UIManager的方法进行调用。

### UIManager核心方法

| 方法名 | 描述 | 参数 |
|--------|------|------|
| OpenPanel | 打开指定名称的面板 | panelName: 面板名称 |
| ClosePanel | 关闭指定名称的面板 | panelName: 面板名称 |
| UpdatePanel | 更新指定面板的数据 | panelName: 面板名称, data: 更新数据 |
| RegisterPanel | 注册面板到UIManager | panelName: 面板名称, panel: 面板实例 |
| UnregisterPanel | 从UIManager注销面板 | panelName: 面板名称 |
| CloseAllPanels | 关闭所有打开的面板 | 无 |

## 五、事件驱动机制

UI面板支持通过事件驱动机制自动响应游戏状态变化。例如，当游戏状态切换到结算状态时，UIManager会自动打开结算面板。

### 游戏状态与UI面板的对应关系

| 游戏状态 | 对应面板 |
|----------|----------|
| 主菜单 | MainMenuPanel |
| 游戏中 | GamePanel |
| 暂停 | PausePanel |
| 结算 | SettlementPanel |

## 六、注意事项

1. **面板命名**：确保面板的_name字段与UIManager中注册的名称一致
2. **组件引用**：确保所有必要的组件引用都已正确设置
3. **Canvas设置**：确保Canvas的设置正确，避免UI显示异常
4. **性能优化**：避免同时显示过多面板，及时关闭不需要的面板
5. **事件监听**：确保在面板销毁时移除事件监听，避免内存泄漏

## 七、示例场景

在项目中创建了一个示例场景`UISampleScene.unity`，演示了如何使用这些UI面板。您可以参考该场景了解具体的实现方式。

## 八、常见问题

### 1. 面板无法打开

**可能原因**：
- 面板未注册到UIManager
- 面板名称拼写错误
- 面板GameObject被销毁

**解决方案**：
- 检查面板的Awake()方法是否正确注册面板
- 检查面板名称是否与UIManager中调用的名称一致
- 检查面板GameObject是否存在

### 2. 面板显示异常

**可能原因**：
- Canvas设置不正确
- 面板的RectTransform设置错误
- 组件引用未设置

**解决方案**：
- 检查Canvas的Render Mode和UI Scale Mode设置
- 调整面板的RectTransform参数
- 检查面板的组件引用是否都已设置

### 3. 面板事件不响应

**可能原因**：
- 按钮事件未正确绑定
- 事件回调方法不存在
- 面板被其他UI遮挡

**解决方案**：
- 检查按钮的OnClick事件是否正确绑定
- 检查事件回调方法是否存在
- 调整面板的层级或遮挡关系

## 九、更新记录

| 日期 | 版本 | 更新内容 | 更新人 |
|------|------|----------|--------|
| 2026-01-18 | v1.0 | 初始版本，包含所有UI面板的使用指南 | AI助手 |

---

**注**：本文档将根据UI面板的更新和扩展不断完善。