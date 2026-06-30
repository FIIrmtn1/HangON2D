# Task 1: SaveSystem

## Context
Unity 6 project at C:/Users/FIIrm/Handon2D. 2D URP. Adding a main menu — this task creates the save/load helper used by the menu controller.

## File to Create
`Assets/Scripts/SaveSystem.cs`

## Requirements
Static class (no MonoBehaviour). Uses PlayerPrefs only. Implement exactly these members:

```csharp
using UnityEngine;

public static class SaveSystem
{
    const string KEY_CHAPTER  = "chapter_reached";
    const string KEY_MUSIC    = "music_vol";
    const string KEY_SFX      = "sfx_vol";

    public static bool  HasSave()                => PlayerPrefs.GetInt(KEY_CHAPTER, 0) > 0;
    public static int   GetChapter()             => PlayerPrefs.GetInt(KEY_CHAPTER, 1);
    public static void  SaveChapter(int index)   { PlayerPrefs.SetInt(KEY_CHAPTER, index); PlayerPrefs.Save(); }
    public static void  ClearSave()              { PlayerPrefs.DeleteKey(KEY_CHAPTER); PlayerPrefs.Save(); }

    public static float GetMusicVol()            => PlayerPrefs.GetFloat(KEY_MUSIC, 1f);
    public static void  SetMusicVol(float v)     { PlayerPrefs.SetFloat(KEY_MUSIC, v); PlayerPrefs.Save(); }
    public static float GetSFXVol()              => PlayerPrefs.GetFloat(KEY_SFX, 1f);
    public static void  SetSFXVol(float v)       { PlayerPrefs.SetFloat(KEY_SFX, v); PlayerPrefs.Save(); }
}
```

## Interfaces Produced (consumed by Task 4)
- `SaveSystem.HasSave() → bool`
- `SaveSystem.GetChapter() → int`
- `SaveSystem.SaveChapter(int index)`
- `SaveSystem.ClearSave()`
- `SaveSystem.GetMusicVol() → float`
- `SaveSystem.SetMusicVol(float v)`
- `SaveSystem.GetSFXVol() → float`
- `SaveSystem.SetSFXVol(float v)`

## Steps
1. Write `Assets/Scripts/SaveSystem.cs` with the exact code above
2. Verify Unity console shows no compile errors (check via Unity MCP `read_console`)
3. Commit: `git add Assets/Scripts/SaveSystem.cs && git commit -m "feat: add SaveSystem static helper (PlayerPrefs)"`

## Report File
Write your report to: `C:/Users/FIIrm/Handon2D/.superpowers/sdd/task-1-report.md`

## Report Contract
Include: status (DONE/BLOCKED/NEEDS_CONTEXT), commit SHA, one-line test summary, any concerns.
