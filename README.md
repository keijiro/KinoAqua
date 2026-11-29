# KinoAqua

![screenshot](https://i.imgur.com/AqIJD8rl.jpg)
![gif](https://i.imgur.com/ZiZ0Avs.gif)

**KinoAqua** is a custom post-processing effect for Unity URP that creates a
watercolor effect. The shader implementation of the effect is inspired by
[a Shadertoy effect] created by Florian Berger (flockaroo).

[a Shadertoy effect]: https://www.shadertoy.com/view/ltyGRV#

Note that the shader hasn't been optimized enough for practical use. Although
it's compatible with most of the platforms, it may run significantly slow on
some devices like mobiles.

## System requirements

- Unity 6.3 or later
- Universal Render Pipeline (Render Graph)

## How to install

[Follow those instructions] to set up the scoped registry. Then, you can install
the KinoAqua (`jp.keijiro.kino.aqua.universal`) package via Package Manager.

[Follow those instructions]:
  https://gist.github.com/keijiro/f8c7e8ff29bfe63d86b888901b82644c

## Update note (v3 to v4)

- HDRP support was dropped. KinoAqua is now a URP-only package.
- The `jp.keijiro.kino.aqua` core package was merged into
  `jp.keijiro.kino.aqua.universal`. Remove `jp.keijiro.kino.aqua` from your
  project manifest if it was installed explicitly.
- The shader was changed, so scene references from Aqua Effect need to be
  updated. The references are upgraded automatically: Open each scene that uses
  Aqua Effect once, then save it.

## How to set up

First, you must add the Aqua Effect Feature to the URP Renderer Features list.
Please check [the manual page] if you haven't used renderer features with URP.

The Aqua Effect Feature only provides the Pass Event property, which controls
the render pass injection point. You can control the effect using the Aqua
Effect component.

You should add the Aqua Effect component to cameras to activate the effect.

[the manual page]:
  https://docs.unity3d.com/Manual/urp/urp-renderer-feature.html
