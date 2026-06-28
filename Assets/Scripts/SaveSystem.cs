using UnityEngine;

public static class SaveSystem
{
    const string KEY_CHAPTER  = "chapter_reached";
    const string KEY_MUSIC    = "music_vol";
    const string KEY_SFX      = "sfx_vol";

    public static float SFXVolume { get; private set; } = 1f;

    static SaveSystem()
    {
        SFXVolume = PlayerPrefs.GetFloat(KEY_SFX, 1f);
    }

    public static bool  HasSave()                => PlayerPrefs.GetInt(KEY_CHAPTER, 0) > 0;
    public static int   GetChapter()             => PlayerPrefs.GetInt(KEY_CHAPTER, 1);
    public static void  SaveChapter(int index)   { PlayerPrefs.SetInt(KEY_CHAPTER, index); PlayerPrefs.Save(); }
    public static void  ClearSave()              { PlayerPrefs.DeleteKey(KEY_CHAPTER); PlayerPrefs.Save(); }

    public static float GetMusicVol()            => PlayerPrefs.GetFloat(KEY_MUSIC, 1f);
    public static void  SetMusicVol(float v)     { PlayerPrefs.SetFloat(KEY_MUSIC, v); PlayerPrefs.Save(); }
    public static float GetSFXVol()              => SFXVolume;
    public static void  SetSFXVol(float v)       { SFXVolume = v; PlayerPrefs.SetFloat(KEY_SFX, v); PlayerPrefs.Save(); }
}
