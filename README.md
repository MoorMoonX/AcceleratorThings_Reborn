# Accelerator Things (Reborn)

Accelerator Things adds five new kinds of accelerator gadgets to **Slime Rancher 2**:

- **Triaccelerator** — splits objects travelling through the accelerator path into two separate directions.
- **Upccelerator** — fires objects up at an incline.
- **Vaccelerator** — boosts the speed of objects passing through it and projects a vacuum stream that pulls items off the ground or out of storage.
- **Accelefilter** — a customisable filter ring: the item type shown on its display is sent onto a separate path, and everything else is boosted along the other path.
- **Bigccelerator** — launches large objects at high speed, including the player.

All five accelerator variants can be purchased from the ProntoMart as soon as the Accelerator is unlocked.

## Requirements

- Slime Rancher 2 **1.3.0** (Steam, Windows)
- [MelonLoader](https://github.com/LavaGang/MelonLoader/) **0.7.5**

## Installation

1. Install MelonLoader 0.7.5 for Slime Rancher 2.
2. Copy `AcceleratorThings.dll` into the game's `Mods` folder (for example `...\Slime Rancher 2\Mods\`).
3. Start the game. The mod loads automatically and needs no extra configuration.

This build is for Slime Rancher 2 1.3.0 only; other game versions are not supported.

## Before you remove or pick things up

- **Back up your saves before installing or removing the mod.** In our test, removing it kept the vanilla progress and items, but every gadget added by this mod, along with its blueprints and Pedia entries, disappeared from the save. Once the game has saved without the mod, only a backup brings them back.
- **Take the item out of an Accelefilter's display before picking the gadget up.** The game does not return the displayed item.

## Languages

Gadget names, descriptions and Pedia text are localised into nine languages: English, 简体中文, 日本語, 한국어, Deutsch, Español, Français, Português and Русский. Other game languages fall back to English.

## Multiplayer

Basic safeguards for **LYCOREIA** co-op sessions are included: when LYCOREIA is installed, the mod detects the session and keeps co-op-sensitive behaviours guarded (items that would normally be destroyed on vacuum are left untouched in a session, and the Bigccelerator only launches the local player). LYCOREIA is optional; single-player does not require it. Single-player has been tested, while **multiplayer play has not been verified yet**.

## Credits and origins

- Original **Accelerator Things** mod and gadget concepts: **Lionmeow** ([Lionmeow/AcceleratorThings](https://github.com/Lionmeow/AcceleratorThings)).
- This fork, **AcceleratorThings_Reborn** ([MoorMoonX/AcceleratorThings_Reborn](https://github.com/MoorMoonX/AcceleratorThings_Reborn)), adapts the mod to Slime Rancher 2 1.3.0 and MelonLoader 0.7.5, adds nine-language localisation and the LYCOREIA co-op safeguards.
- Credit to **Atmudia** for helping immensely with the Addressables and shop systems.

## License

This project is licensed under the **GNU General Public License v3.0 (GPL-3.0)**. See [LICENSE](LICENSE) for the full text.

`AcceleratorThings/LycoreiaClient.cs` is the LYCOREIA SDK client file, Copyright (c) 2026 Rylaix and Kum1te, used under the **MIT License**; see `AcceleratorThings/LycoreiaClient.LICENSE.txt` for the full notice. That MIT notice covers only the SDK file and does not cover LYCOREIA itself.

---

## 中文簡介

**Accelerator Things (Reborn)** 為《Slime Rancher 2》加入五種加速器設施：三向加速器（分成兩條路線）、向上加速器（斜向上發射）、真空加速器（加速並以真空吸流吸取物品）、過濾加速器（把展示的物品分流到另一條路線）及大型加速器（可發射大型物件與玩家）。解鎖遊戲中的加速器後，即可在 ProntoMart 購買。

- **適用版本**：Slime Rancher 2 1.3.0（Steam，Windows）、MelonLoader 0.7.5。
- **安裝**：把 `AcceleratorThings.dll` 放進遊戲目錄的 `Mods` 資料夾，啟動遊戲即可，無需額外設定。
- **備份**：安裝或移除模組前請先備份存檔。實測移除後原版進度與物品保留，但本模組的設施、藍圖與百科項目會從存檔消失；遊戲在沒有模組時存過檔後，只能靠備份找回。
- **收回過濾加速器**：請先取出頂部展示的物品，遊戲不會返還它。
- **語言**：設施名稱、描述與百科文字支援九種語言（英文、簡體中文、日文、韓文、德文、西班牙文、法文、葡萄牙文、俄文），其他語言回退為英文。
- **聯機**：已加入 LYCOREIA 聯機會話的基本保護（未安裝 LYCOREIA 不影響單機）；**單機已測試，聯機尚未驗證**。
- **來源與授權**：原作 Accelerator Things 由 Lionmeow 製作；本專案為移植至 1.3.0 的 Fork（AcceleratorThings_Reborn），依 GPL-3.0 授權。`LycoreiaClient.cs` 為 LYCOREIA SDK 檔案，依 MIT 授權（詳見 `AcceleratorThings/LycoreiaClient.LICENSE.txt`，僅涵蓋該 SDK 檔案）。
