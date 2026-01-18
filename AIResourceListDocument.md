# 街头美食王 - AI资源待办清单

## 一、项目概述
```json
{
  "project_name": "街头美食王",
  "project_type": "2D休闲模拟经营+烹饪游戏",
  "engine": "Unity 2022.3.46f1c1",
  "current_date": "2026-01-18",
  "resource_progress": 30,
  "next_resource_task": "完成基础食材和厨具资源"
}
```

## 二、资源需求清单

### 1. 食材资源

#### 1.1 基础食材资源
```json
[
  {
    "type": "sprite",
    "name": "生番茄",
    "path": "Assets/Resources/pngs/ingredients/ingredient_tomato_raw.png",
    "size": "128x128",
    "format": "PNG",
    "style": "2D卡通风格",
    "description": "红色番茄，带绿色蒂部",
    "status": "available",
    "priority": "high"
  },
  {
    "type": "sprite",
    "name": "生土豆",
    "path": "Assets/Resources/pngs/ingredients/ingredient_potato_raw.png",
    "size": "128x128",
    "format": "PNG",
    "style": "2D卡通风格",
    "description": "棕色土豆，带泥土纹理",
    "status": "available",
    "priority": "high"
  },
  {
    "type": "sprite",
    "name": "生青菜",
    "path": "Assets/Resources/pngs/ingredients/ingredient_vegetable_raw.png",
    "size": "128x128",
    "format": "PNG",
    "style": "2D卡通风格",
    "description": "绿色青菜，带根部",
    "status": "missing",
    "priority": "medium"
  },
  {
    "type": "sprite",
    "name": "生牛肉",
    "path": "Assets/Resources/pngs/ingredients/ingredient_beef_raw.png",
    "size": "128x128",
    "format": "PNG",
    "style": "2D卡通风格",
    "description": "红色牛肉，带白色脂肪纹理",
    "status": "available",
    "priority": "high"
  },
  {
    "type": "sprite",
    "name": "生猪肉",
    "path": "Assets/Resources/pngs/ingredients/ingredient_pork_raw.png",
    "size": "128x128",
    "format": "PNG",
    "style": "2D卡通风格",
    "description": "粉红色猪肉，带白色脂肪纹理",
    "status": "missing",
    "priority": "medium"
  },
  {
    "type": "sprite",
    "name": "生鸡肉",
    "path": "Assets/Resources/pngs/ingredients/ingredient_chicken_raw.png",
    "size": "128x128",
    "format": "PNG",
    "style": "2D卡通风格",
    "description": "白色鸡肉，带皮",
    "status": "missing",
    "priority": "medium"
  },
  {
    "type": "sprite",
    "name": "生鱼",
    "path": "Assets/Resources/pngs/ingredients/ingredient_fish_raw.png",
    "size": "128x128",
    "format": "PNG",
    "style": "2D卡通风格",
    "description": "银灰色鱼，带鱼鳞纹理",
    "status": "missing",
    "priority": "low"
  },
  {
    "type": "sprite",
    "name": "生虾",
    "path": "Assets/Resources/pngs/ingredients/ingredient_shrimp_raw.png",
    "size": "128x128",
    "format": "PNG",
    "style": "2D卡通风格",
    "description": "粉红色虾，带须",
    "status": "missing",
    "priority": "low"
  },
  {
    "type": "sprite",
    "name": "米饭",
    "path": "Assets/Resources/pngs/ingredients/ingredient_rice_cooked.png",
    "size": "128x128",
    "format": "PNG",
    "style": "2D卡通风格",
    "description": "白色米饭，颗粒状",
    "status": "missing",
    "priority": "medium"
  },
  {
    "type": "sprite",
    "name": "面条",
    "path": "Assets/Resources/pngs/ingredients/ingredient_noodle_raw.png",
    "size": "128x128",
    "format": "PNG",
    "style": "2D卡通风格",
    "description": "白色面条，条状",
    "status": "missing",
    "priority": "medium"
  },
  {
    "type": "sprite",
    "name": "面包",
    "path": "Assets/Resources/pngs/ingredients/ingredient_bread_cooked.png",
    "size": "128x128",
    "format": "PNG",
    "style": "2D卡通风格",
    "description": "金黄色面包，带烤痕",
    "status": "missing",
    "priority": "low"
  },
  {
    "type": "sprite",
    "name": "鸡蛋",
    "path": "Assets/Resources/pngs/ingredients/ingredient_egg_raw.png",
    "size": "128x128",
    "format": "PNG",
    "style": "2D卡通风格",
    "description": "白色鸡蛋，带褐色斑点",
    "status": "available",
    "priority": "high"
  }
]
```

#### 1.2 加工食材资源
```json
[
  {
    "type": "sprite",
    "name": "番茄块",
    "path": "Assets/Resources/pngs/ingredients/ingredient_tomato_cut.png",
    "size": "128x128",
    "format": "PNG",
    "style": "2D卡通风格",
    "description": "红色番茄块，块状",
    "status": "missing",
    "priority": "high"
  },
  {
    "type": "sprite",
    "name": "土豆丝",
    "path": "Assets/Resources/pngs/ingredients/ingredient_potato_shredded.png",
    "size": "128x128",
    "format": "PNG",
    "style": "2D卡通风格",
    "description": "黄色土豆丝，丝状",
    "status": "missing",
    "priority": "medium"
  },
  {
    "type": "sprite",
    "name": "牛肉片",
    "path": "Assets/Resources/pngs/ingredients/ingredient_beef_sliced.png",
    "size": "128x128",
    "format": "PNG",
    "style": "2D卡通风格",
    "description": "红色牛肉片，片状",
    "status": "missing",
    "priority": "medium"
  },
  {
    "type": "sprite",
    "name": "鸡肉丁",
    "path": "Assets/Resources/pngs/ingredients/ingredient_chicken_diced.png",
    "size": "128x128",
    "format": "PNG",
    "style": "2D卡通风格",
    "description": "白色鸡肉丁，丁状",
    "status": "missing",
    "priority": "low"
  },
  {
    "type": "sprite",
    "name": "鱼块",
    "path": "Assets/Resources/pngs/ingredients/ingredient_fish_cut.png",
    "size": "128x128",
    "format": "PNG",
    "style": "2D卡通风格",
    "description": "银灰色鱼块，块状",
    "status": "missing",
    "priority": "low"
  },
  {
    "type": "sprite",
    "name": "虾球",
    "path": "Assets/Resources/pngs/ingredients/ingredient_shrimp_ball.png",
    "size": "128x128",
    "format": "PNG",
    "style": "2D卡通风格",
    "description": "粉红色虾球，球状",
    "status": "missing",
    "priority": "low"
  },
  {
    "type": "sprite",
    "name": "米饭团",
    "path": "Assets/Resources/pngs/ingredients/ingredient_rice_ball.png",
    "size": "128x128",
    "format": "PNG",
    "style": "2D卡通风格",
    "description": "白色米饭团，团状",
    "status": "missing",
    "priority": "low"
  },
  {
    "type": "sprite",
    "name": "鸡蛋液",
    "path": "Assets/Resources/pngs/ingredients/ingredient_egg_liquid.png",
    "size": "128x128",
    "format": "PNG",
    "style": "2D卡通风格",
    "description": "黄色鸡蛋液，液态",
    "status": "available",
    "priority": "high"
  },
  {
    "type": "sprite",
    "name": "碎番茄",
    "path": "Assets/Resources/pngs/ingredients/ingredient_tomato_mashed.png",
    "size": "128x128",
    "format": "PNG",
    "style": "2D卡通风格",
    "description": "红色碎番茄，泥状",
    "status": "available",
    "priority": "high"
  },
  {
    "type": "sprite",
    "name": "生牛肉粒",
    "path": "Assets/Resources/pngs/ingredients/ingredient_beef_diced.png",
    "size": "128x128",
    "format": "PNG",
    "style": "2D卡通风格",
    "description": "红色牛肉粒，粒状",
    "status": "available",
    "priority": "high"
  },
  {
    "type": "sprite",
    "name": "番茄炒鸡蛋",
    "path": "Assets/Resources/pngs/ingredients/ingredient_tomato_egg_stirfried.png",
    "size": "128x128",
    "format": "PNG",
    "style": "2D卡通风格",
    "description": "红色番茄和黄色鸡蛋的混合菜品",
    "status": "available",
    "priority": "high"
  },
  {
    "type": "sprite",
    "name": "牛排",
    "path": "Assets/Resources/pngs/ingredients/ingredient_beef_steak.png",
    "size": "128x128",
    "format": "PNG",
    "style": "2D卡通风格",
    "description": "熟牛排，带烤痕",
    "status": "available",
    "priority": "high"
  }
]
```

#### 1.3 调料资源
```json
[
  {
    "type": "sprite",
    "name": "盐瓶",
    "path": "Assets/Resources/pngs/ingredients/ingredient_salt_bottle.png",
    "size": "128x128",
    "format": "PNG",
    "style": "2D卡通风格",
    "description": "白色盐瓶，带盐粒",
    "status": "missing",
    "priority": "medium"
  },
  {
    "type": "sprite",
    "name": "糖瓶",
    "path": "Assets/Resources/pngs/ingredients/ingredient_sugar_bottle.png",
    "size": "128x128",
    "format": "PNG",
    "style": "2D卡通风格",
    "description": "白色糖瓶，带糖粒",
    "status": "missing",
    "priority": "medium"
  },
  {
    "type": "sprite",
    "name": "酱油瓶",
    "path": "Assets/Resources/pngs/ingredients/ingredient_soy_sauce_bottle.png",
    "size": "128x128",
    "format": "PNG",
    "style": "2D卡通风格",
    "description": "棕色酱油瓶，带标签",
    "status": "missing",
    "priority": "medium"
  },
  {
    "type": "sprite",
    "name": "辣椒酱",
    "path": "Assets/Resources/pngs/ingredients/ingredient_chili_sauce_bottle.png",
    "size": "128x128",
    "format": "PNG",
    "style": "2D卡通风格",
    "description": "红色辣椒酱，带辣椒图案",
    "status": "missing",
    "priority": "medium"
  },
  {
    "type": "sprite",
    "name": "醋瓶",
    "path": "Assets/Resources/pngs/ingredients/ingredient_vinegar_bottle.png",
    "size": "128x128",
    "format": "PNG",
    "style": "2D卡通风格",
    "description": "白色醋瓶，带醋字",
    "status": "missing",
    "priority": "low"
  },
  {
    "type": "sprite",
    "name": "调料盒",
    "path": "Assets/Resources/pngs/ingredients/ingredient_seasoning_box.png",
    "size": "128x128",
    "format": "PNG",
    "style": "2D卡通风格",
    "description": "调料盒，带多种调料",
    "status": "available",
    "priority": "medium"
  }
]
```

### 2. 厨具资源
```json
[
  {
    "type": "sprite",
    "name": "砧板",
    "path": "Assets/Resources/pngs/tools/tool_cuttingboard_normal_level1.png",
    "size": "256x256",
    "format": "PNG",
    "style": "2D卡通风格",
    "description": "木质砧板，带刀痕",
    "status": "available",
    "priority": "high"
  },
  {
    "type": "sprite",
    "name": "菜刀",
    "path": "Assets/Resources/pngs/tools/tool_knife_normal_level1.png",
    "size": "256x256",
    "format": "PNG",
    "style": "2D卡通风格",
    "description": "金属色刀身，木质刀柄",
    "status": "available",
    "priority": "high"
  },
  {
    "type": "sprite",
    "name": "锅",
    "path": "Assets/Resources/pngs/tools/tool_pan_normal_level1.png",
    "size": "256x256",
    "format": "PNG",
    "style": "2D卡通风格",
    "description": "黑色锅身，木质锅盖",
    "status": "available",
    "priority": "high"
  },
  {
    "type": "sprite",
    "name": "铲子",
    "path": "Assets/Resources/pngs/tools/tool_spatula_normal_level1.png",
    "size": "256x256",
    "format": "PNG",
    "style": "2D卡通风格",
    "description": "金属色铲头，木质手柄",
    "status": "missing",
    "priority": "medium"
  },
  {
    "type": "sprite",
    "name": "炸锅",
    "path": "Assets/Resources/pngs/tools/tool_fryer_normal_level1.png",
    "size": "256x256",
    "format": "PNG",
    "style": "2D卡通风格",
    "description": "金属色炸锅，带油",
    "status": "missing",
    "priority": "medium"
  },
  {
    "type": "sprite",
    "name": "搅拌机",
    "path": "Assets/Resources/pngs/tools/tool_blender_normal_level1.png",
    "size": "256x256",
    "format": "PNG",
    "style": "2D卡通风格",
    "description": "白色搅拌机，带搅拌叶",
    "status": "missing",
    "priority": "low"
  },
  {
    "type": "sprite",
    "name": "烤架",
    "path": "Assets/Resources/pngs/tools/tool_grill_normal_level1.png",
    "size": "256x256",
    "format": "PNG",
    "style": "2D卡通风格",
    "description": "金属色烤架，带烤网",
    "status": "missing",
    "priority": "low"
  },
  {
    "type": "sprite",
    "name": "盘子",
    "path": "Assets/Resources/pngs/tools/tool_plate_normal_level1.png",
    "size": "256x256",
    "format": "PNG",
    "style": "2D卡通风格",
    "description": "白色盘子，带花纹",
    "status": "available",
    "priority": "high"
  },
  {
    "type": "sprite",
    "name": "瓶子",
    "path": "Assets/Resources/pngs/tools/tool_bottle_normal_level1.png",
    "size": "128x128",
    "format": "PNG",
    "style": "2D卡通风格",
    "description": "透明瓶子，带液体",
    "status": "available",
    "priority": "medium"
  },
  {
    "type": "sprite",
    "name": "桌面",
    "path": "Assets/Resources/pngs/tools/tool_tablecloth_normal_level1.png",
    "size": "512x512",
    "format": "PNG",
    "style": "2D卡通风格",
    "description": "蓝色桌布，带花纹",
    "status": "available",
    "priority": "high"
  }
]
```

### 3. 角色资源
```json
[
  {
    "type": "sprite",
    "name": "摊主角色",
    "path": "Assets/Resources/pngs/characters/character_stallholder_cooking.png",
    "size": "128x128",
    "format": "PNG",
    "style": "2D卡通风格",
    "description": "可定制的摊主角色",
    "status": "missing",
    "priority": "high"
  },
  {
    "type": "sprite",
    "name": "普通顾客1",
    "path": "Assets/Resources/pngs/characters/character_customer_normal_idle.png",
    "size": "128x128",
    "format": "PNG",
    "style": "2D卡通风格",
    "description": "男性普通顾客，休闲装",
    "status": "available",
    "priority": "high"
  },
  {
    "type": "sprite",
    "name": "普通顾客2",
    "path": "Assets/Resources/pngs/characters/character_customer_female_idle.png",
    "size": "128x128",
    "format": "PNG",
    "style": "2D卡通风格",
    "description": "女性普通顾客，职业装",
    "status": "available",
    "priority": "high"
  },
  {
    "type": "sprite",
    "name": "普通顾客3",
    "path": "Assets/Resources/pngs/characters/character_customer_elder_idle.png",
    "size": "128x128",
    "format": "PNG",
    "style": "2D卡通风格",
    "description": "老人普通顾客，休闲装",
    "status": "available",
    "priority": "high"
  },
  {
    "type": "sprite",
    "name": "普通顾客4",
    "path": "Assets/Resources/pngs/characters/character_customer_child_idle.png",
    "size": "128x128",
    "format": "PNG",
    "style": "2D卡通风格",
    "description": "小孩普通顾客，校服",
    "status": "available",
    "priority": "high"
  },
  {
    "type": "sprite",
    "name": "挑剔顾客",
    "path": "Assets/Resources/pngs/characters/character_customer_picky_idle.png",
    "size": "128x128",
    "format": "PNG",
    "style": "2D卡通风格",
    "description": "男性挑剔顾客，西装",
    "status": "available",
    "priority": "medium"
  },
  {
    "type": "sprite",
    "name": "VIP顾客",
    "path": "Assets/Resources/pngs/characters/character_customer_vip_happy.png",
    "size": "128x128",
    "format": "PNG",
    "style": "2D卡通风格",
    "description": "女性VIP顾客，华丽服装",
    "status": "available",
    "priority": "medium"
  },
  {
    "type": "sprite",
    "name": "美食评论家",
    "path": "Assets/Resources/pngs/characters/character_critic_idle.png",
    "size": "128x128",
    "format": "PNG",
    "style": "2D卡通风格",
    "description": "男性美食评论家，记者装",
    "status": "available",
    "priority": "medium"
  }
]
```

### 4. 场景资源
```json
[
  {
    "type": "sprite",
    "name": "摊位背景",
    "path": "Assets/Resources/pngs/scenes/scene_stall_day_clear.png",
    "size": "1024x768",
    "format": "PNG",
    "style": "2D卡通风格",
    "description": "包含摊位、工作台、食材箱的背景",
    "status": "missing",
    "priority": "high"
  },
  {
    "type": "sprite",
    "name": "街道场景",
    "path": "Assets/Resources/pngs/scenes/scene_street_day_clear.png",
    "size": "1024x768",
    "format": "PNG",
    "style": "2D卡通风格",
    "description": "包含行人、车辆、建筑的街道背景",
    "status": "missing",
    "priority": "medium"
  },
  {
    "type": "sprite",
    "name": "市场场景",
    "path": "Assets/Resources/pngs/scenes/scene_market_day_clear.png",
    "size": "1024x768",
    "format": "PNG",
    "style": "2D卡通风格",
    "description": "包含摊位、商贩、顾客的市场背景",
    "status": "missing",
    "priority": "medium"
  },
  {
    "type": "sprite",
    "name": "日景背景",
    "path": "Assets/Resources/pngs/scenes/scene_background_day_clear.png",
    "size": "1024x768",
    "format": "PNG",
    "style": "2D卡通风格",
    "description": "明亮色调，蓝天白云的日景背景",
    "status": "missing",
    "priority": "medium"
  },
  {
    "type": "sprite",
    "name": "夜景背景",
    "path": "Assets/Resources/pngs/scenes/scene_background_night_clear.png",
    "size": "1024x768",
    "format": "PNG",
    "style": "2D卡通风格",
    "description": "暗色调，灯光效果的夜景背景",
    "status": "missing",
    "priority": "medium"
  }
]
```

### 5. UI资源
```json
[
  {
    "type": "sprite",
    "name": "主菜单背景",
    "path": "Assets/Resources/UI/panels/ui_panel_mainmenu.png",
    "size": "1920x1080",
    "format": "PNG",
    "style": "2D卡通风格",
    "description": "包含游戏logo的主菜单背景",
    "status": "missing",
    "priority": "high"
  },
  {
    "type": "sprite",
    "name": "游戏界面布局",
    "path": "Assets/Resources/UI/panels/ui_panel_game.png",
    "size": "1920x1080",
    "format": "PNG",
    "style": "2D卡通风格",
    "description": "包含金币、等级、时间显示的游戏界面布局",
    "status": "missing",
    "priority": "high"
  },
  {
    "type": "sprite",
    "name": "采购界面背景",
    "path": "Assets/Resources/UI/panels/ui_panel_shop.png",
    "size": "1920x1080",
    "format": "PNG",
    "style": "2D卡通风格",
    "description": "市场背景的采购界面",
    "status": "missing",
    "priority": "medium"
  },
  {
    "type": "sprite",
    "name": "升级界面背景",
    "path": "Assets/Resources/UI/panels/ui_panel_upgrade.png",
    "size": "1920x1080",
    "format": "PNG",
    "style": "2D卡通风格",
    "description": "车间背景的升级界面",
    "status": "missing",
    "priority": "medium"
  },
  {
    "type": "sprite",
    "name": "结算界面背景",
    "path": "Assets/Resources/UI/panels/ui_panel_result.png",
    "size": "1920x1080",
    "format": "PNG",
    "style": "2D卡通风格",
    "description": "账本背景的结算界面",
    "status": "missing",
    "priority": "medium"
  },
  {
    "type": "sprite",
    "name": "按钮资源",
    "path": "Assets/Resources/UI/buttons/ui_button_normal.png",
    "size": "128x64",
    "format": "PNG",
    "style": "2D卡通风格",
    "description": "包含正常/点击/禁用状态的按钮资源",
    "status": "missing",
    "priority": "high"
  },
  {
    "type": "sprite",
    "name": "金币图标",
    "path": "Assets/Resources/UI/icons/ui_icon_gold.png",
    "size": "64x64",
    "format": "PNG",
    "style": "2D卡通风格",
    "description": "金黄色，带光泽的金币图标",
    "status": "missing",
    "priority": "high"
  },
  {
    "type": "sprite",
    "name": "等级图标",
    "path": "Assets/Resources/UI/icons/ui_icon_level.png",
    "size": "64x64",
    "format": "PNG",
    "style": "2D卡通风格",
    "description": "盾牌形状，带星星的等级图标",
    "status": "missing",
    "priority": "high"
  },
  {
    "type": "sprite",
    "name": "经验条",
    "path": "Assets/Resources/UI/icons/ui_icon_experience.png",
    "size": "400x20",
    "format": "PNG",
    "style": "2D卡通风格",
    "description": "蓝色背景，黄色进度条的经验条",
    "status": "missing",
    "priority": "high"
  }
]
```

### 6. 动画资源
```json
[
  {
    "type": "animation",
    "name": "番茄切割动画",
    "path": "Assets/Resources/Animations/ingredients/animation_tomato_cutting_normal.anim",
    "frames": 15,
    "duration": 0.5,
    "format": "Unity动画",
    "style": "2D卡通风格",
    "description": "从完整到块状的番茄切割动画",
    "status": "missing",
    "priority": "high"
  },
  {
    "type": "animation",
    "name": "土豆切割动画",
    "path": "Assets/Resources/Animations/ingredients/animation_potato_cutting_normal.anim",
    "frames": 15,
    "duration": 0.5,
    "format": "Unity动画",
    "style": "2D卡通风格",
    "description": "从完整到块状的土豆切割动画",
    "status": "missing",
    "priority": "medium"
  },
  {
    "type": "animation",
    "name": "食材翻炒动画",
    "path": "Assets/Resources/Animations/ingredients/animation_ingredient_stirfrying_loop.anim",
    "frames": 15,
    "duration": 0.3,
    "format": "Unity动画",
    "style": "2D卡通风格",
    "description": "上下翻动效果的食材翻炒动画，循环播放",
    "status": "missing",
    "priority": "high"
  },
  {
    "type": "animation",
    "name": "食材沸腾动画",
    "path": "Assets/Resources/Animations/ingredients/animation_ingredient_boiling_loop.anim",
    "frames": 15,
    "duration": 0.3,
    "format": "Unity动画",
    "style": "2D卡通风格",
    "description": "气泡上升效果的食材沸腾动画，循环播放",
    "status": "missing",
    "priority": "medium"
  },
  {
    "type": "animation",
    "name": "食材油炸动画",
    "path": "Assets/Resources/Animations/ingredients/animation_ingredient_frying_loop.anim",
    "frames": 15,
    "duration": 0.3,
    "format": "Unity动画",
    "style": "2D卡通风格",
    "description": "油花飞溅效果的食材油炸动画，循环播放",
    "status": "missing",
    "priority": "medium"
  },
  {
    "type": "animation",
    "name": "菜刀切割动画",
    "path": "Assets/Resources/Animations/tools/animation_knife_cutting_normal.anim",
    "frames": 15,
    "duration": 0.5,
    "format": "Unity动画",
    "style": "2D卡通风格",
    "description": "上下切割动作的菜刀动画",
    "status": "missing",
    "priority": "high"
  },
  {
    "type": "animation",
    "name": "锅铲翻炒动画",
    "path": "Assets/Resources/Animations/tools/animation_spatula_stirfrying_loop.anim",
    "frames": 15,
    "duration": 0.3,
    "format": "Unity动画",
    "style": "2D卡通风格",
    "description": "左右翻炒动作的锅铲动画，循环播放",
    "status": "missing",
    "priority": "high"
  },
  {
    "type": "animation",
    "name": "炸锅冒泡动画",
    "path": "Assets/Resources/Animations/tools/animation_fryer_bubbling_loop.anim",
    "frames": 15,
    "duration": 0.3,
    "format": "Unity动画",
    "style": "2D卡通风格",
    "description": "气泡从底部上升的炸锅动画，循环播放",
    "status": "missing",
    "priority": "medium"
  },
  {
    "type": "animation",
    "name": "搅拌机旋转动画",
    "path": "Assets/Resources/Animations/tools/animation_blender_rotating_loop.anim",
    "frames": 15,
    "duration": 0.2,
    "format": "Unity动画",
    "style": "2D卡通风格",
    "description": "搅拌叶旋转的搅拌机动画，循环播放",
    "status": "missing",
    "priority": "low"
  },
  {
    "type": "animation",
    "name": "烤架加热动画",
    "path": "Assets/Resources/Animations/tools/animation_grill_heating_loop.anim",
    "frames": 15,
    "duration": 0.3,
    "format": "Unity动画",
    "style": "2D卡通风格",
    "description": "火焰闪烁效果的烤架加热动画，循环播放",
    "status": "missing",
    "priority": "low"
  },
  {
    "type": "animation",
    "name": "摊主拖拽动画",
    "path": "Assets/Resources/Animations/characters/animation_stallholder_dragging_normal.anim",
    "frames": 15,
    "duration": 0.5,
    "format": "Unity动画",
    "style": "2D卡通风格",
    "description": "手部移动动作的摊主拖拽动画",
    "status": "missing",
    "priority": "medium"
  },
  {
    "type": "animation",
    "name": "摊主烹饪动画",
    "path": "Assets/Resources/Animations/characters/animation_stallholder_cooking_loop.anim",
    "frames": 15,
    "duration": 0.3,
    "format": "Unity动画",
    "style": "2D卡通风格",
    "description": "翻炒动作的摊主烹饪动画，循环播放",
    "status": "missing",
    "priority": "medium"
  },
  {
    "type": "animation",
    "name": "顾客等待动画",
    "path": "Assets/Resources/Animations/characters/animation_customer_waiting_loop.anim",
    "frames": 15,
    "duration": 1.0,
    "format": "Unity动画",
    "style": "2D卡通风格",
    "description": "左右张望的顾客等待动画，循环播放",
    "status": "missing",
    "priority": "high"
  },
  {
    "type": "animation",
    "name": "顾客满意动画",
    "path": "Assets/Resources/Animations/characters/animation_customer_happy_normal.anim",
    "frames": 15,
    "duration": 0.5,
    "format": "Unity动画",
    "style": "2D卡通风格",
    "description": "微笑、拍手的顾客满意动画",
    "status": "missing",
    "priority": "high"
  },
  {
    "type": "animation",
    "name": "顾客不满意动画",
    "path": "Assets/Resources/Animations/characters/animation_customer_angry_normal.anim",
    "frames": 15,
    "duration": 0.5,
    "format": "Unity动画",
    "style": "2D卡通风格",
    "description": "皱眉、摇头的顾客不满意动画",
    "status": "missing",
    "priority": "high"
  }
]
```

### 7. 音效资源
```json
[
  {
    "type": "sound",
    "name": "切菜音效",
    "path": "Assets/Resources/Sounds/cooking/sound_cooking_cutting.wav",
    "duration": 0.5,
    "format": "WAV",
    "description": "清晰的切割声，无杂音",
    "status": "available",
    "priority": "high"
  },
  {
    "type": "sound",
    "name": "翻炒音效",
    "path": "Assets/Resources/Sounds/cooking/sound_cooking_stirfrying.wav",
    "duration": 1.0,
    "format": "WAV",
    "description": "循环播放的翻炒声，带锅铲碰撞声",
    "status": "missing",
    "priority": "high"
  },
  {
    "type": "sound",
    "name": "油炸音效",
    "path": "Assets/Resources/Sounds/cooking/sound_cooking_frying.wav",
    "duration": 2.0,
    "format": "WAV",
    "description": "循环播放的油炸声，带油花飞溅声",
    "status": "available",
    "priority": "high"
  },
  {
    "type": "sound",
    "name": "沸腾音效",
    "path": "Assets/Resources/Sounds/cooking/sound_cooking_boiling.wav",
    "duration": 2.0,
    "format": "WAV",
    "description": "循环播放的沸腾声，带气泡破裂声",
    "status": "missing",
    "priority": "medium"
  },
  {
    "type": "sound",
    "name": "搅拌音效",
    "path": "Assets/Resources/Sounds/cooking/sound_cooking_mixing.wav",
    "duration": 1.0,
    "format": "WAV",
    "description": "循环播放的搅拌声，带电机声",
    "status": "missing",
    "priority": "low"
  },
  {
    "type": "sound",
    "name": "拖拽音效",
    "path": "Assets/Resources/Sounds/interaction/sound_interaction_drag.wav",
    "duration": 0.3,
    "format": "WAV",
    "description": "轻微的拖拽声，带摩擦感",
    "status": "missing",
    "priority": "medium"
  },
  {
    "type": "sound",
    "name": "点击音效",
    "path": "Assets/Resources/Sounds/interaction/sound_interaction_click.wav",
    "duration": 0.3,
    "format": "WAV",
    "description": "清晰的点击声，带反馈感",
    "status": "missing",
    "priority": "high"
  },
  {
    "type": "sound",
    "name": "确认音效",
    "path": "Assets/Resources/Sounds/interaction/sound_interaction_confirm.wav",
    "duration": 0.5,
    "format": "WAV",
    "description": "愉快的确认声，带上升音调",
    "status": "missing",
    "priority": "high"
  },
  {
    "type": "sound",
    "name": "取消音效",
    "path": "Assets/Resources/Sounds/interaction/sound_interaction_cancel.wav",
    "duration": 0.5,
    "format": "WAV",
    "description": "低沉的取消声，带下降音调",
    "status": "missing",
    "priority": "high"
  },
  {
    "type": "sound",
    "name": "街道喧嚣音效",
    "path": "Assets/Resources/Sounds/environment/sound_environment_street_noise.wav",
    "duration": 30.0,
    "format": "WAV",
    "description": "循环播放的街道声，包含行人、车辆",
    "status": "missing",
    "priority": "medium"
  },
  {
    "type": "sound",
    "name": "市场嘈杂音效",
    "path": "Assets/Resources/Sounds/environment/sound_environment_market_noise.wav",
    "duration": 30.0,
    "format": "WAV",
    "description": "循环播放的市场声，包含叫卖、讨价还价",
    "status": "missing",
    "priority": "medium"
  },
  {
    "type": "sound",
    "name": "雨声音效",
    "path": "Assets/Resources/Sounds/environment/sound_environment_rain.wav",
    "duration": 30.0,
    "format": "WAV",
    "description": "循环播放的雨声，带雷声效果",
    "status": "missing",
    "priority": "low"
  },
  {
    "type": "sound",
    "name": "主背景音乐",
    "path": "Assets/Resources/Sounds/music/sound_music_mainmenu_relaxed.wav",
    "duration": 120.0,
    "format": "WAV",
    "description": "轻松愉快的主背景音乐，循环播放",
    "status": "missing",
    "priority": "high"
  },
  {
    "type": "sound",
    "name": "高峰期音乐",
    "path": "Assets/Resources/Sounds/music/sound_music_peak_intense.wav",
    "duration": 120.0,
    "format": "WAV",
    "description": "紧张的高峰期音乐，循环播放",
    "status": "missing",
    "priority": "medium"
  },
  {
    "type": "sound",
    "name": "结算音乐",
    "path": "Assets/Resources/Sounds/music/sound_music_result_warm.wav",
    "duration": 120.0,
    "format": "WAV",
    "description": "温馨的结算音乐，循环播放",
    "status": "missing",
    "priority": "medium"
  },
  {
    "type": "sound",
    "name": "水音效",
    "path": "Assets/Resources/Sounds/cooking/sound_cooking_water.wav",
    "duration": 1.0,
    "format": "WAV",
    "description": "水流声",
    "status": "available",
    "priority": "medium"
  },
  {
    "type": "sound",
    "name": "煎音效",
    "path": "Assets/Resources/Sounds/cooking/sound_cooking_frying.wav",
    "duration": 2.0,
    "format": "WAV",
    "description": "煎制食物的声音",
    "status": "available",
    "priority": "high"
  }
]
```

## 三、资源统计
```json
{
  "total_resources": 118,
  "available_resources": 26,
  "missing_resources": 92,
  "resource_types": {
    "sprite": 71,
    "animation": 15,
    "sound": 32
  },
  "priority_distribution": {
    "high": 48,
    "medium": 43,
    "low": 27
  }
}
```

## 四、资源需求优先级

1. **高优先级资源**（48项）：
   - 基础食材和加工食材资源
   - 核心厨具资源
   - 基本UI资源
   - 关键烹饪和交互音效
   - 核心动画资源

2. **中优先级资源**（43项）：
   - 扩展食材资源
   - 辅助厨具资源
   - 场景背景资源
   - 辅助音效
   - 辅助动画资源

3. **低优先级资源**（27项）：
   - 特殊食材资源
   - 特殊厨具资源
   - 环境音效
   - 次要动画资源

## 五、资源准备计划

### 1. 第一阶段（2周）：完成核心资源
   - 基础食材资源（12项）
   - 核心厨具资源（8项）
   - 关键UI资源（9项）
   - 核心音效资源（8项）
   - 核心动画资源（5项）

### 2. 第二阶段（2周）：完成扩展资源
   - 扩展食材资源（15项）
   - 辅助厨具资源（5项）
   - 场景背景资源（5项）
   - 辅助音效资源（10项）
   - 辅助动画资源（5项）

### 3. 第三阶段（1周）：完成特殊资源
   - 特殊食材资源（8项）
   - 特殊厨具资源（2项）
   - 环境音效资源（3项）
   - 次要动画资源（5项）

## 六、资源管理建议

1. **资源命名规范**：
   - 使用清晰的命名格式，如：资源类型_资源名称_状态_变体
   - 例如：ingredient_tomato_raw.png，sound_cooking_cutting.wav

2. **资源存放结构**：
   - 按资源类型和子分类存放
   - 例如：Assets/Resources/pngs/ingredients/，Assets/Resources/Sounds/cooking/，Assets/Resources/Animations/characters/

3. **资源优化建议**：
   - 图片资源：使用适当的压缩格式，如PNG 8位或WebP
   - 音频资源：使用适当的压缩格式，如OGG或MP3
   - 动画资源：优化关键帧数量，减少不必要的动画帧

4. **资源版本管理**：
   - 对资源进行版本控制，便于回滚和更新
   - 使用资源清单文件记录资源版本和依赖关系

5. **资源预加载策略**：
   - 营业前预加载常用资源
   - 使用资源管理器进行统一管理和缓存

## 七、下一步行动

1. 优先准备高优先级的核心资源
2. 制定详细的资源制作和采购计划
3. 建立资源管理系统，确保资源的有效管理和使用
4. 定期检查资源准备进度，及时调整计划
5. 与开发团队紧密配合，确保资源需求与开发进度同步