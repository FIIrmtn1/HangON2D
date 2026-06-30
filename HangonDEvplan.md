# 🪝 Hanging on the Line — Development Milestone Plan
### เจตจำนงสุดท้ายของไม้แขวนพลาสติก
> NSC Entry · รหัส 28P21C00462 · Unity 6000.4.8f1 · 2D Top-Down Stealth Puzzle  
> Team: Thinakrit & Nattawin + Advisor | Platform: PC Windows 10/11 (64-bit) | Single-player

---

## §0 — 3D → 2D Design Translation

The source GDD describes a **3D Stealth Puzzle-Adventure**. The team has decided to build in **2D top-down** (camera overhead, gravity-free movement on the x/y plane). The table below records how each core mechanic and objective translates.

| GDD (3D) | Top-Down 2D Reinterpretation | Unity Tech |
|---|---|---|
| **Hook** — IK arm hooks a high rail to swing upward and hide | **Grapple-to-Anchor** — fire toward a tagged anchor point (table leg, drawer handle); `DistanceJoint2D` pulls Bendy to it; swing pivot to dodge cones | `DistanceJoint2D` / `TargetJoint2D` + reel-in coroutine; anchor GameObjects tagged `Anchor` |
| **Snap Spring** — charge plastic body, 3D arc launch up & forward | **Charged Dash** — hold to charge a meter, release for a linear `AddForce(Impulse)` burst with friction decay across exposed floor | `Rigidbody2D.AddForce(Impulse)` + `linearDamping`; charge bar UI |
| **Quiet Hang** — freeze on rail to blend in with laundry | **Freeze-to-Blend** — hold still; detection multiplier → 0; sprite/material swaps to "inanimate hanger"; cone passes over | `detectionMultiplier` flag; state change on `QuietHang2D` |
| **Vision Cone (3D)** | **2D FOV Cone** — raycast fan, blue→yellow→red suspicion progression; wall & furniture occlusion | `Physics2D.Raycast` fan + FSM `(Patrol / Suspicious / Chase)` |
| **Objective 3: 3-axis spatial reasoning (กว้าง-ยาว-สูง)** | **Retargeted to x/y floor-plan reasoning** — routing gaps in patrol paths, line-of-sight geometry, momentum/friction distance estimation for puzzles | Physics-based 2D puzzles; no 3D axis reintroduced |
| Items, Inventory, Crafting, Momo diegetic UI, 5 chapters, 3 endings, Secret Parts, QTE, adaptive difficulty | **Kept as-is** — all platform-agnostic by design | Per GDD §7 |

> ⚠️ **Design risk:** The original USP was 3-axis physics traversal. Top-down removes verticality. Mitigation: make **momentum/friction/elasticity puzzles** (e.g., scale balance, box toppling, door slam) and **line-of-sight geometry** the differentiators, preserving the Game-Based Learning physics pillar on the 2D plane.

---

## §1 — Storyboard & Level Beats

### The Escape Mission (Chronological)

**Beat 1 — Baby's Bedroom · Chapter 1**  
*Goal: Don't wake the baby.*  
Momo the moth introduces the iron rule: *"When I fold my wings and perch still — danger is near. Stop moving!"* Bendy sneaks through a toy-strewn floor in top-down view, **grapples across shelves**, and **freezes (Quiet Hang)** every time the baby stirs, reading Momo's wing animation as the threat cue.  
> Enemies: Pudding (baby). Teaches: Hook + Quiet Hang. **Tutorial chapter.**  
> Secret Part: 🔋 **Button Battery** — under the baby's bed.

---

**Beat 2 — Living Room · Chapter 2**  
*Goal: Stealth past the child and the cat.*  
Bendy enters the recycling/sorting zone. Moji the cat prowls and Chin sits nearby. Momo points to a **water bottle**. Bendy must pose as junk in dark corners, then **grapple the water bottle to knock it over** — the crash lures Moji and distracts Chin, opening a silent path through.  
> Enemies: Moji (cat), Chin (older child). Teaches: Physics distraction + Vision Cone evasion.  
> Secret Part: 🔧 **Broken Toy Chip** — fallen from Moji's toy.

---

**Beat 3 — Hallway · Chapter 3**  
*Goal: Escape the cleaning robot.*  
A brutal DIY cleaning robot gives chase. Bendy must **Snap-dash into stacked cardboard boxes** to create a roadblock, then **hook-swing the door and slam it shut** to barely lock Dusty out.  
> Enemy: Dusty (robot vacuum — pursuit/pressure chapter). Teaches: Snap Spring + Hook under time pressure.  
> Items: 📎 **Metal Paperclip** (hallway floor) + 🔌 **Copper Wire** (inside a cardboard box).

---

**Beat 4 — NPC Clue · Bridge → Chapter 4**  
Catching its breath behind the door, Bendy overhears the **scrap-weight dealer NPC** shouting into a phone:  
*"The house key is sitting on the plate of the deadly scale by the front door!"*  
Momo urges forward — this is the only way out.

---

**Beat 5 — Deadly Scale · Chapter 4**  
*Goal: Steal the key without making noise.*  
The house key rests on a rusted scale plate. Stepping on it wrong rings the needle — waking everyone. Momo warns against approaching directly. Bendy uses wits: **Snap-dash hard into the opposite pan** so the key flips off silently, then **hooks the keyring and pries the door open**.  
> Physics puzzle: balance/impact + silence. Teaches: momentum estimation.  
> Item: 🟤 **Modeling Clay** — mold under the pan to absorb impact (100% silent).

---

**Beat 6 — Final Obstacle: The Child! · Chapter 5**  
As the front door cracks open and morning light pours in, a giant shadow falls — **Chin stands blocking the doorway**, eyes locked on the living hanger clutching the key. The outcome branches on the player's run.

---

### The Three Endings

| Ending | Condition | What Happens |
|---|---|---|
| **Normal End** 🌤️ | Secret Parts incomplete + QTE cleared | The child smiles and steps aside. Bendy and Momo leap onto the wind, floating back to the clothesline — free to watch the wide world forever. |
| **Bad End** 💀 | Secret Parts incomplete + QTE failed | The child cries; the scrap dealer wakes. Bendy is stuffed into a fertilizer sack — *5 kg / 100 baht* — bound for the smelter. Momo circles the sack in grief. |
| **Secret End** ⚡ | All 3 Secret Parts collected | Bendy assembles tape + copper wire + battery + chip, jacks the hook into Dusty's circuit board, **hacks it to ram the rolling-shutter door open**, rides it out, and leads every plastic bag to freedom. True hero. |

---

### Items Reference

**Gameplay Enhancers** (eases obstacles when collected):

| Item | Chapter Found | Use |
|---|---|---|
| 📎 Metal Paperclip | Ch3 — Hallway | Extend hook reach OR jam Dusty's gear wheel to stall it |
| 🟤 Modeling Clay | Ch4 — Near NPC | Pad scale pan → absorb impact → 100% silent key grab |

**Secret Parts** (all 3 → unlock Secret End):

| Part | Chapter Found | Location |
|---|---|---|
| 🔋 Button Battery | Ch1 — Bedroom | Under the baby's bed |
| 🔌 Copper Wire | Ch3 — Hallway | Inside a cardboard box |
| 🔧 Broken Toy Chip | Ch2 — Living Room | Fallen from Moji's toy |

> 💡 **Craft gimmick:** In the final scene, Bendy binds all three with scrap tape → hooks into Dusty's circuit board → hacks the rolling-shutter door open.

---

## §2 — Milestone Plan

Timeline is **relative weeks (W1 = project start)**. A competition-ready **Vertical Slice gates at ~W8** — this is the NSC R2 demo target. Phases expand linearly if the deadline is longer.

---

### Phase 1 — Pre-Production *(≈ W1–W3)*
**Concept lock · 2D GDD · Gray-box Prototype**

**Objectives**
- Lock the top-down 2D design (this document = the 2D GDD v1)
- Prove all 3 core skills feel good in gray-box *before* any art is made
- Establish tunable physics params in Inspector so the team can iterate without code changes

**Deliverables**
- ✅ 2D GDD v1 (`HangonDEvplan.md`)
- 🎮 Gray-box Unity scene `Proto_Bedroom`: Bendy moves top-down, all 3 skills functional on placeholder sprites
- 👁️ 1 enemy with a working 2D Vision Cone FSM (blue→yellow→red)
- 🔧 Inspector-exposed params: `moveSpeed`, `dashForce`, `dashDrag`, `coneAngle`, `coneRange`, `suspicionRate`

**Pitfalls / Scope Guards**
- ❌ No art assets yet — placeholder squares only
- ❌ No 5-chapter layout yet
- ❌ Don't over-engineer the FSM (3 states only: Patrol / Suspicious / Chase)
- 🚦 **Decision Gate:** If Hook + Dash + Cone aren't fun in gray-box → fix the mechanic, do NOT paper over it with content

---

### Phase 2 — Production *(≈ W4–W16)*
**Vertical Slice → Alpha → Beta**

#### Vertical Slice *(≈ W4–W8)* — NSC R2 Demo Target
- Chapter 1 "Baby's Bedroom" fully playable with **near-final art**
- All 3 skills working, 1–2 enemy types (Pudding + Moji), Momo diegetic alerts
- Checkpoint + Game Over loop, 1 ending path, basic inventory
- ✅ Deliverable: Playable VS build (submit for NSC R2 if applicable)

#### Alpha *(≈ W9–W13)* — All Systems, Skeleton Content
- Chapters 1–5 blocked out (gray rooms with correct layout)
- All enemies: Pudding, Moji, Dusty, Chin (+ NPC scrap dealer audio)
- Secret Parts (3) collectible + crafting UI wired
- QTE finale coded (timing bar), adaptive difficulty (bar shrinks after >10 Game Overs)
- All 3 endings wired to conditions (SecretPartCount, GameOverCount)
- Full inventory UI
- ✅ Deliverable: Alpha build (all features, rough content)

#### Beta *(≈ W14–W16)* — Feature Freeze
- All 5 chapters art-complete
- Audio in (SFX + BGM per chapter)
- Cutscenes / Momo dialogue
- Full balance pass (enemy speeds, cone angles, dash force)
- ❌ **Zero new features from this point**
- ✅ Deliverable: Beta build (feature-complete + content-complete)

**Pitfalls / Scope Guards**
- ❌ Feature freeze at Alpha→Beta is non-negotiable
- ❌ Resist adding mechanics/items/endings beyond the GDD
- ⚠️ Cut chapters before cutting polish if behind schedule
- ⚠️ The grapple rework (3D IK → 2D DistanceJoint2D) is the highest-risk task — spike it in W1
- ❌ Never commission art before the gray-box is fun

---

### Phase 3 — Launch Prep & Gold *(≈ W17–W22)*
**QA · Optimization · Submission**

**Objectives**
- Stabilize to zero P0/P1 bugs
- Hit system requirements: i5-9400F / GTX 1050 Ti / 4 GB RAM / Win10-11 / DirectX 11 @ 60 fps
- Produce all NSC submission deliverables

**Deliverables**
- 🐛 Bug-triaged stable build (Gold candidate)
- ⚡ Performance pass: steady 60 fps on min-spec, < 1 GB build size
- 📦 Standalone Windows build + installer
- 📄 NSC documentation: updated report, demo video, presentation slides
- ♿ Accessibility pass: adaptive QTE verified, colorblind-friendly cone colors option

**Pitfalls / Scope Guards**
- ❌ No new features during stabilization
- ⚠️ Profile on min-spec hardware in Beta — don't discover perf problems on submission day
- 🔒 Keep one frozen "judge build" branch — never touch it after Gold
- ⏰ Budget extra time for Windows build/installer surprises

---

### Phase 4 — Post-Launch *(≈ W23+)*
**Feedback · Portfolio · (Light)**

**Objectives**
- Address top judge/playtester feedback
- Release a public portfolio build

**Deliverables**
- 🩹 Patch: top-priority feedback fixes
- 🌐 itch.io / portfolio release page + gameplay trailer
- 📝 Post-mortem document
- (Optional) Wishlist Steam page — only if pursuing commercial release

**Pitfalls / Scope Guards**
- ❌ Don't turn a competition entry into an indefinite live-ops project
- ⏰ Time-box post-launch work to 2–3 weeks max
- 🚀 DLC / commercial expansion = separate future decision, not part of this plan

---

> **📏 Scaling note:** If deadline is short (~8 weeks), ship the Vertical Slice as the final product and collapse Phases 3–4 into a 1-week polish/submit pass. If deadline is long (~28+ weeks), expand W-numbers linearly with buffer between Alpha and Beta.

---

## §3 — Persona Review Score

*See `REPORT.md` for the full multi-persona critique loop (critic / worstcase / skeptic / user-persona), 0–100 votes, iteration history, and the ≥85 gate result.*

---

*Last updated: 2026-06-27 | Plan version: 1.0 (post-storyboard)*
