using UnityEngine;
using Core;
using System.Collections.Generic;

namespace Systems.CustomerSystem
{
    /// <summary>
    /// VIP顾客
    /// 特殊需求，高额奖励，优先服务，耐心值较高
    /// </summary>
    public class VIPCustomer : Customer
    {
        public override void Initialize(string customerId, CustomerType customerType)
        {
            base.Initialize(customerId, customerType);
            
            // VIP顾客的特殊初始化
            Patience = 100f; // VIP顾客耐心值较高
        }
        
        /// <summary>
        /// 生成订单
        /// </summary>
        protected override void GenerateOrder()
        {
            // VIP顾客订单较为特殊，随机选择1-2道高级菜品
            int orderCount = Random.Range(1, 3);
            OrderItems.Clear();
            
            // 临时使用硬编码的高级菜品列表，避免依赖MenuManager
            List<string> premiumDishes = new List<string> { "lobster", "steak", "sushi", "caviar" };
            List<string> availableDishes = premiumDishes;
            
            // 如果没有高级菜品，使用普通菜品
            if (availableDishes.Count == 0)
            {
                availableDishes = new List<string> { "noodle", "rice", "dumpling", "soup" };
            }
            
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
            // VIP顾客评价标准较高，但小费丰厚
            if (foodQuality >= 85f)
            {
                SatisfactionRating = 5;
            }
            else if (foodQuality >= 75f)
            {
                SatisfactionRating = 4;
            }
            else if (foodQuality >= 65f)
            {
                SatisfactionRating = 3;
            }
            else if (foodQuality >= 55f)
            {
                SatisfactionRating = 2;
            }
            else
            {
                SatisfactionRating = 1;
            }
            
            // 计算小费（基础金额的0-50%）
            float baseAmount = OrderItems.Count * 25f; // 每道菜25元基础价格
            TipAmount = baseAmount * (SatisfactionRating / 5f) * 0.25f;
            PaymentAmount = baseAmount + TipAmount;
        }
    }
}