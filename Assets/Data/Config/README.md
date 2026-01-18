# 资源配置文件对接规范

## 配置文件用途
用于管理游戏中的各种资源配置信息，包括食材、厨具、角色、音效、动画、UI等资源的配置。

## 配置文件类型
- **食材配置**：`ingredients.json` - 配置游戏中的食材资源
- **厨具配置**：`tools.json` - 配置游戏中的厨具资源
- **角色配置**：`characters.json` - 配置游戏中的角色资源
- **音效配置**：`sounds.json` - 配置游戏中的音效资源
- **动画配置**：`animations.json` - 配置游戏中的动画资源
- **UI配置**：`ui.json` - 配置游戏中的UI资源
- **场景配置**：`scenes.json` - 配置游戏中的场景资源

## 配置文件格式
所有配置文件均使用JSON格式，便于读取和管理。

## 配置文件示例

### 食材配置示例
```json
{
  "ingredients": [
    {
      "name": "番茄",
      "id": "tomato",
      "type": "vegetable",
      "price": 5,
      "freshness": 100,
      "cooking_time": 30,
      "sprite_path": "pngs/ingredients/ingredient_tomato_raw",
      "cut_sprite_path": "pngs/ingredients/ingredient_tomato_cut",
      "cooked_sprite_path": "pngs/ingredients/ingredient_tomato_cooked",
      "tags": ["fresh", "raw", "vegetable"],
      "cutting_animation": "Animations/ingredients/animation_tomato_cutting_normal",
      "cooking_sound": "Sounds/cooking/cutting"
    }
  ]
}
```

### 厨具配置示例
```json
{
  "tools": [
    {
      "name": "砧板",
      "id": "cuttingboard",
      "type": "tool",
      "level": 1,
      "price": 100,
      "durability": 100,
      "efficiency": 1.0,
      "sprite_path": "pngs/tools/tool_cuttingboard_normal_level1",
      "cutting_animation": "Animations/tools/animation_cuttingboard_cutting",
      "cutting_sound": "Sounds/cooking/cutting"
    }
  ]
}
```

## 配置文件管理
1. 配置文件存储在`Assets/Data/Config/`文件夹中
2. 每个资源类型对应一个配置文件
3. 配置文件使用ScriptableObject或JSON格式
4. 使用ConfigManager加载和管理配置文件
5. 配置文件需要与实际资源文件保持一致

## 配置文件更新
1. 当添加、修改或删除资源时，需要同步更新对应的配置文件
2. 配置文件更新后，需要测试游戏，确保配置正确
3. 记录配置文件更新日志

## 配置文件验证
1. 开发团队需要验证配置文件的格式和内容是否正确
2. 验证配置文件与实际资源文件的对应关系
3. 验证配置文件的语法和逻辑是否正确

## 交付与验收
1. 开发团队完成配置文件编写后，进行内部验证
2. 提交配置文件给测试团队进行测试
3. 测试通过后，确认配置文件可用

## 版权与安全
- 确保配置文件的安全性，避免被篡改
- 保护配置文件中的敏感信息
- 定期备份配置文件

## 更新日志
| 日期 | 版本 | 更新内容 | 作者 |
|------|------|----------|------|
| 2026-01-18 | 1.0 | 初始版本 | 游戏开发团队 |