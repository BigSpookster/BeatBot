using UnityEngine;
using UnityEngine.UI;
using FMODUnity;

public class SettingsMenu : MonoBehaviour
{
    // Slider Variables
    public Slider masterSlider;
    public Slider SFXSlider;
    public Slider musicSlider;

    // Variable that tracks if any settings have been changed
    private bool settingsChanged = false;

    // These three functions control the volume (Set settingChanged to true if changed)
    public void SetMasterVolume(float volume)
    {
        RuntimeManager.GetBus("bus:/").setVolume(volume);
        settingsChanged = true;
    }

    public void SetSFXVolume(float volume)
    {
        RuntimeManager.GetBus("bus:/SFX").setVolume(volume);
        settingsChanged = true;
    }

    public void SetMusicVolume(float volume)
    {
        RuntimeManager.GetBus("bus:/Music").setVolume(volume);
        settingsChanged = true;
    }

    private void OnEnable()
    {
        RuntimeManager.GetBus("bus:/").getVolume(out float masterVolume);

        RuntimeManager.GetBus("bus:/SFX").getVolume(out float SFXVolume);

        RuntimeManager.GetBus("bus:/Music").getVolume(out float musicVolume);

        masterSlider.SetValueWithoutNotify(masterVolume);
        SFXSlider.SetValueWithoutNotify(SFXVolume);
        musicSlider.SetValueWithoutNotify(musicVolume);
    }

    // Saves settings to changed values
    public void SaveCurrentSettings()
    {
        // Return if settings weren't changed
        if (!settingsChanged)
        {
            return;
        }

        // Don't save if there isn't anywhere to save it
        if (DataPersistenceManager.instance == null)
        {
            return;
        }

        // Save settings and then changed tracking variable to false after changing
        DataPersistenceManager.instance.SaveSettings(masterSlider.value, SFXSlider.value, musicSlider.value);
        settingsChanged = false;
    }

    private void OnDisable()
    {
        Debug.Log("Settings menu disabled. Settings changed: "+ settingsChanged);
        SaveCurrentSettings();
    }
}