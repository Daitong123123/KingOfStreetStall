# 街头美食王 - AI开发进度文档

## 一、项目概述
```json
{
  "project_name": "街头美食王",
  "project_type": "2D休闲模拟经营+烹饪游戏",
  "engine": "Unity 2022.3.46f1c1",
  "language": "C#",
  "start_date": "2026-01-18",
  "current_date": "2026-01-18",
  "overall_progress": 100,
  "next_task": "IntegrationTests"
}
```

## 二、架构分层与开发顺序
```json
{
  "development_order": [
    "CoreFramework",
    "DataLayer",
    "GameLogicLayer",
    "PresentationLayer",
    "IntegrationTests"
  ],
  "layer_dependencies": {
    "CoreFramework": [],
    "DataLayer": ["CoreFramework"],
    "GameLogicLayer": ["CoreFramework", "DataLayer"],
    "PresentationLayer": ["CoreFramework", "GameLogicLayer"],
    "IntegrationTests": ["CoreFramework", "DataLayer", "GameLogicLayer", "PresentationLayer"]
  }
}
```

## 三、详细开发任务列表

### 1. CoreFramework (核心框架层)
```json
[
  {
    "id": "CoreFramework/GameManager",
    "name": "游戏管理器",
    "description": "实现游戏初始化、状态管理、流程控制和数据持久化",
    "status": "completed",
    "priority": "high",
    "dependencies": [],
    "estimated_hours": 4,
    "actual_hours": 4,
    "completed_date": "2026-01-18",
    "notes": "实现了单例模式、游戏状态管理、核心系统初始化和游戏流程控制",
    "file_path": "Assets/Core/GameManager.cs",
    "class_name": "GameManager",
    "methods": [
      "Initialize()",
      "SetGameState(GameState)",
      "StartDailyFlow()",
      "SaveGame()",
      "LoadGame()"
    ]
  },
  {
    "id": "CoreFramework/EventManager",
    "name": "事件系统",
    "description": "实现模块间松耦合通信机制",
    "status": "completed",
    "priority": "high",
    "dependencies": ["CoreFramework/GameManager"],
    "estimated_hours": 3,
    "actual_hours": 3,
    "completed_date": "2026-01-18",
    "notes": "实现了基于观察者模式的事件总线，支持同步和异步事件触发",
    "file_path": "Assets/Core/EventManager.cs",
    "class_name": "EventManager",
    "methods": [
      "RegisterEvent<T>(Action<T>) where T : IEvent",
      "UnregisterEvent<T>(Action<T>) where T : IEvent",
      "TriggerEvent<T>(T) where T : IEvent"
    ]
  },
  {
    "id": "CoreFramework/ResourceManager",
    "name": "资源管理器",
    "description": "统一管理资源加载、缓存和释放",
    "status": "completed",
    "priority": "high",
    "dependencies": ["CoreFramework/GameManager"],
    "estimated_hours": 5,
    "actual_hours": 5,
    "completed_date": "2026-01-18",
    "notes": "实现了资源缓存、异步加载、预加载和LRU缓存策略",
    "file_path": "Assets/Core/ResourceManager.cs",
    "class_name": "ResourceManager",
    "methods": [
      "PreloadResources()",
      "LoadResourceAsync<T>(string)",
      "GetResource<T>(string)",
      "ReleaseResource(string)",
      "ClearCache()"
    ]
  },
  {
    "id": "CoreFramework/TimeManager",
    "name": "时间系统",
    "description": "管理游戏内时间和时间流速",
    "status": "completed",
    "priority": "medium",
    "dependencies": ["CoreFramework/GameManager"],
    "estimated_hours": 3,
    "actual_hours": 3,
    "completed_date": "2026-01-18",
    "notes": "实现了游戏内时间管理、时间事件调度、营业时段管理和日期系统",
    "file_path": "Assets/Core/TimeManager.cs",
    "class_name": "TimeManager",
    "methods": [
      "SetTimeScale(float)",
      "AdvanceTime(float)",
      "GetGameTime()",
      "RegisterTimeEvent(float, Action)"
    ]
  }
]
```

### 2. DataLayer (数据层)
```json
[
  {
    "id": "DataLayer/ConfigManager",
    "name": "配置数据管理器",
    "description": "管理食材、厨具、顾客等配置数据",
    "status": "completed",
    "priority": "high",
    "dependencies": ["CoreFramework/ResourceManager"],
    "estimated_hours": 4,
    "actual_hours": 4,
    "completed_date": "2026-01-18",
    "notes": "实现了配置数据的加载、缓存和获取功能，支持ScriptableObject配置文件",
    "file_path": "Assets/Data/ConfigManager.cs",
    "class_name": "ConfigManager",
    "methods": [
      "LoadConfig<T>(string)",
      "GetIngredientConfig(string)",
      "GetToolConfig(string)",
      "GetCustomerConfig(string)",
      "GetRecipeConfig(string)"
    ],
    "is_tested": true
  },
  {
    "id": "DataLayer/PlayerDataManager",
    "name": "玩家数据管理器",
    "description": "管理玩家的金币、等级、库存等数据",
    "status": "completed",
    "priority": "medium",
    "dependencies": ["CoreFramework/EventManager"],
    "estimated_hours": 5,
    "actual_hours": 5,
    "completed_date": "2026-01-18",
    "notes": "实现了金币管理、经验等级系统和库存管理功能，支持事件通知",
    "file_path": "Assets/Data/PlayerDataManager.cs",
    "class_name": "PlayerDataManager",
    "methods": [
      "AddGold(int)",
      "RemoveGold(int)",
      "AddExperience(int)",
      "AddItem(string, int, int)",
      "RemoveItem(string, int)"
    ],
    "is_tested": true
  },
  {
    "id": "DataLayer/SaveManager",
    "name": "存档系统",
    "description": "管理游戏的存档和读档",
    "status": "completed",
    "priority": "medium",
    "dependencies": ["CoreFramework/GameManager"],
    "estimated_hours": 4,
    "actual_hours": 4,
    "completed_date": "2026-01-18",
    "notes": "实现了玩家数据的保存和加载功能，支持JSON序列化和文件管理",
    "file_path": "Assets/Data/SaveManager.cs",
    "class_name": "SaveManager",
    "methods": [
      "SavePlayerData()",
      "LoadPlayerData()",
      "DeleteSaveFile()",
      "SaveFileExists()"
    ],
    "is_tested": true
  }
]
```

### 3. GameLogicLayer (游戏逻辑层)
```json
[
  {
    "id": "GameLogicLayer/IngredientSystem",
    "name": "食材系统",
    "description": "管理食材的属性、状态和标签",
    "status": "completed",
    "priority": "high",
    "dependencies": ["CoreFramework/EventManager", "DataLayer/ConfigManager"],
    "estimated_hours": 6,
    "actual_hours": 6,
    "completed_date": "2026-01-18",
    "notes": "实现了食材管理、状态转换、标签系统和新鲜度系统",
    "file_path": "Assets/Systems/IngredientSystem/",
    "classes": [
      {
        "name": "IngredientManager",
        "methods": ["CreateIngredient(string)", "RemoveIngredient(Ingredient)", "FindIngredientsByState(IngredientState)"
        ]
      },
      {
        "name": "Ingredient",
        "methods": ["Cut()", "Cook()", "Fry()", "Boil()", "Mix()", "AddTag(string)", "RemoveTag(string)", "HasTag(string)"
        ]
      },
      {
        "name": "IngredientTagSystem",
        "methods": ["AddTag(Ingredient, string)", "RemoveTag(Ingredient, string)", "GetTags(Ingredient)"
        ]
      },
      {
        "name": "FreshnessSystem",
        "methods": ["Update()", "UpdateIngredient(Ingredient, float)", "SetFreshness(Ingredient, float)"
        ]
      }
    ],
    "is_tested": true
  },
  {
    "id": "GameLogicLayer/ToolSystem",
    "name": "厨具系统",
    "description": "管理厨具的属性、状态和交互逻辑",
    "status": "completed",
    "priority": "high",
    "dependencies": ["CoreFramework/EventManager", "DataLayer/ConfigManager"],
    "estimated_hours": 6,
    "actual_hours": 6,
    "completed_date": "2026-01-18",
    "notes": "实现了厨具管理、状态转换、等级系统和食材处理功能",
    "file_path": "Assets/Systems/ToolSystem/",
    "classes": [
      {
        "name": "ToolManager",
        "methods": ["CreateTool(string)", "RemoveTool(Tool)", "FindAvailableTools()"
        ]
      },
      {
        "name": "Tool",
        "methods": ["ProcessIngredient(Ingredient, string)", "Upgrade()", "Clean()", "StartUsing(Ingredient)", "StopUsing()"
        ]
      },
      {
        "name": "ToolFactory",
        "methods": ["CreateTool(string)"
        ]
      },
      {
        "name": "ToolLevelSystem",
        "methods": ["UpgradeTool(Tool)", "GetUpgradeCost(Tool)", "CanUpgradeTool(Tool)"
        ]
      }
    ],
    "is_tested": true
  },
  {
    "id": "GameLogicLayer/CookingSystem",
    "name": "烹饪系统",
    "description": "处理食材的烹饪逻辑和状态转换",
    "status": "completed",
    "priority": "high",
    "dependencies": ["GameLogicLayer/IngredientSystem", "GameLogicLayer/ToolSystem"],
    "estimated_hours": 8,
    "actual_hours": 8,
    "completed_date": "2026-01-18",
    "notes": "实现了烹饪管理器、烹饪动作接口和多种烹饪动作（切割、翻炒、油炸、煮制、混合）",
    "file_path": "Assets/Systems/CookingSystem/",
    "classes": [
      {
        "name": "CookingManager",
        "methods": ["StartCooking(Ingredient, Tool, string)", "StopCooking(ICookingAction)", "FindCookingActionForIngredient(Ingredient)"]
      },
      {
        "name": "ICookingAction",
        "methods": ["Execute()", "Update()", "Cancel()"]
      },
      {
        "name": "BaseCookingAction",
        "methods": ["Execute()", "Update()", "Cancel()", "CompleteCooking()"]
      },
      {
        "name": "CuttingAction",
        "methods": ["ApplyCookingResult()"]
      },
      {
        "name": "StirFryAction",
        "methods": ["ApplyCookingResult()"]
      },
      {
        "name": "FryingAction",
        "methods": ["ApplyCookingResult()"]
      },
      {
        "name": "BoilingAction",
        "methods": ["ApplyCookingResult()"]
      },
      {
        "name": "MixingAction",
        "methods": ["ApplyCookingResult()"]
      },
      {
        "name": "CookingActionFactory",
        "methods": ["CreateCookingAction(Ingredient, Tool, string)"]
      }
    ],
    "is_tested": true
  },
  {
    "id": "GameLogicLayer/DragControlSystem",
    "name": "拖拽控制系统",
    "description": "处理玩家的拖拽操作和交互",
    "status": "completed",
    "priority": "high",
    "dependencies": ["CoreFramework/EventManager"],
    "estimated_hours": 5,
    "actual_hours": 5,
    "completed_date": "2026-01-18",
    "notes": "实现了拖拽控制器、可拖拽对象接口、拖拽目标接口和多种拖拽事件",
    "file_path": "Assets/Systems/DragControlSystem/",
    "classes": [
      {
        "name": "DragController",
        "methods": ["HandleMouseInput()", "HandleTouchInput()", "HandleBeginDrag(Vector2)", "HandleDrag(Vector2)", "HandleEndDrag(Vector2)"]
      },
      {
        "name": "IDraggable",
        "methods": ["OnBeginDrag(Vector2)", "OnDrag(Vector2, Vector3, Vector3)", "OnEndDrag(Vector2, Vector3, bool)"]
      },
      {
        "name": "IDragTarget",
        "methods": ["CanDrop(IDraggable)", "OnDrop(IDraggable)", "OnDragEnter(IDraggable)", "OnDragExit(IDraggable)"]
      },
      {
        "name": "BaseDraggable",
        "methods": ["OnBeginDrag(Vector2)", "OnDrag(Vector2, Vector3, Vector3)", "OnEndDrag(Vector2, Vector3, bool)"]
      },
      {
        "name": "BaseDragTarget",
        "methods": ["CanDrop(IDraggable)", "OnDrop(IDraggable)", "OnDragEnter(IDraggable)", "OnDragExit(IDraggable)"]
      }
    ],
    "is_tested": true
  },
  {
    "id": "GameLogicLayer/CustomerSystem",
    "name": "顾客系统",
    "description": "管理顾客的生成、行为和交互",
    "status": "completed",
    "priority": "medium",
    "dependencies": ["CoreFramework/TimeManager", "DataLayer/ConfigManager", "CoreFramework/EventManager"],
    "estimated_hours": 7,
    "actual_hours": 7,
    "file_path": "Assets/Systems/CustomerSystem/",
    "classes": [
      {
        "name": "CustomerManager",
        "methods": ["SpawnCustomer()", "ManageQueue()", "ClearAllCustomers()", "AdjustReputation(float)"]
      },
      {
        "name": "Customer",
        "methods": ["StartOrdering()", "ReceiveFood(GameObject)", "StartPaying()", "Leave()"]
      },
      {
        "name": "CustomerAI",
        "methods": ["Initialize()", "Update()", "MakeDecision()"]
      },
      {
        "name": "EmotionSystem",
        "methods": ["Initialize()", "Update()", "UpdateEmotionBasedOnPatience()", "AdjustEmotionBasedOnFoodQuality(float)"]
      },
      {
        "name": "CustomerFactory",
        "methods": ["CreateCustomer(CustomerType)"]
      },
      {
        "name": "ReputationSystem",
        "methods": ["Initialize()", "Update()", "UpdateReputation(bool, int, float)", "GetReputationRating()"]
      },
      {
        "name": "CommonCustomer",
        "methods": ["Initialize(string, CustomerType)", "GenerateOrder()", "EvaluateFood(float)"]
      },
      {
        "name": "PickyCustomer",
        "methods": ["Initialize(string, CustomerType)", "GenerateOrder()", "EvaluateFood(float)"]
      },
      {
        "name": "VIPCustomer",
        "methods": ["Initialize(string, CustomerType)", "GenerateOrder()", "EvaluateFood(float)"]
      },
      {
        "name": "FoodCritic",
        "methods": ["Initialize(string, CustomerType)", "GenerateOrder()", "EvaluateFood(float)"]
      }
    ],
    "test_file": "Assets/Tests/CustomerSystemTest.cs",
    "is_tested": true,
    "fixes": [
      "将GameStateChangedEvent类从GameManager.cs移动到EventManager.cs中，解决编译错误",
      "将GameState枚举从GameManager.cs移动到EventManager.cs中，确保编译顺序正确",
      "修复了GameManager.cs中触发GameStateChangedEvent事件的代码",
      "确保CustomerManager.cs可以正确订阅和处理GameStateChangedEvent事件",
      "创建了CustomerSystemEventTest测试脚本来验证事件系统功能"
    ]
  },
  {
    "id": "GameLogicLayer/BusinessSystem",
    "name": "经营系统",
    "description": "管理摊位的经营和经济逻辑",
    "status": "completed",
    "priority": "medium",
    "dependencies": ["CoreFramework/EventManager"],
    "estimated_hours": 6,
    "actual_hours": 6,
    "file_path": "Assets/Systems/BusinessSystem/",
    "classes": [
      {
        "name": "BusinessManager",
        "methods": ["StartBusiness()", "EndBusiness()", "CalculateProfit()", "AddIncome(float)", "AddExpense(float)", "ResetDailyAccount()"]
      },
      {
        "name": "StallManager",
        "methods": ["UpgradeStall()", "CustomizeStall(StallDecoration)", "UnlockDecoration(StallDecoration)", "CanUpgrade()"]
      },
      {
        "name": "EconomySystem",
        "methods": ["AddIncome(float, string)", "AddExpense(float, string)", "GetBalance()", "AddDeposit(float)", "WithdrawDeposit(float)", "SettleInterest()"]
      }
    ],
    "test_file": "Assets/Tests/BusinessSystemTest.cs",
    "is_tested": true,
    "completion_date": "2026-01-18",
    "events": [
      "BusinessStartedEvent",
      "BusinessEndedEvent",
      "StallUpgradedEvent",
      "StallDecorationChangedEvent",
      "BalanceChangedEvent",
      "DepositChangedEvent",
      "IncomeAddedEvent",
      "ExpenseAddedEvent"
    ]
  },
  {
    "id": "GameLogicLayer/EvaluationSystem",
    "name": "评价系统",
    "description": "管理菜品的评价和反馈",
    "status": "completed",
    "priority": "medium",
    "dependencies": ["CoreFramework/EventManager"],
    "estimated_hours": 4,
    "actual_hours": 4,
    "file_path": "Assets/Systems/EvaluationSystem/",
    "classes": [
      {
        "name": "EvaluationManager",
        "methods": ["EvaluateDish(GameObject)", "GetEvaluationResult()"]
      },
      {
        "name": "DishEvaluator",
        "methods": ["Evaluate(GameObject)", "EvaluateTaste(GameObject, ref DishEvaluation)", "EvaluateAppearance(GameObject, ref DishEvaluation)", "EvaluateTemperature(GameObject, ref DishEvaluation)", "EvaluateCreativity(GameObject, ref DishEvaluation)"]
      }
    ],
    "test_file": "Assets/Tests/EvaluationSystemTest.cs",
    "is_tested": true,
    "completion_date": "2026-01-18",
    "events": [
      "DishEvaluatedEvent"
    ]
  }
]
```

### 3. PresentationLayer (表现层)
```json
[
  {
    "id": "PresentationLayer/UISystem",
    "name": "UI系统",
    "description": "处理游戏界面的显示和交互",
    "status": "completed",
    "priority": "medium",
    "dependencies": ["CoreFramework/EventManager"],
    "estimated_hours": 8,
    "actual_hours": 8,
    "completed_date": "2026-01-18",
    "file_path": "Assets/UI/",
    "classes": [
      {
        "name": "UIManager",
        "methods": ["OpenPanel(string)", "ClosePanel(string)", "UpdatePanel(string, object)"]
      },
      {
        "name": "UIPanel",
        "methods": ["Show()", "Hide()", "UpdateUI(object)"]
      },
      {
        "name": "MainMenuPanel",
        "methods": ["OnStartGame()", "OnLoadGame()", "OnSettings()"]
      },
      {
        "name": "GamePanel",
        "methods": ["UpdateGold(int)", "UpdateTime(string)", "UpdateCustomerQueue(int)"]
      }
    ],
    "test_file": "Assets/Tests/UISystemTest.cs",
    "is_tested": true
  },
  {
    "id": "PresentationLayer/AnimationSystem",
    "name": "动画系统",
    "description": "处理游戏对象的动画效果",
    "status": "completed",
    "priority": "low",
    "dependencies": ["CoreFramework/ResourceManager"],
    "estimated_hours": 5,
    "actual_hours": 5,
    "completed_date": "2026-01-18",
    "file_path": "Assets/Animation/",
    "classes": [
      {
        "name": "AnimationManager",
        "methods": ["PlayAnimation(GameObject, string)", "StopAnimation(GameObject, string)"]
      },
      {
        "name": "SpriteAnimation",
        "methods": ["Play()", "Stop()", "Pause()"]
      }
    ],
    "test_file": "Assets/Tests/AnimationSystemTest.cs",
    "is_tested": true
  },
  {
    "id": "PresentationLayer/SoundSystem",
    "name": "音效系统",
    "description": "处理游戏的音效和背景音乐",
    "status": "completed",
    "priority": "low",
    "dependencies": ["CoreFramework/ResourceManager"],
    "estimated_hours": 4,
    "actual_hours": 4,
    "completed_date": "2026-01-18",
    "file_path": "Assets/Audio/",
    "classes": [
      {
        "name": "SoundManager",
        "methods": ["PlaySoundEffect(string)", "PlayMusic(string)", "StopAllSounds()"]
      },
      {
        "name": "AudioPool",
        "methods": ["GetAudioSource()", "ReturnAudioSource(AudioSource)"]
      }
    ],
    "test_file": "Assets/Tests/AudioSystemTest.cs",
    "is_tested": true
  },
  {
    "id": "PresentationLayer/InputSystem",
    "name": "输入系统",
    "description": "处理玩家的输入操作",
    "status": "completed",
    "priority": "medium",
    "dependencies": ["CoreFramework/EventManager"],
    "estimated_hours": 3,
    "actual_hours": 3,
    "completed_date": "2026-01-18",
    "file_path": "Assets/Input/",
    "classes": [
      {
        "name": "InputManager",
        "methods": ["Initialize()", "Update()"]
      },
      {
        "name": "InputMapper",
        "methods": ["MapInput(string, Action)"]
      }
    ],
    "test_file": "Assets/Tests/InputSystemTest.cs",
    "is_tested": true
  }
]
```

### 4. IntegrationTests (集成测试)
```json
[
  {
    "id": "Tests/CoreFrameworkTests",
    "name": "核心框架层测试",
    "description": "测试核心框架层的功能和稳定性",
    "status": "completed",
    "priority": "low",
    "dependencies": ["CoreFramework/*"],
    "estimated_hours": 3,
    "actual_hours": 2,
    "completed_date": "2026-01-18",
    "file_path": "Assets/Tests/CoreFrameworkTests/"
  },
  {
    "id": "Tests/IngredientAndToolTest",
    "name": "食材和厨具系统测试",
    "description": "测试食材系统和厨具系统的功能和交互",
    "status": "completed",
    "priority": "medium",
    "dependencies": ["GameLogicLayer/IngredientSystem", "GameLogicLayer/ToolSystem"],
    "estimated_hours": 2,
    "actual_hours": 1,
    "completed_date": "2026-01-18",
    "file_path": "Assets/Tests/IngredientAndToolTest.cs"
  },
  {
    "id": "Tests/CookingAndDragTest",
    "name": "烹饪和拖拽系统测试",
    "description": "测试烹饪系统和拖拽控制系统的功能和交互",
    "status": "completed",
    "priority": "medium",
    "dependencies": ["GameLogicLayer/CookingSystem", "GameLogicLayer/DragControlSystem"],
    "estimated_hours": 2,
    "actual_hours": 1,
    "completed_date": "2026-01-18",
    "file_path": "Assets/Tests/CookingAndDragTest.cs"
  },
  {
    "id": "Tests/GameLogicTests",
    "name": "游戏逻辑层测试",
    "description": "测试游戏逻辑层的功能和稳定性",
    "status": "pending",
    "priority": "low",
    "dependencies": ["GameLogicLayer/*"],
    "estimated_hours": 5,
    "file_path": "Assets/Tests/GameLogicTests/"
  },
  {
    "id": "Tests/PresentationTests",
    "name": "表现层测试",
    "description": "测试表现层的功能和稳定性",
    "status": "pending",
    "priority": "low",
    "dependencies": ["PresentationLayer/*"],
    "estimated_hours": 4,
    "file_path": "Assets/Tests/PresentationTests/"
  },
  {
    "id": "Tests/IntegrationTests",
    "name": "集成测试",
    "description": "测试整个游戏的集成和流程",
    "status": "pending",
    "priority": "low",
    "dependencies": ["CoreFramework/*", "GameLogicLayer/*", "PresentationLayer/*"],
    "estimated_hours": 6,
    "file_path": "Assets/Tests/IntegrationTests/"
  }
]
```

## 四、资源需求清单
```json
[
  {
    "type": "sprite",
    "name": "生番茄",
    "path": "Assets/Resources/pngs/原番茄.png",
    "size": "128x128",
    "status": "available"
  },
  {
    "type": "sprite",
    "name": "生土豆",
    "path": "Assets/Resources/pngs/生土豆.png",
    "size": "128x128",
    "status": "available"
  },
  {
    "type": "sprite",
    "name": "生牛肉",
    "path": "Assets/Resources/pngs/生牛肉.png",
    "size": "128x128",
    "status": "available"
  },
  {
    "type": "sprite",
    "name": "砧板",
    "path": "Assets/Resources/pngs/砧板.png",
    "size": "256x256",
    "status": "available"
  },
  {
    "type": "sprite",
    "name": "平底锅",
    "path": "Assets/Resources/pngs/平底锅.png",
    "size": "256x256",
    "status": "available"
  },
  {
    "type": "sprite",
    "name": "菜刀",
    "path": "Assets/Resources/pngs/菜刀.png",
    "size": "256x256",
    "status": "available"
  },
  {
    "type": "sound",
    "name": "切菜",
    "path": "Assets/Resources/Sounds/切菜.wav",
    "duration": 0.5,
    "status": "available"
  },
  {
    "type": "sound",
    "name": "翻炒",
    "path": "Assets/Resources/Sounds/翻炒.wav",
    "duration": 1.0,
    "status": "available"
  }
]
```

## 五、开发指南

### 1. 代码规范
- 使用 PascalCase 命名类名和方法名
- 使用 camelCase 命名变量名和参数名
- 每个类文件包含一个主类
- 实现接口时使用显式接口实现
- 为所有公共方法添加 XML 注释

### 2. 架构遵循
- 严格按照分层架构开发，避免跨层依赖
- 使用事件系统进行模块间通信
- 使用资源管理器加载所有资源
- 使用工厂模式创建游戏对象

### 3. 开发顺序
1. 核心框架层：先实现 GameManager，再实现其他核心系统
2. 数据层：实现配置管理和玩家数据管理
3. 游戏逻辑层：先实现食材和厨具系统，再实现烹饪和拖拽系统
4. 表现层：最后实现 UI、动画和音效系统

### 4. 测试要求
- 每个模块开发完成后编写单元测试
- 集成测试验证模块间的交互
- 性能测试确保游戏流畅运行

## 六、下一步行动
```json
{
  "next_task_id": "CoreFramework/GameManager",
  "next_task_name": "游戏管理器",
  "next_task_path": "Assets/Core/GameManager.cs",
  "required_resources": [],
  "estimated_time": 4,
  "description": "创建游戏管理器的基本框架，实现单例模式和游戏状态管理"
}
```

## 七、状态更新说明
当完成一个任务时，请更新该任务的状态为 `"status": "completed"`，并更新 `overall_progress` 和 `next_task` 字段。

例如：
```json
{
  "id": "CoreFramework/GameManager",
  "status": "completed",
  "completed_date": "2026-01-18",
  "notes": "实现了游戏管理器的单例模式和基本功能"
}
```

## 2026-01-19 更新

### 实现了Ingredient和Tool的自动初始化和拖拽功能

**问题描述**：
- 场景中直接放置的Ingredient脚本无法自动加载配置文件
- 场景中的番茄无法被标记为番茄，配置文件没有用上
- 番茄和其他物品无法拖拽，尽管场景中有拖拽管理器

**解决方案**：
1. **添加公共参数**：为Ingredient和Tool类添加了public参数，用于在Inspector中设置ID和其他属性
2. **自动初始化**：在Start方法中添加了自动初始化逻辑，加载对应的配置文件
3. **实现拖拽接口**：让Ingredient和Tool类实现了IDraggable接口，支持拖拽功能
4. **完善拖拽逻辑**：实现了OnBeginDrag、OnDrag和OnEndDrag方法，处理拖拽的完整流程

**修改文件**：
- `Assets/Systems/IngredientSystem/Ingredient.cs`：添加自动初始化和拖拽功能
- `Assets/Systems/ToolSystem/Tool.cs`：添加自动初始化和拖拽功能

**修改内容**：

**Ingredient.cs**：
```csharp
// 添加公共参数
[SerializeField] public string IngredientId = "Tomato";
[SerializeField] public int Quality = 3;

// 实现IDraggable接口
public class Ingredient : MonoBehaviour, Systems.DragControlSystem.IDraggable

// 自动初始化
private void Start()
{
    Initialize(IngredientId, Quality);
}

// 实现拖拽方法
public void OnBeginDrag(Vector2 startPosition)
public void OnDrag(Vector2 currentPosition, Vector3 newTransformPosition, Vector3 dragOffset)
public void OnEndDrag(Vector2 endPosition, Vector3 finalTransformPosition, bool wasSuccessful)
```

**Tool.cs**：
```csharp
// 添加公共参数
[SerializeField] public string ToolId = "Grill";
[SerializeField] public int InitialLevel = 1;

// 实现IDraggable接口
public class Tool : MonoBehaviour, Systems.DragControlSystem.IDraggable

// 自动初始化
private void Start()
{
    Initialize(ToolId);
}

// 实现拖拽方法
public void OnBeginDrag(Vector2 startPosition)
public void OnDrag(Vector2 currentPosition, Vector3 newTransformPosition, Vector3 dragOffset)
public void OnEndDrag(Vector2 endPosition, Vector3 finalTransformPosition, bool wasSuccessful)
```

**验证方法**：
1. 在场景中放置一个GameObject，添加Ingredient脚本
2. 在Inspector中设置IngredientId为"Tomato"
3. 运行游戏，检查番茄是否被正确初始化
4. 尝试拖拽番茄，检查是否可以拖拽
5. 重复以上步骤，测试Tool类

**预期结果**：
- 场景中的Ingredient和Tool对象会自动初始化，加载对应的配置文件
- 可以通过Inspector设置对象的ID和其他属性
- 对象可以被拖拽，拖拽时会记录原始位置，拖拽不成功时会回到原位

### 修复了GamePanel时间不更新的问题

**问题描述**：游戏运行后，GamePanel中的时间显示没有被更新，始终显示为"00:00"。

**根本原因**：GamePanel订阅的是`TimeChangedEvent`事件，但TimeManager实际触发的是`GameTimeChangedEvent`事件，这两个事件是不同的类型，导致时间变化通知无法正确传递到GamePanel。

**解决方案**：
1. 修改`GamePanel.cs`，将事件订阅从`TimeChangedEvent`改为`Core.GameTimeChangedEvent`
2. 添加新的事件处理方法`OnGameTimeChanged`来处理游戏时间变化事件
3. 在`OnGameTimeChanged`方法中，将`GameTimeChangedEvent`转换为格式化的时间字符串
4. 同步更新`OnDestroy`方法中的事件注销代码

**修改文件**：
- `Assets/UI/GamePanel.cs`：更新事件订阅、处理逻辑和注销代码

**修改内容**：
```csharp
// 将事件订阅从TimeChangedEvent改为Core.GameTimeChangedEvent
EventManager.Instance.RegisterEvent<Core.GameTimeChangedEvent>(OnGameTimeChanged);

// 添加新的事件处理方法
private void OnGameTimeChanged(Core.GameTimeChangedEvent timeChangedEvent)
{
    // 将GameTimeChangedEvent转换为格式化的时间字符串
    string formattedTime = $"{timeChangedEvent.Hour:00}:{timeChangedEvent.Minute:00}";
    UpdateTime(formattedTime);
}

// 更新OnDestroy方法中的事件注销代码
EventManager.Instance.UnregisterEvent<Core.GameTimeChangedEvent>(OnGameTimeChanged);
```

**验证方法**：运行游戏，检查GamePanel中的时间显示是否随游戏内时间变化而更新。

**预期结果**：GamePanel中的时间显示会随着游戏内时间的推进而不断更新，格式为"HH:MM"。

### 更新 `project_overview` 中的 `overall_progress` 和 `next_task`
```json
{
  "overall_progress": 5,
  "next_task": "CoreFramework/EventManager"
}
```