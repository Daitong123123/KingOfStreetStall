using UnityEngine;
using System;

namespace Systems.EvaluationSystem
{
    /// <summary>
    /// 菜品评价器
    /// 负责具体的菜品评价逻辑
    /// </summary>
    public class DishEvaluator
    {
        #region 评价方法
        /// <summary>
        /// 评价菜品
        /// </summary>
        /// <param name="dish">菜品游戏对象</param>
        /// <returns>完整的菜品评价</returns>
        public DishEvaluation Evaluate(GameObject dish)
        {
            DishEvaluation evaluation = new DishEvaluation();
            
            // 评价各个维度
            EvaluateTaste(dish, ref evaluation);
            EvaluateAppearance(dish, ref evaluation);
            EvaluateTemperature(dish, ref evaluation);
            EvaluateCreativity(dish, ref evaluation);
            
            // 计算总体评价（1-5星）
            int totalScore = evaluation.TasteScore + evaluation.AppearanceScore + 
                          evaluation.TemperatureScore + evaluation.CreativityScore;
            float averageScore = totalScore / 4f;
            evaluation.OverallRating = Mathf.Clamp(Mathf.RoundToInt(averageScore / 2f), 1, 5);
            
            // 生成总体评价文字
            GenerateOverallComment(ref evaluation);
            
            return evaluation;
        }
        
        /// <summary>
        /// 评价味道
        /// </summary>
        /// <param name="dish">菜品游戏对象</param>
        /// <param name="evaluation">评价结果对象</param>
        public void EvaluateTaste(GameObject dish, ref DishEvaluation evaluation)
        {
            // 这里应该根据菜品的实际属性（味道标签、调味等）来评价
            // 目前使用随机值模拟
            int tasteScore = UnityEngine.Random.Range(5, 11);
            evaluation.TasteScore = tasteScore;
            
            // 生成味道评价文字
            if (tasteScore >= 9)
            {
                evaluation.TasteComment = "味道绝佳，令人惊艳！";
            }
            else if (tasteScore >= 7)
            {
                evaluation.TasteComment = "味道很好，非常满意。";
            }
            else if (tasteScore >= 5)
            {
                evaluation.TasteComment = "味道一般，还算可以。";
            }
            else if (tasteScore >= 3)
            {
                evaluation.TasteComment = "味道欠佳，需要改进。";
            }
            else
            {
                evaluation.TasteComment = "味道糟糕，难以接受！";
            }
        }
        
        /// <summary>
        /// 评价外观
        /// </summary>
        /// <param name="dish">菜品游戏对象</param>
        /// <param name="evaluation">评价结果对象</param>
        public void EvaluateAppearance(GameObject dish, ref DishEvaluation evaluation)
        {
            // 这里应该根据菜品的实际属性（颜色、装饰、完整性等）来评价
            // 目前使用随机值模拟
            int appearanceScore = UnityEngine.Random.Range(5, 11);
            evaluation.AppearanceScore = appearanceScore;
            
            // 生成外观评价文字
            if (appearanceScore >= 9)
            {
                evaluation.AppearanceComment = "卖相极佳，令人赏心悦目！";
            }
            else if (appearanceScore >= 7)
            {
                evaluation.AppearanceComment = "外观很好，卖相不错。";
            }
            else if (appearanceScore >= 5)
            {
                evaluation.AppearanceComment = "外观一般，中规中矩。";
            }
            else if (appearanceScore >= 3)
            {
                evaluation.AppearanceComment = "外观欠佳，不够吸引人。";
            }
            else
            {
                evaluation.AppearanceComment = "外观糟糕，让人没有食欲！";
            }
        }
        
        /// <summary>
        /// 评价温度
        /// </summary>
        /// <param name="dish">菜品游戏对象</param>
        /// <param name="evaluation">评价结果对象</param>
        public void EvaluateTemperature(GameObject dish, ref DishEvaluation evaluation)
        {
            // 这里应该根据菜品的实际属性（温度标签）来评价
            // 目前使用随机值模拟
            int temperatureScore = UnityEngine.Random.Range(5, 11);
            evaluation.TemperatureScore = temperatureScore;
            
            // 生成温度评价文字
            if (temperatureScore >= 9)
            {
                evaluation.TemperatureComment = "温度正好，热乎可口！";
            }
            else if (temperatureScore >= 7)
            {
                evaluation.TemperatureComment = "温度适宜，感觉不错。";
            }
            else if (temperatureScore >= 5)
            {
                evaluation.TemperatureComment = "温度一般，还能接受。";
            }
            else if (temperatureScore >= 3)
            {
                evaluation.TemperatureComment = "温度欠佳，不够理想。";
            }
            else
            {
                evaluation.TemperatureComment = "温度糟糕，完全不合适！";
            }
        }
        
        /// <summary>
        /// 评价创意
        /// </summary>
        /// <param name="dish">菜品游戏对象</param>
        /// <param name="evaluation">评价结果对象</param>
        public void EvaluateCreativity(GameObject dish, ref DishEvaluation evaluation)
        {
            // 这里应该根据菜品的实际属性（食材组合、烹饪方式等）来评价
            // 目前使用随机值模拟
            int creativityScore = UnityEngine.Random.Range(3, 11);
            evaluation.CreativityScore = creativityScore;
            
            // 生成创意评价文字
            if (creativityScore >= 9)
            {
                evaluation.CreativityComment = "创意十足，非常独特！";
            }
            else if (creativityScore >= 7)
            {
                evaluation.CreativityComment = "很有创意，令人惊喜。";
            }
            else if (creativityScore >= 5)
            {
                evaluation.CreativityComment = "有一定创意，还算新颖。";
            }
            else if (creativityScore >= 3)
            {
                evaluation.CreativityComment = "创意一般，比较普通。";
            }
            else
            {
                evaluation.CreativityComment = "缺乏创意，过于常规！";
            }
        }
        
        /// <summary>
        /// 生成总体评价文字
        /// </summary>
        /// <param name="evaluation">评价结果对象</param>
        private void GenerateOverallComment(ref DishEvaluation evaluation)
        {
            switch (evaluation.OverallRating)
            {
                case 5:
                    evaluation.OverallComment = "这是我吃过的最好的美食之一！强烈推荐！";
                    break;
                case 4:
                    evaluation.OverallComment = "非常美味的菜品，值得再来品尝！";
                    break;
                case 3:
                    evaluation.OverallComment = "还不错的菜品，有一定特色。";
                    break;
                case 2:
                    evaluation.OverallComment = "不太满意的体验，需要改进。";
                    break;
                case 1:
                    evaluation.OverallComment = "非常糟糕的菜品，不建议尝试！";
                    break;
                default:
                    evaluation.OverallComment = "一般般的菜品。";
                    break;
            }
        }
        #endregion
    }
}