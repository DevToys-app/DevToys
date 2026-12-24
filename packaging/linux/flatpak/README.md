# Flatpak packaging

This directory contains everything needed to build DevToys as a Flatpak (`app.devtoys.DevToys`). It is self-contained: it can be built in place or copied as-is into a [Flathub](https://github.com/flathub) repository.

## Contents

| Path | Purpose |
| --- | --- |
| `app.devtoys.DevToys.yml` | Flatpak manifest: builds DevToys (pinned to a release tag), the bundled DevToys.Tools plugin, the launcher and the desktop data. |
| `data/` | Desktop entry, AppStream metainfo and icons installed into the app. |
| `sources/nuget/devtoys-linux.json` | Offline NuGet packages for `DevToys.Linux` (restore + publish). |
| `sources/nuget/devtoys-tools.json` | Offline NuGet packages for the `DevToys.Tools` plugin. |
| `sources/node/` | Offline npm cache for the Blazor frontend and the `package-lock.json` it was generated from. |

The manifest builds two architectures (`x86_64` and `aarch64`), selecting the matching .NET runtime pack through `DOTNET_RUNTIME`.

## Building

Requires `flatpak` and `flatpak-builder`, with Flathub configured:

```sh
flatpak remote-add --if-not-exists flathub https://flathub.org/repo/flathub.flatpakrepo
flatpak install flathub \
  org.gnome.Platform//51 org.gnome.Sdk//51 \
  org.freedesktop.Sdk.Extension.dotnet8 org.freedesktop.Sdk.Extension.node22

flatpak-builder --user --force-clean --repo=repo build-dir packaging/linux/flatpak/app.devtoys.DevToys.yml
flatpak build-bundle repo app.devtoys.DevToys.flatpak app.devtoys.DevToys
flatpak install --user app.devtoys.DevToys.flatpak
```

The application is installed as `/app/bin/devtoys` (a small wrapper around `/app/lib/app.devtoys.DevToys/DevToys.Linux`).

## Updating to a new DevToys release

1. Update the `tag`/`commit` of the `devtoys` module and the `commit` of the `devtoys-tools` module in `app.devtoys.DevToys.yml`.
2. Regenerate the offline sources (both generators come from [flatpak-builder-tools](https://github.com/flatpak/flatpak-builder-tools)):
   * npm: `flatpak-node-generator npm src/app/dev/DevToys.Blazor/package-lock.json -o sources/node/sources.json` (copy the lockfile from the repository into `sources/node/`).
   * NuGet: `flatpak-dotnet-generator.py` for `src/app/dev/platforms/desktop/DevToys.Linux/DevToys.Linux.csproj` (for both `linux-x64` and `linux-arm64`) into `sources/nuget/devtoys-linux.json`, and for `src/DevToys.Tools/DevToys.Tools.csproj` into `sources/nuget/devtoys-tools.json`.
   * Add the `monaco-editor` archive checksum if the version in the build scripts changes.
3. Add the new release to the `<releases>` section of `data/app.devtoys.DevToys.metainfo.xml`.
