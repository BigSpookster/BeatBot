using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using UnityEngine.EventSystems;
using FMODUnity;

[DefaultExecutionOrder(-100)]
public class PauseMenu : MonoBehaviour
{
    [Header("Menu Containers")]
    public GameObject container;
    [SerializeField] private GameObject settingsMenu;
    [SerializeField] private CanvasGroup healthBarGroup;

    [Header("Menu Selection")]
    [SerializeField] private Button resumeButton;
    [SerializeField] private Button optionsButton;
    [SerializeField] private Slider masterSlider;

    [Header("Input Actions")]
    [SerializeField] private InputActionReference pauseInput;
    [SerializeField] private InputActionReference cancelInput;

    [Header("Pause Configuration")]
    [SerializeField] private bool freezeGameplay = false;

    // Track whether this menu has actually frozen gameplay.
    private bool gameplayFrozen = false;
    private float previousTimeScale = 1f;

    public static bool IsPaused { get; private set; }

    private static int resumeFrame = -1;

    public static bool BlockGameplayInput => IsPaused || Time.frameCount == resumeFrame;

    private bool pauseBlocked = false;

    private void OnEnable()
    {
        pauseInput.action.Enable();
    }

    private void OnDisable()
    {
        if (pauseInput != null)
        {
            pauseInput.action.Disable();
        }

        // Just in case unhiding health bar fails in later function
        if (healthBarGroup != null)
        {
            healthBarGroup.alpha = 1f;
        }

        UnfreezeGameplay();

        IsPaused = false;
    }

    private void Start()
    {
        IsPaused = false;
        resumeFrame = -1;

        container.SetActive(false);
        settingsMenu.SetActive(false);
    }

    private void Update()
    {
        // Check if game shouldn't be paused (Like during deathscreen)
        if (pauseBlocked)
        {
            return;
        }
 
        // Open or close menus using ESC or Options.
        if (pauseInput.action.WasPressedThisFrame())
        {
            if (!IsPaused)
            {
                OpenPauseMenu();
            }
            else if (settingsMenu.activeSelf)
            {
                BackButton();
            }
            else
            {
                ResumeButton();
            }

            return;
        }

        // Return to the previous menu using Cancel.
        if (IsPaused && cancelInput != null &&
            cancelInput.action.WasPressedThisFrame())
        {
            if (settingsMenu.activeSelf)
            {
                BackButton();
            }
            else
            {
                ResumeButton();
            }
        }
    }

    public void ResumeButton()
    {
        settingsMenu.SetActive(false);
        container.SetActive(false);

        UnfreezeGameplay();

        resumeFrame = Time.frameCount;
        IsPaused = false;

        // Unhide health bar when unpausing
        if (healthBarGroup != null)
        {
            healthBarGroup.alpha = 1f;
        }
        
        SelectMenuObject(null);
    }

    public void OptionsButton()
    {
        container.SetActive(false);
        settingsMenu.SetActive(true);

        SelectMenuObject(masterSlider.gameObject);
    }

    public void BackButton()
    {
        settingsMenu.SetActive(false);
        container.SetActive(true);

        SelectMenuObject(optionsButton.gameObject);
    }

    public void MainMenuButton()
    {
        ResumeButton();
        SceneManager.LoadScene("TitleScreen");
    }

    public void QuitGameButton()
    {
        ResumeButton();
        Application.Quit();
    }

    // Automatically select a UI object for controller navigation.
    private void SelectMenuObject(GameObject selectedObject)
    {
        if (EventSystem.current != null)
        {
            EventSystem.current.SetSelectedGameObject(null);
            EventSystem.current.SetSelectedGameObject(selectedObject);
        }
    }

    private void FreezeGameplay()
    {
        if (!freezeGameplay || gameplayFrozen)
        {
            return;
        }

        // Store the current time scale before freezing.
        previousTimeScale = Time.timeScale;

        // Freeze Unity gameplay and physics.
        Time.timeScale = 0f;

        // Pause FMOD audio.
        if (RuntimeManager.IsInitialized)
        {
            RuntimeManager.PauseAllEvents(true);
        }

        gameplayFrozen = true;
    }

    private void UnfreezeGameplay()
    {
        if (!gameplayFrozen)
        {
            return;
        }

        // Restore Unity gameplay and physics.
        Time.timeScale = previousTimeScale;

        // Resume FMOD audio.
        if (RuntimeManager.IsInitialized)
        {
            RuntimeManager.PauseAllEvents(false);
        }

        gameplayFrozen = false;
    }

    public void OpenPauseMenu()
    {
        if (pauseBlocked)
        {
            return;
        }

        IsPaused = true;

        // Hide health bar when pausing
        if (healthBarGroup != null)
        {
            healthBarGroup.alpha = 0f;
        }
        
        FreezeGameplay();

        settingsMenu.SetActive(false);
        container.SetActive(true);

        SelectMenuObject(resumeButton.gameObject);
    }

    public void BlockPausingForDeath()
    {
        pauseBlocked = true;

        // Close the pause menu if it is already open.
        if (IsPaused)
        {
            ResumeButton();
        }
    }
}