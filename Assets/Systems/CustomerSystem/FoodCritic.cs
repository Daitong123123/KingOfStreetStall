using UnityEngine;
using Core;
using System.Collections.Generic;

namespace Systems.CustomerSystem
{
    /// <summary>
    /// 美食评论家
    /// 随机出现，评价影响声誉，耐心值中等
    /// </summary>
    public class FoodCritic : Customer
    {
        public override void Initialize(string customerId, CustomerType customerType)
        {
            base.Initialize(customerId, customerType);
            
            // 美食评论家的特殊初始化
            Patience = 70f; // 美食评论家耐心值中等
        }
        
        /// <summary>
        /// 生成订单
        /// </summary>
        protected override void GenerateOrder()
        {
            // 美食评论家订单多样化，随机选择2-3道菜
            int orderCount = Random.Range(2, 4);
            OrderItems.Clear();
            
            // 临时使用硬编码的菜品列表，避免依赖MenuManager
            List<string> availableDishes = new List<string> { "noodle", "rice", "dumpling", "soup", "vegetable" };
            for (int i = 0; i < orderCount; i++)
            {
                if (availableDishes.Count > 0)
                {
                    int randomIndex = Random.Range(0, availableDishes.Count);
                    OrderItems.Add(availableDishes[randomIndex]);
                    availableDishes.RemoveAt(randomIndex);
                }
            }
            
            HasOrdered = true;
        }
        
        /// <summary>
        /// 评价食物
        /// </summary>
        /// <param name="foodQuality">食物质量（0-100）</param>
        protected override void EvaluateFood(float foodQuality)
        {
            // 美食评论家评价非常专业和严格
            if (foodQuality >= 95f)
            {
                SatisfactionRating = 5;
            }
            else if (foodQuality >= 85f)
            {
                SatisfactionRating = 4;
            }
            else if (foodQuality >= 75f)
            {
                SatisfactionRating = 3;
            }
            else if (foodQuality >= 65f)
            {
                SatisfactionRating = 2;
            }
            else
            {
                SatisfactionRating = 1;
            }
            
            // 计算小费（基础金额的0-40%）
            float baseAmount = OrderItems.Count * 20f; // 每道菜20元基础价格
            TipAmount = baseAmount * (SatisfactionRating / 5f) * 0.2f;
            PaymentAmount = baseAmount + TipAmount;
            
            // 触发美食评论家评价事件，影响声誉
            EventManager.Instance.TriggerEvent(new FoodCriticEvaluatedEvent
            {
                Customer = this,
                Rating = SatisfactionRating,
                Comment = GetComment(SatisfactionRating)
            });
        }
        
        /// <summary>
        /// 根据评分生成评论
        /// </summary>
        /// <param name="rating">评分（1-5）</param>
        /// <returns>评论内容</returns>
        private string GetComment(int rating)
        {
            switch (rating)
            {
                case 5:
                    return "这是我吃过的最好的街头美食！强烈推荐！";
                case 4:
                    return "味道非常不错，值得一来。";
                case 3:
                    return "一般般，没有特别的亮点。";
                case 2:
                    return "味道欠佳，有待改进。";
                case 1:
                    return "非常失望，不建议尝试。";
                default:
                    return "";
            }
        }
        
        #region 美食评论家相关事件
        /// <summary>
        /// 美食评论家评价事件
        /// </summary>
        public class FoodCriticEvaluatedEvent : IEvent
        {
            public Customer Customer;
            public int Rating;
            public string Comment;
        }
        #endregion
    }
}