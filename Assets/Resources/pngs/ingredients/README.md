# 食材美术资源对接规范

## 资源类型
食材美术资源，包括各种蔬菜、肉类、水产类、主食类等食材的图片资源。

## 资源用途
用于游戏中的食材显示，包括生食材、加工食材和烹饪完成的食材。

## 命名规范
- 命名格式：`ingredient_名称_状态_变体.png`
- 示例：
  - 生番茄：`ingredient_tomato_raw.png`
  - 切好的番茄：`ingredient_tomato_cut.png`
  - 炒好的番茄：`ingredient_tomato_stirfried.png`

## 格式与规格要求
| 属性 | 要求 |
|------|------|
| 格式 | PNG |
| 分辨率 | 128x128像素 |
| 像素密度 | 72 DPI |
| 透明度 | 透明背景 |
| 风格 | 2D卡通风格，色彩鲜明，细节丰富 |

## 质量标准
- 风格统一，符合游戏的2D卡通风格
- 色彩鲜明，对比度适中
- 细节丰富，清晰可见
- 边缘光滑，无锯齿
- 透明背景处理得当，无杂色

## 导入设置
在Unity编辑器中，选中资源后，在Inspector面板中设置以下属性：
- Texture Type: Sprite (2D and UI)
- Sprite Mode: Single
- Pixels Per Unit: 100
- Filter Mode: Bilinear
- Compression: Compressed
- Format: Automatic (Truecolor if transparent, RGB Compressed DXT5 if opaque)

## 资源配置
食材资源需要在`Assets/Data/Config/ingredients.json`文件中进行配置，包含以下信息：
- 资源名称
- 资源ID
- 资源类型
- 价格
- 新鲜度
- 烹饪时间
- 各种状态的精灵路径
- 标签
- 相关动画和音效

## 示例配置
```json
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
```

## 交付与验收
1. 美术团队完成资源制作后，打包资源文件
2. 交付资源包给开发团队
3. 提供资源清单，列出所有资源的名称、类型、规格等信息
4. 开发团队检查资源数量和质量
5. 检查资源是否符合命名规范和格式要求
6. 在Unity项目中测试资源
7. 验收通过后，确认接收资源

## 版权与安全
- 确保所有资源的版权合法
- 避免使用未经授权的资源
- 保护游戏资源的机密性，避免资源泄露给第三方

## 更新日志
| 日期 | 版本 | 更新内容 | 作者 |
|------|------|----------|------|
| 2026-01-18 | 1.0 | 初始版本 | 游戏开发团队 |