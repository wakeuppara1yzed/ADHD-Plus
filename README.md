# ADHD+

[**Download for Windows x64**](https://github.com/wakeuppara1yzed/ADHD-Plus/releases/download/v1.3.0/ADHD-Plus-Setup-1.3.0-x64.exe)  ·  [All releases](https://github.com/wakeuppara1yzed/ADHD-Plus/releases)

[![Donate USDT](docs/donate.svg)](#donate)

**Instagram Reels, TikTok, and YouTube Shorts in one phone-sized window for Windows.**

ADHD+ puts all three feeds within a sideways swipe. Scroll to watch the next video on the current platform, or drag across the platform bar to move to another one. Each service keeps its own recommendations, follows, and account.

The window opens at about 394 × 780 pixels. You can tuck it beside a chat, resize it to fit a second monitor, or pin it above another window. If you prefer the keyboard, press **Alt + 1**, **Alt + 2**, or **Alt + 3** to jump straight to a feed.

<img src="docs/home.png" width="320" alt="ADHD+ home screen showing the three feeds, browser selector, and connection mode">

## Install

1. Open **Releases** on this repository and download `ADHD-Plus-Setup-1.3.0-x64.exe`.
2. Run the installer and select whether to create a desktop shortcut.
3. Launch **ADHD+** from the Start menu or desktop. Choose a feed and sign in on the website if you want personalized recommendations.

You need Windows 10 version 1809 or later, or Windows 11, on an x64 PC with internet access and Microsoft Edge or Google Chrome installed. The installer is unsigned, so Windows may display a publisher warning.

## Key features

- **One window for three platforms.** Switch between Reels, TikTok, and Shorts with a swipe or a keyboard shortcut.
- **Personalized feeds.** Sign in on each platform and keep your sessions in dedicated browser profiles.
- **Always on top.** Pin the resizable window beside another app.
- **Optional Happ integration.** Route video feeds through a local SOCKS5 proxy.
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

New installations use the Windows network connection. To route ADHD+ through Happ, install Happ separately, select a working server, and configure its local SOCKS5 proxy on `127.0.0.1:10808`. Keep TUN and the system proxy off in Happ. To share the connection with another app, set its SOCKS5 proxy to the same address.

Click **Connection** on the ADHD+ home screen and confirm the switch to Happ. If Happ is unavailable, ADHD+ waits for it and offers a retry. It never switches back to System automatically. Existing Happ users keep their connection mode when upgrading.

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
