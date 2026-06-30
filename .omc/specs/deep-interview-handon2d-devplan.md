# Deep Interview Spec: Hanging on the Line — Full Dev Plan

## Metadata
- Interview ID: di-handon2d-devplan-001
- Rounds: 14
- Final Ambiguity Score: ~21% (coverage-weighted across 6 components)
- Type: brownfield
- Generated: 2026-06-30
- Threshold: 20%
- Threshold Source: default
- Initial Context Summarized: no
- Status: BELOW_THRESHOLD_EARLY_EXIT (21% — remaining gaps are implementation-detail level only)

---

## Clarity Breakdown

| Dimension | Score | Weight | Weighted |
|-----------|-------|--------|----------|
| Goal Clarity | 0.82 | 0.35 | 0.29 |
| Constraint Clarity | 0.74 | 0.25 | 0.19 |
| Success Criteria | 0.79 | 0.25 | 0.20 |
| Context Clarity | 0.72 | 0.15 | 0.11 |
| **Total Clarity** | | | **0.79** |
| **Ambiguity** | | | **~21%** |

---

## Topology

| Component | Status | Description | Coverage |
|-----------|--------|-------------|----------|
| Art Asset Plan | active | Sprite list, animation frames, character & environment art per chapter | Covered — PS/AI pipeline, PNG per PPU, bedroom assets as reference |
| Audio Plan | active | SFX, ambient lines, music per chapter + Unity integration | Covered — free libraries, ElevenLabs Ch3 voice, Unity AudioSource |
| Unity Project Structure | active | Full folder tree blueprint for all chapters, scenes, prefabs, audio, art | Covered — folders only, no naming convention |
| Systems & Architecture | active | Existing scripts to extend + 8 new systems, detector-component pattern | Covered — EnemyFSM2D base, NoiseEmitter first |
| Inventory Architecture | active | 3-tier item data model, SaveSystem extension, consumable logic | Covered — PlayerPrefs bool keys, two Paperclip keys |
| Dev Roadmap | active | Ordered milestones, 3-person team, systems/scene split | Covered — full game scope, no fixed deadline |

---

## Goal

Build the complete *Hanging on the Line* game (5 chapters + 3 endings, all GDD content) with a 3-person team (Dev A: systems/C#, Dev B: scenes/Unity Editor, 1 Artist: Photoshop/Illustrator), using free SFX/BGM libraries and ElevenLabs for the Ch3 voice line, extending the existing brownfield codebase rather than rewriting it.

---

## Constraints

- **Team:** 3 people — Dev A (systems scripts), Dev B (scene assembly/Unity Editor), Artist (art production)
- **Dev A/B split:** Dev A writes all C# scripts. Dev B wires scenes, prefabs, waypoints, audio, animation in Unity Editor.
- **Art tool:** Photoshop / Illustrator — flat matte vector style (2D Kawaii / Soft Matte Minimalist, pastel tones)
- **Art handoff:** Artist exports PNG at correct PPU, places in correct `Assets/Sprites/` subfolder. Dev B handles Unity import settings.
- **Audio source:** Free SFX libraries (freesound.org, Kenney, Zapsplat). Free BGM libraries (OpenGameArt, itch.io, Kevin MacLeod). No audio middleware (Unity AudioSource only).
- **Ch3 voice line:** ElevenLabs TTS, processed in Audacity (slight reverb + low-pass filter to simulate phone/radio ambient)
- **Inventory persistence:** Extend existing `SaveSystem.cs` with PlayerPrefs bool keys. No new persistence layer.
- **Enemy AI:** Detector-component pattern — `EnemyFSM2D` remains as shared FSM base; swap in per-enemy detector components outputting `suspicionLevel`
- **Scope:** All 5 chapters + 3 endings (Normal, Bad, Secret). No scope cuts.
- **Deadline:** None fixed. Milestones are ordered, not time-boxed.
- **Folder naming:** No asset naming convention. Artist and devs name files at their own discretion.
- **Project structure:** Full folder tree blueprint (folders only)

---

## Non-Goals

- Audio middleware (FMOD, Wwise) — Unity AudioSource only
- Asset naming conventions — out of scope for this plan
- Vertical slice only — full game is the target
- Background music middleware or adaptive audio
- Multiplayer or platform targets beyond PC (Keyboard & Mouse)
- Custom shaders beyond URP 2D Lit for Momo glow

---

## Acceptance Criteria

### Art Asset Plan
- [ ] All character sprites exist: Bendy (5 poses), Momo (6 glow states × 2–3 frames each), Pudding (2 states), Mochi (4 states), Dusty (2 states + disabled), Shin (3 states)
- [ ] All 5 room backgrounds + furniture props exist as PNGs
- [ ] All 8 item sprites exist (Push Pin, Masking Tape, Paperclip, Fridge Magnet, Modeling Clay, Battery, Chip, Wire, Hacking Item)
- [ ] Crushed hanger (Ch4 story beat) and clothesline + second hanger (Secret Ending) exist
- [ ] All PNGs placed in correct `Assets/Sprites/{Room}/` subfolder

### Audio Plan
- [ ] 5 chapter BGM tracks sourced and imported (matching chapter emotional tone)
- [ ] 3 ending audio tracks sourced and imported (bittersweet, silent/minimal, warm)
- [ ] All SFX from PRE_DEV_ESSENTIALS.md §4 sourced and imported
- [ ] Ch3 ambient voice line generated via ElevenLabs, processed in Audacity, imported as AudioClip
- [ ] All AudioSources assigned to correct GameObjects by Dev B

### Unity Project Structure
- [ ] Full folder tree as defined in §Project Structure below exists in Assets/
- [ ] Physics2D layers configured: Player, Enemy, Hookable, Trigger, Ground
- [ ] Tags configured: Player, Enemy, HookPoint, ItemPickup, NoiseTrigger, ItemTier1, ItemTier2, ItemTier3
- [ ] Bootstrap scene exists with DontDestroyOnLoad managers

### Systems & Architecture
- [ ] `NoiseEmitter.cs` — emits noise radius based on player speed
- [ ] `AudioRadiusDetector.cs` — outputs suspicionLevel from audio radius (Mochi)
- [ ] `NoiseThresholdDetector.cs` — outputs suspicionLevel from noise events (Pudding)
- [ ] `ProximityDetector.cs` — outputs suspicionLevel from contact zone (Dusty)
- [ ] `MomoController.cs` — 6-state glow FSM, animation triggers
- [ ] `ChapterManager.cs` — scene load/unload, inventory persistence pass-through
- [ ] `CraftingSystem.cs` — checks hasBattery + hasChip + hasWire → grants HackingItem
- [ ] `QTEController.cs` — 3-beam laser sequence, SPACE timing, death-count adaptive window
- [ ] All 4 enemy detector components wired to EnemyFSM2D instances in Chapter scenes

### Inventory Architecture
- [ ] `SaveSystem.cs` extended with all new keys (see §Inventory Architecture)
- [ ] `hasPaperclip`, `used_paperclip_as_lockpick`, `used_paperclip_as_jam` keys functional
- [ ] All 3 Secret Part flags (`hasBattery`, `hasChip`, `hasWire`) functional
- [ ] CraftingSystem fires when all 3 flags true; Momo glows white 2s; HackingItem added to inventory
- [ ] `TotalDeaths` increments on every chapter reset; QTE window widens at 10+

### Dev Roadmap
- [ ] All 5 chapters playable end-to-end
- [ ] All 3 endings reachable
- [ ] No chapter soft-locks (being caught resets chapter from start, no progress loss)
- [ ] Momo correctly communicates enemy state in every chapter (no HUD fallback)

---

## Assumptions Exposed & Resolved

| Assumption | Challenge | Resolution |
|------------|-----------|------------|
| Audio needs professional middleware | "What if you just use AudioSource?" | Free libraries + Unity AudioSource — FMOD out of scope |
| Art needs to be produced from scratch | "Bedroom assets already exist" | Artist uses bedroom assets as style reference; same pipeline going forward |
| All team members do everything | "Who does what?" | Strict split: Dev A = C#, Dev B = Unity Editor, Artist = PS/AI PNG |
| One FSM script handles all enemies | "Mochi/Pudding/Dusty don't use vision cones" | Detector-component pattern — EnemyFSM2D stays, 3 new detector components added |
| Inventory needs a new persistence layer | "SaveSystem already exists" | Extend SaveSystem with new PlayerPrefs bool keys only |
| Paperclip is a simple bool | "Two distinct use cases" | Two keys: `used_paperclip_as_lockpick` + `used_paperclip_as_jam` |
| Plan needs asset naming conventions | "Do you need naming rules?" | No — folder structure only, naming at team discretion |
| Plan should do a vertical slice first | "What if Ch1 alone is enough?" | User confirmed: full game (all 5 chapters + 3 endings) is the target |

---

## 1. Art Asset Plan

**Pipeline:** Photoshop / Illustrator → flat matte vector → PNG per pose/frame at target PPU → placed in `Assets/Sprites/{Room}/` by Artist → imported/assigned in Unity by Dev B.

**Style reference:** Existing bedroom assets (`1BedFront.png`, `1BedSide.png`, etc.) define the visual bar.

### Character Sprites

| Character | Poses / States | Notes |
|-----------|---------------|-------|
| **Bendy** | idle, walk (4 frames), hooked/hanging, snap-spring charge, snap-spring release | White plastic hanger, expressive eyes |
| **Momo** | 6 glow states × 2–3 frames each | Gold (resting), Gold→Orange (caution), Orange (suspicious), Red steady (chase), Red flashing + wing-flap (imminent), White (joy) |
| **Pudding** | sleeping (1–2 frames), awake/crying (3–4 frames) | Baby in bed |
| **Mochi** | idle (2), patrol (4), ears-up suspicious (1), chase (4–6) | Round orange tabby |
| **Dusty** | idle/patrol (2–4 rim-light frames), disabled (1) | Flat disc robot vacuum |
| **Shin** | walking (4–6), crouching (2), hand reaching (1) | Seen from Bendy's low perspective — enormous scale |

### Environment Art (per chapter)

| Chapter | Assets Needed |
|---------|--------------|
| Ch1 Bedroom | Wardrobe, Desk + lamp, Bed (top + side), Curtain rod, Windowsill, Window gap, Sunlight shaft |
| Ch2 Living Room | Entry rug, Bookshelf, Sofa, Coffee table, Distraction cup on shelf, TV cabinet, TV (on) |
| Ch3 Kitchen | Kitchen doorway, Counter + sink, Fridge (with phone/radio prop), Dining table + chairs, Back door |
| Ch4 Laundry Room | Laundry entry, Washing machine + dryer, Crushed hanger (story prop), Linen shelf, Exit vent |
| Ch5 Hallway | Hallway floor + walls, Coat rack + wall hooks, Hacking terminal, Laser corridor (3 beams), Garden threshold |

### Special Props

| Asset | Chapter | Notes |
|-------|---------|-------|
| Crushed hanger | Ch4 Zone B | Flat, old, half-buried — emotional story beat |
| Clothesline + second hanger | Secret Ending | Warm light; old bent hanger standing on line |

### Items

| Item | Tier | Notes |
|------|------|-------|
| Push Pin | 1 (env) | Small, wall-mountable |
| Masking Tape | 2 (consumable) | Roll form |
| Paperclip | 2 (consumable) | Single paperclip |
| Fridge Magnet | 1 (env) | Colourful magnet |
| Modeling Clay | 2 (consumable) | Small lump |
| Button Battery | 3 (secret) | Small coin battery |
| Broken Toy Chip | 3 (secret) | Small PCB piece |
| Copper Wire | 3 (secret) | Short wire coil |
| Hacking Item (assembled) | 2 | Compact device — built from 3 parts |

---

## 2. Audio Plan

**Integration:** All audio via Unity `AudioSource` components. Dev B assigns clips in Unity Editor. No FMOD/Wwise.

### Background Music (5 chapter tracks + 3 ending tracks)

| Track | Chapter/Scene | Emotional Target | Source |
|-------|--------------|-----------------|--------|
| bgm_ch1 | Bedroom | Curious, light, wondering | Free library |
| bgm_ch2 | Living Room | Wonder at its peak, hopeful | Free library |
| bgm_ch3 | Kitchen | Uneasy, dimming, off-kilter | Free library |
| bgm_ch4 | Laundry Room | Heavy, damp, defiant | Free library |
| bgm_ch5 | Hallway | Tense, final, quiet dread | Free library |
| bgm_ending_normal | Normal Ending cutscene | Bittersweet, quiet | Free library |
| bgm_ending_bad | Bad Ending cutscene | Silent or minimal sting | Free library / silence |
| bgm_ending_secret | Secret Ending cutscene | Warm, tender, magical | Free library |

### SFX

| Sound | Notes |
|-------|-------|
| footstep_soft | Low volume (walk speed) — drives Mochi detection |
| footstep_loud | High volume (run speed) — above Mochi detection threshold |
| hook_attach | Short click/metal sound |
| hook_swing | Whoosh |
| snap_charge | Rising tension (scales with hold duration) |
| snap_release | Boing/spring launch |
| pudding_cry | Soft baby cry |
| mochi_meow_far | Gentle/chirpy — distance > detection radius |
| mochi_meow_near | Louder, increasing frequency — closing in |
| dusty_hum_normal | Low constant motor hum |
| dusty_hum_close | Higher pitch — proximity-based pitch shift |
| dusty_disabled | Stutter + stop |
| shin_stomp | Heavy, earthquake-scale impact |
| shin_hum | Gentle humming/singing — contrast to stomp scale |
| laser_warning | Rising tone before each QTE beam |
| laser_hit | Flash alarm — triggers Bad Ending |
| item_pickup | Subtle chime |
| crafting_merge | Gentle 3-part merge sound |
| chapter_exit | Soft transition whoosh |

### Ambient / Narrative

| Sound | Placement | Notes |
|-------|-----------|-------|
| **Ch3 voice line** | Ch3 Zone B, near Fridge — triggered as Bendy crosses | *"...things that aren't useful anymore... there's no point keeping them... you just throw them away."* — ElevenLabs TTS voice, processed in Audacity: slight reverb + low-pass filter to simulate phone/radio |
| Washing machine hum | Ch4 background loop | Constant ambient vibration feel |
| Outdoor ambience (grey) | Normal Ending garden | Flat, car-passing, indifferent city sound |
| Outdoor ambience (warm) | Secret Ending garden | Soft wind, birdsong, warm afternoon feel |

---

## 3. Unity Project Structure

**Goal:** Full folder tree blueprint. No file naming convention — team names files at their discretion.

```
Assets/
├── Scenes/
│   ├── Bootstrap.unity          ← persistent managers, SaveSystem init
│   ├── MainMenu.unity
│   ├── Ch1_Bedroom.unity
│   ├── Ch2_LivingRoom.unity
│   ├── Ch3_Kitchen.unity
│   ├── Ch4_LaundryRoom.unity
│   ├── Ch5_Hallway.unity
│   ├── Ending_Normal.unity
│   ├── Ending_Bad.unity
│   └── Ending_Secret.unity
│
├── Scripts/
│   ├── Player/
│   │   ├── PlayerController2D.cs    ← EXISTS
│   │   ├── NoiseEmitter.cs          ← NEW
│   │   ├── HookGrapple2D.cs         ← EXISTS
│   │   ├── SnapDash2D.cs            ← EXISTS
│   │   └── QuietHang2D.cs           ← EXISTS
│   ├── Enemies/
│   │   ├── EnemyFSM2D.cs            ← EXISTS (shared FSM base)
│   │   ├── VisionCone2D.cs          ← EXISTS (Shin detector)
│   │   ├── AudioRadiusDetector.cs   ← NEW (Mochi)
│   │   ├── NoiseThresholdDetector.cs← NEW (Pudding)
│   │   └── ProximityDetector.cs     ← NEW (Dusty)
│   ├── Systems/
│   │   ├── SaveSystem.cs            ← EXISTS (extend with new keys)
│   │   ├── GameManager.cs           ← EXISTS
│   │   ├── ChapterManager.cs        ← NEW
│   │   ├── CraftingSystem.cs        ← NEW
│   │   ├── QTEController.cs         ← NEW
│   │   └── MomoController.cs        ← NEW
│   └── UI/
│       ├── HUD.cs                   ← EXISTS (review — Momo replaces most UI)
│       └── MainMenuController.cs    ← EXISTS
│
├── Prefabs/
│   ├── Characters/
│   │   ├── Bendy.prefab
│   │   ├── Momo.prefab
│   │   ├── Pudding.prefab
│   │   ├── Mochi.prefab
│   │   ├── Dusty.prefab
│   │   └── Shin.prefab
│   ├── Items/
│   │   ├── Tier1/              ← env tools (Push Pin, Fridge Magnet, Distraction Cup)
│   │   ├── Tier2/              ← consumables (Masking Tape, Paperclip, Modeling Clay)
│   │   └── Tier3/              ← secret parts (Battery, Chip, Wire)
│   └── UI/
│       └── InventorySlot.prefab
│
├── Sprites/
│   ├── Characters/
│   │   ├── Bendy/
│   │   ├── Momo/
│   │   ├── Pudding/
│   │   ├── Mochi/
│   │   ├── Dusty/
│   │   └── Shin/
│   ├── Bedroom/                ← PARTIALLY EXISTS (bedroom assets)
│   ├── LivingRoom/
│   ├── Kitchen/
│   ├── LaundryRoom/
│   ├── Hallway/
│   └── Items/
│
├── Audio/
│   ├── BGM/
│   ├── SFX/
│   └── Ambient/
│
├── Animations/
│   ├── Bendy/
│   ├── Momo/
│   ├── Pudding/
│   ├── Mochi/
│   ├── Dusty/
│   └── Shin/
│
├── Settings/                   ← EXISTS (URP settings)
└── Screenshots/                ← EXISTS
```

### Unity Configuration Checklist

| Config | Value |
|--------|-------|
| Render Pipeline | URP 2D (for Momo glow via Light2D) |
| Physics2D Layers | Player, Enemy, Hookable, Trigger, Ground |
| Tags | Player, Enemy, HookPoint, ItemPickup, NoiseTrigger, ItemTier1, ItemTier2, ItemTier3 |
| Gravity | (0, 0) — top-down, no gravity |
| Default Physics Material | Zero friction for smooth WASD feel |

---

## 4. Systems & Architecture

### Existing Scripts (Status)

| Script | Status | Notes |
|--------|--------|-------|
| `PlayerController2D.cs` | ✅ Complete | WASD, Rigidbody2D, SetQuiet(), detectionMultiplier |
| `EnemyFSM2D.cs` | ✅ Complete | Patrol/Suspicious/Chase/ReturnToPatrol FSM, reads VisionCone2D.suspicionLevel |
| `VisionCone2D.cs` | ✅ Complete | Shin's vision detector — outputs suspicionLevel |
| `HookGrapple2D.cs` | ✅ Exists | Review for correctness |
| `SnapDash2D.cs` | ✅ Exists | Review for correctness |
| `QuietHang2D.cs` | ✅ Exists | Review for correctness |
| `SaveSystem.cs` | ⚠️ Extend | Chapter + audio volume only — needs inventory keys |
| `GameManager.cs` | ⚠️ Review | Unknown state — review scope |
| `HUD.cs` | ⚠️ Review | Momo replaces most UI — review what HUD still needs |
| `MainMenuController.cs` | ✅ Exists | Likely complete |
| `CameraFollow2D.cs` | ✅ Exists | Already in use |

### New Systems (Dev A Build Order)

**Priority 1 — Unlocks enemy AI testing:**
```
NoiseEmitter.cs
  Reads: PlayerController2D.rb.linearVelocity.magnitude
  Outputs: float noiseRadius (0 when quiet, scales with speed)
  Used by: AudioRadiusDetector, NoiseThresholdDetector

AudioRadiusDetector.cs  (Mochi)
  Reads: NoiseEmitter.noiseRadius
  Outputs: float suspicionLevel (for EnemyFSM2D)
  Trigger: noiseRadius > detectionRadius → suspicionLevel += delta

NoiseThresholdDetector.cs  (Pudding)
  Reads: NoiseEmitter.noiseRadius
  Outputs: float suspicionLevel
  Trigger: noiseRadius > wakeThreshold → instant chase; 4s timer to sleep reset

ProximityDetector.cs  (Dusty)
  Reads: Physics2D overlap/distance to Player
  Outputs: suspicionLevel = 1.0 immediately on contact — no FSM (instant reset)
  Note: Dusty has no Patrol/Suspicious/Chase — ProximityDetector sends direct reset event
```

**Priority 2 — Unlocks playtesting feedback:**
```
MomoController.cs
  States: Gold, GoldDimming, Orange, RedSteady, RedFlashing, White
  Driven by: EnemyFSM2D.currentState across all enemies in scene
  Outputs: Animator parameter, glow Light2D color + intensity
  Special: White state triggered by CraftingSystem, chapter clear, story beat moments
```

**Priority 3 — Unlocks multi-chapter flow:**
```
ChapterManager.cs
  On scene load: read all inventory PlayerPrefs keys → populate runtime state
  On chapter clear: write all inventory PlayerPrefs keys → SaveSystem.SaveChapter(index)
  Scene order: Bootstrap → Ch1 → Ch2 → Ch3 → Ch4 → Ch5 → Ending_{type}
```

**Priority 4 — Unlocks Secret Ending path:**
```
CraftingSystem.cs
  Checks: SaveSystem.HasBattery && SaveSystem.HasChip && SaveSystem.HasWire
  On true: MomoController.SetState(White, 2s) → SaveSystem.SetHasHackingItem(true)
  Called: every time a Tier 3 item is collected
```

**Priority 5 — Final chapter systems:**
```
QTEController.cs
  Sequence: 3 beams, increasing sweep speed
  Input: SPACE at correct timing window → Snap Spring animation
  Miss: freeze → Shin appears → trigger Ending_Bad scene
  Adaptive: if SaveSystem.TotalDeaths >= 10 → timing window *= 1.5f (silent)
```

### Detector Component Interface

All detectors implement the same interface so EnemyFSM2D reads them identically:

```csharp
public interface IEnemyDetector {
    float suspicionLevel { get; }  // 0.0 (unaware) → 1.0 (certain)
}
```

VisionCone2D (Shin), AudioRadiusDetector (Mochi), NoiseThresholdDetector (Pudding) all implement IEnemyDetector.
Dusty's ProximityDetector bypasses the FSM and fires a direct reset event.

---

## 5. Inventory Architecture

### SaveSystem Extension

Add to `SaveSystem.cs`:

```csharp
// ── Inventory Keys ─────────────────────────────────────
const string KEY_DEATHS           = "total_deaths";
const string KEY_PAPERCLIP        = "has_paperclip";
const string KEY_LOCKPICK_USED    = "used_paperclip_as_lockpick";
const string KEY_JAM_USED         = "used_paperclip_as_jam";
const string KEY_MASKING_TAPE     = "has_masking_tape";
const string KEY_MODELING_CLAY    = "has_modeling_clay";
const string KEY_BATTERY          = "has_battery";     // Secret Part
const string KEY_CHIP             = "has_chip";         // Secret Part
const string KEY_WIRE             = "has_wire";         // Secret Part
const string KEY_HACKING_ITEM     = "has_hacking_item";// Crafted

// ── Inventory API ───────────────────────────────────────
public static int  GetTotalDeaths()    => PlayerPrefs.GetInt(KEY_DEATHS, 0);
public static void AddDeath()          { PlayerPrefs.SetInt(KEY_DEATHS, GetTotalDeaths() + 1); PlayerPrefs.Save(); }

public static bool HasPaperclip()      => PlayerPrefs.GetInt(KEY_PAPERCLIP, 0) == 1;
public static void SetHasPaperclip(bool v) { PlayerPrefs.SetInt(KEY_PAPERCLIP, v ? 1 : 0); PlayerPrefs.Save(); }
public static void UsePaperclipAsLockpick() { SetHasPaperclip(false); PlayerPrefs.SetInt(KEY_LOCKPICK_USED, 1); PlayerPrefs.Save(); }
public static void UsePaperclipAsJam()      { SetHasPaperclip(false); PlayerPrefs.SetInt(KEY_JAM_USED, 1); PlayerPrefs.Save(); }
public static bool UsedPaperclipAsLockpick() => PlayerPrefs.GetInt(KEY_LOCKPICK_USED, 0) == 1;
public static bool UsedPaperclipAsJam()      => PlayerPrefs.GetInt(KEY_JAM_USED, 0) == 1;

public static bool HasMaskingTape()    => PlayerPrefs.GetInt(KEY_MASKING_TAPE, 0) == 1;
public static void SetHasMaskingTape(bool v) { PlayerPrefs.SetInt(KEY_MASKING_TAPE, v ? 1 : 0); PlayerPrefs.Save(); }

public static bool HasModelingClay()   => PlayerPrefs.GetInt(KEY_MODELING_CLAY, 0) == 1;
public static void SetHasModelingClay(bool v) { PlayerPrefs.SetInt(KEY_MODELING_CLAY, v ? 1 : 0); PlayerPrefs.Save(); }

public static bool HasBattery()        => PlayerPrefs.GetInt(KEY_BATTERY, 0) == 1;
public static void SetHasBattery(bool v) { PlayerPrefs.SetInt(KEY_BATTERY, v ? 1 : 0); PlayerPrefs.Save(); }

public static bool HasChip()           => PlayerPrefs.GetInt(KEY_CHIP, 0) == 1;
public static void SetHasChip(bool v)  { PlayerPrefs.SetInt(KEY_CHIP, v ? 1 : 0); PlayerPrefs.Save(); }

public static bool HasWire()           => PlayerPrefs.GetInt(KEY_WIRE, 0) == 1;
public static void SetHasWire(bool v)  { PlayerPrefs.SetInt(KEY_WIRE, v ? 1 : 0); PlayerPrefs.Save(); }

public static bool HasHackingItem()    => PlayerPrefs.GetInt(KEY_HACKING_ITEM, 0) == 1;
public static void SetHasHackingItem(bool v) { PlayerPrefs.SetInt(KEY_HACKING_ITEM, v ? 1 : 0); PlayerPrefs.Save(); }

public static void ClearInventory()
{
    PlayerPrefs.DeleteKey(KEY_PAPERCLIP); PlayerPrefs.DeleteKey(KEY_LOCKPICK_USED);
    PlayerPrefs.DeleteKey(KEY_JAM_USED);  PlayerPrefs.DeleteKey(KEY_MASKING_TAPE);
    PlayerPrefs.DeleteKey(KEY_MODELING_CLAY); PlayerPrefs.DeleteKey(KEY_BATTERY);
    PlayerPrefs.DeleteKey(KEY_CHIP);      PlayerPrefs.DeleteKey(KEY_WIRE);
    PlayerPrefs.DeleteKey(KEY_HACKING_ITEM);
    PlayerPrefs.Save();
}
```

### Three-Tier Logic Summary

| Tier | Items | Behaviour |
|------|-------|-----------|
| 1 — Environmental | Push Pin, Fridge Magnet, Distraction Cup | No PlayerPrefs key — interact in-scene via proximity, no pickup |
| 2 — Consumable | Masking Tape, Paperclip, Modeling Clay | Bool key: true = in inventory, false = consumed or not found yet |
| 3 — Secret Parts | Battery, Chip, Wire | Bool key: permanent (never consumed); used only for crafting gate check |
| Crafted | Hacking Item | Added by CraftingSystem when all 3 Tier 3 flags are true |

### Crafting Gate

```csharp
// CraftingSystem.cs — called after every Tier 3 item collection
void CheckCraft() {
    if (SaveSystem.HasBattery() && SaveSystem.HasChip() && SaveSystem.HasWire()
        && !SaveSystem.HasHackingItem())
    {
        SaveSystem.SetHasHackingItem(true);
        MomoController.Instance.SetState(MomoState.White, duration: 2f);
        // brief animation on Bendy (Animator trigger: "craft")
    }
}
```

---

## 6. Dev Roadmap

**Team:** Dev A (systems/C#) + Dev B (scenes/Unity Editor) + Artist (PS/AI art)
**Scope:** All 5 chapters + 3 endings
**Deadline:** None — ordered milestones, not time-boxed

### Phase 0 — Foundation (Dev A + Dev B in parallel)

**Dev A:**
- [ ] Write `NoiseEmitter.cs`
- [ ] Write `AudioRadiusDetector.cs`
- [ ] Write `NoiseThresholdDetector.cs`
- [ ] Write `ProximityDetector.cs`
- [ ] Extend `SaveSystem.cs` with full inventory API
- [ ] Create `IEnemyDetector` interface; refactor `VisionCone2D` to implement it

**Dev B:**
- [ ] Create `Bootstrap` scene with persistent managers
- [ ] Set up Physics2D layers + tags (Player, Enemy, HookPoint, etc.)
- [ ] Configure URP 2D pipeline (for Momo glow via Light2D)
- [ ] Create folder structure (see §3)
- [ ] Create base prefabs: Bendy, Momo (placeholder sprites)

**Artist:**
- [ ] Deliver Bendy (5 poses) + Momo (6 glow states) — these unlock all playtesting
- [ ] Bedroom background + furniture complete (partial exists — fill gaps)

**Gate:** Chapter 1 can be assembled only after Phase 0 is complete.

---

### Phase 1 — Chapter 1: Bedroom (Tutorial)

**Dev A:**
- [ ] Write `MomoController.cs` (6-state glow FSM)
- [ ] Configure `EnemyFSM2D` + `NoiseThresholdDetector` for Pudding
- [ ] Verify `HookGrapple2D.cs` — curtain rod hook-point above Bed
- [ ] Verify `SnapDash2D.cs` — full-charge leap over Bed
- [ ] Verify `QuietHang2D.cs` — freeze + zero noise output

**Dev B:**
- [ ] Assemble Ch1_Bedroom scene (4 zones: Wardrobe → Desk → Bed → Windowsill)
- [ ] Place Pudding prefab + waypoints (sleeping centre of Bed zone)
- [ ] Place Push Pin (Zone B, Desk), Masking Tape (Zone A, Wardrobe)
- [ ] Wire MomoController to follow Bendy, update glow from EnemyFSM2D state
- [ ] Story trigger: sunlight shaft at Windowsill → Momo white glow → chapter exit

**Artist:**
- [ ] Deliver Pudding sprites (sleeping + awake/crying)

**Gate:** Ch1 is the playability baseline — all 3 core mechanics must work here before Ch2 starts.

---

### Phase 2 — Chapter 2: Living Room

**Dev A:**
- [ ] Configure `EnemyFSM2D` + `AudioRadiusDetector` for Mochi
- [ ] Implement distraction cup interaction (Tier 1 environmental)
- [ ] Implement Paperclip pickup (Tier 2 consumable)
- [ ] Implement Button Battery pickup (Tier 3 secret)
- [ ] Write `ChapterManager.cs` — first use: Ch1 → Ch2 inventory persist

**Dev B:**
- [ ] Assemble Ch2_LivingRoom scene (3 zones: Entry → Sofa+Table → TV Cabinet)
- [ ] Mochi patrol oval waypoints around Sofa + Coffee Table
- [ ] Place Paperclip (Zone B, Coffee Table), Button Battery (Zone C, behind TV)
- [ ] TV story trigger: scripted pause when Bendy reaches Zone C → Momo gold → TV flicker
- [ ] Source + assign bgm_ch2 AudioSource (looping)

**Artist:**
- [ ] Deliver Mochi sprites (4 states)
- [ ] Deliver Living Room environment

---

### Phase 3 — Chapter 3: Kitchen

**Dev A:**
- [ ] Configure `EnemyFSM2D` + `ProximityDetector` for Dusty
- [ ] Fridge Magnet Tier 1 interaction (redirect Dusty 2s)
- [ ] Modeling Clay pickup (Tier 2 — reduces NoiseEmitter output when active)
- [ ] Broken Toy Chip pickup (Tier 3 secret)
- [ ] `CraftingSystem.cs` — wire to check after each Tier 3 collection

**Dev B:**
- [ ] Assemble Ch3_Kitchen scene (3 zones: Doorway → Counter+Sink → Dining+Back Door)
- [ ] Dusty patrol loop waypoints around Counter + Sink (tight loop)
- [ ] Ch3 ambient voice line: AudioSource near Fridge, triggered as Bendy crosses Zone B
- [ ] Back door exit — stiff open animation (first time leaving feels effortful)
- [ ] Momo glow dim on voice line trigger (not orange — quieter gold)

**Artist:**
- [ ] Deliver Dusty sprites (patrol + disabled)
- [ ] Deliver Kitchen environment
- [ ] Deliver Modeling Clay + Broken Toy Chip item sprites

---

### Phase 4 — Chapter 4: Laundry Room

**Dev A:**
- [ ] Dual-enemy scene: Mochi (stationary AudioRadiusDetector) + Dusty (ProximityDetector)
- [ ] Copper Wire pickup (Tier 3 secret — behind Washing Machine in Dusty zone)
- [ ] CraftingSystem fires after Wire pickup if Battery + Chip already collected
- [ ] Quiet Hang optional moment: 2s still over crushed hanger → MomoController.SetState(White, brief flicker)

**Dev B:**
- [ ] Assemble Ch4_LaundryRoom scene (3 zones)
- [ ] Crushed hanger prop placement (Zone B, visible from Zone A doorway)
- [ ] Dusty wider patrol loop (Washing Machine + Dryer area)
- [ ] Mochi stationary in Zone C near Exit Vent
- [ ] Exit vent requires small hop/hook to reach (Dev B: collider height placement)

**Artist:**
- [ ] Deliver Laundry Room environment
- [ ] Deliver crushed hanger prop
- [ ] Deliver Copper Wire item sprite

---

### Phase 5 — Chapter 5: Hallway + All 3 Endings

**Dev A:**
- [ ] Configure `EnemyFSM2D` + `VisionCone2D` for Shin (vision cone already exists)
- [ ] Shin reach zone: separate ProximityDetector at floor level, activates on crouch cycle
- [ ] Shin phone distraction: Hacking Item terminal interaction → 6s Shin walk-away
- [ ] `QTEController.cs`: 3-beam laser, SPACE timing, adaptive window, Bad Ending trigger
- [ ] All 3 ending scene transitions

**Dev B:**
- [ ] Assemble Ch5_Hallway scene (3 zones: Hallway → Laser Corridor → Garden threshold)
- [ ] Shin patrol waypoints (slow, curious, crouches every 8s)
- [ ] Hacking terminal: hidden near coat rack, behind Shin's patrol path
- [ ] Wall coat hooks: Bendy hook-point triggers Quiet Hang camouflage (Shin AI treats as furniture)
- [ ] Assemble Ending_Normal, Ending_Bad, Ending_Secret cutscene scenes

**Artist:**
- [ ] Deliver Shin sprites (3 states)
- [ ] Deliver Hallway + Garden environment
- [ ] Deliver clothesline + second hanger for Secret Ending

---

### Phase 6 — Polish & Accessibility

**Dev A:**
- [ ] QTE adaptive timing: verify `TotalDeaths >= 10 → window *= 1.5f`
- [ ] Full `SaveSystem.ClearInventory()` on New Game
- [ ] Audio pitch-shift on Dusty proximity (AudioSource.pitch driven by ProximityDetector distance)
- [ ] Snap Spring charge audio scales with hold duration

**Dev B:**
- [ ] Source all remaining SFX (PRE_DEV_ESSENTIALS checklist)
- [ ] Source all BGM tracks — assign looping AudioSources per chapter scene
- [ ] Chapter transition audio fade (bgm out → silence → new chapter bgm in)
- [ ] Animation polish: Momo wing-flap speed increases with danger state
- [ ] Ending cutscene timing tuning

**Artist:**
- [ ] Final pass all sprites — consistency check against bedroom reference
- [ ] Secret Ending garden: warm light, clothesline composition

---

## Technical Context

### Brownfield Codebase Findings

- **PlayerController2D.cs (line 17–18):** `isQuiet` and `detectionMultiplier` are already public — other scripts can read these directly
- **EnemyFSM2D.cs (line 83):** reads `cone.suspicionLevel` where `cone` is a `VisionCone2D` — refactoring to `IEnemyDetector` allows any detector component to be swapped in at line 83 without changing the FSM logic
- **SaveSystem.cs:** Static class with `PlayerPrefs` — safe to extend with new `const string KEY_*` + methods. No inheritance or interface required.
- **HUD.cs:** Not yet reviewed — review early to determine if existing HUD overlaps with Momo or can be stripped down

---

## Ontology (Key Entities)

| Entity | Type | Fields | Relationships |
|--------|------|--------|---------------|
| Bendy | core domain | position, isQuiet, detectionMultiplier, inventory | has Momo, has Items |
| Momo | core domain | glowState, currentColor, intensity | companion to Bendy, reads EnemyFSM2D states |
| Chapter | core domain | index (1–5), zones[], enemies[], items[], exitTrigger | contains Enemies, Items |
| Enemy | core domain | type (Pudding/Mochi/Dusty/Shin), FSM state, detector | has IEnemyDetector, patrols Chapter zone |
| IEnemyDetector | core domain | suspicionLevel | implemented by VisionCone2D, AudioRadiusDetector, NoiseThresholdDetector, ProximityDetector |
| SaveSystem | supporting | 15 PlayerPrefs keys | owned by static class, read by ChapterManager, CraftingSystem |
| InventoryItem | core domain | id, tier, isConsumed | Tier 2 items consumed on use; Tier 3 permanent |
| HackingItem | supporting | isUnlocked | crafted from Battery + Chip + Wire; unlocks Secret Ending |
| DevA | external | systems responsibility | writes all .cs scripts |
| DevB | external | scenes responsibility | wires Unity Editor, prefabs, audio, animation |
| Artist | external | art production | PS/AI, PNG at PPU, places in Assets/Sprites/ |

---

## Interview Transcript

<details>
<summary>Full Q&A (14 rounds)</summary>

**Round 0 — Topology confirmation**
Q: Are these 6 top-level components right?
A: Looks right, all 6.

**Round 1 — Dev Roadmap / Constraint Clarity**
Q: What is the context and deadline for this project?
A: 3 people → 2 dev and 1 art

**Round 2 — Audio Plan / Constraint Clarity**
Q: Who handles audio and what's the integration approach?
A: Free SFX libraries (no musician)

**Round 3 — Art Asset Plan / Constraint Clarity**
Q: What tool does the artist use?
A: Photoshop / Illustrator (matte vector)

**Round 4 — Dev Roadmap / Success Criteria (Contrarian)**
Q: What is the target endpoint?
A: All 5 chapters + 3 endings

**Round 5 — Inventory Architecture / Constraint Clarity**
Q: How should consumables persist across scenes?
A: Extend SaveSystem with PlayerPrefs keys

**Round 6 — Systems & Architecture / Goal Clarity (Simplifier)**
Q: Detector-component vs. per-enemy scripts?
A: Detector component per enemy type (Recommended)

**Round 7 — Audio Plan / Goal Clarity**
Q: Background music per chapter or SFX only?
A: Background music per chapter (free library)

**Round 8 — Unity Project Structure / Criteria (Ontologist)**
Q: What should the project structure plan focus on?
A: Document the full target folder tree

**Round 9 — Art Asset Plan / Success Criteria**
Q: What defines "done" for an art asset handoff?
A: PNG exported at correct PPU, added to Unity project

**Round 10 — Dev Roadmap / Constraint Clarity**
Q: How are the 2 devs splitting work?
A: Systems dev + Scene/Level dev

**Round 11 — Systems & Architecture / Success Criteria**
Q: Which new system does Dev A build first?
A: NoiseEmitter + detector components

**Round 12 — Audio Plan / Success Criteria**
Q: How is the Ch3 ambient voice line produced?
A: AI voice (ElevenLabs / TTS)

**Round 13 — Inventory Architecture / Success Criteria**
Q: How is the Paperclip dual-use tracked in SaveSystem?
A: Track which use was made (two separate keys)

**Round 14 — Unity Project Structure / Context Clarity**
Q: Should the plan also define file naming conventions?
A: Folders only — artist/dev decides file names

</details>
