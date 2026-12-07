# Parallax

<img src="docs/images/parallax-icon.png" width="112" height="112" alt="Parallax">

Parallax 是《最终幻想 XIV》国服的第一人称与越肩镜头插件。低头可以看见自己的身体，也可以把镜头移到肩后，分别调整步行、骑乘和飞行时的构图。<br>
Parallax adds first-person and over-the-shoulder cameras to FFXIV CN. Look down to see your own body, or frame the view over your shoulder with separate controls for walking, riding and flying.

## 安装 / Installation

1. 在 Dalamud 设置的「实验性」页，将下面的地址添加到自定义插件仓库，启用并保存。<br>
   Open the **Experimental** tab in Dalamud settings, add the URL below to **Custom Plugin Repositories**, enable it and save.

   ```text
   https://raw.githubusercontent.com/pascalial98-hue/Parallax/main/repo.json
   ```

2. 在插件安装器里搜索 **Parallax** 并安装。输入 `/para` 打开设置，输入 `/para toggle` 开关镜头功能。<br>
   Search for **Parallax** in the plugin installer. Open settings with `/para` or toggle the camera with `/para toggle`.

## 从 POV+ 迁移 / Moving from POV+

先在插件管理器中停用 POV+，保留它的配置。首次启动时，Parallax 会把已有的镜头设置、校准值和预设复制到独立配置中，原文件保留。之后两个插件的设置分别保存。<br>
Disable POV+ in the plugin installer and keep its configuration. On first launch, Parallax copies your camera settings, calibration and presets into a separate configuration, preserving the original. Each plugin then saves its own settings.

[发布记录 / Releases](https://github.com/pascalial98-hue/Parallax/releases) · [构建 / Build](docs/BUILD.md) · [署名 / Credits](NOTICE.md) · [许可 / License](LICENSE.md) · [AI 使用 / AI usage](docs/AI_USAGE.md)
