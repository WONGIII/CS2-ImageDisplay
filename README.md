# CS2 Image Display 图片显示插件

CounterStrikeSharp 每回合准备时间显示自定义图片插件。

## 功能

- 每回合准备时间（freeze time）开始时在屏幕中央显示自定义图片
- 图片持续显示5秒（可配置）
- 图片URL在配置文件中设置
- 使用 `PrintToCenterHtml` + OnTick 持续刷新，确保图片正确加载显示

## 安装

1. 将 `tupian.dll` 放入 `addons/counterstrikesharp/plugins/tupian/`
2. 启动服务器或热重载：`css_plugins load "Image Display Plugin"`
3. 插件会自动生成配置文件

## 配置文件位置

配置文件自动生成在：

```
addons/counterstrikesharp/configs/plugins/tupian/tupian.json
```

## 配置

```json
{
  "DisplayDuration": 5.0,
  "ImageUrl": "https://example.com/image.png"
}
```

| 配置项 | 默认值 | 说明 |
|--------|--------|------|
| `DisplayDuration` | 5.0 | 图片显示时长（秒） |
| `ImageUrl` | https://example.com/image.png | 图片链接，支持任何公开可访问的URL |

## 指令

| 指令 | 说明 |
|------|------|
| `css_plugins reload "Image Display Plugin"` | 热重载插件（修改配置后） |

## 依赖

- CounterStrikeSharp v201+
- .NET 10.0

## 编译

```bash
dotnet restore
dotnet build
```

dll 输出在 `bin/Debug/net10.0/tupian.dll`
