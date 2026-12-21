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

## 越肩缩放轨迹 / Shoulder zoom path

在 `/para` 的步行或骑乘越肩设置中打开「构图」。肩位、高度和最近距离确定起点。用「编辑终点」拖动预览中的坐标轴，或输入 XYZ 偏移，调整镜头拉到最远时的位置。偏移默认为零，原有构图保持不变。<br>
In `/para`, open **Framing** for the on-foot or mounted shoulder camera. Shoulder position, height and minimum distance define the start. Choose **Edit endpoint** to drag the handles or enter XYZ offsets from the original far position. All offsets default to zero.

点击「自动计算横向构图」可一次性设置终点 X 偏移，保留 Y 和 Z。在平视、视场角不变且无遮挡时，角色在画面中的横向位置会随缩放保持稳定。改变起点或最远距离后可重新计算。<br>
**Match horizontal framing** sets the X offset once and leaves Y and Z alone. This keeps the character at the same horizontal position when the camera is level, the field of view is fixed and the path is clear. Run it again after changing the start or the far distance.

![固定肩位与自动计算横向构图的俯视图 / Top view of fixed and matched shoulder framing](docs/images/shoulder-zoom.svg)

## 从 POV+ 迁移 / Moving from POV+

先在插件管理器中停用 POV+，保留它的配置。首次启动时，Parallax 会把已有的镜头设置、校准值和预设复制到独立配置中，原文件保留。之后两个插件的设置分别保存。<br>
Disable POV+ in the plugin installer and keep its configuration. On first launch, Parallax copies your camera settings, calibration and presets into a separate configuration, preserving the original. Each plugin then saves its own settings.

[发布记录 / Releases](https://github.com/pascalial98-hue/Parallax/releases) · [构建 / Build](docs/BUILD.md) · [署名 / Credits](NOTICE.md) · [许可 / License](LICENSE.md) · [AI 使用 / AI usage](docs/AI_USAGE.md)
