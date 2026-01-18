using UnityEngine;
using Core;
using System.Collections.Generic;

namespace Systems.CustomerSystem
{
    /// <summary>
    /// 普通顾客
    /// 基础需求，正常支付，耐心值中等
    /// </summary>
    public class CommonCustomer : Customer
    {
        public override void Initialize(string customerId, CustomerType customerType)
        {
            base.Initialize(customerId, customerType);
            
            // 普通顾客的特殊初始化
            Patience = 80f; // 普通顾客耐心值为80
        }
        
        /// <summary>
        /// 生成订单
        /// </summary>
        protected override void GenerateOrder()
        {
            // 普通顾客订单简单，随机选择1-2道菜
            int orderCount = Random.Range(1, 3);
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
            // 普通顾客评价较为宽容
            if (foodQuality >= 70f)
            {
                SatisfactionRating = 5;
            }
            else if (foodQuality >= 50f)
            {
                SatisfactionRating = 4;
            }
            else if (foodQuality >= 30f)
            {
                SatisfactionRating = 3;
            }
            else if (foodQuality >= 10f)
            {
                SatisfactionRating = 2;
            }
            else
            {
                SatisfactionRating = 1;
            }
            
            // 计算小费（基础金额的0-20%）
            float baseAmount = OrderItems.Count * 10f; // 每道菜10元基础价格
            TipAmount = baseAmount * (SatisfactionRating / 5f) * 0.1f;
            PaymentAmount = baseAmount + TipAmount;
        }
    }
}