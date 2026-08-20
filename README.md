# Dungeon Defenders Gear Optimizer - Sigmur's fork

A browser-based tool for optimizing equipment in Dungeon Defenders. Runs entirely in your
browser - no data is sent to any server.

**▶ [Open the tool](https://sigmur.github.io/DDGO/)** · based on
[QuanticMage/DDGO](https://github.com/QuanticMage/DDGO) version 1.14 · fork version 1.4

## Video walkthrough

Rather than a wall of text, here is the tool in action - click the thumbnail to watch on YouTube:

[![DDGO walkthrough](https://img.youtube.com/vi/8zplihu-gyc/maxresdefault.jpg)](https://youtu.be/8zplihu-gyc)

## Original documentation

The upstream README - how to export your `.dun` save, the item grid, filters, the search
expression language - is still accurate and kept here: **[ORIGINAL_README.md](ORIGINAL_README.md)**.

## What changed in this fork

### Hero panels

- **Panel layout.** The game-art paper doll is gone.
- **Stats in a labelled grid**, grouped hero / ability / tower / resist, each with a full-name
  tooltip.
- **Gear slots cells**, ordered armour, weapon, pet, then accessories. Item quality is a
  coloured top edge instead of a glow ring, and slots the class cannot use are dimmed with an
  invalid-slot overlay, so an unusable slot reads differently from an empty one.
- **Icon strip for panel actions** - Reload, Equip Best, Clear, lock, remove - as round buttons
  instead of a row of text buttons, just slimmer.
- **Panels per row** now divides the row width, so N panels fill the row exactly at any N.
- **Archetype chips** under the hero name show what that panel is actually scoring for.
- **Per-slot padlocks** protect individual pieces from Equip Best, plus *Lock all* feature.
- **Drag to reorder** panels by a handle.
- **Hero tags** a tag library seeded with Builder / Dps & a filter bar above the hero row, 
  bulk actions scoped to only the heroes currently shown.
- **Hero importance** field, which sets the order Auto Equip All works through the roster.
- **Easy item name copy** Copy-name button on equipped items, and the panel's own equipped total under the action row.

### Item tooltips

- Hovering a gear slot no longer overwrites the hero's stat block. The item's numbers show in a
  tooltip laid out like the in-game comparison: fixed columns, icons, green/red values.
- **Hold Shift** to see what each piece becomes once its upgrade levels are spent for that hero -
  changed stats in blue, with the rank and level cost underneath. The hero's own stat block does
  the same, totalled across everything equipped.
- The two old "show as upgraded" toggles are gone; everything shows current values, and Shift is
  the only projection.

### Auto Equip All & Equip Best

- **Auto Equip All** runs across every unlocked hero in Importance order, reserving each hero's
  picks so a later hero cannot strip an earlier one.
- **A review step before anything is applied.** The report shows, per hero: slots moved, focus
  stats, raw stat gain, upgrade levels split into break-even and step-up, and the post-upgrade end
  state. Expand a row to see what was handed to other heroes and what changed on this one, with an
  in-game style item comparison on hover. Individual hand-overs can be refused.
- **Equip Best uses the same review flow** (toggleable in Settings, on by default), with a
  "Taken from another hero" column.
- Green markers on the slots a run changed, cleared per slot once you hand-edit.
- Equip Best can now pick weapons and pets too, opt-in per target. Damage not handled.

### Custom targets (new scoring system)

- Build your own scoring target with **per-stat weights** instead of picking from the fixed
  priority lists.
- **Requirements**: minimum per item, minimum per character (the whole-hero floor, including
  level-up points and set bonus), and minimum resist.
- **Expected upgrade level**, so items score against realistic investment rather than their cap.
- Editor with three columns, stat icons, and an icon picker - class heads, stats, every ability,
  and 56 tower / build-wheel icons grouped by class. Explicit Apply / Revert with a dirty
  indicator.
- Targets persist, lead the archetype dropdown ahead of the presets, and are remembered per hero.

### Settings & your data

- The always-on utility row and the data box **collapse into one Settings dialog**
- **Export / import a DDGO data bundle** - settings plus the cached save file, portable across
  browsers and origins - and a **Clear all data** action.
- "Compact Display" is now "Compact list" (it only ever affected the item grid); Character Zoom
  dropped.
- Destructive actions confirm first, and say what they are about to close or delete.

### Loading your save

- The save file card is a **labelled drop target**, dashed like the first-load one, that
  lights up with "Release to load" on drag.
- **Rejecting a file no longer destroys your loaded save.** Dropping a non-`.dun` used to
  overwrite the cached file and leave you back on the landing page next visit.
- **Hero panels come back after a reload** - count, hero, archetype, locks, importance and
  per-slot locks - and startup shows restore progress instead of an idle drop zone.

### Item grid

- The grid follows the selected hero's archetype, with a single highlight colour for equipped gear
  (the panels themselves already tell you whose is whose).
- Metrics and filter rows swapped, plus a "Selected" metric card.

## Credits

Original tool by [QuanticMage](https://github.com/QuanticMage/DDGO). Modifications in this fork are
AI-assisted. Some images are the property of Trendy Entertainment / Chromatic Games.
