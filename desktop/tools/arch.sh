#!/usr/bin/env bash
set -euo pipefail
pacman -Syu --noconfirm --needed fakeroot binutils zstd file findutils gawk grep gzip sed which
useradd -m builder
cd /home/builder
cp /tools/PKGBUILD .
chown builder:builder PKGBUILD
runuser -u builder -- env VERSION="$VERSION" makepkg --nodeps --noconfirm
pkg="adhd-plus-$VERSION-1-x86_64.pkg.tar.zst"
pacman -Qip "$pkg"
pacman -Qlp "$pkg" | grep 'opt/adhd-plus/resources/app/main.cjs'
pacman -U --noconfirm "$pkg"
runuser -u builder -- test -x /usr/bin/adhd-plus
ldd "$(readlink -f /usr/bin/adhd-plus)" > /tmp/linked
if grep 'not found' /tmp/linked; then exit 1; fi
cp "$pkg" /out/
