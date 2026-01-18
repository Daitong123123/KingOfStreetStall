using System;
using System.Collections.Generic;

namespace Systems.RecipeSystem
{
    /// <summary>
    /// 食谱食材需求
    /// </summary>
    [Serializable]
    public class RecipeIngredient
    {
        /// <summary>
        /// 食材ID
        /// </summary>
        public string IngredientId;
        
        /// <summary>
        /// 所需数量
        /// </summary>
        public int Quantity;
        
        /// <summary>
        /// 是否必需（如果为false，则为可选食材）
        /// </summary>
        public bool IsRequired;
    }
    
    /// <summary>
    /// 食谱效果
    /// </summary>
    [Serializable]
    public class RecipeEffect
    {
        /// <summary>
        /// 效果类型（例如：品质提升、创意加分等）
        /// </summary>
        public string EffectType;
        
        /// <summary>
        /// 效果值
        /// </summary>
        public float EffectValue;
    }
    
    /// <summary>
    /// 食谱
    /// </summary>
    [Serializable]
    public class Recipe
    {
        /// <summary>
        /// 食谱ID
        /// </summary>
        public string RecipeId;
        
        /// <summary>
        /// 食谱名称
        /// </summary>
        public string Name;
        
        /// <summary>
        /// 食谱描述
        /// </summary>
        public string Description;
        
        /// <summary>
        /// 所需食材列表
        /// </summary>
        public List<RecipeIngredient> Ingredients;
        
        /// <summary>
        /// 食谱效果列表
        /// </summary>
        public List<RecipeEffect> Effects;
        
        /// <summary>
        /// 基础品质
        /// </summary>
        public int BaseQuality;
        
        /// <summary>
        /// 创意加分
        /// </summary>
        public float CreativityBonus;
        
        /// <summary>
        /// 食谱解锁等级
        /// </summary>
        public int UnlockLevel;
    }
}