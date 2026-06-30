# Hanging on the Line — Pre-Dev Essentials

> Everything that must be decided, gathered, or created BEFORE writing code.

---

## 1. Design Decisions (Finalize First)

These numbers drive every AI and physics script. Lock them before implementation.

### Movement & Noise
| Value | Unit | Status |
|-------|------|--------|
| Walk speed | units/s | [ ] |
| Run speed | units/s | [ ] |
| Walk noise radius | units | [ ] |
| Run noise radius | units | [ ] |
| Quiet Hang noise radius | units | [ ] — should be ~0 |

### Enemy Thresholds
| Enemy | Parameter | Value | Status |
|-------|-----------|-------|--------|
| Pudding | Noise wake threshold | float | [ ] |
| Pudding | Sleep reset timer | 4s | [x] |
| Mochi | Detection radius (audio) | units | [ ] |
| Mochi | Suspicious → Chase delay | 1s | [x] |
| Mochi | Chase → Reset (lost) timer | 3s | [x] |
| Dusty | Contact zone radius | units | [ ] |
| Dusty | Disable duration (Paperclip) | 3–4s | [x] |
| Shin | Vision cone angle | degrees | [ ] |
| Shin | Vision cone range | units | [ ] |
| Shin | Reach zone radius | units | [ ] |
| Shin | Crouch cycle interval | 8s | [x] |
| Shin | Phone distraction window | 6s | [x] |

### Physics
| Value | Unit | Status |
|-------|------|--------|
| Snap Spring min force (tap) | N or impulse | [ ] |
| Snap Spring max force (5s) | N or impulse | [ ] |
| Hook swing speed | units/s | [ ] |
| Modeling Clay mass modifier | multiplier | [ ] |

### QTE
| Value | Status |
|-------|--------|
| Beam 1 sweep speed | [ ] |
| Beam 2 sweep speed | [ ] |
| Beam 3 sweep speed | [ ] |
| Normal timing window | [ ] |
| Extended timing window (10+ deaths) | [ ] |

---

## 2. Room Layout

Lock pixel/unit scale before any scene building. Everything depends on this.

| Room | Zones | Key Dimensions Needed |
|------|-------|----------------------|
| Ch1 Bedroom | A Wardrobe → B Desk → C Bed → D Windowsill | Bed size, curtain rod height |
| Ch2 Living Room | A Entry → B Sofa+Table → C TV Cabinet | Mochi patrol oval path |
| Ch3 Kitchen | A Doorway → B Counter+Sink → C Dining+Back Door | Dusty loop path, shelf height |
| Ch4 Laundry Room | A Entry → B Washing Machine → C Linen Shelf | Vent position, shelf height |
| Ch5 Hallway | A Hallway → B Laser Corridor → C Garden | Laser beam positions, coat rack position |

**Decide:** 1 Unity unit = ? pixels = ? cm in-world

---

## 3. Art Assets

### Characters
| Asset | Frames Needed | Status |
|-------|--------------|--------|
| Bendy idle | 1–2 | [ ] |
| Bendy walk | 4–6 | [ ] |
| Bendy hooked (hanging) | 1 | [ ] |
| Bendy snap spring charge | 2–3 | [ ] |
| Bendy snap spring release | 2–3 | [ ] |
| Momo gold (resting) | 2 | [ ] |
| Momo gold→orange (caution) | 2 | [ ] |
| Momo orange (suspicious) | 2 | [ ] |
| Momo red steady (chase) | 2–3 | [ ] |
| Momo red flashing + wing flap | 4–6 | [ ] |
| Momo white (joy) | 2–3 | [ ] |
| Pudding sleeping | 1–2 | [ ] |
| Pudding awake/crying | 3–4 | [ ] |
| Mochi idle | 2 | [ ] |
| Mochi patrol | 4 | [ ] |
| Mochi suspicious (ears up) | 1 | [ ] |
| Mochi chase | 4–6 | [ ] |
| Dusty idle/patrol | 2–4 (rim lights) | [ ] |
| Dusty disabled | 1 | [ ] |
| Shin walking | 4–6 | [ ] |
| Shin crouching | 2 | [ ] |

### Environment (per room)
| Asset | Status |
|-------|--------|
| Ch1 background + furniture | [ ] |
| Ch2 background + furniture | [ ] |
| Ch3 background + furniture | [ ] |
| Ch4 background + furniture | [ ] |
| Ch5 background + furniture | [ ] |
| Crushed hanger (Ch4 story beat) | [ ] |
| Clothesline + second hanger (Secret Ending) | [ ] |

### Items
| Item | Status |
|------|--------|
| Push Pin | [ ] |
| Masking Tape | [ ] |
| Paperclip | [ ] |
| Fridge Magnet | [ ] |
| Modeling Clay | [ ] |
| Button Battery | [ ] |
| Broken Toy Chip | [ ] |
| Copper Wire | [ ] |
| Hacking Item (assembled) | [ ] |

### UI
| Asset | Notes | Status |
|-------|-------|--------|
| Inventory slot (Tier 2) | Minimal; corner of screen | [ ] |
| Chapter title card | Text only; minimal | [ ] |
| Bad Ending text | *"The hanger's last wish went unheard."* | [ ] |

---

## 4. Audio

### SFX
| Sound | Notes | Status |
|-------|-------|--------|
| Footstep — soft (walk) | Low volume | [ ] |
| Footstep — loud (run) | High volume | [ ] |
| Hook attach | Short click/metal | [ ] |
| Hook swing | Whoosh | [ ] |
| Snap Spring charge | Rising tension | [ ] |
| Snap Spring release | Boing/launch | [ ] |
| Pudding cry | Soft baby cry | [ ] |
| Mochi meow — distant | Gentle/chirpy | [ ] |
| Mochi meow — close | Louder, frequent | [ ] |
| Dusty hum — normal | Low motor | [ ] |
| Dusty hum — close | Higher pitch | [ ] |
| Dusty disable (jam) | Stutter/stop | [ ] |
| Shin stomp | Heavy, earthquake-scale | [ ] |
| Shin hum/singing | Gentle contrast to stomps | [ ] |
| Laser beam — rising tone | QTE warning | [ ] |
| Laser beam — hit | Flash/alarm | [ ] |
| Item pickup | Subtle | [ ] |
| Crafting event | Gentle merge sound | [ ] |
| Chapter exit | Soft transition | [ ] |

### Ambient / Narrative
| Sound | Chapter | Status |
|-------|---------|--------|
| Ch3 ambient voice: *"things that aren't useful anymore... you just throw them away"* | Ch3 Zone B near Fridge | [ ] |
| Washing machine/dryer hum | Ch4 background | [ ] |
| Outdoor ambience — grey/flat | Normal Ending garden | [ ] |
| Outdoor ambience — warm afternoon | Secret Ending garden | [ ] |

### Music
| Track | Status |
|-------|--------|
| Ch1 theme — curious, light | [ ] |
| Ch2 theme — wonder, hopeful | [ ] |
| Ch3 theme — uneasy, dimming | [ ] |
| Ch4 theme — heavy, defiant | [ ] |
| Ch5 theme — tense, final | [ ] |
| Normal Ending — bittersweet | [ ] |
| Bad Ending — silent or minimal | [ ] |
| Secret Ending — warm, tender | [ ] |

---

## 5. Unity Project Setup

| Task | Status |
|------|--------|
| Set render pipeline (URP recommended for 2D lighting on Momo glow) | [ ] |
| Set pixel-per-unit to match art scale | [ ] |
| Configure Input System (WASD, E, SPACE) | [ ] |
| Set up Physics2D layers: Player, Enemy, Hookable, Trigger | [ ] |
| Create tag list: Enemy, HookPoint, ItemPickup, NoiseTrigger | [ ] |
| Set up scene structure (Bootstrap + 5 chapters + 3 endings) | [ ] |
| Configure PlayerPrefs keys schema (see DEV_ESSENTIALS.md §2) | [ ] |
| Set up camera — top-down, partial room view, follow Bendy | [ ] |
| Create base prefabs: Bendy, Momo, each enemy, each item | [ ] |

---

## 6. Tools & Software

| Tool | Purpose | Ready? |
|------|---------|--------|
| Unity (LTS) | Engine | [ ] |
| Aseprite / Photoshop | Sprite & animation | [ ] |
| Audacity / DAW | SFX recording & editing | [ ] |
| VS Code / Rider | C# scripting | [ ] |
| Git + GitHub | Version control | [x] |

---

## 7. Reference Material to Have Open

- `HangingOnTheLine_GDD_Full.md` — canonical design document
- `DEV_ESSENTIALS.md` — scripts, systems, build order
- This file — pre-dev checklist

---

## Readiness Gate

**Do not start coding until:**

- [ ] All `TBD` numbers in Section 1 are filled in
- [ ] Room scale (units per pixel) is decided
- [ ] Bendy + Momo sprites exist (even rough placeholders)
- [ ] Unity project layers and tags are configured
- [ ] Ch1 room layout is blocked out in scene
