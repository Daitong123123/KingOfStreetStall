# 厨具美术资源对接规范

## 资源类型
厨具美术资源，包括砧板、锅、炸锅、搅拌机、烤架等厨具的图片资源。

## 资源用途
用于游戏中的厨具显示，包括不同等级和状态的厨具。

## 命名规范
- 命名格式：`tool_名称_状态_等级.png`
- 示例：
  - 基础砧板：`tool_cuttingboard_normal_level1.png`
  - 高级锅：`tool_wok_advanced_level3.png`

## 格式与规格要求
| 属性 | 要求 |
|------|------|
| 格式 | PNG |
| 分辨率 | 256x256像素 |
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
厨具资源需要在`Assets/Data/Config/tools.json`文件中进行配置，包含以下信息：
- 资源名称
- 资源ID
- 资源类型
- 等级
- 价格
- 耐久度
- 效率
- 精灵路径
- 相关动画和音效

## 示例配置
```json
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