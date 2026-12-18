# VR item system

A small item and equip-slot system for VR in Unity, built on the XR Interaction Toolkit for Quest 2. The player has three slots (left hand, right hand and head) and can pick up, equip, use and release items. New item types are added by writing one small class.

I wrote it in a week in July 2023 as a take-home exercise, with the aim of keeping an interaction system easy to extend.

## How it is put together

- **Slots.** [`ItemSlot`](Scripts/ItemSlots/ItemSlot.cs) holds the item equipped in one slot. [`ItemSlotManager`](Scripts/ItemSlots/ItemSlotManager.cs) handles what happens between slots, such as finding the item in the other hand.
- **Items.** Every item derives from [`BaseItem`](Scripts/Items/BaseItem.cs), which implements [`IUsable`](Scripts/Items/IUsable.cs). An item overrides only the events it cares about: use pressed, use released, secondary use, equipped and released.
- **Input.** [`InputManager`](Scripts/InputManager/InputManager.cs) maps the game's own list of actions to Unity Input System actions through a [ScriptableObject](Scripts/InputManager/InputActionSO.cs), so items subscribe to an action by name and never touch controller bindings.
- **XR glue.** [`ItemEquipHandler`](Scripts/ItemSlots/ItemEquipHandler.cs) and [`XRItemSlotHandler`](Scripts/ItemSlots/XRItemSlotHandler.cs) keep the XR Interaction Toolkit details out of the items.

## Items included

| Item | What it shows |
|---|---|
| [Gun](Scripts/Items/Gun/Gun.cs) and [ammo clip](Scripts/Items/Ammo/AmmoClip.cs) | Single and automatic fire modes, reloading with a clip held in the other hand |
| [Flashlight](Scripts/Items/FlashLight/FlashLight.cs) | A simple toggled item |
| [Rock](Scripts/Items/Throwables/Rock.cs) | A throwable |
| [Rotatable item](Scripts/Items/NotEquippable/RotatableItem.cs) and [pushable button](Scripts/Items/NotEquippable/PushableButton.cs) | Things you use without equipping them |

## Adding a new item

[`ScriptTemplates`](ScriptTemplates) holds a Unity script template. Placed in a project's `Assets/ScriptTemplates` folder, it adds a menu entry that creates a new item class already derived from `BaseItem`, with the use method stubbed.

## What is in this repository

The **scripts only**, published for reading: 22 C# files, about 1,100 lines, written by hand. The scenes, prefabs and art are left out because the project used asset-store packs that are not mine to redistribute.

Built with Unity 2021.3 and the XR Interaction Toolkit 2.4. Two scripts use [DOTween](https://dotween.demigiant.com/). Known gaps, as noted in the code: bullets are instantiated rather than pooled, and equipping has no audio or visual cue yet.

## Licence

© 2023 Sahan Randula. All rights reserved. The code is published for reading and review; it is not open source.

More of my work: [sahanrandula.com](https://sahanrandula.com/)
