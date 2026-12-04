# Frosty YAML Export Plugin 1.0.6.3

This plugin adds the `Export as YAML` feature to [Frosty Editor 1.0.6.3](https://github.com/CadeEvs/FrostyToolsuite), backported from Frosty Editor 1.0.7 with the help of AI.

Only `EBX` assets are supported, like in the 1.0.7 fork.

The plugin was compiled by GitHub Actions. I have reviewed its codes myself and tested it on my own PC.

---

- Right-click an asset in the Data Explorer > **Export as YAML**
- **Tools > Export EBX to YAML** exports all EBX. Existing files will be skipped. The bulk export is sequential and has no folder-skip options.

---

**Source/Credits**

* wavebend

https://github.com/wavebend/FrostyToolsuite/blob/621f9d7c162f7bac5a8c9a361a9f94c31ede45ec/FrostySdk/IO/EbxYamlWriter.cs
