# Task 2: MainMenu USS (visual styles)

## Context
Unity 6 project at C:/Users/FIIrm/Handon2D. Adding main menu UI using UI Toolkit. This task creates all the visual styles. Task 3 will create the UXML that references these classes.

## File to Create
`Assets/UI/MainMenu.uss`

## Requirements
Create exactly this file:

```css
/* ── Root ── */
.menu-root {
    flex-direction: row;
    width: 100%;
    height: 100%;
    background-color: #87CEEB;
}

/* Sky gradient — overlaid full-screen */
.bg-gradient {
    position: absolute;
    left: 0; top: 0; right: 0; bottom: 0;
    background-color: #87CEEB;
}

/* ── Left panel (title + buttons) ── */
.left-panel {
    position: absolute;
    left: 60px;
    top: 60px;
    width: 340px;
    flex-direction: column;
    align-items: flex-start;
}

.title-label {
    font-size: 64px;
    color: white;
    -unity-font-style: bold-and-italic;
    white-space: normal;
    margin-bottom: 40px;
    -unity-text-outline-width: 2px;
    -unity-text-outline-color: rgba(0,0,80,0.3);
}

/* ── Menu buttons ── */
.menu-btn {
    width: 280px;
    height: 64px;
    margin-bottom: 16px;
    border-radius: 24px;
    background-color: rgba(59,100,163,0.85);
    border-width: 0;
    color: white;
    font-size: 28px;
    -unity-font-style: bold;
    -unity-text-align: middle-center;
    cursor: link;
    transition-duration: 0.1s;
    transition-property: background-color;
}

.menu-btn:hover {
    background-color: rgba(80,130,200,0.95);
}

.menu-btn:disabled {
    opacity: 0.4;
    cursor: arrow;
}

/* ── Settings panel ── */
.settings-panel {
    position: absolute;
    left: 0; top: 0; right: 0; bottom: 0;
    align-items: center;
    justify-content: center;
    display: none;
}

.settings-card {
    background-color: rgba(40,80,140,0.9);
    border-radius: 20px;
    padding: 40px;
    width: 420px;
    flex-direction: column;
    align-items: stretch;
}

.settings-title {
    font-size: 48px;
    color: white;
    -unity-font-style: bold-and-italic;
    -unity-text-align: middle-center;
    margin-bottom: 32px;
}

.volume-row {
    flex-direction: row;
    align-items: center;
    margin-bottom: 20px;
    justify-content: space-between;
}

.volume-label {
    font-size: 22px;
    color: white;
    width: 140px;
}

.volume-value {
    font-size: 18px;
    color: rgba(255,255,255,0.75);
    width: 46px;
    -unity-text-align: middle-right;
}

/* ── Confirm overlay ── */
.confirm-overlay {
    position: absolute;
    left: 0; top: 0; right: 0; bottom: 0;
    background-color: rgba(0,0,0,0.6);
    align-items: center;
    justify-content: center;
    display: none;
}

.confirm-card {
    background-color: white;
    border-radius: 16px;
    padding: 40px;
    width: 440px;
    flex-direction: column;
    align-items: center;
}

.confirm-text {
    font-size: 22px;
    color: rgb(30,30,60);
    -unity-text-align: middle-center;
    white-space: normal;
    margin-bottom: 32px;
}

.confirm-row {
    flex-direction: row;
    justify-content: space-around;
    width: 100%;
}

.confirm-btn {
    width: 140px;
    height: 52px;
    border-radius: 16px;
    background-color: rgba(59,100,163,0.85);
    border-width: 0;
    color: white;
    font-size: 22px;
    -unity-font-style: bold;
    -unity-text-align: middle-center;
    cursor: link;
}

.confirm-btn:hover {
    background-color: rgba(80,130,200,0.95);
}

/* Visibility helpers */
.panel-visible {
    display: flex;
}
```

## Global Constraints
- Button bg: `rgba(59,100,163,0.85)`, hover: `rgba(80,130,200,0.95)`
- Background: `#87CEEB`
- No external packages or font imports

## Steps
1. Write `Assets/UI/MainMenu.uss` with the exact content above
2. Commit: `git -C "C:/Users/FIIrm/Handon2D" add Assets/UI/MainMenu.uss && git -C "C:/Users/FIIrm/Handon2D" commit -m "feat: add MainMenu USS visual styles"`

## Report File
Write your report to: `C:/Users/FIIrm/Handon2D/.superpowers/sdd/task-2-report.md`

## Report Contract
Include: status (DONE/BLOCKED/NEEDS_CONTEXT), commit SHA, one-line summary, any concerns.
