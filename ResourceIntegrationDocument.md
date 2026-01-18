# 《街头美食王》资源对接文档

## 一、文档概述

本文档旨在规范《街头美食王》游戏项目中美术、音效、动画等资源的制作、命名、格式和导入流程，确保开发团队与美术团队之间的高效协作，保证资源的一致性和可维护性。

## 二、资源类型与分类

### 1. 资源类型

| 资源类型 | 描述 | 示例 |
|----------|------|------|
| 美术资源 | 游戏中的视觉元素 | 食材图片、厨具图片、角色图片、场景背景 |
| 音效资源 | 游戏中的音效和音乐 | 切菜声、翻炒声、背景音乐 |
| 动画资源 | 游戏中的动画效果 | 切割动画、烹饪动画、顾客动画 |
| UI资源 | 游戏中的界面元素 | 按钮、面板、图标 |

### 2. 资源分类

| 资源分类 | 子分类 | 存储位置 |
|----------|--------|----------|
| 美术资源 | 食材 | Assets/Resources/pngs/ingredients/ |
| 美术资源 | 厨具 | Assets/Resources/pngs/tools/ |
| 美术资源 | 角色 | Assets/Resources/pngs/characters/ |
| 美术资源 | 场景 | Assets/Resources/pngs/scenes/ |
| 音效资源 | 烹饪音效 | Assets/Resources/Sounds/cooking/ |
| 音效资源 | 交互音效 | Assets/Resources/Sounds/interaction/ |
| 音效资源 | 环境音效 | Assets/Resources/Sounds/environment/ |
| 音效资源 | 背景音乐 | Assets/Resources/Sounds/music/ |
| 动画资源 | 食材动画 | Assets/Resources/Animations/ingredients/ |
| 动画资源 | 厨具动画 | Assets/Resources/Animations/tools/ |
| 动画资源 | 角色动画 | Assets/Resources/Animations/characters/ |
| UI资源 | 按钮 | Assets/Resources/UI/buttons/ |
| UI资源 | 面板 | Assets/Resources/UI/panels/ |
| UI资源 | 图标 | Assets/Resources/UI/icons/ |

## 三、资源命名规范

### 1. 通用命名规范

- 使用英文命名，避免中文和特殊字符
- 使用下划线(_)分隔单词，不使用空格或连字符
- 命名清晰、简洁，能准确描述资源内容
- 遵循"资源类型_资源名称_状态_变体"的命名结构
- 保持命名的一致性，相同类型资源使用相同的命名格式

### 2. 美术资源命名

#### 食材资源

- 命名格式：`ingredient_名称_状态_变体.png`
- 示例：
  - 生番茄：`ingredient_tomato_raw.png`
  - 切好的番茄：`ingredient_tomato_cut.png`
  - 炒好的番茄：`ingredient_tomato_stirfried.png`

#### 厨具资源

- 命名格式：`tool_名称_状态_等级.png`
- 示例：
  - 基础砧板：`tool_cuttingboard_normal_level1.png`
  - 高级锅：`tool_wok_advanced_level3.png`

#### 角色资源

- 命名格式：`character_类型_名称_动作.png`
- 示例：
  - 普通顾客：`character_customer_normal_idle.png`
  - VIP顾客：`character_customer_vip_happy.png`
  - 摊主：`character_stallholder_cooking.png`

#### 场景资源

- 命名格式：`scene_名称_时间_天气.png`
- 示例：
  - 街道日景：`scene_street_day_clear.png`
  - 市场夜景：`scene_market_night_rainy.png`

### 3. 音效资源命名

#### 烹饪音效

- 命名格式：`sound_cooking_动作.wav`
- 示例：
  - 切菜声：`sound_cooking_cutting.wav`
  - 翻炒声：`sound_cooking_stirfrying.wav`
  - 油炸声：`sound_cooking_frying.wav`

#### 交互音效

- 命名格式：`sound_interaction_动作.wav`
- 示例：
  - 点击声：`sound_interaction_click.wav`
  - 拖拽声：`sound_interaction_drag.wav`
  - 确认声：`sound_interaction_confirm.wav`

#### 环境音效

- 命名格式：`sound_environment_名称.wav`
- 示例：
  - 街道喧嚣声：`sound_environment_street_noise.wav`
  - 雨声：`sound_environment_rain.wav`

#### 背景音乐

- 命名格式：`sound_music_场景_情绪.wav`
- 示例：
  - 主菜单音乐：`sound_music_mainmenu_relaxed.wav`
  - 营业高峰期音乐：`sound_music_peak_intense.wav`
  - 结算音乐：`sound_music_result_warm.wav`

### 4. 动画资源命名

- 命名格式：`animation_对象_动作_变体.anim`
- 示例：
  - 番茄切割动画：`animation_tomato_cutting_normal.anim`
  - 锅翻炒动画：`animation_wok_stirfrying_loop.anim`
  - 顾客等待动画：`animation_customer_waiting_idle.anim`

### 5. UI资源命名

- 命名格式：`ui_组件_名称_状态.png`
- 示例：
  - 开始按钮：`ui_button_start_normal.png`
  - 金币图标：`ui_icon_gold.png`
  - 主菜单面板：`ui_panel_mainmenu.png`

## 四、资源格式与规格要求

### 1. 美术资源

| 资源类型 | 格式 | 分辨率 | 像素密度 | 透明度 | 备注 |
|----------|------|--------|----------|--------|------|
| 食材 | PNG | 128x128 | 72 DPI | 透明背景 | 支持多种状态 |
| 厨具 | PNG | 256x256 | 72 DPI | 透明背景 | 支持不同等级 |
| 角色 | PNG | 128x128 | 72 DPI | 透明背景 | 支持多种动作 |
| 场景 | PNG | 1024x768 | 72 DPI | 不透明 | 支持日夜交替 |
| UI按钮 | PNG | 128x64 | 72 DPI | 透明背景 | 包含正常/点击/禁用状态 |
| UI图标 | PNG | 64x64 | 72 DPI | 透明背景 | 清晰可见 |

### 2. 音效资源

| 资源类型 | 格式 | 采样率 | 位深度 | 声道 | 长度 | 备注 |
|----------|------|--------|--------|------|------|------|
| 烹饪音效 | WAV/OGG | 44.1 kHz | 16位 | 单声道 | 0.5-2秒 | 清晰、无杂音 |
| 交互音效 | WAV/OGG | 44.1 kHz | 16位 | 单声道 | 0.3-1秒 | 反馈明确 |
| 环境音效 | WAV/OGG | 44.1 kHz | 16位 | 立体声 | 30秒（循环） | 真实、沉浸式 |
| 背景音乐 | WAV/OGG | 44.1 kHz | 16位 | 立体声 | 120秒（循环） | 适配场景氛围 |

### 3. 动画资源

| 资源类型 | 格式 | 帧率 | 帧数 | 长度 | 备注 |
|----------|------|------|------|------|------|
| 食材动画 | Unity动画 | 30 FPS | 15帧 | 0.5秒 | 流畅、自然 |
| 厨具动画 | Unity动画 | 30 FPS | 15帧 | 0.3-1秒 | 循环或一次性 |
| 角色动画 | Unity动画 | 30 FPS | 15帧 | 0.5-1秒 | 表情和动作清晰 |

## 五、资源制作流程

### 1. 资源需求确认

1. 游戏设计团队根据需求文档提出资源需求
2. 美术团队确认资源需求，包括数量、规格、风格等
3. 双方签订资源制作协议，明确交付时间和质量要求

### 2. 资源制作

1. 美术团队根据设计文档和参考图制作资源
2. 制作过程中保持与游戏设计团队的沟通，及时调整
3. 确保资源符合命名规范、格式要求和风格统一

### 3. 资源审核

1. 美术团队完成资源制作后，进行内部审核
2. 提交资源给游戏设计团队进行外部审核
3. 审核通过后进入资源导入流程
4. 审核不通过则返回修改，直到符合要求

### 4. 资源导入

1. 开发团队将审核通过的资源导入Unity项目
2. 按照资源分类存储到指定位置
3. 设置资源属性，确保正确配置
4. 编写资源配置文件，记录资源信息

### 5. 资源测试

1. 在游戏中测试资源的显示效果和性能
2. 测试资源在不同设备上的表现
3. 确保资源不影响游戏帧率和稳定性
4. 测试资源的交互效果

### 6. 资源优化

1. 根据测试结果优化资源
2. 调整资源大小、格式或质量
3. 确保资源的加载和使用效率

### 7. 资源更新

1. 如需更新资源，重复上述流程
2. 确保更新后的资源与现有资源兼容
3. 记录资源更新日志

## 六、资源导入与配置

### 1. 美术资源导入

1. 将美术资源复制到指定文件夹
2. 在Unity编辑器中选中资源
3. 在Inspector面板中设置以下属性：
   - Texture Type: Sprite (2D and UI)
   - Sprite Mode: Single
   - Pixels Per Unit: 100
   - Filter Mode: Bilinear
   - Compression: Compressed
   - Format: Automatic (Truecolor if transparent, RGB Compressed DXT5 if opaque)
4. 点击"Apply"按钮应用设置

### 2. 音效资源导入

1. 将音效资源复制到指定文件夹
2. 在Unity编辑器中选中资源
3. 在Inspector面板中设置以下属性：
   - Load Type: Decompress On Load (短音效) 或 Compressed In Memory (长音效)
   - Compression Format: Vorbis
   - Quality: 0.7
   - Force To Mono: 单声道音效勾选，立体声音效不勾选
4. 点击"Apply"按钮应用设置

### 3. 动画资源导入

1. 将动画资源（如Sprite Sheet）复制到指定文件夹
2. 在Unity编辑器中选中资源
3. 在Inspector面板中设置以下属性：
   - Texture Type: Sprite (2D and UI)
   - Sprite Mode: Multiple
   - Pixels Per Unit: 100
   - Filter Mode: Bilinear
   - Compression: Compressed
4. 点击"Sprite Editor"按钮，切割Sprite Sheet
5. 创建动画控制器，将动画片段添加到控制器中
6. 将动画控制器赋值给相应的游戏对象

### 4. UI资源导入

1. 将UI资源复制到指定文件夹
2. 在Unity编辑器中选中资源
3. 在Inspector面板中设置以下属性：
   - Texture Type: Sprite (2D and UI)
   - Sprite Mode: Single
   - Pixels Per Unit: 100
   - Filter Mode: Point (no filter)
   - Compression: Compressed
   - Format: Automatic (Truecolor if transparent, RGB Compressed DXT5 if opaque)
4. 点击"Apply"按钮应用设置

## 七、资源配置文件

### 1. 资源配置文件格式

使用JSON格式存储资源配置信息，便于读取和管理。

#### 食材配置文件示例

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

#### 厨具配置文件示例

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

### 2. 资源配置文件管理

1. 配置文件存储在Assets/Data/Config/文件夹中
2. 每个资源类型对应一个配置文件
3. 配置文件使用ScriptableObject或JSON格式
4. 使用ConfigManager加载和管理配置文件

## 八、资源协作与版本控制

### 1. 资源协作工具

- 使用Git进行版本控制
- 建立资源库，便于资源管理和共享
- 使用云存储服务（如Google Drive、Dropbox）存储原始资源文件
- 建立资源审核和反馈机制

### 2. 资源版本控制

1. 为每个资源添加版本号
2. 使用Git提交资源文件和配置文件
3. 编写清晰的提交信息，说明资源的变更内容
4. 定期备份资源库

### 3. 资源命名冲突处理

1. 建立资源命名规范，避免冲突
2. 使用唯一的资源ID标识资源
3. 定期检查资源库，清理重复资源
4. 使用资源管理工具检测命名冲突

## 九、资源质量标准

### 1. 美术资源质量标准

- 风格统一，符合游戏的2D卡通风格
- 色彩鲜明，对比度适中
- 细节丰富，清晰可见
- 边缘光滑，无锯齿
- 透明背景处理得当，无杂色

### 2. 音效资源质量标准

- 清晰无杂音
- 音量适中，不刺耳
- 符合场景氛围
- 循环音效过渡自然
- 交互音效反馈明确

### 3. 动画资源质量标准

- 流畅自然，无卡顿
- 动作符合物理规律
- 帧率稳定
- 循环动画过渡平滑
- 与音效同步

### 4. UI资源质量标准

- 清晰可见，易于识别
- 风格统一，符合游戏整体风格
- 交互反馈明确
- 适配不同分辨率
- 支持多种状态

## 十、资源优化建议

### 1. 美术资源优化

- 使用适当的分辨率，避免过大或过小
- 压缩图片，减少文件大小
- 使用图集（Sprite Atlas）合并多个小图片
- 避免过度使用透明通道
- 使用Mipmap优化远处物体的显示效果

### 2. 音效资源优化

- 压缩音频文件，减少文件大小
- 使用合适的音频格式（WAV适合高质量音效，OGG适合压缩音频）
- 短音效使用Decompress On Load，长音效使用Compressed In Memory
- 循环音效确保过渡自然

### 3. 动画资源优化

- 减少动画帧数，避免过度动画
- 使用动画状态机管理复杂动画
- 避免在动画中使用过多的骨骼或关键帧
- 使用动画重定向技术复用动画

### 4. 资源加载优化

- 预加载常用资源，减少运行时加载时间
- 使用异步加载技术，避免阻塞主线程
- 实现资源缓存机制，避免重复加载
- 及时释放不使用的资源

## 十一、资源管理工具

### 1. Unity内置工具

- Sprite Editor：用于切割Sprite Sheet和编辑Sprite
- Animation Editor：用于创建和编辑动画
- Audio Mixer：用于混音和音量控制
- Profiler：用于分析资源性能

### 2. 第三方工具

- Adobe Photoshop：用于制作和编辑美术资源
- Adobe Animate：用于制作2D动画
- Audacity：用于编辑和处理音效
- TexturePacker：用于创建Sprite Atlas
- Asset Store插件：用于资源管理和优化

## 十二、资源交接流程

### 1. 资源交付

1. 美术团队完成资源制作后，打包资源文件
2. 交付资源包给开发团队
3. 提供资源清单，列出所有资源的名称、类型、规格等信息
4. 提供资源设计说明，解释资源的使用场景和效果

### 2. 资源验收

1. 开发团队接收资源包
2. 检查资源数量和质量
3. 检查资源是否符合命名规范和格式要求
4. 在Unity项目中测试资源
5. 验收通过后，确认接收资源

### 3. 资源文档

1. 提供资源制作文档，说明资源的制作过程和技术细节
2. 提供资源使用文档，说明资源的使用方法和注意事项
3. 提供资源更新日志，记录资源的变更历史

## 十三、资源安全与版权

1. **资源版权**：
   - 确保所有资源的版权合法
   - 避免使用未经授权的资源
   - 购买或获取资源的合法许可

2. **资源保密**：
   - 保护游戏资源的机密性
   - 避免资源泄露给第三方
   - 使用加密技术保护重要资源

3. **资源备份**：
   - 定期备份资源库
   - 建立异地备份机制
   - 确保资源的安全性和完整性

## 十四、常见问题与解决方案

| 问题 | 可能原因 | 解决方案 |
|------|----------|----------|
| 资源显示异常 | 资源格式或配置错误 | 检查资源属性设置，确保正确配置 |
| 资源加载缓慢 | 资源过大或格式不合适 | 优化资源大小和格式，使用异步加载 |
| 游戏帧率下降 | 资源过多或质量过高 | 优化资源，减少资源数量或降低质量 |
| 资源冲突 | 资源命名不规范 | 遵循资源命名规范，使用唯一资源ID |
| 资源不兼容 | 资源格式或版本不兼容 | 确保资源与Unity版本兼容，使用标准格式 |

## 十五、总结

本资源对接文档详细描述了《街头美食王》游戏项目中美术、音效、动画等资源的制作、命名、格式和导入流程。通过遵循本文档的规范和流程，可以确保资源的一致性和可维护性，提高开发团队与美术团队之间的协作效率，保证游戏的质量和性能。

开发团队和美术团队应严格遵循本文档的要求，确保资源的制作、导入和使用符合规范。同时，应根据项目的实际情况和需求，不断优化和更新资源对接流程，提高资源管理的效率和质量。