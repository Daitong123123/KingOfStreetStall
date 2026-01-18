using System.Collections.Generic;
using UnityEngine;
using Core;
using Data;

namespace Systems.ToolSystem
{
    /// <summary>
    /// 厨具管理器
    /// 负责管理所有厨具实例，提供创建、查找和管理厨具的功能
    /// </summary>
    public class ToolManager : MonoBehaviour
    {
        #region 单例模式
        private static ToolManager _instance;
        public static ToolManager Instance
        {
            get
            {
                if (_instance == null)
                {
                    GameObject managerObj = new GameObject("ToolManager");
                    _instance = managerObj.AddComponent<ToolManager>();
                    DontDestroyOnLoad(managerObj);
                }
                return _instance;
            }
        }
        #endregion

        #region 字段和属性
        /// <summary>
        /// 厨具实例列表
        /// </summary>
        private List<Tool> _tools = new List<Tool>();
        
        /// <summary>
        /// 厨具工厂
        /// </summary>
        private ToolFactory _factory;
        
        /// <summary>
        /// 厨具等级系统
        /// </summary>
        private ToolLevelSystem _levelSystem;
        
        /// <summary>
        /// 当前场景中的厨具数量
        /// </summary>
        public int CurrentToolCount { get { return _tools.Count; } }
        #endregion

        #region 生命周期方法
        private void Awake()
        {
            // 确保单例唯一性
            if (_instance != null && _instance != this)
            {
                Destroy(gameObject);
                return;
            }
            
            _instance = this;
            DontDestroyOnLoad(gameObject);
            
            // 初始化组件
            InitializeComponents();
        }
        
        private void OnDestroy()
        {
            // 清理资源
            ClearAllTools();
        }
        #endregion

        #region 初始化方法
        /// <summary>
        /// 初始化组件
        /// </summary>
        private void InitializeComponents()
        {
            _factory = new ToolFactory();
            _levelSystem = new ToolLevelSystem();
            
            Debug.Log("ToolManager initialized with factory and level system");
        }
        
        /// <summary>
        /// 初始化厨具系统
        /// </summary>
        public void Initialize()
        {
            // 这里可以添加初始化逻辑，比如加载配置或预创建厨具
            Debug.Log("ToolSystem initialized");
        }
        #endregion

        #region 厨具管理
        /// <summary>
        /// 创建厨具实例
        /// </summary>
        /// <param name="toolId">厨具ID</param>
        /// <returns>创建的厨具实例</returns>
        public Tool CreateTool(string toolId)
        {
            Tool tool = _factory.CreateTool(toolId);
            if (tool != null)
            {
                _tools.Add(tool);
                
                // 触发厨具创建事件
                EventManager.Instance.TriggerEvent(new ToolCreatedEvent
                {
                    Tool = tool
                });
                
                Debug.Log($"Created tool: {toolId}, Total: {_tools.Count}");
            }
            return tool;
        }
        
        /// <summary>
        /// 从场景中移除厨具
        /// </summary>
        /// <param name="tool">要移除的厨具</param>
        public void RemoveTool(Tool tool)
        {
            if (tool != null && _tools.Contains(tool))
            {
                // 触发厨具移除事件
                EventManager.Instance.TriggerEvent(new ToolRemovedEvent
                {
                    Tool = tool
                });
                
                _tools.Remove(tool);
                
                // 销毁游戏对象
                Destroy(tool.gameObject);
                
                Debug.Log($"Removed tool: {tool.ToolId}, Total: {_tools.Count}");
            }
        }
        
        /// <summary>
        /// 清理所有厨具
        /// </summary>
        public void ClearAllTools()
        {
            for (int i = _tools.Count - 1; i >= 0; i--)
            {
                RemoveTool(_tools[i]);
            }
            
            Debug.Log("All tools cleared");
        }
        
        /// <summary>
        /// 查找场景中的所有厨具
        /// </summary>
        /// <returns>厨具列表</returns>
        public List<Tool> FindAllTools()
        {
            return new List<Tool>(_tools);
        }
        
        /// <summary>
        /// 根据ID查找厨具
        /// </summary>
        /// <param name="toolId">厨具ID</param>
        /// <returns>找到的厨具实例</returns>
        public Tool FindToolById(string toolId)
        {
            return _tools.Find(tool => tool.ToolId == toolId);
        }
        
        /// <summary>
        /// 根据类型查找厨具
        /// </summary>
        /// <typeparam name="T">厨具类型</typeparam>
        /// <returns>找到的厨具列表</returns>
        public List<T> FindToolsByType<T>() where T : Tool
        {
            List<T> result = new List<T>();
            foreach (Tool tool in _tools)
            {
                if (tool is T)
                {
                    result.Add(tool as T);
                }
            }
            return result;
        }
        
        /// <summary>
        /// 根据状态查找厨具
        /// </summary>
        /// <param name="state">厨具状态</param>
        /// <returns>找到的厨具列表</returns>
        public List<Tool> FindToolsByState(ToolState state)
        {
            List<Tool> result = new List<Tool>();
            foreach (Tool tool in _tools)
            {
                if (tool.CurrentState == state)
                {
                    result.Add(tool);
                }
            }
            return result;
        }
        
        /// <summary>
        /// 查找可用的厨具（空闲状态）
        /// </summary>
        /// <returns>可用的厨具列表</returns>
        public List<Tool> FindAvailableTools()
        {
            return FindToolsByState(ToolState.Idle);
        }
        #endregion

        #region 厨具等级系统方法
        /// <summary>
        /// 升级厨具
        /// </summary>
        /// <param name="tool">要升级的厨具</param>
        /// <returns>是否升级成功</returns>
        public bool UpgradeTool(Tool tool)
        {
            return _levelSystem.UpgradeTool(tool);
        }
        
        /// <summary>
        /// 获取厨具升级所需的资源
        /// </summary>
        /// <param name="tool">厨具</param>
        /// <returns>所需资源</returns>
        public ToolUpgradeCost GetToolUpgradeCost(Tool tool)
        {
            return _levelSystem.GetUpgradeCost(tool);
        }
        
        /// <summary>
        /// 检查厨具是否可以升级
        /// </summary>
        /// <param name="tool">厨具</param>
        /// <returns>是否可以升级</returns>
        public bool CanUpgradeTool(Tool tool)
        {
            return _levelSystem.CanUpgradeTool(tool);
        }
        #endregion
        
        #region 批量操作
        /// <summary>
        /// 批量创建厨具
        /// </summary>
        /// <param name="toolIds">厨具ID列表</param>
        /// <returns>创建的厨具列表</returns>
        public List<Tool> CreateTools(List<string> toolIds)
        {
            List<Tool> result = new List<Tool>();
            foreach (string toolId in toolIds)
            {
                Tool tool = CreateTool(toolId);
                if (tool != null)
                {
                    result.Add(tool);
                }
            }
            return result;
        }
        
        /// <summary>
        /// 批量移除厨具
        /// </summary>
        /// <param name="tools">要移除的厨具列表</param>
        public void RemoveTools(List<Tool> tools)
        {
            foreach (Tool tool in tools)
            {
                RemoveTool(tool);
            }
        }
        
        /// <summary>
        /// 批量升级厨具
        /// </summary>
        /// <param name="tools">要升级的厨具列表</param>
        /// <returns>升级成功的数量</returns>
        public int UpgradeTools(List<Tool> tools)
        {
            int successCount = 0;
            foreach (Tool tool in tools)
            {
                if (UpgradeTool(tool))
                {
                    successCount++;
                }
            }
            return successCount;
        }
        #endregion
        
        #region 工具方法
        /// <summary>
        /// 获取厨具的使用效率
        /// </summary>
        /// <param name="tool">厨具</param>
        /// <returns>效率百分比</returns>
        public float GetToolEfficiency(Tool tool)
        {
            return tool != null ? tool.CurrentEfficiency : 0f;
        }
        
        /// <summary>
        /// 检查厨具是否可以处理指定食材
        /// </summary>
        /// <param name="tool">厨具</param>
        /// <param name="ingredient">食材</param>
        /// <returns>是否可以处理</returns>
        public bool CanProcessIngredient(Tool tool, Systems.IngredientSystem.Ingredient ingredient)
        {
            return tool != null && tool.IsCompatibleWithIngredient(ingredient);
        }
        
        /// <summary>
        /// 检查厨具是否支持指定烹饪方式
        /// </summary>
        /// <param name="tool">厨具</param>
        /// <param name="cookingMethod">烹饪方式</param>
        /// <returns>是否支持</returns>
        public bool SupportsCookingMethod(Tool tool, string cookingMethod)
        {
            return tool != null && tool.SupportsCookingMethod(cookingMethod);
        }
        #endregion
    }
    
    #region 厨具工厂类
    /// <summary>
    /// 厨具工厂
    /// 负责创建厨具实例
    /// </summary>
    public class ToolFactory
    {
        /// <summary>
        /// 创建厨具实例
        /// </summary>
        /// <param name="toolId">厨具ID</param>
        /// <returns>创建的厨具实例</returns>
        public Tool CreateTool(string toolId)
        {
            // 加载厨具配置
            ToolConfig config = ConfigManager.Instance.GetToolConfig(toolId);
            if (config == null)
            {
                Debug.LogError($"Failed to create tool: Config not found for {toolId}");
                return null;
            }
            
            // 创建游戏对象
            GameObject toolObj = new GameObject(toolId);
            
            // 根据厨具类型创建相应的组件
            Tool tool = null;
            switch (config.ToolType)
            {
                case Data.ToolType.CuttingBoard:
                    tool = toolObj.AddComponent<CuttingBoard>();
                    break;
                case Data.ToolType.Wok:
                    tool = toolObj.AddComponent<Wok>();
                    break;
                case Data.ToolType.DeepFryer:
                    tool = toolObj.AddComponent<DeepFryer>();
                    break;
                case Data.ToolType.Blender:
                    tool = toolObj.AddComponent<Blender>();
                    break;
                case Data.ToolType.Grill:
                    tool = toolObj.AddComponent<Grill>();
                    break;
                case Data.ToolType.Plate:
                    tool = toolObj.AddComponent<Plate>();
                    break;
                default:
                    // 默认创建基础Tool组件
                    tool = toolObj.AddComponent<Tool>();
                    break;
            }
            
            // 初始化厨具
            tool.Initialize(toolId);
            
            // 这里可以添加其他组件，比如SpriteRenderer、Collider等
            // 实际游戏中可能需要从资源管理器加载厨具模型
            
            return tool;
        }
    }
    #endregion
    
    #region 厨具等级系统
    /// <summary>
    /// 厨具升级成本
    /// </summary>
    public class ToolUpgradeCost
    {
        public int GoldCost;
        public Dictionary<string, int> ResourceCosts;
    }
    
    /// <summary>
    /// 厨具等级系统
    /// 管理厨具的升级
    /// </summary>
    public class ToolLevelSystem
    {
        /// <summary>
        /// 升级厨具
        /// </summary>
        /// <param name="tool">要升级的厨具</param>
        /// <returns>是否升级成功</returns>
        public bool UpgradeTool(Tool tool)
        {
            if (tool == null || !CanUpgradeTool(tool))
                return false;
            
            // 这里可以添加升级逻辑，比如检查资源是否足够
            // 实际游戏中可能需要与PlayerDataManager交互
            
            // 调用厨具自身的升级方法
            return tool.Upgrade();
        }
        
        /// <summary>
        /// 获取厨具升级所需的资源
        /// </summary>
        /// <param name="tool">厨具</param>
        /// <returns>所需资源</returns>
        public ToolUpgradeCost GetUpgradeCost(Tool tool)
        {
            if (tool == null)
                return null;
            
            // 这里实现升级成本计算逻辑
            // 实际游戏中可能需要更复杂的公式
            int goldCost = 100 * tool.CurrentLevel;
            
            return new ToolUpgradeCost
            {
                GoldCost = goldCost,
                ResourceCosts = new Dictionary<string, int> { { "Wood", 5 * tool.CurrentLevel } }
            };
        }
        
        /// <summary>
        /// 检查厨具是否可以升级
        /// </summary>
        /// <param name="tool">厨具</param>
        /// <returns>是否可以升级</returns>
        public bool CanUpgradeTool(Tool tool)
        {
            if (tool == null || tool.Config == null)
                return false;
            
            // 检查是否达到最大等级
            return tool.CurrentLevel < tool.Config.MaxLevel;
        }
    }
    #endregion
}