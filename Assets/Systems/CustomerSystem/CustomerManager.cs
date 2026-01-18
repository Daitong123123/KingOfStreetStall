using System.Collections.Generic;
using UnityEngine;
using Core;

namespace Systems.CustomerSystem
{
    /// <summary>
    /// 顾客系统管理器
    /// 负责管理顾客的生成、排队、服务和离开
    /// </summary>
    public class CustomerManager : MonoBehaviour
    {
        #region 单例模式
        private static CustomerManager _instance;
        public static CustomerManager Instance
        {
            get
            {
                if (_instance == null)
                {
                    GameObject managerObj = new GameObject("CustomerManager");
                    _instance = managerObj.AddComponent<CustomerManager>();
                    DontDestroyOnLoad(managerObj);
                }
                return _instance;
            }
        }
        #endregion
        
        #region 字段和属性
        /// <summary>
        /// 当前店内顾客列表
        /// </summary>
        private List<Customer> _currentCustomers = new List<Customer>();
        
        /// <summary>
        /// 排队顾客列表
        /// </summary>
        private Queue<Customer> _waitingQueue = new Queue<Customer>();
        
        /// <summary>
        /// 最大同时服务顾客数量
        /// </summary>
        private const int MAX_SERVING_CUSTOMERS = 4;
        
        /// <summary>
        /// 最大排队顾客数量
        /// </summary>
        private const int MAX_QUEUE_SIZE = 10;
        
        /// <summary>
        /// 顾客生成间隔（秒）
        /// </summary>
        private float _spawnInterval = 5f;
        
        /// <summary>
        /// 下一次生成顾客的时间
        /// </summary>
        private float _nextSpawnTime = 0f;
        
        /// <summary>
        /// 顾客生成概率权重
        /// </summary>
        private Dictionary<CustomerType, float> _customerSpawnWeights = new Dictionary<CustomerType, float>()
        {
            { CustomerType.Common, 0.6f },    // 60% 普通顾客
            { CustomerType.Picky, 0.2f },      // 20% 挑剔顾客
            { CustomerType.VIP, 0.15f },        // 15% VIP顾客
            { CustomerType.FoodCritic, 0.05f }  // 5% 美食评论家
        };
        
        /// <summary>
        /// 顾客工厂
        /// </summary>
        private CustomerFactory _customerFactory;
        
        /// <summary>
        /// 声誉系统
        /// </summary>
        private ReputationSystem _reputationSystem;
        
        /// <summary>
        /// 当前店内顾客数量
        /// </summary>
        public int CurrentCustomerCount { get { return _currentCustomers.Count; } }
        
        /// <summary>
        /// 排队顾客数量
        /// </summary>
        public int QueueLength { get { return _waitingQueue.Count; } }
        
        /// <summary>
        /// 摊位声誉值（0-100）
        /// </summary>
        public float Reputation { get { return _reputationSystem.Reputation; } }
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
        
        private void Start()
        {
            // 注册事件监听
            RegisterEvents();
        }
        
        private void Update()
        {
            // 管理顾客生成
            ManageCustomerSpawn();
            
            // 管理队列
            ManageQueue();
            
            // 更新声誉系统
            _reputationSystem.Update();
        }
        #endregion
        
        #region 初始化方法
        /// <summary>
        /// 初始化组件
        /// </summary>
        private void InitializeComponents()
        {
            _customerFactory = new CustomerFactory();
            _reputationSystem = new ReputationSystem();
            
            Debug.Log("CustomerManager initialized with factory and reputation system");
        }
        
        /// <summary>
        /// 注册事件监听
        /// </summary>
        private void RegisterEvents()
        {
            EventManager.Instance.RegisterEvent<CustomerLeftEvent>(OnCustomerLeft);
            EventManager.Instance.RegisterEvent<GameStateChangedEvent>(OnGameStateChanged);
        }
        
        /// <summary>
        /// 初始化顾客系统
        /// </summary>
        public void Initialize()
        {
            // 重置状态
            ClearAllCustomers();
            _nextSpawnTime = Time.time + _spawnInterval;
            
            // 初始化声誉系统
            _reputationSystem.Initialize();
            
            // 确保事件已注册
            RegisterEvents();
            
            Debug.Log("CustomerSystem initialized");
        }
        #endregion
        
        #region 顾客生成管理
        /// <summary>
        /// 管理顾客生成
        /// </summary>
        private void ManageCustomerSpawn()
        {
            // 检查游戏状态是否为营业中
            if (GameManager.Instance.CurrentState != GameState.InGame)
                return;
            
            // 检查是否可以生成新顾客
            if (Time.time >= _nextSpawnTime && 
                _currentCustomers.Count < MAX_SERVING_CUSTOMERS && 
                _waitingQueue.Count < MAX_QUEUE_SIZE)
            {
                // 生成顾客
                SpawnCustomer();
                
                // 基于声誉和游戏时间计算下一次生成时间
                _nextSpawnTime = Time.time + CalculateSpawnInterval();
            }
        }
        
        /// <summary>
        /// 计算顾客生成间隔（基于声誉和游戏时间）
        /// </summary>
        /// <returns>生成间隔（秒）</returns>
        private float CalculateSpawnInterval()
        {
            // 基础间隔 3-8秒
            float baseMinInterval = 3f;
            float baseMaxInterval = 8f;
            
            // 声誉影响：声誉越高，间隔越短
            float reputationFactor = Reputation / 100f; // 0-1
            float minInterval = baseMinInterval - (baseMinInterval * 0.5f * reputationFactor); // 最低1.5秒
            float maxInterval = baseMaxInterval - (baseMaxInterval * 0.5f * reputationFactor); // 最低4秒
            
            // 游戏时间影响：模拟午餐和晚餐高峰期
            float timeOfDayFactor = GetTimeOfDayFactor();
            minInterval *= timeOfDayFactor;
            maxInterval *= timeOfDayFactor;
            
            return Random.Range(minInterval, maxInterval);
        }
        
        /// <summary>
        /// 获取一天中的时间因素
        /// </summary>
        /// <returns>时间因素（0.5-1.5）</returns>
        private float GetTimeOfDayFactor()
        {
            // 模拟一天中的时间，这里使用游戏内时间或系统时间
            // 假设游戏内时间每小时60秒（可以根据实际游戏设计调整）
            float gameTime = Time.time % (24 * 60); // 0-1440秒，代表一天24小时
            
            // 午餐高峰期：11:00-13:00（660-780秒）
            // 晚餐高峰期：17:00-19:00（1020-1140秒）
            float peakTimeFactor = 0.7f; // 高峰期生成更快
            float normalTimeFactor = 1.2f; // 非高峰期生成较慢
            
            if ((gameTime >= 660f && gameTime <= 780f) || (gameTime >= 1020f && gameTime <= 1140f))
            {
                return peakTimeFactor; // 高峰期
            }
            else if ((gameTime >= 780f && gameTime <= 900f) || (gameTime >= 1140f && gameTime <= 1260f))
            {
                return 1.0f; // 正常时段
            }
            else
            {
                return normalTimeFactor; // 低峰时段
            }
        }
        
        /// <summary>
        /// 生成顾客
        /// </summary>
        private void SpawnCustomer()
        {
            // 根据权重随机选择顾客类型
            CustomerType customerType = GetRandomCustomerType();
            
            // 使用工厂创建顾客
            Customer customer = _customerFactory.CreateCustomer(customerType);
            
            if (customer != null)
            {
                // 添加到队列或店内
                if (_currentCustomers.Count < MAX_SERVING_CUSTOMERS)
                {
                    // 直接添加到店内
                    _currentCustomers.Add(customer);
                    Debug.Log($"Spawned {customerType} customer, current count: {_currentCustomers.Count}");
                }
                else
                {
                    // 添加到队列
                    _waitingQueue.Enqueue(customer);
                    Debug.Log($"Added {customerType} customer to queue, queue length: {_waitingQueue.Count}");
                }
            }
        }
        
        /// <summary>
        /// 根据权重随机选择顾客类型
        /// </summary>
        /// <returns>顾客类型</returns>
        private CustomerType GetRandomCustomerType()
        {
            // 根据声誉动态调整权重
            Dictionary<CustomerType, float> dynamicWeights = GetDynamicSpawnWeights();
            
            float totalWeight = 0;
            foreach (float weight in dynamicWeights.Values)
            {
                totalWeight += weight;
            }
            
            float random = Random.Range(0f, totalWeight);
            float cumulative = 0f;
            
            foreach (KeyValuePair<CustomerType, float> pair in dynamicWeights)
            {
                cumulative += pair.Value;
                if (random <= cumulative)
                {
                    return pair.Key;
                }
            }
            
            // 默认返回普通顾客
            return CustomerType.Common;
        }
        
        /// <summary>
        /// 获取基于声誉的动态生成权重
        /// </summary>
        /// <returns>动态权重字典</returns>
        private Dictionary<CustomerType, float> GetDynamicSpawnWeights()
        {
            Dictionary<CustomerType, float> dynamicWeights = new Dictionary<CustomerType, float>(_customerSpawnWeights);
            
            // 声誉影响：声誉越高，VIP和美食评论家权重越高
            float reputationFactor = Reputation / 100f; // 0-1
            
            // 调整权重
            // 普通顾客：声誉越高，权重越低
            dynamicWeights[CustomerType.Common] = Mathf.Max(0.3f, 0.6f - (0.3f * reputationFactor));
            
            // 挑剔顾客：权重基本不变
            dynamicWeights[CustomerType.Picky] = 0.2f;
            
            // VIP顾客：声誉越高，权重越高
            dynamicWeights[CustomerType.VIP] = 0.15f + (0.2f * reputationFactor);
            
            // 美食评论家：声誉越高，权重越高
            dynamicWeights[CustomerType.FoodCritic] = 0.05f + (0.15f * reputationFactor);
            
            return dynamicWeights;
        }
        #endregion
        
        #region 队列管理
        /// <summary>
        /// 管理顾客队列
        /// </summary>
        private void ManageQueue()
        {
            // 检查是否有空位可以从队列中添加顾客到店内
            while (_currentCustomers.Count < MAX_SERVING_CUSTOMERS && _waitingQueue.Count > 0)
            {
                // 从队列中取出顾客
                Customer customer = _waitingQueue.Dequeue();
                _currentCustomers.Add(customer);
                
                // 开始点餐
                customer.StartOrdering();
                
                Debug.Log($"Customer moved from queue to table, current count: {_currentCustomers.Count}, queue length: {_waitingQueue.Count}");
            }
        }
        #endregion
        
        #region 顾客管理
        /// <summary>
        /// 清除所有顾客
        /// </summary>
        public void ClearAllCustomers()
        {
            // 清除店内顾客
            foreach (Customer customer in _currentCustomers)
            {
                if (customer != null && customer.gameObject != null)
                {
                    Destroy(customer.gameObject);
                }
            }
            _currentCustomers.Clear();
            
            // 清除队列顾客
            foreach (Customer customer in _waitingQueue)
            {
                if (customer != null && customer.gameObject != null)
                {
                    Destroy(customer.gameObject);
                }
            }
            _waitingQueue.Clear();
            
            Debug.Log("All customers cleared");
        }
        
        /// <summary>
        /// 移除顾客
        /// </summary>
        /// <param name="customer">要移除的顾客</param>
        public void RemoveCustomer(Customer customer)
        {
            if (_currentCustomers.Contains(customer))
            {
                _currentCustomers.Remove(customer);
                Debug.Log($"Removed customer, current count: {_currentCustomers.Count}");
            }
        }
        
        /// <summary>
        /// 查找顾客
        /// </summary>
        /// <param name="customerId">顾客ID</param>
        /// <returns>找到的顾客</returns>
        public Customer FindCustomer(string customerId)
        {
            return _currentCustomers.Find(c => c.CustomerId == customerId);
        }
        #endregion
        
        #region 事件处理
        /// <summary>
        /// 处理顾客离开事件
        /// </summary>
        /// <param name="e">顾客离开事件</param>
        private void OnCustomerLeft(CustomerLeftEvent e)
        {
            // 从当前顾客列表中移除
            RemoveCustomer(e.Customer);
            
            // 更新声誉
            _reputationSystem.UpdateReputation(e.WasSatisfied, e.Customer.SatisfactionRating, e.TipAmount);
            
            Debug.Log($"Customer left, satisfaction: {e.WasSatisfied}, tip: {e.TipAmount}, reputation: {_reputationSystem.Reputation}");
        } 
        
        /// <summary>
        /// 处理游戏状态变化事件
        /// </summary>
        /// <param name="e">游戏状态变化事件</param>
        private void OnGameStateChanged(GameStateChangedEvent e)
        {
            switch (e.NewState)
            {
                case GameState.InGame:
                    // 开始营业，初始化顾客系统
                    Initialize();
                    break;
                case GameState.Paused:
                    // 暂停游戏，暂停顾客生成
                    break;
                case GameState.GameOver:
                    // 游戏结束，清除所有顾客
                    ClearAllCustomers();
                    break;
                case GameState.MainMenu:
                    // 主菜单，清除所有顾客
                    ClearAllCustomers();
                    break;
            }
        }
        #endregion
        
        #region 声誉管理
        /// <summary>
        /// 获取声誉评级
        /// </summary>
        /// <returns>声誉评级</returns>
        public string GetReputationRating()
        {
            return _reputationSystem.GetReputationRating();
        }
        
        /// <summary>
        /// 获取声誉影响说明
        /// </summary>
        /// <returns>声誉影响说明</returns>
        public string GetReputationEffect()
        {
            return _reputationSystem.GetReputationEffect();
        }
        #endregion
        
        #region 调试方法
        /// <summary>
        /// 手动生成顾客
        /// </summary>
        /// <param name="customerType">顾客类型</param>
        public void SpawnCustomer(CustomerType customerType)
        {
            Customer customer = _customerFactory.CreateCustomer(customerType);
            if (customer != null)
            {
                _currentCustomers.Add(customer);
                customer.StartOrdering();
                Debug.Log($"Manually spawned {customerType} customer");
            }
        }
        
        /// <summary>
        /// 手动调整声誉
        /// </summary>
        /// <param name="amount">调整量</param>
        public void AdjustReputation(float amount)
        {
            _reputationSystem.AdjustReputation(amount);
        }
        #endregion
    }
    
    #region 顾客工厂
    /// <summary>
    /// 顾客工厂
    /// 负责创建不同类型的顾客实例
    /// </summary>
    public class CustomerFactory
    {
        /// <summary>
        /// 创建顾客
        /// </summary>
        /// <param name="customerType">顾客类型</param>
        /// <returns>创建的顾客实例</returns>
        public Customer CreateCustomer(CustomerType customerType)
        {
            GameObject customerObj = new GameObject($"{customerType}Customer_{Random.Range(1000, 9999)}");
            Customer customer = null;
            
            // 根据类型创建不同的顾客实例
            switch (customerType)
            {
                case CustomerType.Common:
                    customer = customerObj.AddComponent<CommonCustomer>();
                    break;
                case CustomerType.Picky:
                    customer = customerObj.AddComponent<PickyCustomer>();
                    break;
                case CustomerType.VIP:
                    customer = customerObj.AddComponent<VIPCustomer>();
                    break;
                case CustomerType.FoodCritic:
                    customer = customerObj.AddComponent<FoodCritic>();
                    break;
            }
            
            if (customer != null)
            {
                // 使用固定的顾客类型作为配置ID，避免随机ID导致找不到配置文件
                string configId = customerType.ToString();
                // 初始化顾客
                customer.Initialize(configId, customerType);
            }
            
            return customer;
        }
    }
    #endregion
    
    #region 声誉系统
    /// <summary>
    /// 声誉系统
    /// 管理摊位的声誉和口碑
    /// </summary>
    public class ReputationSystem
    {
        /// <summary>
        /// 初始声誉值
        /// </summary>
        private const float INITIAL_REPUTATION = 50f;
        
        /// <summary>
        /// 声誉值（0-100）
        /// </summary>
        private float _reputation = INITIAL_REPUTATION;
        public float Reputation { get { return _reputation; } }
        
        /// <summary>
        /// 声誉变化历史
        /// </summary>
        private Queue<float> _reputationHistory = new Queue<float>();
        
        /// <summary>
        /// 初始化声誉系统
        /// </summary>
        public void Initialize()
        {
            _reputation = INITIAL_REPUTATION;
            _reputationHistory.Clear();
            Debug.Log("ReputationSystem initialized");
        }
        
        /// <summary>
        /// 更新声誉系统
        /// </summary>
        public void Update()
        {
            // 这里可以添加声誉的自然恢复或衰减逻辑
            // 比如每天固定恢复或衰减一定声誉值
        }
        
        /// <summary>
        /// 更新声誉
        /// </summary>
        /// <param name="wasSatisfied">顾客是否满意</param>
        /// <param name="rating">评分（1-5）</param>
        /// <param name="tipAmount">小费金额</param>
        public void UpdateReputation(bool wasSatisfied, int rating, float tipAmount)
        {
            // 根据顾客满意度和评分更新声誉
            float reputationChange = 0f;
            
            // 评分影响（1-5星对应 -2到+2分）
            reputationChange += (rating - 3) * 0.5f;
            
            // 小费影响
            if (tipAmount > 0)
            {
                // 正小费，增加声誉
                reputationChange += tipAmount * 0.01f;
            }
            else if (tipAmount < 0)
            {
                // 负小费（投诉），减少声誉
                reputationChange += tipAmount * 0.1f;
            }
            
            // 更新声誉
            AdjustReputation(reputationChange);
        }
        
        /// <summary>
        /// 调整声誉值
        /// </summary>
        /// <param name="amount">调整量</param>
        public void AdjustReputation(float amount)
        {
            _reputation += amount;
            _reputation = Mathf.Clamp(_reputation, 0f, 100f);
            
            // 记录声誉变化
            _reputationHistory.Enqueue(_reputation);
            
            // 最多保存10条历史记录
            if (_reputationHistory.Count > 10)
            {
                _reputationHistory.Dequeue();
            }
            
            Debug.Log($"Reputation adjusted by {amount}, new value: {_reputation}");
        }
        
        /// <summary>
        /// 获取声誉评级
        /// </summary>
        /// <returns>声誉评级字符串</returns>
        public string GetReputationRating()
        {
            if (_reputation >= 90)
            {
                return "极受欢迎";
            }
            else if (_reputation >= 70)
            {
                return "非常受欢迎";
            }
            else if (_reputation >= 50)
            {
                return "受欢迎";
            }
            else if (_reputation >= 30)
            {
                return "一般";
            }
            else if (_reputation >= 10)
            {
                return "不受欢迎";
            }
            else
            {
                return "非常不受欢迎";
            }
        }
        
        /// <summary>
        /// 获取声誉影响说明
        /// </summary>
        /// <returns>声誉影响说明</returns>
        public string GetReputationEffect()
        {
            if (_reputation >= 80)
            {
                return "顾客源源不断，VIP顾客增多";
            }
            else if (_reputation >= 60)
            {
                return "顾客稳定，偶尔有VIP顾客";
            }
            else if (_reputation >= 40)
            {
                return "顾客一般，很少有VIP顾客";
            }
            else if (_reputation >= 20)
            {
                return "顾客较少，基本没有VIP顾客";
            }
            else
            {
                return "顾客稀少，可能面临倒闭风险";
            }
        }
    }
    #endregion
}
