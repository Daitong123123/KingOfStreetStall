using UnityEngine;
using Core;
using System;

namespace Systems.EvaluationSystem
{
    /// <summary>
    /// 评价系统事件定义
    /// </summary>
    public class DishEvaluatedEvent : IEvent
    {
        public GameObject Dish;
        public int OverallRating;
        public DishEvaluation Evaluation;
    }

    public class EvaluationManager : MonoBehaviour
    {
        #region 单例模式
        private static EvaluationManager _instance;
        public static EvaluationManager Instance
        {
            get
            {
                if (_instance == null)
                {
                    GameObject evaluationManagerObj = new GameObject("EvaluationManager");
                    _instance = evaluationManagerObj.AddComponent<EvaluationManager>();
                    DontDestroyOnLoad(evaluationManagerObj);
                }
                return _instance;
            }
        }
        #endregion

        #region 字段和属性
        /// <summary>
        /// 菜品评价器
        /// </summary>
        private DishEvaluator _dishEvaluator;
        
        /// <summary>
        /// 总评价次数
        /// </summary>
        private int _totalEvaluations = 0;
        public int TotalEvaluations => _totalEvaluations;
        
        /// <summary>
        /// 平均评价分数
        /// </summary>
        private float _averageRating = 3f;
        public float AverageRating => _averageRating;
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
            
            // 初始化菜品评价器
            _dishEvaluator = new DishEvaluator();
            
            // 确保评价影响系统被初始化
            var effectSystem = EvaluationEffectSystem.Instance;
            
            Debug.Log("EvaluationManager initialized");
        }
        #endregion

        #region 评价管理
        /// <summary>
        /// 评价菜品
        /// </summary>
        /// <param name="dish">菜品游戏对象</param>
        /// <returns>评价结果</returns>
        public DishEvaluation EvaluateDish(GameObject dish)
        {
            if (dish == null)
            {
                Debug.LogWarning("Cannot evaluate null dish");
                return null;
            }
            
            // 使用菜品评价器进行评价
            DishEvaluation evaluation = _dishEvaluator.Evaluate(dish);
            
            if (evaluation != null)
            {
                // 更新评价统计
                UpdateEvaluationStats(evaluation.OverallRating);
                
                // 触发菜品评价事件
                EventManager.Instance.TriggerEvent(new DishEvaluatedEvent
                {
                    Dish = dish,
                    OverallRating = evaluation.OverallRating,
                    Evaluation = evaluation
                });
                
                Debug.Log(string.Format("Dish evaluated: Overall Rating: {0}/5, Taste: {1}/10, Appearance: {2}/10, Temperature: {3}/10, Creativity: {4}/10", 
                    evaluation.OverallRating, 
                    evaluation.TasteScore, 
                    evaluation.AppearanceScore, 
                    evaluation.TemperatureScore, 
                    evaluation.CreativityScore));
            }
            
            return evaluation;
        }
        
        /// <summary>
        /// 更新评价统计
        /// </summary>
        /// <param name="rating">新的评价分数</param>
        private void UpdateEvaluationStats(int rating)
        {
            _totalEvaluations++;
            
            // 计算新的平均分数
            _averageRating = ((_averageRating * (_totalEvaluations - 1)) + rating) / _totalEvaluations;
        }
        
        /// <summary>
        /// 获取评价结果
        /// </summary>
        /// <returns>评价结果</returns>
        public EvaluationResult GetEvaluationResult()
        {
            return new EvaluationResult
            {
                TotalEvaluations = _totalEvaluations,
                AverageRating = _averageRating,
                RatingLevel = GetRatingLevel(_averageRating)
            };
        }
        
        /// <summary>
        /// 根据平均分数获取评价等级
        /// </summary>
        /// <param name="averageRating">平均分数</param>
        /// <returns>评价等级</returns>
        private string GetRatingLevel(float averageRating)
        {
            if (averageRating >= 4.5f)
                return "Excellent";
            else if (averageRating >= 3.5f)
                return "Very Good";
            else if (averageRating >= 2.5f)
                return "Good";
            else if (averageRating >= 1.5f)
                return "Fair";
            else
                return "Poor";
        }
        #endregion
    }

    /// <summary>
    /// 菜品评价结果
    /// </summary>
    [Serializable]
    public class DishEvaluation
    {
        /// <summary>
        /// 味道分数（0-10）
        /// </summary>
        public int TasteScore;
        
        /// <summary>
        /// 味道评价
        /// </summary>
        public string TasteComment;
        
        /// <summary>
        /// 外观分数（0-10）
        /// </summary>
        public int AppearanceScore;
        
        /// <summary>
        /// 外观评价
        /// </summary>
        public string AppearanceComment;
        
        /// <summary>
        /// 温度分数（0-10）
        /// </summary>
        public int TemperatureScore;
        
        /// <summary>
        /// 温度评价
        /// </summary>
        public string TemperatureComment;
        
        /// <summary>
        /// 创意分数（0-10）
        /// </summary>
        public int CreativityScore;
        
        /// <summary>
        /// 创意评价
        /// </summary>
        public string CreativityComment;
        
        /// <summary>
        /// 总体评价（1-5星）
        /// </summary>
        public int OverallRating;
        
        /// <summary>
        /// 总体评价文字
        /// </summary>
        public string OverallComment;
    }

    /// <summary>
    /// 评价系统结果
    /// </summary>
    [Serializable]
    public class EvaluationResult
    {
        /// <summary>
        /// 总评价次数
        /// </summary>
        public int TotalEvaluations;
        
        /// <summary>
        /// 平均分数
        /// </summary>
        public float AverageRating;
        
        /// <summary>
        /// 评价等级
        /// </summary>
        public string RatingLevel;
    }
}