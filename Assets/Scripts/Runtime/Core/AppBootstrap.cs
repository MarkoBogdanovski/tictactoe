using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using XOTicTacToe.Services;
using XOTicTacToe.UI;

namespace XOTicTacToe.Core
{
    public sealed class AppBootstrap : MonoBehaviour
    {
        public static AppBootstrap Instance { get; private set; }
        public static GameServices Services => Instance.services;

        private GameServices services;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Initialize()
        {
            if (Instance != null)
            {
                return;
            }

            GameObject bootstrapObject = new GameObject(nameof(AppBootstrap));
            Instance = bootstrapObject.AddComponent<AppBootstrap>();
            DontDestroyOnLoad(bootstrapObject);
        }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Application.targetFrameRate = 60;
            services = new GameServices(this);
            SceneManager.sceneLoaded += OnSceneLoaded;
        }

        private void Start()
        {
            string activeScene = SceneManager.GetActiveScene().name;
            if (activeScene == "SampleScene")
            {
                SceneManager.LoadScene("PlayScene");
            }
            else
            {
                OnSceneLoaded(SceneManager.GetActiveScene(), LoadSceneMode.Single);
            }
        }

        private void OnDestroy()
        {
            if (Instance == this)
            {
                SceneManager.sceneLoaded -= OnSceneLoaded;
            }
        }

        private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            EnsureEventSystem();
            RemoveSceneControllers();

            switch (scene.name)
            {
                case "PlayScene":
                    new GameObject(nameof(PlaySceneController)).AddComponent<PlaySceneController>();
                    break;
                case "GameScene":
                    new GameObject(nameof(GameSceneController)).AddComponent<GameSceneController>();
                    break;
            }
        }

        private static void EnsureEventSystem()
        {
            if (Object.FindObjectOfType<EventSystem>() != null)
            {
                return;
            }

            GameObject eventSystemObject = new GameObject("EventSystem");
            eventSystemObject.AddComponent<EventSystem>();
            eventSystemObject.AddComponent<StandaloneInputModule>();
        }

        private static void RemoveSceneControllers()
        {
            foreach (MonoBehaviour behaviour in Object.FindObjectsOfType<MonoBehaviour>(true))
            {
                if (behaviour is PlaySceneController || behaviour is GameSceneController)
                {
                    Destroy(behaviour.gameObject);
                }
            }
        }
    }
}
