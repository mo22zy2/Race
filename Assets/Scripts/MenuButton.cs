using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Racing
{
    /// <summary>
    /// Connects a UI Button to a menu action without manual UnityEvent wiring.
    /// </summary>
    [RequireComponent(typeof(Button))]
    public class MenuButton : MonoBehaviour
    {
        public enum Action
        {
            ShowMainMenu,
            ShowTrackSelection,
            ShowHowToPlay,
            LoadScene,
            Quit,
            OpenPause,
            Resume,
            RestartScene
        }

        [SerializeField] private Action action;
        [SerializeField] private string sceneName;

        /// <summary>Configures the button action in the Editor.</summary>
        public void Configure(Action menuAction, string targetScene = "")
        {
            action = menuAction;
            sceneName = targetScene;
        }

        private void Awake()
        {
            GetComponent<Button>().onClick.AddListener(Execute);
        }

        private void Execute()
        {
            MenuNavigation nav = FindObjectOfType<MenuNavigation>();
            if (nav == null)
            {
                Debug.LogWarning($"MenuButton on '{gameObject.name}' could not find a MenuNavigation component in the scene.");
                return;
            }

            switch (action)
            {
                case Action.ShowMainMenu: nav.ShowMainMenu(); break;
                case Action.ShowTrackSelection: nav.ShowTrackSelection(); break;
                case Action.ShowHowToPlay: nav.ShowHowToPlay(); break;
                case Action.LoadScene: nav.LoadScene(sceneName); break;
                case Action.Quit: nav.QuitGame(); break;
                case Action.OpenPause: nav.SetPaused(true); break;
                case Action.Resume: nav.SetPaused(false); break;
                case Action.RestartScene: nav.LoadScene(SceneManager.GetActiveScene().name); break;
            }
        }
    }
}
