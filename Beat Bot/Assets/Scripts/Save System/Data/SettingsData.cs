using UnityEngine;

[System.Serializable]
public class SettingsData
{
    // Individual Volume Variables
    public float masterVolume;
    public float SFXVolume;
    public float musicVolume;

    // Default settings
    public SettingsData()
    {
        this.masterVolume = 1f;
        this.SFXVolume = 1f;
        this.musicVolume = 1f;
    }
}
