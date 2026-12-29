# ADHD+

[English](https://github.com/wakeuppara1yzed/ADHD-Plus/blob/main/README.md) · [Русский](https://github.com/wakeuppara1yzed/ADHD-Plus/blob/main/docs/README.ru.md) · [简体中文](https://github.com/wakeuppara1yzed/ADHD-Plus/blob/main/docs/README.zh-CN.md) · [日本語](https://github.com/wakeuppara1yzed/ADHD-Plus/blob/main/docs/README.ja.md)

[**Windows x64 版をダウンロード**](https://github.com/wakeuppara1yzed/ADHD-Plus/releases/download/v0.7.0/ADHD-Plus-Setup-0.7.0-x64.exe) · [**macOS・Linux プレビュー版**](#preview) · [VPN とプロキシの設定](#vpn) · [リリース一覧](https://github.com/wakeuppara1yzed/ADHD-Plus/releases) · [開発を支援する](#donate)

**Instagram Reels、TikTok、YouTube Shorts をスマートフォンほどの大きさのウィンドウで楽しめます。** クリックでサービスを切り替え、戻ったときに続きを再生できます。アカウント、フォロー、おすすめはサービスごとに独立しています。

<img src="https://raw.githubusercontent.com/wakeuppara1yzed/ADHD-Plus/v0.7.0/docs/home-ja.png" width="320" alt="ADHD+">

**0.7.0 からの自動更新** · 今回は手動でインストールしてください。以降は起動時に GitHub で署名済みの新しいリリース（プレビュー版を含む）を確認し、進捗と残り時間を表示します。更新後は自動的に再起動します。Linux ではインストールを承認してください。macOS では書き込み可能な「アプリケーション」に ADHD+.app を置いてください。ホームのベルを押すと変更点が表示され、次の更新までベルが消えます。

<a name="preview"></a>

## macOS・Linux プレビュー版 · 0.7.0

[0.7.0 のリリースページ](https://github.com/wakeuppara1yzed/ADHD-Plus/releases/tag/v0.7.0)からお使いの環境に合うテスト版を選んでください。安定版は引き続き [Windows 0.5.0](https://github.com/wakeuppara1yzed/ADHD-Plus/releases/tag/v0.5.0) です。

| 環境 | インストール方法 |
| --- | --- |
| macOS 13 以降 · Intel | [Intel 版 ZIP](https://github.com/wakeuppara1yzed/ADHD-Plus/releases/download/v0.7.0/ADHD-Plus-0.7.0-macOS-Intel.zip) を展開し、**ADHD+.app** を「アプリケーション」に移動します。 |
| macOS 13 以降 · Apple シリコン（M シリーズ） | [Apple シリコン版 ZIP](https://github.com/wakeuppara1yzed/ADHD-Plus/releases/download/v0.7.0/ADHD-Plus-0.7.0-macOS-Apple-Silicon.zip) を展開し、**ADHD+.app** を「アプリケーション」に移動します。 |
| Debian 12 以降 · amd64 | [.deb](https://github.com/wakeuppara1yzed/ADHD-Plus/releases/download/v0.7.0/adhd-plus_0.7.0_amd64.deb) をダウンロードし、保存先で `sudo apt install ./adhd-plus_0.7.0_amd64.deb` を実行します。 |
| Arch Linux · x86_64 | [Arch パッケージ](https://github.com/wakeuppara1yzed/ADHD-Plus/releases/download/v0.7.0/adhd-plus-0.7.0-1-x86_64.pkg.tar.zst) をダウンロードし、保存先で `sudo pacman -U ./adhd-plus-0.7.0-1-x86_64.pkg.tar.zst` を実行します。 |

Apple メニューの「この Mac について」でプロセッサを確認できます。M シリーズの場合は Apple シリコン版を選びます。Mac 版はアドホック署名のみで、Developer ID 署名と Apple の公証はありません。[初回起動時に macOS がブロックする場合があります](https://support.apple.com/ja-jp/102445)。Linux ではアプリ一覧または `adhd-plus` コマンドから起動します。Wayland 環境によっては、ウィンドウの位置や最前面表示が制限されます。

**Mac での初回起動**

Apple が検証できない場合は「完了」を選びます。入手元を信頼し、ZIP のハッシュを [SHA256SUMS.txt](https://github.com/wakeuppara1yzed/ADHD-Plus/releases/download/v0.7.0/SHA256SUMS.txt) と照合した場合に限り、「システム設定」→「プライバシーとセキュリティ」→「セキュリティ」で ADHD+.app の「このまま開く」を選んで確認します。マルウェアや破損の警告が出た場合は起動しないでください。

内蔵ブラウザーのプロファイルは普段のブラウザーとは別です。フィードを選んで各サイトにログインしてください。[Google は埋め込みブラウザーからのログインを制限することがあります](https://support.google.com/accounts/answer/7675428?hl=ja)。ログイン、再生、いいね、フィードの切り替えをお試しください。

**接続設定。** 通常の回線やシステム全体の VPN では「システム接続」を選びます。アプリ専用のプロキシを使う場合は、先に `127.0.0.1:10808` で SOCKS5 クライアントを起動し、ホーム画面下部の接続表示をクリックして切り替えます。クライアントの起動と終了は手動です。Happ の自動制御と Edge・Chrome の選択は Windows 版の機能です。

[ビルド手順とテスト項目](https://github.com/wakeuppara1yzed/ADHD-Plus/blob/main/docs/desktop.md) · [問題を報告](https://github.com/wakeuppara1yzed/ADHD-Plus/issues)

## Windows へのインストール

1. `ADHD-Plus-Setup-0.7.0-x64.exe` をダウンロードします。更新する場合は、先に ADHD+ を通常の手順で終了してください。
2. インストーラーを実行します。デスクトップにショートカットを作成するか選べます。現在の Windows ユーザー用にインストールされます。
3. スタートメニューまたはデスクトップから ADHD+ を開き、フィードを選んで各公式サイトにログインします。

Windows 10 バージョン 1809 以降または Windows 11（x64）、インターネット接続、Microsoft Edge または Google Chrome が必要です。インストーラーは未署名のため、発行元について Windows が警告を表示する場合があります。

## 画面と操作

初回起動時のサイズは約 394 × 780 で、画面の拡大率に応じて変わります。終了時のモニター、位置、サイズが保存されます。前回のモニターが接続されていない場合は、利用可能な画面に表示されます。

| 操作 | 方法 |
| --- | --- |
| 動画を送る、戻す | 動画の上でマウスホイールを回します |
| サービスを切り替える | 上部のサービス名をクリックします |
| Reels、TikTok、Shorts を開く | 順に **Alt + 1**、**Alt + 2**、**Alt + 3** |
| ホームに戻る | **ADHD+** をクリックするか **Alt + Home** |
| 標準サイズに戻す | ピンの左にあるスマートフォンのアイコン |
| 常に手前に表示する | タイトルバーのピン |
| ヘルプを開く | ホーム画面上部の **ⓘ** |

ホーム画面上部の言語コードをクリックすると、英語、ロシア語、簡体字中国語、アラビア語、日本語、韓国語、トルコ語、スペイン語、ドイツ語、フランス語、ポルトガル語、ヒンディー語から選べます。選択は保存されます。各サイトには Windows の言語設定が渡されますが、アカウントの設定が優先されることがあります。

## アカウントと再生 · Windows

ホーム画面下部で Edge または Chrome を選びます。ADHD+ は各サービスの公式サイトを開きます。ブラウザー、サービス、接続モードの組み合わせごとに専用プロファイルを使用するため、普段のブラウザーでログイン済みでも初回はログインが必要な場合があります。

開いたフィードはメモリに保持されます。切り替えると動画が一時停止し、戻ると再生が再開します。手動で止めた動画は停止したままです。再生制御には ADHD+ 専用のブラウザーと通信するパイプを使います。タイトルバーに「手動で一時停止」と表示された場合は、切り替える前に動画を止めてください。

アプリの終了、ページの再読み込み、ブラウザーや接続モードの変更で再生位置が失われることがあります。サイト側で動画が入れ替わることもあります。アンインストール後もプロファイルと設定は残ります。Windows アカウントを共有している場合は、先に各サイトからログアウトしてください。

<a name="vpn"></a>

## VPN とプロキシの設定 · Windows

ADHD+ は VPN なしでも利用できます。ホーム画面下部には**現在の接続モード**が表示されます。変更するときだけクリックして確認します。切り替えると開いているフィードが閉じ、別のログイン情報が使われます。

| 用途 | ADHD+ のモード | 接続と切断 |
| --- | --- | --- |
| ADHD+ だけで Happ を使う | 接続 · Happ | ADHD+ が管理 |
| Windows 全体で VPN を使う | システム接続 | 利用者または VPN クライアントが管理 |
| その他のプロキシや PAC を使う | システム接続 | Windows またはプロキシクライアントが管理 |

### ADHD+ だけで Happ を使う

1. [Windows x64 版 Happ](https://www.happ.su/main) を既定のフォルダー `C:\Program Files\FlyFrogLLC\Happ` にインストールします。接続先のサーバーまたはサブスクリプションは別途用意してください。
2. Happ の **+** をクリックします。サーバーまたはサブスクリプションのリンク全体をコピーして、クリップボードから取り込みます。手動の場合は SOCKS5、VLESS、VMess、Trojan、Shadowsocks、Hysteria2 のいずれかを選び、提供元の設定値を入力します。[Happ の手順](https://www.happ.su/main/faq/adding-configuration-subscription)も参照してください。リンク、パスワード、構成ファイルは公開しないでください。
3. 使用するサーバーを選び、一度接続して動作を確認してから**切断**します。普段 Windows 全体で VPN を使う場合は、切断した状態で TUN の設定をオンにしておけます。
4. Happ の LAN 設定でローカル SOCKS5 のアドレスが `127.0.0.1`、ポートが `10808` であることを確認し、LAN からのアクセスはオフにします。Windows にこのプロキシを手動で追加する必要はありません。接続先のポートが `443` なら、その値は変更しません。ADHD+ はローカルポートを Happ 付属の Xray が使用していることを確認します。
5. ADHD+ で「システム接続」をクリックして切り替えを確認します。「接続 · Happ」と表示されていれば、そのままフィードを開けます。

ADHD+ が接続を開始するときは、Happ の TUN とシステムプロキシが一時的にオフになります。同じプロキシを指定したアプリを除き、ほかのアプリは通常の回線を使います。最小化やフィードの切り替えでは接続が続きます。**×** または **Alt + F4** で終了するか、システム接続に戻すと、ADHD+ が開始した接続が切断され、以前の設定に戻ります。Happ 自体は通知領域に残ることがあります。

**Windows 全体で使うには**、ADHD+ を通常終了し、Happ の TUN をオンにして手動で接続します。ADHD+ の起動前に手動で接続していた場合は、終了後もその接続が続きます。アプリ専用に戻すには、ADHD+ を閉じ、Happ を切断してから ADHD+ を開き直します。

### その他の VPN

「システム接続」を選び、フィードを開く前に VPN に接続します。起動済みの場合は ADHD+ を開き直してください。使い終わったら VPN クライアントで切断します。

- **Proton VPN、NordVPN、Surfshark**。Windows アプリにログインして地域を選び、接続します。[スプリットトンネリング](https://protonvpn.com/support/protonvpn-split-tunneling)を使う場合は、選択したブラウザーの `msedge.exe` または `chrome.exe` を VPN の対象に含めます。通常のブラウザーウィンドウにも影響することがあります。
- **[WireGuard](https://www.wireguard.com/install/)**。提供元の `.conf` ファイルを取り込み、トンネルを有効にします。インターネット通信が対象となる設定を選んでください。[Windows での設定例](https://protonvpn.com/support/wireguard-manual-windows)。
- **[OpenVPN Connect](https://openvpn.net/connect-docs/import-profile/)**。`.ovpn` ファイルまたはプロファイル URL を取り込み、必要に応じて認証情報を入力し、接続します。
- **[Windows 標準の VPN（IKEv2 など）](https://support.microsoft.com/en-us/windows/experience/connectivity-networking/connect-to-a-vpn-in-windows)**。「設定 → ネットワークとインターネット → VPN → VPN の追加」で Windows 標準のプロバイダーを選びます。提供元のサーバーアドレス、VPN の種類、サインイン方法を入力し、保存して接続します。

### その他のプロキシ

「システム接続」では Windows または外部クライアントで設定します。ADHD+ に任意のプロキシアドレスやパスワードを入力する欄はありません。ほかのアプリにも影響するため、変更前の設定を控えてください。

- **HTTP**。「設定 → ネットワークとインターネット → プロキシ」の手動設定でアドレスとポートを別々に入力します。HTTPS サイトへの対応が必要です。プロキシ自体への接続に HTTPS が必要な場合は、提供元のクライアントかスクリプトを使います。
- **PAC**。自動設定でセットアップスクリプトを有効にし、信頼できる提供元の URL を入力して保存します。[Microsoft の手順](https://support.microsoft.com/en-us/windows/experience/connectivity-networking/use-a-proxy-server-in-windows)。
- **SOCKS5、[v2rayN](https://github.com/2dust/v2rayN/wiki/Description-of-system-proxy-routing)、Clash Verge Rev**。SOCKS5 は上記の手順で Happ に登録できます。別のクライアントではプロファイルを取り込み、サーバーを選んでシステムプロキシまたは TUN を有効にします。ADHD+ はシステム接続のままにします。ローカルポートを開くだけでは Windows の経路は変わりません。

使用後は設定を元に戻すか、クライアントを閉じる前にシステムプロキシや TUN をオフにしてください。

### トラブルシューティング

- **Happ 未接続**。サーバー、インストール先、ポート 10808 を確認します。競合を解消して「再試行」をクリックしてください。システム接続には自動で切り替わりません。
- **終了後も接続が続く**。手動の接続は維持されます。クラッシュや強制終了の後は、Happ で切断し、TUN とシステムプロキシを確認してください。
- **普段のブラウザーでしか開けない**。普段使っている VPN 拡張機能は ADHD+ の専用プロファイルには引き継がれません。選択したブラウザーの経路設定と、フィードを開いたときの VPN 通信ログを確認してください。別のウィンドウで表示した IP アドレスだけでは経路を確認できません。

## ビルドとプロジェクト情報 · Windows

Windows で .NET Framework 4.x コンパイラーを使って `src\Build.cmd` を実行すると、ルートに `ADHD+.exe` が生成されます。ロシア語対応の Inno Setup 6.7.3 で `installer\ADHD.iss` をコンパイルすると、`installer\dist\` に単一のインストーラーが生成されます。Inter フォントは [SIL Open Font License 1.1](https://github.com/wakeuppara1yzed/ADHD-Plus/blob/main/src/fonts/LICENSE_FONT) に基づいて配布されます。

ADHD+ は独立したプロジェクトで、Instagram、TikTok、YouTube、Happ との提携関係はありません。サイトやブラウザーの変更により動作が変わる場合があります。

<a name="donate"></a>

## ADHD+ の開発を支援する

**TRON ネットワーク（TRC-20）の USDT** で開発を支援できます。

```text
TMiSLzYhAUUtyTv1FtgQFVcNanESZ58yEr
```
