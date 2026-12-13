using UnityEngine;
using UnityEngine.SceneManagement;

namespace KrustyRush
{
    public enum ShiftState { Playing, Paused, Won, Failed, Complete, Loading }

    [DefaultExecutionOrder(-200)]
    public sealed class LevelController : MonoBehaviour
    {
        public LevelConfigSO[] levels;
        public ServiceUI service;
        public ShiftUI screen;
        public LevelConfigSO Config { get; private set; }
        public ShiftState State { get; private set; }
        public float Remaining { get; private set; }
        public ShiftStats Stats { get; private set; }
        public ShiftStats Total => GameProgress.Current.Previous.Including(Stats);
        public EconomyManager Economy => service.kitchen.economy;
        CustomerSpawner spawner;
        CanvasGroup gameplay;
        int resumeFrame;

        void Awake()
        {
#if M1_VALIDATION || M3_VALIDATION || PHASE3_VALIDATION || M2_VALIDATION
            enabled=false;
            screen.gameObject.SetActive(false);
            return;
#else
            Time.timeScale=1;
            Config=levels[GameProgress.Current.Index];
            Remaining=Config.timeLimit;
            service.kitchen.inventory.level=Config;
            spawner=GetComponent<CustomerSpawner>();
            spawner.Configure(Config);
            gameplay=service.GetComponent<CanvasGroup>();
            service.kitchen.Paid+=OnPaid;
#endif
        }

        void OnDestroy()
        {
            if (service && service.kitchen) service.kitchen.Paid-=OnPaid;
        }

        void Update()
        {
            if (State==ShiftState.Playing)
            {
                Remaining=Mathf.Max(0,Remaining-Time.deltaTime);
                if (Remaining<=0) { Finish(false); return; }
                if (Input.GetKeyDown(KeyCode.Escape)) Pause();
            }
            else if (State==ShiftState.Paused && Input.GetKeyDown(KeyCode.Escape)) Resume();
        }

        void OnApplicationPause(bool paused)
        {
            if (paused && enabled && gameplay && screen.Ready) Pause();
        }

        void OnPaid(Vector3 origin,int amount)
        {
            if (State==ShiftState.Playing && Economy.Served>=Config.targetOrders) Finish(true);
        }

        void Freeze()
        {
            Time.timeScale=0;
            gameplay.blocksRaycasts=false;
            gameplay.interactable=false;
            service.input.Stick=Vector2.zero;
            service.player.GetComponent<Rigidbody2D>().linearVelocity=Vector2.zero;
        }

        void Finish(bool won)
        {
            State=won ? (Config.levelNumber==4 ? ShiftState.Complete : ShiftState.Won) : ShiftState.Failed;
            Stats=new ShiftStats(Economy,Config.targetOrders);
            Freeze();
            gameplay.alpha=0;
            spawner.enabled=false;
            foreach (var guest in FindObjectsByType<CustomerController>(FindObjectsSortMode.None))
                guest.gameObject.SetActive(false);
            screen.ShowResults();
        }

        public void Pause()
        {
            if (State!=ShiftState.Playing || resumeFrame==Time.frameCount) return;
            State=ShiftState.Paused;
            Freeze();
            screen.ShowPause();
        }

        public void Resume()
        {
            if (State!=ShiftState.Paused) return;
            resumeFrame=Time.frameCount;
            State=ShiftState.Playing;
            gameplay.blocksRaycasts=true;
            gameplay.interactable=true;
            screen.HidePanel();
            Time.timeScale=1;
        }

        public void Next()
        {
            if (State!=ShiftState.Won) return;
            GameProgress.Current.Advance(Stats,Economy);
            Reload();
        }

        public void Retry()
        {
            if (State==ShiftState.Paused || State==ShiftState.Won || State==ShiftState.Failed) Reload();
        }

        void Reload()
        {
            State=ShiftState.Loading;
            SceneManager.LoadScene("Restaurant");
        }

        public void ReturnToMenu()
        {
            State=ShiftState.Loading;
            GameProgress.Reset();
            SceneManager.LoadScene("MainMenu");
        }
    }
}
