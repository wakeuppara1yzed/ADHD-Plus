"""Download a pinned Electron runtime, test it, and build native distribution files."""
from pathlib import Path
import hashlib
import os
import platform
import plistlib
import shutil
import struct
import subprocess
import sys
import tempfile

from stage import ROOT, APP, SRC, VERSION, stage

MAC = sys.platform == 'darwin'
ARCH = {'arm64': 'arm64', 'x86_64': 'x64'}[platform.machine()]
ELECTRON = '45.8.2'
DIST = ROOT / 'dist'
CACHE = ROOT / '.cache'
URL = 'https://github.com/wakeuppara1yzed/ADHD-Plus'
BUNDLE = 'io.github.wakeuppara1yzed.adhdplus'


def run(*args, **kwargs):
    subprocess.run(args, check=True, **kwargs)


def runtime(dest, arch):
    name = f"electron-v{ELECTRON}-{'darwin' if MAC else 'linux'}-{arch}.zip"
    checksums = {s.split()[1]:s.split()[0] for s in (ROOT/'tools/checksums.txt').read_text().splitlines() if s.strip()}
    file = CACHE/name
    if not file.exists():
        run('curl', '-fsSL', '--retry', '3', '-o', file,
            f'https://github.com/electron/electron/releases/download/v{ELECTRON}/{name}')
    if hashlib.sha256(file.read_bytes()).hexdigest() != checksums[name]:
        raise ValueError(f'Bad checksum for {name}')
    run('unzip', '-q', file, '-d', dest)


def fill(resources):
    (resources/'default_app.asar').unlink(missing_ok=True)
    shutil.copytree(APP,resources/'app')


def icns(out):
    # Reuse the PNG representations in the Windows multi-size icon.
    raw = (SRC/'ADHD+.ico').read_bytes()
    chunks = []
    for i in range(struct.unpack_from('<H',raw,4)[0]):
        w, size, pos = struct.unpack_from('<B7xII',raw,6+i*16)
        kind = {16:b'icp4',32:b'icp5',64:b'icp6',128:b'ic07',0:b'ic08'}.get(w)
        if kind:
            chunks.append(kind+struct.pack('>I',size+8)+raw[pos:pos+size])
    data = b''.join(chunks)
    out.write_bytes(b'icns'+struct.pack('>I',8+len(data))+data)


def macos(root, arch):
    bundle = root/'ADHD+.app'
    (root/'Electron.app').rename(bundle)
    contents = bundle/'Contents'
    resources = contents/'Resources'
    fill(resources)
    for name in ('LICENSE','LICENSES.chromium.html'):
        shutil.copyfile(root/name, resources/name)
    info = contents/'Info.plist'
    meta = plistlib.loads(info.read_bytes())
    meta.update(CFBundleName='ADHD+',CFBundleDisplayName='ADHD+',CFBundleIdentifier=BUNDLE,
                CFBundleVersion=VERSION,CFBundleShortVersionString=VERSION,
                LSApplicationCategoryType='public.app-category.entertainment')
    info.write_bytes(plistlib.dumps(meta))
    icns(resources/meta['CFBundleIconFile'])
    for plist in (contents/'Frameworks').glob('*.app/Contents/Info.plist'):
        helper = plistlib.loads(plist.read_bytes())
        helper['CFBundleIdentifier'] = BUNDLE+'.helper.'+hashlib.sha256(plist.parents[1].name.encode()).hexdigest()[:10]
        helper['CFBundleDisplayName'] = plist.parents[1].stem.replace('Electron','ADHD+')
        plist.write_bytes(plistlib.dumps(helper))
    binary = contents/'MacOS'/meta['CFBundleExecutable']
    run('lipo',binary,'-verify_arch','arm64' if arch=='arm64' else 'x86_64')
    run('codesign','--force','--deep','--timestamp=none','--sign','-',bundle)
    run('codesign','--verify','--deep','--strict','--verbose=2',bundle)
    if arch == ARCH:
        check_launch(binary)
    tag = 'Apple-Silicon' if arch=='arm64' else 'Intel'
    archive = DIST/f'ADHD-Plus-{VERSION}-macOS-{tag}.zip'
    payload = root/'payload'
    payload.mkdir()
    bundle.rename(payload/bundle.name)
    shutil.copyfile(ROOT/'FIRST-OPEN.txt', payload/'FIRST-OPEN.txt')
    run('ditto','-c','-k','--norsrc',payload,archive)
    run('ditto','-x','-k',archive,root/'check')
    run('codesign','--verify','--deep','--strict',root/'check/ADHD+.app')
    if (root/'check/FIRST-OPEN.txt').read_bytes() != (ROOT/'FIRST-OPEN.txt').read_bytes():
        raise ValueError('Missing first-launch instructions')


def check_launch(binary):
    # Run the packaged entry point, with a new profile and no account data.
    run(*([] if MAC else ['xvfb-run','-a']),binary,'--adhd-check-startup',timeout=40)


def linux(root):
    target = ROOT/'build/linux'
    if target.exists():
        shutil.rmtree(target)
    opt = target/'opt/adhd-plus'
    opt.parent.mkdir(parents=True)
    shutil.copytree(root,opt,symlinks=True)
    # copytree inherits the private build directory's mode. Installed files must
    # be readable and directories traversable by the desktop user.
    opt.chmod(0o755)
    (opt/'electron').rename(opt/'adhd-plus')
    fill(opt/'resources')
    share = target/'usr/share'
    desktop = share/'applications/adhd-plus.desktop'
    icon = share/'icons/hicolor/256x256/apps/adhd-plus.png'
    for folder in (desktop.parent,icon.parent,target/'usr/bin'):
        folder.mkdir(parents=True,exist_ok=True)
    shutil.copyfile(APP/'icon.png',icon)
    (target/'usr/bin/adhd-plus').symlink_to('/opt/adhd-plus/adhd-plus')
    desktop.write_text("""[Desktop Entry]
Type=Application
Name=ADHD+
Comment=Watch Reels, TikTok and Shorts
Exec=/opt/adhd-plus/adhd-plus
Icon=adhd-plus
Terminal=false
StartupWMClass=adhd-plus
Categories=AudioVideo;Video;
""")
    run('desktop-file-validate',desktop)
    check_launch(opt/'adhd-plus')
    control=target/'DEBIAN/control'
    control.parent.mkdir()
    control.write_text(f"""Package: adhd-plus
Version: {VERSION}
Architecture: amd64
Maintainer: ADHD+ <55475743+wakeuppara1yzed@users.noreply.github.com>
Homepage: {URL}
Section: video
Priority: optional
Installed-Size: {sum(f.stat().st_size for f in opt.rglob('*') if f.is_file())//1024}
Depends: libc6 (>= 2.36), libgtk-3-0 | libgtk-3-0t64, libnotify4, libnss3, libxss1, libxtst6, libatspi2.0-0 | libatspi2.0-0t64, libx11-xcb1, libdrm2, libgbm1, libasound2 | libasound2t64, libxkbcommon0, libxdamage1, libxrandr2, libcups2 | libcups2t64, libsecret-1-0, ca-certificates, xdg-utils, pkexec
Description: Compact desktop viewer for Reels, TikTok and Shorts
 Watch short videos in separate persistent browser sessions.
""")
    deb = DIST/f'adhd-plus_{VERSION}_amd64.deb'
    run('dpkg-deb','--root-owner-group','-Zxz','-z3','--build',target,deb)
    run('dpkg-deb','--info',deb)
    run('docker','run','--rm','-v',f'{DIST}:/out:ro','debian:bookworm-slim','bash','-ec',
        'apt-get update -qq && apt-get install -y --no-install-recommends /out/*.deb >/dev/null && '
        'runuser -u nobody -- test -x /usr/bin/adhd-plus && ldd "$(readlink -f /usr/bin/adhd-plus)" > /tmp/linked && '
        '! grep "not found" /tmp/linked')
    control.unlink()
    control.parent.rmdir()
    # makepkg runs as a regular builder inside a clean Arch container.
    run('docker','run','--rm','-v',f'{target}:/payload:ro','-v',f'{ROOT}/tools:/tools:ro',
        '-v',f'{DIST}:/out','-e',f'VERSION={VERSION}','archlinux:base','bash','/tools/arch.sh')


if __name__ == '__main__':
    if not MAC and (sys.platform!='linux' or ARCH!='x64'):
        raise SystemExit('Use an Intel/Apple Silicon Mac or an x86_64 Linux host')
    stage()
    DIST.mkdir(exist_ok=True)
    CACHE.mkdir(exist_ok=True)
    run('node','--test',ROOT/'test/model.test.cjs')
    with tempfile.TemporaryDirectory() as work:
        root = Path(work)
        runtime(root, ARCH)
        executable = root/('Electron.app/Contents/MacOS/Electron' if MAC else 'electron')
        run(*([] if MAC else ['xvfb-run','-a']),executable,ROOT/'test/smoke.cjs',timeout=80)
        if MAC:
            macos(root, ARCH)
        else:
            linux(root)
    if MAC and '--both-mac' in sys.argv:
        other = 'arm64' if ARCH == 'x64' else 'x64'
        with tempfile.TemporaryDirectory() as work:
            runtime(Path(work), other)
            macos(Path(work), other)
