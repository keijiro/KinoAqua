# Changelog

All notable changes to this project will be documented in this file.

The format is based on [Keep a Changelog](http://keepachangelog.com/en/1.0.0/)
and this project adheres to [Semantic Versioning](http://semver.org/spec/v2.0.0.html).

## [4.0.1] - 2026-12-18

### Changed

- Optimized the shader by precomputing position-dependent values (gradients, edge pattern and hue-shifted color) in a prepass. The effect now runs about 2.5–3 times faster on the GPU, with minor differences in fine details.

## [4.0.0] - 2026-11-29

### Added

- Added Pass Event property to the Aqua Effect Feature to control the render pass injection point.
- Exposed the effect parameters as public properties on the Aqua Effect component.

### Changed

- Dropped HDRP support. KinoAqua is now a URP-only package.
- Merged the `jp.keijiro.kino.aqua` core package into `jp.keijiro.kino.aqua.universal`.
- Migrated the renderer feature to the Render Graph API. Compatibility mode (non-Render Graph path) is no longer supported.
- Replaced the Shader Graph implementation with a non-graph HLSL shader. The package no longer depends on `jp.keijiro.shadergraphassets`.
- Moved the `OverlayMode` enum to the `Kino.Aqua.Universal` namespace.
- Changed the minimum requirement to Unity 6.3 (Universal RP 17.3.0).
