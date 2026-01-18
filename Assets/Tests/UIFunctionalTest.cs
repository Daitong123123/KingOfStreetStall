using UnityEngine;
using UI;
using Core;
using System.Collections.Generic;

/// <summary>
/// UI功能测试脚本
/// 测试新开发的UI功能
/// </summary>
public class UIFunctionalTest : MonoBehaviour
{
    #region 测试字段
    private GameObject _shopPanelObj;
    private ShopPanel _shopPanel;
    private GameObject _upgradePanelObj;
    private UpgradePanel _upgradePanel;
    private GameObject _settlementPanelObj;
    private SettlementPanel _settlementPanel;
    private GameObject _settingsPanelObj;
    private SettingsPanel _settingsPanel;
    private GameObject _actionSelectionObj;
    private ActionSelectionUI _actionSelectionUI;
    private GameObject _itemTooltipObj;
    private ItemTooltipUI _itemTooltipUI;
    
    /// <summary>
    /// 测试结果日志
    /// </summary>
    private string _testResult = "UI功能测试结果：\n";
    #endregion

    #region 生命周期方法
    private void Start()
    {
        Debug.Log("开始测试UI功能...");
        
        // 初始化测试环境
        SetUp();
        
        // 执行测试
        RunTests();
        
        // 清理测试环境
        TearDown();
        
        // 显示测试结果
        Debug.Log(_testResult);
    }
    #endregion

    #region 测试环境设置与清理
    private void SetUp()
    {
        // 确保UI管理器已初始化
        if (UIManager.Instance == null)
        {
            GameObject uiManagerObj = new GameObject("UIManager");
            uiManagerObj.AddComponent<UIManager>();
        }
        
        // 确保事件管理器已初始化
        if (EventManager.Instance == null)
        {
            GameObject eventManagerObj = new GameObject("EventManager");
            eventManagerObj.AddComponent<EventManager>();
        }
        
        // 创建商店面板
        _shopPanelObj = new GameObject("ShopPanel");
        _shopPanel = _shopPanelObj.AddComponent<ShopPanel>();
        _shopPanelObj.AddComponent<CanvasGroup>();
        
        // 创建升级面板
        _upgradePanelObj = new GameObject("UpgradePanel");
        _upgradePanel = _upgradePanelObj.AddComponent<UpgradePanel>();
        _upgradePanelObj.AddComponent<CanvasGroup>();
        
        // 创建结算面板
        _settlementPanelObj = new GameObject("SettlementPanel");
        _settlementPanel = _settlementPanelObj.AddComponent<SettlementPanel>();
        _settlementPanelObj.AddComponent<CanvasGroup>();
        
        // 创建设置面板
        _settingsPanelObj = new GameObject("SettingsPanel");
        _settingsPanel = _settingsPanelObj.AddComponent<SettingsPanel>();
        _settingsPanelObj.AddComponent<CanvasGroup>();
        
        // 创建操作选择UI
        _actionSelectionObj = new GameObject("ActionSelectionUI");
        _actionSelectionUI = _actionSelectionObj.AddComponent<ActionSelectionUI>();
        _actionSelectionObj.AddComponent<CanvasGroup>();
        
        // 创建物品悬浮信息UI
        _itemTooltipObj = new GameObject("ItemTooltipUI");
        _itemTooltipUI = _itemTooltipObj.AddComponent<ItemTooltipUI>();
        _itemTooltipObj.AddComponent<CanvasGroup>();
    }
    
    private void TearDown()
    {
        // 销毁测试对象
        if (_shopPanelObj != null) Object.DestroyImmediate(_shopPanelObj);
        if (_upgradePanelObj != null) Object.DestroyImmediate(_upgradePanelObj);
        if (_settlementPanelObj != null) Object.DestroyImmediate(_settlementPanelObj);
        if (_settingsPanelObj != null) Object.DestroyImmediate(_settingsPanelObj);
        if (_actionSelectionObj != null) Object.DestroyImmediate(_actionSelectionObj);
        if (_itemTooltipObj != null) Object.DestroyImmediate(_itemTooltipObj);
    }
    #endregion

    #region 测试方法
    private void RunTests()
    {
        // 执行所有测试
        TestShopPanel();
        TestUpgradePanel();
        TestSettlementPanel();
        TestSettingsPanel();
        TestActionSelectionUI();
        TestItemTooltipUI();
    }
    
    /// <summary>
    /// 测试商店面板功能
    /// </summary>
    private void TestShopPanel()
    {
        try
        {
            // 测试面板注册
            UIManager.Instance.RegisterPanel("ShopPanel", _shopPanel);
            
            // 测试更新金币显示
            _shopPanel.UpdateGold(100);
            
            // 测试显示食材列表
            List<object> testIngredients = new List<object> { "番茄", "土豆", "青菜" };
            _shopPanel.DisplayIngredients(testIngredients);
            
            // 测试显示厨具列表
            List<object> testTools = new List<object> { "砧板", "菜刀", "锅" };
            _shopPanel.DisplayTools(testTools);
            
            _testResult += "✓ 商店面板功能测试通过\n";
        }
        catch (System.Exception e)
        {
            _testResult += $"✗ 商店面板功能测试失败 - {e.Message}\n";
        }
    }
    
    /// <summary>
    /// 测试升级面板功能
    /// </summary>
    private void TestUpgradePanel()
    {
        try
        {
            // 测试面板注册
            UIManager.Instance.RegisterPanel("UpgradePanel", _upgradePanel);
            
            // 测试更新金币显示
            _upgradePanel.UpdateGold(500);
            
            // 测试更新升级信息
            _upgradePanel.UpdateUpgradeInfo("测试升级信息");
            
            // 测试显示升级列表
            List<object> testUpgrades = new List<object> { "摊位升级", "厨具升级" };
            _upgradePanel.DisplayUpgradeItems(testUpgrades);
            
            _testResult += "✓ 升级面板功能测试通过\n";
        }
        catch (System.Exception e)
        {
            _testResult += $"✗ 升级面板功能测试失败 - {e.Message}\n";
        }
    }
    
    /// <summary>
    /// 测试结算面板功能
    /// </summary>
    private void TestSettlementPanel()
    {
        try
        {
            // 测试面板注册
            UIManager.Instance.RegisterPanel("SettlementPanel", _settlementPanel);
            
            // 测试更新结算信息
            _settlementPanel.UpdateSettlementInfo(1000, 300, 700, 5, 10);
            
            _testResult += "✓ 结算面板功能测试通过\n";
        }
        catch (System.Exception e)
        {
            _testResult += $"✗ 结算面板功能测试失败 - {e.Message}\n";
        }
    }
    
    /// <summary>
    /// 测试设置面板功能
    /// </summary>
    private void TestSettingsPanel()
    {
        try
        {
            // 测试面板注册
            UIManager.Instance.RegisterPanel("SettingsPanel", _settingsPanel);
            
            // 测试初始化设置
            _settingsPanel.InitializeSettings();
            
            // 测试获取当前设置
            float musicVolume, soundEffectVolume;
            bool isMusicEnabled, isSoundEffectEnabled;
            _settingsPanel.GetCurrentSettings(out musicVolume, out soundEffectVolume, out isMusicEnabled, out isSoundEffectEnabled);
            
            _testResult += "✓ 设置面板功能测试通过\n";
        }
        catch (System.Exception e)
        {
            _testResult += $"✗ 设置面板功能测试失败 - {e.Message}\n";
        }
    }
    
    /// <summary>
    /// 测试操作选择UI功能
    /// </summary>
    private void TestActionSelectionUI()
    {
        try
        {
            // 测试显示操作选择UI
            List<string> availableActions = new List<string> { "cut", "fry", "stirfry", "boil" };
            _actionSelectionUI.ShowActionSelection(Vector3.zero, availableActions, OnActionSelected);
            
            // 测试隐藏操作选择UI
            _actionSelectionUI.HideActionSelection();
            
            _testResult += "✓ 操作选择UI功能测试通过\n";
        }
        catch (System.Exception e)
        {
            _testResult += $"✗ 操作选择UI功能测试失败 - {e.Message}\n";
        }
    }
    
    /// <summary>
    /// 测试物品悬浮信息功能
    /// </summary>
    private void TestItemTooltipUI()
    {
        try
        {
            // 创建测试物品数据
            UI.ItemData testItemData = new UI.ItemData();
            testItemData.Name = "测试番茄";
            testItemData.Description = "这是一个测试用的番茄";
            testItemData.Properties = new Dictionary<string, string>
            {
                { "新鲜度", "100%" },
                { "类型", "蔬菜" },
                { "价格", "5" }
            };
            
            // 测试显示物品悬浮信息
            _itemTooltipUI.ShowItemTooltip(Vector3.zero, testItemData);
            
            // 测试更新悬浮信息位置
            _itemTooltipUI.UpdateTooltipPosition(new Vector3(100, 100, 0));
            
            // 测试隐藏物品悬浮信息
            _itemTooltipUI.HideItemTooltip();
            
            _testResult += "✓ 物品悬浮信息功能测试通过\n";
        }
        catch (System.Exception e)
        {
            _testResult += $"✗ 物品悬浮信息功能测试失败 - {e.Message}\n";
        }
    }
    #endregion

    #region 测试回调方法
    /// <summary>
    /// 操作选择回调
    /// </summary>
    /// <param name="action">选择的操作</param>
    private void OnActionSelected(string action)
    {
        Debug.Log($"测试操作选择：{action}");
    }
    #endregion
}
