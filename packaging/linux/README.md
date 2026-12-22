# Linux desktop integration

This directory contains the desktop metadata for the Linux builds of DevToys (Debian package, Flatpak, RPM, ...). It is maintained here so that packagers can take these files directly from upstream instead of copying them, as recommended by [Flathub](https://docs.flathub.org/docs/for-app-authors/requirements#required-metadata).

## Files

| File | Where packagers install it |
| --- | --- |
| `app.devtoys.DevToys.desktop` | `$PREFIX/share/applications/app.devtoys.DevToys.desktop` |
| `app.devtoys.DevToys.metainfo.xml` | `$PREFIX/share/metainfo/app.devtoys.DevToys.metainfo.xml` |

`$PREFIX` is `/app` inside a Flatpak, `/usr` for system packages and `~/.local` for a per-user install.

Both files use the application id `app.devtoys.DevToys`. It is also the icon name referenced by the `.desktop` file (`Icon=app.devtoys.DevToys`) and the `desktop-id` referenced by the metainfo file, so the icon and the desktop entry must be installed under that name.

## Icons

The Linux icons already live in this repository under `assets/logo/Windows-Linux/`:

* `Stable/Icon-Windows-Linux.png` (512x512) and `Stable/Icon-Windows-Linux.svg`
* `Preview/Icon-Windows-Linux-Preview.png` (512x512) and `Preview/Icon-Windows-Linux-Preview.svg`

Packages should install the matching set as:

* `$PREFIX/share/icons/hicolor/512x512/apps/app.devtoys.DevToys.png`
* `$PREFIX/share/icons/hicolor/scalable/apps/app.devtoys.DevToys.svg`

## Executable

The desktop entry runs `devtoys`, so the package must install an executable with that name in its `PATH` (for example `$PREFIX/bin/devtoys`).

## Maintenance

The `<releases>` section of `app.devtoys.DevToys.metainfo.xml` must be updated when a new version is released (version, date, release notes and link to the GitHub release).
