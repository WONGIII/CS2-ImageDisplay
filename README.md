# CS2 Image Display 图片显示插件

CounterStrikeSharp 每回合准备时间显示自定义图片插件。

## 功能

- 每回合准备时间（freeze time）开始时在屏幕中央显示自定义图片
- 图片持续显示5秒（可配置）
- 图片URL在配置文件中设置
- 使用 `PrintToCenterHtml` 实现，支持任意外链图片

## 安装

1. 将 `tupian.dll` 放入 `addons/counterstrikesharp/plugins/tupian/`
2. 启动服务器，插件会自动生成配置
3. 修改配置文件中的 `ImageUrl` 为你的图片链接

## 配置

```json
{
  "DisplayDuration": 5.0,
  "ImageUrl": "https://example.com/image.png"
}
```

| 配置项 | 说明 |
|--------|------|
| `DisplayDuration` | 图片显示时长（秒） |
| `ImageUrl` | 图片链接，支持任何公开可访问的URL |

## 指令

| 指令 | 说明 |
|------|------|
| `css_plugins reload tupian` | 热重载插件（修改配置后） |

## 依赖

- CounterStrikeSharp v201+
- .NET 10.0
