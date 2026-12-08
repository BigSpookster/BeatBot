using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using UnityEngine.EventSystems;

public class MainMenu : MonoBehaviour
{
    [Header("Menu Buttons")]
    [SerializeField] private Button newGameButton;
    [SerializeField] private Button continueGameButton;
    [SerializeField] private Button optionsButton;
    [SerializeField] private Button quitGameButton;

    [Header("Menu Containers")]
    [SerializeField] private CanvasGroup mainMenuGroup;
    [SerializeField] private GameObject settingsMenu;

    [Header("Menu Selection")]
    [SerializeField] private Slider masterSlider;

    [Header("Input Actions")]
    [SerializeField] private InputActionReference cancelInput;

    private void Start()
    {
        if (!DataPersistenceManager.instance.HasGameData())
        {
            continueGameButton.interactable = false;
        }

        ConfigureNavigation();
    }

    private void ConfigureNavigation()
    {
        Navigation newGameNav = newGameButton.navigation;
        Navigation optionsNav = optionsButton.navigation;
        Navigation quitNav = quitGameButton.navigation;

        if (continueGameButton.interactable)
        {
            newGameNav.selectOnRight = continueGameButton;
            optionsNav.selectOnLeft = continueGameButton;
            quitNav.selectOnUp = continueGameButton;
        }
        else
        {
            newGameNav.selectOnRight = optionsButton;
            optionsNav.selectOnLeft = newGameButton;
            quitNav.selectOnUp = newGameButton;
        }

        newGameButton.navigation = newGameNav;
        optionsButton.navigation = optionsNav;
        quitGameButton.navigation = quitNav;
    }

    private void Update()
    {
        // Return to the main menu using the Cancel input.
        if (settingsMenu.activeSelf && cancelInput != null &&
            cancelInput.action.WasPressedThisFrame())
        {
            OnBackClicked();
        }
    }

    public void OnNewGameClicked()
    {
        DisableMenuButtons();
        // Create a new game - which will initialize our game data
        DataPersistenceManager.instance.NewGame();

        // Load the gameplay scene - which will in turn save the game because
        // OnSceneUnloaded() in the DataPersistenceManager
        string startingScene = DataPersistenceManager.instance.GetCheckpointScene();

        DataPersistenceManager.instance.PrepareForDataLoad();

        SceneManager.LoadSceneAsync(startingScene);
    }

    public void OnContinuedGameClicked()
    {
        if (DataPersistenceManager.instance == null)
        {
            Debug.LogError("DataPersistenceManager is missing.");
            return;
        }

        string savedScene =
            DataPersistenceManager.instance.GetCheckpointScene();

        Debug.Log("Continue requested scene: " + savedScene);
        Debug.Log("Current Time Scale: " + Time.timeScale);

        // Verify that the saved scene can actually be loaded.
        if (string.IsNullOrEmpty(savedScene) ||
            !Application.CanStreamedLevelBeLoaded(savedScene))
        {
            Debug.LogError("Invalid saved checkpoint scene: " + savedScene);
            return;
        }

        // Load the saved scene.
        AsyncOperation loadOperation =
            SceneManager.LoadSceneAsync(savedScene);

        if (loadOperation == null)
        {
            Debug.LogError("Failed to load scene: " + savedScene);
            return;
        }

        DataPersistenceManager.instance.PrepareForDataLoad();

        DisableMenuButtons();
    }

    public void OnOptionsClicked()
    {
        // Hide and disable the main menu.
        mainMenuGroup.alpha = 0f;
        mainMenuGroup.interactable = false;
        mainMenuGroup.blocksRaycasts = false;

        // Open the settings menu.
        settingsMenu.SetActive(true);

        SelectMenuObject(masterSlider.gameObject);
    }

    public void OnBackClicked()
    {
        // Close the settings menu.
        settingsMenu.SetActive(false);

        // Show and enable the main menu.
        mainMenuGroup.alpha = 1f;
        mainMenuGroup.interactable = true;
        mainMenuGroup.blocksRaycasts = true;

        SelectMenuObject(optionsButton.gameObject);
    }

    private void SelectMenuObject(GameObject selectedObject)
    {
        if (EventSystem.current != null)
        {
            EventSystem.current.SetSelectedGameObject(null);
            EventSystem.current.SetSelectedGameObject(selectedObject);
        }
    }

    private void DisableMenuButtons()
    {
        newGameButton.interactable = false;
        continueGameButton.interactable = false;
        optionsButton.interactable = false;
        quitGameButton.interactable = false;
    }

    public void OnQuitGameClicked()
    {
    #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
    #else
        Application.Quit();
    #endif
    }
}
