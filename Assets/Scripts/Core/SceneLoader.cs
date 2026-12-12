using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace IdleDefenseSurvival.Core
{
    public enum SceneState { 
        CardCollection, Crafting, Game, Inventory, MainMenu, Upgrade, PetCollection, Laboratory 
    }

    /// <summary>
    /// Global scene loader.
    /// Handles additive scene loading/unloading.
    /// Lives under Bootstrap.
    /// </summary>
    public class SceneLoader : MonoBehaviour
    {
        public static SceneLoader Instance { get; private set; }

        public static event Action OnGameSceneLoaded;
        private bool _isLoading;

        private string _isMainMenu = SceneState.MainMenu.ToString();
        private string _isGame = SceneState.Game.ToString();
        private string _isCardCollection = SceneState.CardCollection.ToString();
        private string _isInventory = SceneState.Inventory.ToString();
        private string _isCrafting = SceneState.Crafting.ToString();
        private string _isUpgrade = SceneState.Upgrade.ToString();
        private string _isPet = SceneState.PetCollection.ToString();
        private string _isLaboratory = SceneState.Laboratory.ToString();

        private void Awake()
        {
            // If an instance already exists, this is a duplicate – destroy it.
            if (Instance != null)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        /// <summary>
        /// Switch from one scene to another.
        /// </summary>
        public void SwitchScene(string unloadScene, string loadScene)
        {
            if (_isLoading)
            {
                Debug.LogWarning(
                    $"[SceneLoader] Scene transition already running. " +
                    $"Ignored: {unloadScene} -> {loadScene}"
                );

                return;
            }

            if (string.IsNullOrEmpty(loadScene))
            {
                Debug.LogError("[SceneLoader] loadScene is empty!");
                return;
            }

            StartCoroutine(SwitchSceneRoutine(unloadScene, loadScene));
        }

        public void RestartGame()
        {
            if (_isLoading)
            {
                Debug.LogWarning("[SceneLoader] Cannot restart the game while a scene transition is running.");
                return;
            }

            StartCoroutine(SwitchSceneRoutine(_isGame, _isGame, true));
        }

        private IEnumerator SwitchSceneRoutine(string unloadScene, string loadScene, bool forceReload = false)
        {
            _isLoading = true;
            try
            {
                // Reset global state ketika kembali ke MainMenu
                if (loadScene == _isMainMenu) ResetGlobalState();

                // =========================
                // LOAD TARGET SCENE
                // =========================
                if (forceReload || !IsSceneLoaded(loadScene))
                {
                    // The Game scene is the last loaded scene during retry; Single replaces it safely.
                    LoadSceneMode loadMode = forceReload ? LoadSceneMode.Single : LoadSceneMode.Additive;
                    AsyncOperation loadOp =
                        SceneManager.LoadSceneAsync(loadScene, loadMode);

                    if (loadOp == null)
                    {
                        Debug.LogError(
                            $"[SceneLoader] Failed to create " +
                            $"LoadSceneAsync for: {loadScene}"
                        );
                        yield break;
                    }
                    while (!loadOp.isDone) yield return null;
                }
                else
                {
                    Debug.Log($"[SceneLoader] Scene already loaded: {loadScene}");
                }

                // =========================
                // SET ACTIVE SCENE
                // =========================
                Scene loadedScene = SceneManager.GetSceneByName(loadScene);
                if (!loadedScene.IsValid() || !loadedScene.isLoaded)
                {
                    Debug.LogError(
                        $"[SceneLoader] Target scene is invalid or not loaded: {loadScene}"
                    );
                    yield break;
                }

                SceneManager.SetActiveScene(loadedScene);

                // =========================
                // UNLOAD PREVIOUS SCENE
                // =========================
                if (!forceReload &&
                    !string.IsNullOrEmpty(unloadScene) &&
                    unloadScene != loadScene &&
                    IsSceneLoaded(unloadScene))
                {
                    AsyncOperation unloadOp = SceneManager.UnloadSceneAsync(unloadScene);
                    if (unloadOp != null)
                        while (!unloadOp.isDone)
                            yield return null;
                }

                // =========================
                // GAME CALLBACK
                // =========================
                if (loadScene == _isGame)
                {
                    Screen.sleepTimeout = SleepTimeout.NeverSleep;
                    OnGameSceneLoaded?.Invoke();
                }
            }
            finally
            {
                // Sangat penting:
                // jangan sampai terkunci true selamanya
                _isLoading = false;
            }
        }

        public void LoadGame() => SwitchScene(_isMainMenu, _isGame);
        public void LoadCardCollection() => SwitchScene(_isMainMenu, _isCardCollection);
        public void LoadInventory() => SwitchScene(_isMainMenu, _isInventory);
        public void LoadCrafting() => SwitchScene(_isMainMenu, _isCrafting);
        public void LoadUpgrade() => SwitchScene(_isMainMenu, _isUpgrade);
        public void LoadPet() => SwitchScene(_isMainMenu, _isPet);
        public void LoadLaboratory() => SwitchScene(_isMainMenu, _isLaboratory);
        
        public void ReturnToMainMenuFromGame() => SwitchScene(_isGame, _isMainMenu);
        public void ReturnToMainMenuFromCardCollection() => SwitchScene(_isCardCollection, _isMainMenu);
        public void ReturnToMainMenuFromInventory() => SwitchScene(_isInventory, _isMainMenu);
        public void ReturnToMainMenuFromCrafting() => SwitchScene(_isCrafting, _isMainMenu);
        public void ReturnToMainMenuFromUpgrade() => SwitchScene(_isUpgrade, _isMainMenu);
        public void ReturnToMainMenuFromPetCollection() => SwitchScene(_isPet, _isMainMenu);
        public void ReturnToMainMenuFromLaboratory() => SwitchScene(_isLaboratory, _isMainMenu);

        private bool IsSceneLoaded(string sceneName)
        {
            Scene scene = SceneManager.GetSceneByName(sceneName);
            return scene.IsValid() && scene.isLoaded;
        }

        public void ResetGlobalState()
        {
            Time.timeScale = 1f;
            Screen.sleepTimeout = SleepTimeout.SystemSetting;   // ← tambah ini
        }

        private void OnEnable() => Screen.sleepTimeout = SleepTimeout.SystemSetting;
        private void OnApplicationQuit() => Screen.sleepTimeout = SleepTimeout.SystemSetting;
        private void OnDisable() => Screen.sleepTimeout = SleepTimeout.SystemSetting;
        private void OnDestroy() => Screen.sleepTimeout = SleepTimeout.SystemSetting;

    }
}