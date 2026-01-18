using System.Collections.Generic;
using UnityEngine;
using Core;
using Data;

namespace Systems.CustomerSystem
{
    #region 顾客情绪枚举
    /// <summary>
    /// 顾客情绪类型
    /// </summary>
    public enum CustomerEmotion
    {
        Happy,      // 开心
        Neutral,    // 中性
        Impatient,  // 不耐烦
        Angry,      // 生气
        Disappointed // 失望
    }
    
    /// <summary>
    /// 顾客类型
    /// </summary>
    public enum CustomerType
    {
        Common,     // 普通顾客
        Picky,      // 挑剔顾客
        VIP,        // VIP顾客
        FoodCritic  // 美食评论家
    }
    
    /// <summary>
    /// 顾客状态
    /// </summary>
    public enum CustomerState
    {
        Waiting,    // 等待
        Ordering,   // 点餐
        Eating,     // 用餐
        Paying,     // 支付
        Leaving,    // 离开
        Gone        // 已离开
    }
    #endregion
    
    #region 顾客相关事件
    /// <summary>
    /// 顾客生成事件
    /// </summary>
    public class CustomerSpawnedEvent : IEvent
    {
        public Customer Customer;
    }
    
    /// <summary>
    /// 顾客离开事件
    /// </summary>
    public class CustomerLeftEvent : IEvent
    {
        public Customer Customer;
        public bool WasSatisfied;
        public float TipAmount;
    }
    
    /// <summary>
    /// 顾客情绪变化事件
    /// </summary>
    public class CustomerEmotionChangedEvent : IEvent
    {
        public Customer Customer;
        public CustomerEmotion OldEmotion;
        public CustomerEmotion NewEmotion;
    }
    
    /// <summary>
    /// 顾客评价事件
    /// </summary>
    public class CustomerEvaluatedEvent : IEvent
    {
        public Customer Customer;
        public int Rating; // 1-5星
        public string Comment;
    }
    
    /// <summary>
    /// 顾客点餐事件
    /// </summary>
    public class CustomerOrderedEvent : IEvent
    {
        public Customer Customer;
        public List<string> OrderItems;
        public float OrderValue;
    }
    
    /// <summary>
    /// 顾客收到食物事件
    /// </summary>
    public class CustomerReceivedFoodEvent : IEvent
    {
        public Customer Customer;
        public GameObject Food;
    }
    
    /// <summary>
    /// 顾客支付事件
    /// </summary>
    public class CustomerPaidEvent : IEvent
    {
        public Customer Customer;
        public float Amount;
        public float TipAmount;
    }
    #endregion
    
    /// <summary>
    /// 顾客基类
    /// 表示游戏中的顾客对象，包含属性、状态和行为
    /// </summary>
    public class Customer : MonoBehaviour
    {
        #region 字段和属性
        /// <summary>
        /// 顾客ID
        /// </summary>
        public string CustomerId { get; private set; }
        
        /// <summary>
        /// 顾客配置
        /// </summary>
        private CustomerConfig _config;
        public CustomerConfig Config { get { return _config; } }
        
        /// <summary>
        /// 顾客类型
        /// </summary>
        public CustomerType Type { get; protected set; }
        
        /// <summary>
        /// 当前状态
        /// </summary>
        private CustomerState _currentState = CustomerState.Waiting;
        public CustomerState CurrentState
        {
            get { return _currentState; }
            set
            {
                if (_currentState != value)
                {
                    CustomerState oldState = _currentState;
                    _currentState = value;
                    
                    // 触发状态变化事件
                    EventManager.Instance.TriggerEvent(new StateChangedEvent
                    {
                        Customer = this,
                        OldState = oldState,
                        NewState = _currentState
                    });
                    
                    Debug.Log($"Customer {CustomerId} state changed: {oldState} -> {_currentState}");
                }
            }
        }
        
        /// <summary>
        /// 当前情绪
        /// </summary>
        private CustomerEmotion _currentEmotion = CustomerEmotion.Neutral;
        public CustomerEmotion CurrentEmotion
        {
            get { return _currentEmotion; }
            set
            {
                if (_currentEmotion != value)
                {
                    CustomerEmotion oldEmotion = _currentEmotion;
                    _currentEmotion = value;
                    
                    // 触发情绪变化事件
                    EventManager.Instance.TriggerEvent(new CustomerEmotionChangedEvent
                    {
                        Customer = this,
                        OldEmotion = oldEmotion,
                        NewEmotion = _currentEmotion
                    });
                    
                    Debug.Log($"Customer {CustomerId} emotion changed: {oldEmotion} -> {_currentEmotion}");
                }
            }
        }
        
        /// <summary>
        /// 耐心值（0-100）
        /// </summary>
        private float _patience = 100f;
        public float Patience
        {
            get { return _patience; }
            set
            {
                float oldPatience = _patience;
                _patience = Mathf.Clamp(value, 0f, 100f);
                
                // 更新情绪
                UpdateEmotionBasedOnPatience();
                
                // 触发耐心变化事件
                EventManager.Instance.TriggerEvent(new PatienceChangedEvent
                {
                    Customer = this,
                    OldPatience = oldPatience,
                    NewPatience = _patience
                });
            }
        }
        
        /// <summary>
        /// 点餐内容
        /// </summary>
        private List<string> _orderItems = new List<string>();
        public List<string> OrderItems { get { return _orderItems; } }
        
        /// <summary>
        /// 等待时间（秒）
        /// </summary>
        public float WaitingTime { get; private set; } = 0f;
        
        /// <summary>
        /// 到达时间
        /// </summary>
        public float ArrivalTime { get; private set; }
        
        /// <summary>
        /// 是否已经点餐
        /// </summary>
        public bool HasOrdered { get; protected set; } = false;
        
        /// <summary>
        /// 是否已经收到食物
        /// </summary>
        public bool HasReceivedFood { get; protected set; } = false;
        
        /// <summary>
        /// 满意度评分（1-5星）
        /// </summary>
        public int SatisfactionRating { get; protected set; } = 3;
        
        /// <summary>
        /// 支付金额
        /// </summary>
        public float PaymentAmount { get; protected set; } = 0f;
        
        /// <summary>
        /// 小费金额
        /// </summary>
        public float TipAmount { get; protected set; } = 0f;
        
        /// <summary>
        /// AI组件
        /// </summary>
        private CustomerAI _customerAI;
        public CustomerAI CustomerAI { get { return _customerAI; } }
        
        /// <summary>
        /// 情绪系统
        /// </summary>
        private EmotionSystem _emotionSystem;
        public EmotionSystem EmotionSystem { get { return _emotionSystem; } }
        #endregion
        
        #region 内部事件定义
        private class StateChangedEvent : IEvent
        {
            public Customer Customer;
            public CustomerState OldState;
            public CustomerState NewState;
        }
        
        private class PatienceChangedEvent : IEvent
        {
            public Customer Customer;
            public float OldPatience;
            public float NewPatience;
        }
        #endregion
        
        #region 生命周期方法
        private void Awake()
        {
            // 初始化AI和情绪系统
            _customerAI = new CustomerAI(this);
            _emotionSystem = new EmotionSystem(this);
        }
        
        private void Update()
        {
            // 更新等待时间
            UpdateWaitingTime();
            
            // 更新AI行为
            _customerAI.Update();
            
            // 更新情绪
            _emotionSystem.Update();
        }
        #endregion
        
        #region 初始化方法
        /// <summary>
        /// 初始化顾客
        /// </summary>
        /// <param name="customerId">顾客ID</param>
        /// <param name="customerType">顾客类型</param>
        public virtual void Initialize(string customerId, CustomerType customerType)
        {
            CustomerId = customerId;
            Type = customerType;
            
            // 加载配置
            _config = ConfigManager.Instance.GetCustomerConfig(customerId);
            
            // 无论是否有配置，都初始化基本属性
            ArrivalTime = Time.time;
            
            // 生成随机订单
            GenerateOrder();
            
            // 初始化AI
            _customerAI.Initialize();
            
            // 初始化情绪系统
            _emotionSystem.Initialize();
            
            if (_config == null)
            {
                // 如果没有配置文件，使用默认值，不影响系统运行
                Debug.LogWarning($"Customer config not found for: {customerId}, using default values");
            }
            
            // 触发顾客生成事件
            EventManager.Instance.TriggerEvent(new CustomerSpawnedEvent { Customer = this });
            
            Debug.Log($"Customer initialized: {CustomerId}, Type: {Type}");
        }
        #endregion
        
        #region 状态转换方法
        /// <summary>
        /// 开始点餐
        /// </summary>
        public void StartOrdering()
        {
            if (CurrentState == CustomerState.Waiting)
            {
                CurrentState = CustomerState.Ordering;
                HasOrdered = true;
                
                // 触发点餐事件
                EventManager.Instance.TriggerEvent(new CustomerOrderedEvent
                {
                    Customer = this,
                    OrderItems = OrderItems,
                    OrderValue = CalculateOrderValue()
                });
                
                Debug.Log($"Customer {CustomerId} started ordering: {string.Join(", ", OrderItems)}");
            }
        }
        
        /// <summary>
        /// 接收食物
        /// </summary>
        /// <param name="food">食物对象</param>
        public void ReceiveFood(GameObject food)
        {
            if (CurrentState == CustomerState.Ordering)
            {
                CurrentState = CustomerState.Eating;
                HasReceivedFood = true;
                
                // 触发接收食物事件
                EventManager.Instance.TriggerEvent(new CustomerReceivedFoodEvent
                {
                    Customer = this,
                    Food = food
                });
                
                // 模拟食物质量（这里可以替换为实际的食物质量计算）
                float foodQuality = Random.Range(50f, 100f);
                
                // 根据食物质量调整情绪
                EmotionSystem.AdjustEmotionBasedOnFoodQuality(foodQuality);
                
                // 评价食物
                EvaluateFood(foodQuality);
                
                Debug.Log($"Customer {CustomerId} received food, quality: {foodQuality}");
            }
        }
        
        /// <summary>
        /// 开始支付
        /// </summary>
        public void StartPaying()
        {
            if (CurrentState == CustomerState.Eating)
            {
                CurrentState = CustomerState.Paying;
                
                // 触发支付事件
                EventManager.Instance.TriggerEvent(new CustomerPaidEvent
                {
                    Customer = this,
                    Amount = PaymentAmount,
                    TipAmount = TipAmount
                });
                
                Debug.Log($"Customer {CustomerId} started paying: {PaymentAmount}");
                
                // 支付完成后自动进入离开状态
                StartCoroutine(PayAndLeave());
            }
        }
        
        /// <summary>
        /// 离开
        /// </summary>
        public void Leave()
        {
            if (CurrentState != CustomerState.Gone)
            {
                CurrentState = CustomerState.Leaving;
                
                // 判断顾客是否满意
                bool wasSatisfied = SatisfactionRating >= 3;
                
                // 触发离开事件
                EventManager.Instance.TriggerEvent(new CustomerLeftEvent
                {
                    Customer = this,
                    WasSatisfied = wasSatisfied,
                    TipAmount = TipAmount
                });
                
                Debug.Log($"Customer {CustomerId} left, satisfied: {wasSatisfied}, tip: {TipAmount}");
                
                // 标记为已离开
                CurrentState = CustomerState.Gone;
                
                // 销毁游戏对象
                Destroy(gameObject);
            }
        }
        #endregion
        
        #region 辅助方法
        /// <summary>
        /// 更新等待时间
        /// </summary>
        private void UpdateWaitingTime()
        {
            if (CurrentState == CustomerState.Waiting || CurrentState == CustomerState.Ordering)
            {
                WaitingTime += Time.deltaTime;
                
                // 根据等待时间减少耐心值
                Patience -= Time.deltaTime * GetPatienceDecreaseRate();
            }
        }
        
        /// <summary>
        /// 获取耐心值减少速率
        /// </summary>
        /// <returns>耐心值减少速率（每秒钟）</returns>
        private float GetPatienceDecreaseRate()
        {
            // 不同顾客类型耐心值减少速率不同
            switch (Type)
            {
                case CustomerType.Common:
                    return 0.5f; // 普通顾客耐心减少较慢
                case CustomerType.Picky:
                    return 1.2f; // 挑剔顾客耐心减少较快
                case CustomerType.VIP:
                    return 0.3f; // VIP顾客耐心减少很慢
                case CustomerType.FoodCritic:
                    return 0.8f; // 美食评论家耐心减少中等
                default:
                    return 0.5f;
            }
        }
        
        /// <summary>
        /// 根据耐心值更新情绪
        /// </summary>
        private void UpdateEmotionBasedOnPatience()
        {
            EmotionSystem.UpdateEmotionBasedOnPatience();
        }
        
        /// <summary>
        /// 生成订单（由子类实现）
        /// </summary>
        protected virtual void GenerateOrder()
        {
            // 默认实现：基础订单生成逻辑
            OrderItems.Clear();
            
            // 根据顾客类型生成不同复杂度的订单
            int baseOrderSize = GetBaseOrderSize();
            
            // 根据游戏进度增加订单复杂度
            float gameProgressFactor = GetGameProgressFactor();
            int finalOrderSize = Mathf.Max(1, Mathf.RoundToInt(baseOrderSize * gameProgressFactor));
            
            // 生成随机菜品
            GenerateRandomDishes(finalOrderSize);
            
            HasOrdered = false;
        }
        
        /// <summary>
        /// 获取基础订单大小
        /// </summary>
        /// <returns>基础订单大小</returns>
        protected int GetBaseOrderSize()
        {
            switch (Type)
            {
                case CustomerType.Common:
                    return Random.Range(1, 3); // 普通顾客：1-2道菜
                case CustomerType.Picky:
                    return Random.Range(2, 4); // 挑剔顾客：2-3道菜
                case CustomerType.VIP:
                    return Random.Range(1, 3); // VIP顾客：1-2道高级菜
                case CustomerType.FoodCritic:
                    return Random.Range(2, 4); // 美食评论家：2-3道菜
                default:
                    return 1;
            }
        }
        
        /// <summary>
        /// 获取游戏进度因子
        /// </summary>
        /// <returns>游戏进度因子（1.0-1.5）</returns>
        protected float GetGameProgressFactor()
        {
            // 这里可以根据实际游戏进度系统获取
            // 临时实现：随着游戏时间增加，订单复杂度增加
            float gameTime = Time.time / 3600f; // 转换为小时
            float progressFactor = 1.0f + Mathf.Min(0.5f, gameTime * 0.1f); // 最多增加50%
            return progressFactor;
        }
        
        /// <summary>
        /// 生成随机菜品
        /// </summary>
        /// <param name="dishCount">菜品数量</param>
        protected void GenerateRandomDishes(int dishCount)
        {
            // 基础菜品列表
            List<string> basicDishes = new List<string> { "noodle", "rice", "dumpling", "soup", "vegetable" };
            
            // 高级菜品列表
            List<string> premiumDishes = new List<string> { "lobster", "steak", "sushi", "caviar" };
            
            // 选择合适的菜品列表
            List<string> availableDishes = new List<string>();
            if (Type == CustomerType.VIP)
            {
                // VIP顾客优先选择高级菜品
                availableDishes.AddRange(premiumDishes);
                if (availableDishes.Count < dishCount)
                {
                    // 如果高级菜品不足，添加基础菜品
                    availableDishes.AddRange(basicDishes);
                }
            }
            else
            {
                // 其他顾客使用基础菜品
                availableDishes.AddRange(basicDishes);
            }
            
            // 随机选择菜品
            List<string> selectedDishes = new List<string>();
            for (int i = 0; i < dishCount; i++)
            {
                if (availableDishes.Count == 0)
                    break;
                    
                int randomIndex = Random.Range(0, availableDishes.Count);
                selectedDishes.Add(availableDishes[randomIndex]);
                availableDishes.RemoveAt(randomIndex);
            }
            
            OrderItems.AddRange(selectedDishes);
        }
        
        /// <summary>
        /// 评价食物（由子类实现）
        /// </summary>
        /// <param name="foodQuality">食物质量（0-100）</param>
        protected virtual void EvaluateFood(float foodQuality)
        {
            // 基础评价逻辑
            CalculateSatisfactionRating(foodQuality);
            CalculatePaymentAndTip(foodQuality);
            
            // 触发顾客评价事件
            EventManager.Instance.TriggerEvent(new CustomerEvaluatedEvent
            {
                Customer = this,
                Rating = SatisfactionRating,
                Comment = GenerateComment(SatisfactionRating)
            });
        }
        
        /// <summary>
        /// 计算满意度评分
        /// </summary>
        /// <param name="foodQuality">食物质量（0-100）</param>
        protected virtual void CalculateSatisfactionRating(float foodQuality)
        {
            // 基础评分逻辑
            if (foodQuality >= 85f)
            {
                SatisfactionRating = 5;
            }
            else if (foodQuality >= 70f)
            {
                SatisfactionRating = 4;
            }
            else if (foodQuality >= 55f)
            {
                SatisfactionRating = 3;
            }
            else if (foodQuality >= 40f)
            {
                SatisfactionRating = 2;
            }
            else
            {
                SatisfactionRating = 1;
            }
        }
        
        /// <summary>
        /// 计算支付金额和小费
        /// </summary>
        /// <param name="foodQuality">食物质量（0-100）</param>
        protected virtual void CalculatePaymentAndTip(float foodQuality)
        {
            // 基础价格：每道菜10元
            float basePricePerDish = GetBasePricePerDish();
            float baseAmount = OrderItems.Count * basePricePerDish;
            
            // 小费计算：基于满意度和食物质量
            float tipRate = GetTipRate() * (SatisfactionRating / 5f);
            TipAmount = baseAmount * tipRate;
            
            // 最终支付金额
            PaymentAmount = baseAmount + TipAmount;
        }
        
        /// <summary>
        /// 获取基础菜价
        /// </summary>
        /// <returns>基础菜价</returns>
        protected float GetBasePricePerDish()
        {
            switch (Type)
            {
                case CustomerType.Common:
                    return 10f; // 普通顾客：每道菜10元
                case CustomerType.Picky:
                    return 15f; // 挑剔顾客：每道菜15元
                case CustomerType.VIP:
                    return 25f; // VIP顾客：每道菜25元
                case CustomerType.FoodCritic:
                    return 20f; // 美食评论家：每道菜20元
                default:
                    return 10f;
            }
        }
        
        /// <summary>
        /// 获取小费率
        /// </summary>
        /// <returns>小费率（0-0.5）</returns>
        protected float GetTipRate()
        {
            switch (Type)
            {
                case CustomerType.Common:
                    return 0.1f; // 普通顾客：10%
                case CustomerType.Picky:
                    return 0.15f; // 挑剔顾客：15%
                case CustomerType.VIP:
                    return 0.25f; // VIP顾客：25%
                case CustomerType.FoodCritic:
                    return 0.2f; // 美食评论家：20%
                default:
                    return 0.1f;
            }
        }
        
        /// <summary>
        /// 生成评价评论
        /// </summary>
        /// <param name="rating">评分（1-5）</param>
        /// <returns>评论内容</returns>
        protected virtual string GenerateComment(int rating)
        {
            switch (rating)
            {
                case 5:
                    return "太好吃了！下次还来！";
                case 4:
                    return "味道不错，值得推荐。";
                case 3:
                    return "一般般，没有特别的惊喜。";
                case 2:
                    return "味道欠佳，需要改进。";
                case 1:
                    return "非常失望，不会再来了。";
                default:
                    return "";
            }
        }
        
        /// <summary>
        /// 计算订单价值
        /// </summary>
        /// <returns>订单价值</returns>
        private float CalculateOrderValue()
        {
            // 默认每道菜10元，子类可以重写或调整
            return OrderItems.Count * 10f;
        }
        
        /// <summary>
        /// 支付并离开的协程
        /// </summary>
        private System.Collections.IEnumerator PayAndLeave()
        {
            // 模拟支付时间
            yield return new WaitForSeconds(2f);
            
            // 支付完成后离开
            Leave();
        }
        #endregion
    }
}