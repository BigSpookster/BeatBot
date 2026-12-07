using UnityEngine;
using FMODUnity;
using System;
using System.Runtime.InteropServices;
using UnityEngine.SceneManagement;

public class MusicManager : MonoBehaviour
{
    public static MusicManager Instance {get; private set;}

    [SerializeField] private FMODUnity.EventReference music;

    public TimelineInfo timelineInfo = null;

    private FMOD.Studio.EventInstance musicInstance;

    private static readonly FMOD.Studio.EVENT_CALLBACK beatCallback = BeatEventCallback;

    public delegate void BeatEventDelegate();
    public static event BeatEventDelegate beatUpdated;

    public delegate void MarkerListenerDelegate();
    public static event MarkerListenerDelegate markerUpdated;

    public static int lastBeat = 0;
    public static string lastMarkerString = null;

    [StructLayout(LayoutKind.Sequential)]
    public class TimelineInfo
    {
        public volatile int currentBeat = 0;
        public volatile string lastMarker = null;
    }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            // Switch music if the new scene uses a different event.
            if (!music.IsNull && (!Instance.musicInstance.isValid() || !Instance.music.Guid.Equals(music.Guid)))
            {
                Instance.SwitchMusic(music);
            }

            Destroy(gameObject);
            return;
        }

        
        Instance = this;

        DontDestroyOnLoad(gameObject);

        StartMusic();

    }

    private void StartMusic()
    {
        if (!music.IsNull)
        {
            musicInstance = RuntimeManager.CreateInstance(music);

            timelineInfo = new TimelineInfo();
            lastBeat = 0;
            lastMarkerString = null;

            GCHandle timelineHandle = GCHandle.Alloc(timelineInfo);

            musicInstance.setUserData(GCHandle.ToIntPtr(timelineHandle));

            musicInstance.setCallback(beatCallback, FMOD.Studio.EVENT_CALLBACK_TYPE.TIMELINE_BEAT | FMOD.Studio.EVENT_CALLBACK_TYPE.TIMELINE_MARKER | FMOD.Studio.EVENT_CALLBACK_TYPE.DESTROYED);

            musicInstance.start();
        }
    }

    private void SwitchMusic(EventReference newMusic)
    {
        StopMusic();

        music = newMusic;

        StartMusic();
    }

    private void StopMusic()
    {
        if (musicInstance.isValid())
        {
            musicInstance.stop(FMOD.Studio.STOP_MODE.IMMEDIATE);
            musicInstance.release();
            musicInstance.clearHandle();
        }

        timelineInfo = null;
    }

    public void PrepareForRespawn()
    {
        // Stop the current music before reloading the scene.
        StopMusic();

        SceneManager.sceneLoaded -= RestartMusicAfterRespawn;
        SceneManager.sceneLoaded += RestartMusicAfterRespawn;
    }

    private void RestartMusicAfterRespawn(Scene scene, LoadSceneMode mode)
    {
        SceneManager.sceneLoaded -= RestartMusicAfterRespawn;

        // Restart music if the new scene has not already started it.
        if (!musicInstance.isValid())
        {
            StartMusic();
        }
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            SceneManager.sceneLoaded -= RestartMusicAfterRespawn;

            StopMusic();

            Instance = null;
        }
    }

    private void Update()
    {
        if(timelineInfo == null)
        {
            return;
        }

        if (lastMarkerString != timelineInfo.lastMarker)
        {
            lastMarkerString = timelineInfo.lastMarker;

            if (markerUpdated != null)
                markerUpdated();

        }

        if (lastBeat != timelineInfo.currentBeat)
        {
            lastBeat = timelineInfo.currentBeat;

            if (beatUpdated != null)
                beatUpdated();

        }

    }

    public void SetMusicParameter(string name, int val)
    {
        musicInstance.setParameterByName(name, val);

    }

    public void PlayOneShotSound(EventReference sound, Vector3 worldPos)
    {
        RuntimeManager.PlayOneShot(sound, worldPos);

    }

#if UNITY_EDITOR
    void OnGUI()
    {
        if (timelineInfo == null)
        {
            return;
        }

        GUILayout.Box($"Current Beat = {timelineInfo.currentBeat}, Last Marker = {(string) timelineInfo.lastMarker}");

    }

#endif

    [AOT.MonoPInvokeCallback(typeof(FMOD.Studio.EVENT_CALLBACK))]
    static FMOD.RESULT BeatEventCallback(FMOD.Studio.EVENT_CALLBACK_TYPE type, IntPtr instancePtr, IntPtr parameterPtr)
    {
        FMOD.Studio.EventInstance Instance = new FMOD.Studio.EventInstance(instancePtr);

        IntPtr timelineInfoPtr;
        FMOD.RESULT result = Instance.getUserData(out timelineInfoPtr);

        if (result != FMOD.RESULT.OK)
            Debug.LogError("Timeline Callback error: " + result);

        else if (timelineInfoPtr != IntPtr.Zero)
        {
            GCHandle timelineHandle = GCHandle.FromIntPtr(timelineInfoPtr);
            TimelineInfo timelineInfo = (TimelineInfo) timelineHandle.Target;

            switch(type)
            {
                case FMOD.Studio.EVENT_CALLBACK_TYPE.TIMELINE_BEAT:
                    {
                        var parameter = (FMOD.Studio.TIMELINE_BEAT_PROPERTIES) Marshal.PtrToStructure(parameterPtr, typeof(FMOD.Studio.TIMELINE_BEAT_PROPERTIES));
                        timelineInfo.currentBeat = parameter.beat;

                    }
                    break;

                case FMOD.Studio.EVENT_CALLBACK_TYPE.TIMELINE_MARKER:
                    {
                        var parameter = (FMOD.Studio.TIMELINE_MARKER_PROPERTIES) Marshal.PtrToStructure(parameterPtr, typeof(FMOD.Studio.TIMELINE_MARKER_PROPERTIES));
                        timelineInfo.lastMarker = (string)parameter.name;

                    }
                    break;
                case FMOD.Studio.EVENT_CALLBACK_TYPE.DESTROYED:
                    {
                        timelineHandle.Free();
                    }
                    break;
            }

        }

        return FMOD.RESULT.OK;

    }

}