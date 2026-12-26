---
name: pipop-fix
description: Diagnose and fix Pipop’s Factory Unity gameplay, prefab and level-authoring issues. Use for the project risk review, memory-key exchanges, machinery, room validation, scene wiring, Spectate or HUD regressions.
---

# Pipop’s Factory fixes

Start with the requested symptom or audit item. For a review, report findings without editing gameplay. For an open-ended repair request, prioritize reachable freezes, lost puzzle resources, then invalid room configuration. Keep separate fixes independently reviewable.

## Preserve the puzzle

Players should have time to plan, understand a failed attempt and retry without precise timing. Keep the two-action limit, the separate access card and the physical uses of discarded keys. Single-solution rooms are valid. Treat new hazards, alternate routes and changes to Spectate behavior as design decisions.

Use the [experience accord](https://www.notion.so/442a1713b5b281fd9674c309903346f1) and [risk review](https://www.notion.so/442a1713b5b281369224cbbdd68344ec) for background if needed. The review describes revision 934d5a6. Recheck the current checkout before treating a finding as open.

## Trace the effective configuration

- Check the working tree and ProjectSettings/ProjectVersion.txt. Scope edits to the relevant files. Preserve unrelated changes, asset GUIDs and .meta files.
- Follow the behavior from Assets/Scripts to Assets/Prefabs and the affected instances under Assets/Scenes. Use ProjectSettings/EditorBuildSettings.asset to identify shipping scenes.
- Compare C# initializers, serialized prefab values and per-instance overrides. Resolve references by GUID and local file ID. A missing override inherits the prefab value. A zero reference can explicitly clear one. Inspect individual vector axes.
- Before changing a shared default or serialized field, record the affected rooms’ effective settings. Preserve compatible field renames with FormerlySerializedAs and migrate changed types explicitly. Prefer Unity serialization for reference changes. Avoid bulk YAML substitutions and incidental scene resaves.

## Repair guide

Use only the sections relevant to the request. Script names below are relative to Assets/Scripts.

### 1. Machinery safety

Inspect Objects/Buttons/MovingPlatformTrigger and Prefabs/Objects/Buttons/PlatformButton.prefab under Assets. The reviewed prefab saved zero direction, distance and speed. With an assigned target at its start, both inner loops can skip every yield inside an infinite loop. Do not reproduce that hang in a live Editor.

Reject missing targets, invalid speeds and coincident endpoints before motion. Ensure the loop yields or terminates even if settings change. Give designers an actionable message naming the object. Keep runtime guards alongside Inspector validation.

Preserve Level 10’s rightward 4-unit and upward 4.5-unit trips and Level 11’s downward 4-unit trip at speed 1 unless intentionally changed. A new default X can turn a Y-only override into diagonal movement. Preserve stop-on-release behavior.

For OpenBarrierTrigger, check the target renderer, collider, sound and sprite sequence. Separate occupancy from actuator state if multiple plates share a gate or lift. Specify any-versus-all activation before changing shared behavior.

### 2. Memory keys and starting actions

Trace Others/GameInputManager, Objects/ObjectInputButtonComponent, Player/PlayerInputComponent and Objects/MemoryKey.prefab. Preserve the ButtonObject tag, physics body and Ground/Pipe support checks.

- Commit a pickup only when adding a distinct supported action with capacity available. Leave duplicates and rejected pickups in the world. Keep the physical object usable as a weight.
- Validate and initialize a throw before clearing the action. On failure retain the action and clean up partial spawns. Keep optional sound outside the success condition.
- Enforce at most two distinct starting actions. Derive capacity from authoritative state. Check inherited D and the legacy buttonSpace spelling against buttonSPACE. Preserve intentional room loadouts.
- For new controls trace PlayerMovementComponent, both sprite mappings and HUD order as well as input. Keep action identity independent of the device binding.

### 3. Room wiring

Inspect Objects/PipeComponent and Player/PlayerMovementComponent.HandleTeleport. The reviewed destination used child index zero, named Square. Preserve the effective landing position when introducing explicit arrival references. Some pipes in Levels 9 and 11 lack outgoing links. Distinguish exits from miswired entrances before adding links.

Trace DoorComponent, DoorTeleporterComponent, Canvas/LevelButtonComponent and both HomeAndMenuScene and MenuScene. Check the card requirement, lock collider, exit trigger, enabled destinations and final return to MenuScene. Avoid advancing solely because a trigger was moved ahead of the lock.

For a requested room validator, report scene, object, field and correction. Distinguish invalid setup from ambiguous intent. Keep validation read-only unless repair is requested.

### 4. Movement and UI

Trace velocity writes in PlayerMovementComponent alongside ConveyorComponent forces and MenuCanvasManager’s Spectate state. Input suppression alone does not freeze machinery. Preserve existing belt routes when changing physics. Confirm the intended simulation policy before changing Spectate.

Inspect Canvas/KeySlotGUICanvas.prefab under Assets/Prefabs. The reviewed root had two assigned slots and its KeySlots child had an empty second KeySlotsManager. Check overrides and references before removing a component. Preserve initial display and refresh on pickup, ejection and restart.

## Evidence and handoff

Review the scoped diff for unexpected overrides, asset churn and changes to puzzle rules. When playtesting is requested, choose relevant cases:

| Area | Expected result |
| --- | --- |
| Levels 3–4 | Recover D after the belt. In 4, leave D on the plate, recover Space and exit with the card. |
| Levels 8, 10, 11 | With only D equipped, another D remains a physical key. A failed throw preserves the action. |
| Levels 6, 9, 11 | Entrances reach intended arrivals. Intentional arrival-only pipes stay one-way. |
| Levels 10–11 | Lifts travel on the original axes and stop when the last occupant leaves. |
| Fresh machinery | Invalid settings fail safely after guards are in place. Valid placements work without copying a room. |

Report the cause, changed assets, impact on existing levels and what was actually checked. Distinguish static inspection from Play Mode observations and list outstanding design choices.
