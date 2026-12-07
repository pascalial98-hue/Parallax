# 构建 / Build

在 Windows 上使用 .NET 10 SDK 和国服 Dalamud API 15 依赖。仓库初始化阶段沿用原工程的构建名称。<br>
Build on Windows with the .NET 10 SDK and Dalamud CN API 15 references. The source snapshot currently uses the inherited project name.

```powershell
./scripts/build.ps1 -DalamudLibPath '<Dalamud reference directory>'
python scripts/verify_dip17.py src/bin/Release/net10.0-windows7.0
```

构建会运行本地化检查和回归测试。开发用安装包输出在 `src/bin/Release/net10.0-windows7.0/PovPlus/latest.zip`。<br>
The build checks localization, runs the regression suite, and creates a development package at the path above.
