# ADHD+

[**Download for Windows x64**](https://github.com/wakeuppara1yzed/ADHD-Plus/releases/download/v0.4.0/ADHD-Plus-Setup-0.4.0-x64.exe)  ·  [All releases](https://github.com/wakeuppara1yzed/ADHD-Plus/releases)

[![Donate USDT](docs/donate.svg)](#donate)

**Instagram Reels, TikTok, and YouTube Shorts in one phone-sized window for Windows.**

ADHD+ puts all three feeds within a sideways swipe. Scroll to watch the next video on the current platform, or drag across the platform bar to move to another one. Each service keeps its own recommendations, follows, and account.

The window opens at about 394 × 780 pixels. You can tuck it beside a chat, resize it to fit a second monitor, or pin it above another window. If you prefer the keyboard, press **Alt + 1**, **Alt + 2**, or **Alt + 3** to jump straight to a feed.

<img src="docs/home.png" width="320" alt="ADHD+ home screen showing the three feeds, browser selector, and connection mode">

## Install

1. Open **Releases** on this repository and download `ADHD-Plus-Setup-0.4.0-x64.exe`.
2. Run the installer and select whether to create a desktop shortcut.
3. Launch **ADHD+** from the Start menu or desktop. Choose a feed and sign in on the website if you want personalized recommendations.

You need Windows 10 version 1809 or later, or Windows 11, on an x64 PC with internet access and Microsoft Edge or Google Chrome installed. The installer is unsigned, so Windows may display a publisher warning.

## Key features

- **One window for three platforms.** Switch between Reels, TikTok, and Shorts with a swipe or a keyboard shortcut.
- **Personalized feeds.** Sign in on each platform and keep your sessions in dedicated browser profiles.
- **Always on top.** Pin the resizable window beside another app.
- **[Optional Happ integration](#optional-happ-connection).** Route video feeds through a local SOCKS5 proxy.
- **Single-file installer.** Install ADHD+ for your Windows account and launch it from the desktop or Start menu.

## Controls

| Action | How |
| --- | --- |
| Browse videos | Scroll up or down over the feed |
| Switch platforms | Drag left or right across the platform bar, or click a platform name |
| Jump to Reels, TikTok, or Shorts | Press **Alt + 1**, **Alt + 2**, or **Alt + 3**, respectively |
| Return home | Click **ADHD+** or press **Alt + Home** |
| Restore the default size | Click the phone icon to the left of the pin. The window remembers its size when closed. |
| Keep the window on top | Click the pin in the title bar |

## Accounts and playback

ADHD+ opens each platform’s official website through Edge or Chrome. Choose your browser at the bottom of the home screen. Each combination of browser, platform, and connection mode has a separate local profile, so you may need to sign in even if you already use that site in your everyday browser.

ADHD+ keeps each opened feed in memory. Switching platforms pauses the current video and returning resumes it. A video paused manually stays paused. The app controls playback through a private browser pipe restricted to the app’s separate browser profiles. If automatic pause is unavailable, the window title shows “Pause manually”.

Closing the app, changing browsers or connection modes, and reloading the page can reset your place. The website may also replace a video. Each website controls its own language, playback, recommendations, and sign-in requirements.

Uninstalling ADHD+ leaves local profiles and preferences on the computer. If you share a Windows account, sign out of each website before uninstalling.

## Optional Happ connection

New installations use **Connection: System**. Choose **Happ** if you want ADHD+ to start a local proxy for its feeds while the rest of Windows keeps its usual connection.

### Set up Happ for Windows

1. Install [Happ for Windows x64](https://www.happ.su/main) in its default folder, `C:\Program Files\FlyFrogLLC\Happ`. Happ is a separate download. You need your own server or subscription.
2. Open Happ, add your subscription or server, and select a working server. Connect once to check that it works, then disconnect.
3. In Happ settings, check that the local SOCKS5 proxy uses `127.0.0.1` on port `10808`. Keep LAN access disabled. If you normally use Happ for all of Windows, leave **TUN** enabled while disconnected.
4. Open ADHD+. At the bottom of the home screen, click **Connection: System** and confirm the switch. The label changes to **Connection: Happ**. If it already says **Connection: Happ**, keep that setting.
5. Open a feed. You may need to sign in once because System and Happ use separate browser profiles. ADHD+ remembers your choice.

### What happens when you open or close ADHD+

| What you do | What happens |
| --- | --- |
| Open ADHD+ with Happ disconnected | ADHD+ temporarily turns off TUN and the system proxy in Happ, then starts the local proxy. Other apps keep their usual connection unless configured to use that proxy. |
| Minimize ADHD+ or switch feeds | The connection stays active. |
| Close ADHD+ with **X** or **Alt+F4** | ADHD+ disconnects the session it started and restores your previous Happ settings. Happ itself may stay open in the tray. |
| Connect Happ manually before opening ADHD+ | ADHD+ uses the existing local proxy and leaves your connection running when you close the app. |
| Switch back to **Connection: System** | ADHD+ releases its own Happ session and uses the Windows connection. |

**To use Happ for all of Windows afterward**, close ADHD+ normally, check that TUN is enabled in Happ, then click Connect in Happ. Disconnect there when you finish.

**If a feed says “Happ is offline”**, check the selected server, installation folder and SOCKS5 port, then click Retry. ADHD+ never falls back to System automatically. If you force-quit ADHD+ in Task Manager or Windows crashes, automatic cleanup may be skipped. Disconnect in Happ and restore your preferred TUN and system proxy settings manually.

## Build from source

The app uses C# and Windows Forms. On Windows, run `src\Build.cmd` with the .NET Framework 4.x compiler available. This creates `ADHD+.exe` in the project root.

To build the installer, install Inno Setup 6.7.3 and compile `installer\ADHD.iss`. The output is a single executable in `installer\dist\`.

## Project status

ADHD+ is an independent desktop app. It is not affiliated with Instagram, TikTok, YouTube, or Happ. Changes to the websites or browsers can affect how the feeds work.

<a name="donate"></a>

## Support ADHD+

If you enjoy using ADHD+ and would like to support its development, you can donate **USDT on the TRON network (TRC-20)**.

```text
TMiSLzYhAUUtyTv1FtgQFVcNanESZ58yEr
```
