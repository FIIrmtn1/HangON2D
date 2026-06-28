# Deep Interview Spec: Bedroom Scene Rebuild with New Assets

## Metadata
- Interview ID: bedroom-scene-rebuild-2026-06-28
- Rounds: 4
- Final Ambiguity Score: 13%
- Type: brownfield
- Generated: 2026-06-28
- Threshold: 0.2
- Threshold Source: default
- Initial Context Summarized: no
- Status: PASSED

## Clarity Breakdown
| Dimension | Score | Weight | Weighted |
|-----------|-------|--------|----------|
| Goal Clarity | 0.90 | 0.40 | 0.36 |
| Constraint Clarity | 0.85 | 0.30 | 0.255 |
| Success Criteria | 0.85 | 0.30 | 0.255 |
| **Total Clarity** | | | **0.87** |
| **Ambiguity** | | | **13%** |

## Topology
| Component | Status | Description | Coverage |
|-----------|--------|-------------|----------|
| Asset Import | active | Import 12 PNGs from `bedroomAsset/` as sprites in Unity | All 12 files imported as Sprite (single), Point filter, transparent bg |
| Scene Cleanup | active | Remove all existing furniture/prop GameObjects from Proto_Bedroom | Clear all prop/deco GameObjects; keep Player, Enemy, Waypoints, Camera, walls |
| Scene Layout | active | Place new sprites in scene with realistic top-down bedroom layout | Rough placement OK, correct sorting layers required |

## Goal
Replace all existing bedroom scene furniture with the 12 new pre-cut assets from `bedroomAsset/`, arranged as a realistic top-down bedroom. The result must be visible in Play mode with correct sorting layers and no z-fighting. User will fine-tune positions in the editor afterward.

## Constraints
- Source assets: `C:/Users/FIIrm/Handon2D/bedroomAsset/` (12 PNG files, backgrounds already removed)
- Asset roles:
  - `bedroom.png` → Room background / walls (sorting order 0)
  - `BedFloor.png` → Floor texture layer (sorting order 1)
  - `carpet.png` → Rug/carpet (sorting order 2)
  - `cabinet.png` → Wardrobe/cabinet
  - `desk.png` → Desk
  - `chair.png` → Chair (at desk)
  - `door.png` → Door
  - `window.png` → Window
  - `tailbed.png` → Bed footboard (bottom part)
  - `topbed.png` → Bed headboard (top part)
  - `blanket.png` → Blanket on bed (stacked above bed parts)
  - `pillow.png` → Pillow on bed (topmost bed layer)
- Bed is assembled from 4 stacked layers: tailbed → topbed → blanket → pillow
- Existing GameObjects to KEEP: Player_Bendy, Enemy, Waypoints (WP1-WP4), Main Camera, wall colliders
- Existing GameObjects to REMOVE: all Prop_*, Deco_*, Floor (old), any sprite-only objects

## Non-Goals
- Physics colliders on furniture (not requested)
- Pixel-perfect position matching (rough placement acceptable)
- Animating any assets
- Camera bounds recalculation (not requested in this task)

## Acceptance Criteria
- [ ] All 12 PNGs imported into `Assets/Sprites/Bedroom/` as sprites
- [ ] All old prop/deco GameObjects removed from Proto_Bedroom scene
- [ ] `bedroom.png` visible as room background at sorting order 0
- [ ] `BedFloor.png` visible as floor texture at sorting order 1
- [ ] Bed assembled from 4 parts (tailbed, topbed, blanket, pillow) against top wall
- [ ] Desk + chair placed on right or left side
- [ ] Cabinet placed against a wall
- [ ] Door at bottom of room, window on a wall
- [ ] Carpet in center area
- [ ] No z-fighting between overlapping sprites (explicit sorting orders set)
- [ ] Scene visible and correct in Play mode

## Technical Context
- Scene: `Assets/Scenes/Proto_Bedroom.unity`
- Existing room is 2.5× scaled (~17×18 world units), camera orthographicSize=3
- Camera follow bounds: x[-3.3,3.3] y[-5.9,5.9] — still valid after this task
- Existing scripts: GameManager.cs, EnemyPatrol.cs, HUDController.cs, CameraFollow2D.cs — untouched
- Assets import path: `Assets/Sprites/Bedroom/`
- Sorting layers used: Default (use sortingOrder int on SpriteRenderer)

## Ontology (Key Entities)
| Entity | Type | Fields | Relationships |
|--------|------|--------|---------------|
| Proto_Bedroom scene | core domain | GameObjects, sprites, camera | Contains all scene objects |
| bedroomAsset/ | external | 12 PNG files | Source for new sprites |
| Room background | supporting | bedroom.png, sorting=0 | Backdrop for entire scene |
| Floor texture | supporting | BedFloor.png, sorting=1 | Layer between bg and furniture |
| Bed assembly | core domain | tailbed/topbed/blanket/pillow, sorting=2-5 | 4-layer stacked sprite group |
| Furniture props | supporting | cabinet/desk/chair/door/window/carpet | Individual placed GameObjects |
