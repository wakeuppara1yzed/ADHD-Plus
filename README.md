# ADHD+

[English](https://github.com/wakeuppara1yzed/ADHD-Plus/blob/main/README.md) · [Русский](https://github.com/wakeuppara1yzed/ADHD-Plus/blob/main/docs/README.ru.md) · [简体中文](https://github.com/wakeuppara1yzed/ADHD-Plus/blob/main/docs/README.zh-CN.md) · [日本語](https://github.com/wakeuppara1yzed/ADHD-Plus/blob/main/docs/README.ja.md)

[**Download for Windows x64**](https://github.com/wakeuppara1yzed/ADHD-Plus/releases/download/v0.7.0/ADHD-Plus-Setup-0.7.0-x64.exe) · [**macOS and Linux preview**](#preview)  ·  [VPN and proxy setup](#vpn-windows)  ·  [All releases](https://github.com/wakeuppara1yzed/ADHD-Plus/releases)

[![Donate USDT](https://raw.githubusercontent.com/wakeuppara1yzed/ADHD-Plus/v0.7.0/docs/donate.svg)](#donate)

**Instagram Reels, TikTok, and YouTube Shorts in one phone-sized window on Windows, macOS and Linux.**

Click a platform name to switch feeds. Scroll to watch the next video. Each service keeps its own recommendations, follows, and account.

The window opens at about 394 × 780 pixels. You can tuck it beside a chat, resize it to fit a second monitor, or pin it above another window. If you prefer the keyboard, press **Alt + 1**, **Alt + 2**, or **Alt + 3** to jump straight to a feed.

<img src="https://raw.githubusercontent.com/wakeuppara1yzed/ADHD-Plus/v0.7.0/docs/home.png" width="320" alt="ADHD+ home screen showing the three feeds, browser selector, and connection mode">

**Automatic updates from 0.7.0** · Install this release once. At startup ADHD+ checks GitHub for newer signed releases, including previews. It shows download progress and time remaining, installs the update, then restarts. On Linux, approve the package manager prompt. On macOS, keep ADHD+.app in a writable Applications folder. Click the bell next to ADHD+ to read the changes and dismiss it for that version.

<a name="preview"></a>

## macOS and Linux preview · 0.7.0

Choose the build for your computer on the [0.7.0 release page](https://github.com/wakeuppara1yzed/ADHD-Plus/releases/tag/v0.7.0). These are test builds. [Windows 0.5.0](https://github.com/wakeuppara1yzed/ADHD-Plus/releases/tag/v0.5.0) remains the stable release.

| Platform | Installation |
| --- | --- |
| macOS 13+ · Intel | [Download the Intel ZIP](https://github.com/wakeuppara1yzed/ADHD-Plus/releases/download/v0.7.0/ADHD-Plus-0.7.0-macOS-Intel.zip), extract it and drag **ADHD+.app** to Applications. |
| macOS 13+ · Apple silicon (M series) | [Download the Apple silicon ZIP](https://github.com/wakeuppara1yzed/ADHD-Plus/releases/download/v0.7.0/ADHD-Plus-0.7.0-macOS-Apple-Silicon.zip), extract it and drag **ADHD+.app** to Applications. |
| Debian 12+ · amd64 | [Download the .deb](https://github.com/wakeuppara1yzed/ADHD-Plus/releases/download/v0.7.0/adhd-plus_0.7.0_amd64.deb). In the download directory, run `sudo apt install ./adhd-plus_0.7.0_amd64.deb`. |
| Arch Linux · x86_64 | [Download the package](https://github.com/wakeuppara1yzed/ADHD-Plus/releases/download/v0.7.0/adhd-plus-0.7.0-1-x86_64.pkg.tar.zst). In the download directory, run `sudo pacman -U ./adhd-plus-0.7.0-1-x86_64.pkg.tar.zst`. |

On a Mac, check **Apple menu → About This Mac**. Choose Intel for an Intel processor or Apple silicon for an M-series chip. The builds are ad hoc signed, without an Apple Developer ID or notarization. [macOS may block the first launch](https://support.apple.com/en-us/102445). Linux users can open **ADHD+** from the app menu or run `adhd-plus`. Some Wayland desktops control window position and pinning.

**First launch on macOS**

If macOS says Apple could not verify the app, click Done. Only if you trust the source and have checked the ZIP against [SHA256SUMS.txt](https://github.com/wakeuppara1yzed/ADHD-Plus/releases/download/v0.7.0/SHA256SUMS.txt), open System Settings → Privacy & Security → Security, find ADHD+.app, click Open Anyway and confirm. If macOS reports malware or a damaged app, stop.

The preview includes its own browser engine. Select a feed and sign in on the site. Your usual browser sessions stay separate. [Google may reject sign-in in embedded browsers](https://support.google.com/accounts/answer/7675428?hl=en). Please test sign-in, playback, likes and feed switching with your own accounts.

**Network.** Leave System selected to use your normal connection or a system VPN. For an app-specific proxy, first start a SOCKS5 client listening on `127.0.0.1:10808`, click the connection label and confirm. Manage the client manually. Automatic Happ startup and shutdown, and the Edge/Chrome selector, are Windows features.

[Build instructions and test checklist](https://github.com/wakeuppara1yzed/ADHD-Plus/blob/main/docs/desktop.md) · [Report a problem](https://github.com/wakeuppara1yzed/ADHD-Plus/issues)

## Windows installation

1. Open **Releases** on this repository and download `ADHD-Plus-Setup-0.7.0-x64.exe`.
2. Run the installer and select whether to create a desktop shortcut.
3. Launch **ADHD+** from the Start menu or desktop. Choose a feed and sign in on the website if you want personalized recommendations.

You need Windows 10 version 1809 or later, or Windows 11, on an x64 PC with internet access and Microsoft Edge or Google Chrome installed. The installer is unsigned, so Windows may display a publisher warning.

## Key features

- **One window for three platforms.** Switch between Reels, TikTok, and Shorts with a click or a keyboard shortcut.
- **Personalized feeds.** Sign in on each platform and keep your sessions in dedicated browser profiles.
- **Always on top.** Pin the resizable window beside another app.
- **[Optional Happ integration](#optional-happ-connection).** Route video feeds through a local SOCKS5 proxy.
- **Single-file installer.** Install ADHD+ for your Windows account and launch it from the desktop or Start menu.

## Controls

| Action | How |
| --- | --- |
| Browse videos | Scroll up or down over the feed |
| Switch platforms | Click a platform name in the top bar |
| Jump to Reels, TikTok, or Shorts | Press **Alt + 1**, **Alt + 2**, or **Alt + 3**, respectively |
| Return home | Click **ADHD+** or press **Alt + Home** |
| Restore the default size | Click the phone icon to the left of the pin. The app restores its monitor, position and size on launch. If the monitor is unavailable, the window opens on an available display. |
| Keep the window on top | Click the pin in the title bar |
| Open the controls guide | Click **ⓘ** on the home screen |

## Interface language

Click the language code at the top of the home screen to choose English, Russian, Simplified Chinese, Arabic, Japanese, Korean, Turkish, Spanish, German, French, Portuguese or Hindi. ADHD+ remembers your choice. Websites receive your Windows language preference and may follow their own account settings.

## Accounts and playback · Windows

ADHD+ opens each platform’s official website through Edge or Chrome. Choose your browser at the bottom of the home screen. Each combination of browser, platform, and connection mode has a separate local profile, so you may need to sign in even if you already use that site in your everyday browser.

ADHD+ keeps each opened feed in memory. Switching platforms pauses the current video and returning resumes it. A video paused manually stays paused. The app controls playback through a private browser pipe restricted to the app’s separate browser profiles. If automatic pause is unavailable, the window title shows “Pause manually”.

Closing the app, changing browsers or connection modes, and reloading the page can reset your place. The website may also replace a video. Each website controls its own language, playback, recommendations, and sign-in requirements.

Uninstalling ADHD+ leaves local profiles and preferences on the computer. If you share a Windows account, sign out of each website before uninstalling.

<a name="vpn-windows"></a>

## VPN and proxy setup · Windows

ADHD+ 0.7.0 works without a VPN. To change the connection, click the **ADHD+** logo to return home. The label at the bottom shows the **current** mode. Click it and confirm only if you want to switch. Changing modes closes open feeds and uses separate sign-ins.

| What you have | Mode in ADHD+ | Who starts and stops the connection? |
| --- | --- | --- |
| [Happ for ADHD+ only](#optional-happ-connection) | Happ | ADHD+ |
| [A VPN app, WireGuard, OpenVPN or a Windows VPN](#other-vpns) | System | You or your VPN client |
| [A proxy address, PAC URL or another proxy client](#other-proxies) | System | Windows or your proxy client |

### Optional Happ connection

**For a VPN that follows ADHD+**, start with Happ disconnected. ADHD+ uses a local SOCKS5 proxy for its feeds. The rest of Windows keeps its usual connection unless another app is explicitly set to use the same proxy.

#### 1. Set up your server in Happ

1. Download [Happ for Windows x64](https://www.happ.su/main) and install it in the default folder `C:\Program Files\FlyFrogLLC\Happ`. You need a working server or subscription from your provider.
2. Open Happ and click **+**. Choose the option that matches what your provider sent you.

   | Provider gives you | What to do in Happ |
   | --- | --- |
   | Subscription URL or server link | Copy the entire link, import it from the clipboard and select a server from the list. |
   | SOCKS5 host and port | Choose **Manual Input → SOCKS5**. Enter the provider’s host, port and credentials if required, then save. |
   | VLESS, VMess, Trojan, Shadowsocks or Hysteria2 settings | Choose **Manual Input**, select that protocol and enter the values from your provider. |

   See [Happ’s import instructions](https://www.happ.su/main/faq/adding-configuration-subscription). Keep server links, passwords and configuration files private.
3. Connect in Happ once to check the server, then **disconnect**. Leave the working server selected. If you usually use Happ across Windows, leave **TUN** enabled while disconnected.

#### 2. Check the local proxy

In Happ settings, find the local SOCKS5 port under the LAN connection settings. Labels vary by version. Use these values on your PC.

| Setting | Value |
| --- | --- |
| Local address | `127.0.0.1` (this PC) |
| Local SOCKS5 port | `10808` |
| Allow connections from LAN | Off |
| Windows manual proxy | Leave unchanged. You do not need to add the Happ address here. |

**Keep the two ports separate.** A provider might give you a remote server on port `443`. Keep `443` in the server profile. ADHD+ connects to Happ locally on `10808`. It checks that Happ’s own Xray process owns this port, so another SOCKS5 client listening there will not work in Happ mode.

#### 3. Connect and check the result

1. Open ADHD+. If the home screen says **Connection · System**, click it and confirm. If it says **Connection · Happ**, you are already set up. ADHD+ remembers the mode.
2. Open a feed. When ADHD+ starts the connection, Happ should connect with TUN and its system proxy temporarily disabled. Minimize ADHD+ or switch feeds to keep the session active.
3. Close ADHD+ with **X** or **Alt+F4**. Check that Happ disconnects and your previous TUN and system proxy settings return. Happ may stay in the tray.
4. To use Happ across Windows afterward, enable **TUN** in Happ if needed and click **Connect**. Disconnect in Happ when finished.

**Already connected manually?** ADHD+ uses the existing Happ connection and leaves it running on exit. To get app-only behavior again, close ADHD+, disconnect Happ and reopen ADHD+. Switching to System also ends a session started by ADHD+.

### Other VPNs

Select **Connection · System** in ADHD+. Connect before opening a feed. After connecting, reopen ADHD+ if it was already running. Close the app and disconnect in your VPN client when finished. Closing ADHD+ alone leaves these VPNs running.

- **VPN apps such as Proton VPN, NordVPN or Surfshark.** Install your provider’s Windows app, sign in, select a location and connect. Start with full-device routing. If you use [split tunneling](https://protonvpn.com/support/protonvpn-split-tunneling), include the browser selected in ADHD+ (`msedge.exe` or `chrome.exe`). A browser-wide rule can also affect ordinary browser windows.
- **WireGuard (.conf).** Install [WireGuard for Windows](https://www.wireguard.com/install/). Choose **Import tunnel(s) from file**, select the provider’s Windows configuration and click **Activate**. Choose **Deactivate** to stop. Use a provider profile that routes internet traffic. [Windows walkthrough](https://protonvpn.com/support/wireguard-manual-windows).
- **OpenVPN (.ovpn).** Install OpenVPN Connect and [import the profile](https://openvpn.net/connect-docs/import-profile/) from a file or the URL supplied by your provider. Enter credentials if prompted and switch the profile on. Use the same switch to disconnect.
- **Windows built-in VPN, including IKEv2.** Go to **Settings → Network & internet → VPN → Add VPN**. Choose **Windows (built-in)**, enter the server address, VPN type and sign-in method supplied by your provider, save and select **Connect**. [Microsoft’s VPN guide](https://support.microsoft.com/en-us/windows/experience/connectivity-networking/connect-to-a-vpn-in-windows).

### Other proxies

Use **Connection · System**. ADHD+ 0.7.0 has no custom proxy address or password field. Windows proxy settings also affect other applications that honor them. Record the previous settings before making changes.

- **HTTP proxy for web traffic.** Go to **Settings → Network & internet → Proxy → Manual proxy setup**. Enable the proxy, enter the host and port separately and save. Use a proxy that supports HTTPS sites. If the proxy itself requires an HTTPS connection, use the provider’s client or setup script.
- **Automatic configuration (PAC).** Under **Proxy → Automatic proxy setup**, enable **Use setup script**, paste the provider’s script URL and save. Only use a script from a trusted source. [Microsoft’s proxy guide](https://support.microsoft.com/en-us/windows/experience/connectivity-networking/use-a-proxy-server-in-windows).
- **SOCKS5 or encrypted proxy clients.** For a SOCKS5 server, you can use [Happ’s manual setup](#optional-happ-connection) above and switch to Happ mode. To keep using a different client such as [v2rayN](https://github.com/2dust/v2rayN/wiki/Description-of-system-proxy-routing) or Clash Verge Rev, import your provider’s profile there, select a server and enable its **System Proxy** or **TUN** mode. Keep ADHD+ in System mode. A local SOCKS5 listener by itself does not change Windows routing.

When finished, restore the previous Windows proxy settings or disable the client’s system proxy or TUN mode before exiting it.

### Troubleshooting

| Symptom | What to check |
| --- | --- |
| **Happ is offline** | Test the selected server in Happ. Check the default installation folder and local port `10808`. Resolve any port conflict, then click **Try again**. Happ mode never switches to System automatically. |
| Happ stayed connected after exit | A manual session stays active. After a crash or **End task**, disconnect in Happ and restore TUN and the system proxy manually. |
| A site works in your browser but not in ADHD+ | A VPN extension in your everyday browser does not carry over to ADHD+ profiles. Use a Windows client and check its routing rules for the selected browser. |
| You want to verify routing | In System mode, check the VPN client’s traffic log for the selected browser while loading a feed. A public IP check in another browser window alone cannot confirm the route used by ADHD+. |

## Build from source · Windows

The app uses C# and Windows Forms. On Windows, run `src\Build.cmd` with the .NET Framework 4.x compiler available. This creates `ADHD+.exe` in the project root.

To build the installer, install Inno Setup 6.7.3 with Russian language support and compile `installer\ADHD.iss`. The output is a single executable in `installer\dist\`.

Inter is bundled under the [SIL Open Font License 1.1](https://github.com/wakeuppara1yzed/ADHD-Plus/blob/main/src/fonts/LICENSE_FONT).

## Project status

ADHD+ is an independent desktop app. It is not affiliated with Instagram, TikTok, YouTube, or Happ. Changes to the websites or browsers can affect how the feeds work.

<a name="donate"></a>

## Support ADHD+

If you enjoy using ADHD+ and would like to support its development, you can donate **USDT on the TRON network (TRC-20)**.

```text
TMiSLzYhAUUtyTv1FtgQFVcNanESZ58yEr
```
