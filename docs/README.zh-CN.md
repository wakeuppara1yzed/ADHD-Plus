# ADHD+

[English](https://github.com/wakeuppara1yzed/ADHD-Plus/blob/main/README.md) · [Русский](https://github.com/wakeuppara1yzed/ADHD-Plus/blob/main/docs/README.ru.md) · [简体中文](https://github.com/wakeuppara1yzed/ADHD-Plus/blob/main/docs/README.zh-CN.md) · [日本語](https://github.com/wakeuppara1yzed/ADHD-Plus/blob/main/docs/README.ja.md)

[**下载 Windows x64 版**](https://github.com/wakeuppara1yzed/ADHD-Plus/releases/download/v0.7.0/ADHD-Plus-Setup-0.7.0-x64.exe) · [**macOS 和 Linux 预览版**](#preview) · [VPN 和代理设置](#vpn) · [所有版本](https://github.com/wakeuppara1yzed/ADHD-Plus/releases) · [支持项目](#donate)

**在一个手机屏幕大小的窗口中观看 Instagram Reels、TikTok 和 YouTube Shorts。** 点击名称即可切换平台，返回时可以继续观看。每个平台都有独立的账号、关注列表和推荐内容。

<img src="https://raw.githubusercontent.com/wakeuppara1yzed/ADHD-Plus/v0.7.0/docs/home-zh.png" width="320" alt="ADHD+">

**从 0.7.0 开始自动更新** · 请先手动安装此版本。以后每次启动时，应用会在 GitHub 上检查已签名的新版本（包括预览版），显示下载进度及预计剩余时间，并在安装后重新启动。Linux 用户需确认系统安装提示。macOS 用户请将 ADHD+.app 放在可写的“应用程序”文件夹中。点击主页上 ADHD+ 旁的铃铛即可阅读更新内容，铃铛会隐藏至下次更新。

<a name="preview"></a>

## macOS 和 Linux 预览版 · 0.7.0

请在 [0.7.0 发布页面](https://github.com/wakeuppara1yzed/ADHD-Plus/releases/tag/v0.7.0)选择适合您电脑的测试版本。[Windows 0.5.0](https://github.com/wakeuppara1yzed/ADHD-Plus/releases/tag/v0.5.0) 仍为稳定版。

| 平台 | 安装方法 |
| --- | --- |
| macOS 13 及以上 · Intel | 下载 [Intel ZIP](https://github.com/wakeuppara1yzed/ADHD-Plus/releases/download/v0.7.0/ADHD-Plus-0.7.0-macOS-Intel.zip)，解压后将 **ADHD+.app** 拖入“应用程序”。 |
| macOS 13 及以上 · Apple 芯片（M 系列） | 下载 [Apple 芯片 ZIP](https://github.com/wakeuppara1yzed/ADHD-Plus/releases/download/v0.7.0/ADHD-Plus-0.7.0-macOS-Apple-Silicon.zip)，解压后将 **ADHD+.app** 拖入“应用程序”。 |
| Debian 12 及以上 · amd64 | 下载 [.deb](https://github.com/wakeuppara1yzed/ADHD-Plus/releases/download/v0.7.0/adhd-plus_0.7.0_amd64.deb)，在下载目录中执行 `sudo apt install ./adhd-plus_0.7.0_amd64.deb`。 |
| Arch Linux · x86_64 | 下载 [Arch 软件包](https://github.com/wakeuppara1yzed/ADHD-Plus/releases/download/v0.7.0/adhd-plus-0.7.0-1-x86_64.pkg.tar.zst)，在下载目录中执行 `sudo pacman -U ./adhd-plus-0.7.0-1-x86_64.pkg.tar.zst`。 |

在苹果菜单中打开“关于本机”查看处理器型号。M 系列请选择 Apple 芯片版。两个版本均采用本地临时签名，未使用 Apple Developer ID，也未经过苹果公证。[macOS 可能会阻止首次启动](https://support.apple.com/zh-cn/102445)。在 Linux 上可从应用菜单启动 ADHD+，或运行 `adhd-plus`。部分 Wayland 环境会自行管理窗口位置与置顶行为。

**在 Mac 上首次启动**

如果 Apple 无法验证此应用，请点按“完成”。仅当您信任来源并已对照 [SHA256SUMS.txt](https://github.com/wakeuppara1yzed/ADHD-Plus/releases/download/v0.7.0/SHA256SUMS.txt) 核实 ZIP 校验值后，才可前往“系统设置”→“隐私与安全性”→“安全性”，找到 ADHD+.app，点按“仍要打开”并确认。如果系统提示恶意软件或应用已损坏，请勿运行。

这些版本内置浏览器，与日常浏览器的登录状态相互独立。请选择平台并在网站登录。[Google 可能限制嵌入式浏览器登录](https://support.google.com/accounts/answer/7675428?hl=zh-Hans)。测试时请检查登录、播放、点赞和平台切换。

**网络设置。** 使用普通网络或系统 VPN 时，保留“系统连接”。若需单独使用代理，先启动监听 `127.0.0.1:10808` 的 SOCKS5 客户端，点击主页底部的连接选项并确认。请手动管理客户端。自动控制 Happ 和选择 Edge 或 Chrome 是 Windows 版功能。

[构建和测试说明](https://github.com/wakeuppara1yzed/ADHD-Plus/blob/main/docs/desktop.md) · [反馈问题](https://github.com/wakeuppara1yzed/ADHD-Plus/issues)

## Windows 安装

1. 下载 `ADHD-Plus-Setup-0.7.0-x64.exe`。升级前请先正常关闭 ADHD+。
2. 运行安装程序，选择是否创建桌面快捷方式。程序会安装到当前 Windows 用户账户下。
3. 从桌面或开始菜单启动 ADHD+，选择平台并在官方网站上登录。

需要 Windows 10 1809 或更高版本或 Windows 11（x64）、互联网连接以及 Microsoft Edge 或 Google Chrome。安装程序尚未签名，Windows 可能会提示发布者未知。

## 界面和操作

窗口初始大小约为 394 × 780，实际大小取决于显示缩放比例。关闭时，应用会记住显示器、位置和大小。如果原显示器已断开，窗口会出现在可用的屏幕上。

| 操作 | 方法 |
| --- | --- |
| 浏览视频 | 在视频上滚动鼠标滚轮 |
| 切换平台 | 点击上方的平台名称 |
| 打开 Reels、TikTok、Shorts | 分别按 **Alt + 1**、**Alt + 2**、**Alt + 3** |
| 返回主页 | 点击 **ADHD+** 或按 **Alt + Home** |
| 恢复默认大小 | 点击图钉左侧的手机图标 |
| 窗口置顶 | 点击图钉 |
| 查看帮助 | 点击主页顶部的 **ⓘ** |

点击主页顶部的语言代码即可选择英语、俄语、简体中文、阿拉伯语、日语、韩语、土耳其语、西班牙语、德语、法语、葡萄牙语或印地语。应用会保存选择。各网站收到的是 Windows 语言偏好，网站的账号设置可能优先。

## 账号和播放 · Windows

在主页底部选择 Edge 或 Chrome。ADHD+ 通过浏览器打开各平台的官方网站。浏览器、平台和连接模式的每种组合都有独立的本地配置文件。即使已在日常使用的浏览器中登录，首次打开时也可能需要重新登录。

打开过的内容流会保留在内存中。切换平台时视频会暂停，返回时继续播放。手动暂停的视频会保持暂停。ADHD+ 通过专用通信管道控制自己启动的浏览器实例。如果标题栏显示“请手动暂停”，请在切换前手动暂停视频。

关闭应用、刷新页面、更换浏览器或切换连接模式可能会丢失观看位置。网站也可能替换视频。卸载后，本地配置文件和偏好设置会保留。如果与他人共用 Windows 账户，请先在各网站退出登录。

<a name="vpn"></a>

## VPN 和代理设置 · Windows

ADHD+ 无需 VPN 即可使用。主页底部显示**当前连接模式**。如需更改，请点击并确认。切换模式会关闭已打开的内容流，并使用独立的登录信息。

| 使用场景 | ADHD+ 模式 | 连接由谁控制 |
| --- | --- | --- |
| 仅让 ADHD+ 通过 Happ 连接 | 连接 · Happ | ADHD+ |
| 使用 Windows 上的 VPN | 系统连接 | 用户或 VPN 客户端 |
| 使用其他代理或 PAC | 系统连接 | Windows 或代理客户端 |

### 仅为 ADHD+ 启用 Happ

1. 将 [Happ Windows x64 版](https://www.happ.su/main) 安装到默认目录 `C:\Program Files\FlyFrogLLC\Happ`。请自行准备可用的服务器或订阅。
2. 在 Happ 中点击 **+**。复制完整的服务器或订阅链接，从剪贴板导入并选择服务器。也可以选择手动输入，指定 SOCKS5、VLESS、VMess、Trojan、Shadowsocks 或 Hysteria2，然后填写服务商提供的参数。参考 [Happ 导入说明](https://www.happ.su/main/faq/adding-configuration-subscription)。请勿公开订阅链接、密码或配置文件。
3. 连接一次以确认服务器可用，然后**断开连接**并保留所选服务器。如果平时使用全局 VPN，可以在断开状态下保留 TUN 开关。
4. 在 Happ 的局域网设置中检查本地 SOCKS5 地址 `127.0.0.1` 和端口 `10808`。关闭局域网访问，无需在 Windows 中手动添加此代理。远程服务器端口（如 `443`）按服务商要求填写。ADHD+ 会检查本地端口是否由 Happ 自带的 Xray 进程监听。
5. 在 ADHD+ 主页点击**系统连接**，确认切换。如果已经显示**连接 · Happ**，直接打开内容流即可。

ADHD+ 自行建立连接时会暂时关闭 Happ 的 TUN 和系统代理。除非单独指定了相同代理，其他应用仍使用原有网络。切换平台或最小化窗口不会断开连接。点击 **×**、按 **Alt + F4** 或切回系统连接时，ADHD+ 会断开自己建立的连接并恢复设置。Happ 可能仍在系统托盘中运行。

**如需让整个 Windows 使用 VPN**，请正常关闭 ADHD+，在 Happ 中打开 TUN 并手动连接。若在打开 ADHD+ 前已手动连接 Happ，退出 ADHD+ 后该连接会保留。要恢复仅供应用使用的模式，请先关闭 ADHD+，断开 Happ，再启动 ADHD+。

### 其他 VPN

选择**系统连接**，先连接 VPN，再打开内容流。如果 ADHD+ 已经运行，请重启应用。使用完毕后，在 VPN 客户端中手动断开。

- **Proton VPN、NordVPN、Surfshark**。登录 Windows 客户端，选择地区并连接。若启用[拆分隧道](https://protonvpn.com/support/protonvpn-split-tunneling)，请将所选浏览器的 `msedge.exe` 或 `chrome.exe` 纳入 VPN。此规则可能也会影响普通浏览器窗口。
- **[WireGuard](https://www.wireguard.com/install/)**。导入服务商提供的 `.conf` 文件并激活隧道。请选择包含互联网流量的配置。[Windows 设置示例](https://protonvpn.com/support/wireguard-manual-windows)。
- **[OpenVPN Connect](https://openvpn.net/connect-docs/import-profile/)**。导入 `.ovpn` 文件或配置文件网址，按提示输入凭据并连接。
- **[Windows 内置 VPN（包括 IKEv2）](https://support.microsoft.com/en-us/windows/experience/connectivity-networking/connect-to-a-vpn-in-windows)**。打开“设置 → 网络和 Internet → VPN → 添加 VPN”，选择 Windows 内置提供商，填写服务器地址、VPN 类型和登录方式，保存后连接。

### 其他代理

在**系统连接**模式下，通过 Windows 或外部客户端设置代理。ADHD+ 没有自定义代理地址或密码输入框。更改 Windows 代理也可能影响其他软件，请先记下原设置。

- **HTTP 代理**。进入“设置 → 网络和 Internet → 代理”，在手动设置中分别输入地址和端口。代理需要支持 HTTPS 网站。如果连接代理本身必须使用 HTTPS，请使用服务商的客户端或脚本。
- **PAC**。在自动代理设置中启用设置脚本，粘贴可信服务商提供的脚本网址并保存。[Microsoft 说明](https://support.microsoft.com/en-us/windows/experience/connectivity-networking/use-a-proxy-server-in-windows)。
- **SOCKS5、[v2rayN](https://github.com/2dust/v2rayN/wiki/Description-of-system-proxy-routing) 或 Clash Verge Rev**。SOCKS5 服务器可按上述方法添加到 Happ。使用其他客户端时，请导入配置、选择服务器并启用系统代理或 TUN，ADHD+ 保持系统连接模式。仅开启本地 SOCKS5 端口不会更改 Windows 路由。

使用完毕后请恢复原代理设置，或在退出客户端前关闭其系统代理或 TUN。

### 常见问题

- **Happ 未连接**。检查服务器、安装目录和本地端口 10808。解决端口冲突后点击“重试”。ADHD+ 不会自动切换到系统连接。
- **退出后 Happ 仍处于连接状态**。手动建立的连接会保留。如果应用崩溃或被任务管理器强制关闭，请手动断开并检查 TUN 和系统代理。
- **普通浏览器可以访问，应用却无法访问**。日常浏览器中的 VPN 扩展不会自动应用到 ADHD+ 的独立配置文件。检查 VPN 的浏览器分流规则和打开视频时的流量日志。仅查看其他浏览器窗口中的公网 IP 无法确认 ADHD+ 的实际路由。

## 从源码构建及项目信息 · Windows

在 Windows 中使用 .NET Framework 4.x 编译器运行 `src\Build.cmd`，根目录下将生成 `ADHD+.exe`。使用带俄语支持的 Inno Setup 6.7.3 编译 `installer\ADHD.iss`，单文件安装程序位于 `installer\dist\`。Inter 字体遵循 [SIL Open Font License 1.1](https://github.com/wakeuppara1yzed/ADHD-Plus/blob/main/src/fonts/LICENSE_FONT)。

ADHD+ 是独立项目，与 Instagram、TikTok、YouTube 或 Happ 没有关联。网站或浏览器更新可能影响播放。

<a name="donate"></a>

## 支持 ADHD+

如需支持本项目，可以通过 **TRON 网络（TRC-20）捐赠 USDT**。

```text
TMiSLzYhAUUtyTv1FtgQFVcNanESZ58yEr
```
