using System.Collections;
using System.Collections.Generic;
using Microsoft.Win32.SafeHandles;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;

using UnityEngine.UI;

public class Game : MonoSingleton<Game>
{
    // public enum GAME_STATE
    // {
    //     Ready,
    //     InGame,
    //     GameOver
    // }

    //public GameObject panelReady;
    //public GameObject panelIngame;
    //public GameObject PanelGameOver;


    //public Slider hpBar;

    //public PipelineManager pipelineManager;
    //public UnitManager unitManager;
    public GAME_STATE status;
    public Player Player;

    //public LevelManager LevelManager;
    public int currentLevelId= 1;
    //public int score;
    //public TMP_Text uiScore;
    //public TMP_Text uiScore2;

    //public TMP_Text uiLevelName;

    // public int Score
    // {
    //     get { return score; }
    //     set
    //     {
    //         score = value;
    //         //uiScore.text = score.ToString();
    //         //uiScore2.text = score.ToString();
    //     }
    // }


    private GAME_STATE Status
    {
        get { return status; }
        set
        {
            status = value;
            UIManager.Instance.UpdateUI();
        }
    }

    // Start is called before the first frame update
    void Start()
    {
        //this.panelReady.SetActive(true);
        this.Status = GAME_STATE.Ready;
        this.Player.OnDeath += Player_OnDeath;
        //this.Player.OnScore += Player_OnScore;
    }

    

    // private void Player_OnScore(int score)
    // {
    //     this.Score += score;
    // }

    private void Player_OnDeath(Unit sender)
    {

        // this.Status = GAME_STATE.GameOver;
        if(Player.life<=0)
        {
            this.Status = GAME_STATE.GameOver;
            UnitManager.Instance.Clear();
        }
        else
        {
            Player.ReBirth();
            // this.Player.Init();
            // this.hpBar.value = this.Player.HP;
            // Player.Fly();
        }

        //this.pipelineManager.Stop();
        //this.unitManager.Stop();
        //UnitManager.Instance.Stop();
        // UpdateUI();
    }

    // Update is called once per frame
    // void Update()
    // {
    //     this.hpBar.value = Mathf.Lerp(this.hpBar.value, this.Player.HP, 0.1f);
    //     //this.hpBar.value = this.Player.HP;
    //     if(Player!=null)
    //     {
    //         this.uiScore.text = this.Player.life.ToString();
    //     }
    // }
    public void StartGame()
    {
        InitPlayer();
        this.Status = GAME_STATE.InGame;
        // UpdateUI();
        //pipelineManager.StartRun();
        //unitManager.Begin();
        Player.Fly();
        Debug.LogFormat("StartGame:{0}",this.status);
        //this.hpBar.value = this.Player.HP;
        //this.LevelManager.unitManager = this.unitManager;
        //this.LevelManager.currentPlayer = this.Player;
        LoadLevel();
    }
    private void LoadLevel()
    {
        
        //this.LevelManager.LoadLevel(this.currentLevelId);
        LevelManager.Instance.LoadLevel(this.currentLevelId);
        //this.uiLevelName.text = string.Format("LEVEL {0}: {1}", this.LevelManager.level.LevelID, this.LevelManager.level.Name);
        //this.uiLevelName.text = string.Format("LEVEL {0}: {1}", LevelManager.Instance.level.LevelID, LevelManager.Instance.level.Name);
        //this.LevelManager.level.OnLevelEnd += OnLevelEnd;
        LevelManager.Instance.level.OnLevelEnd += OnLevelEnd;
    }

    void OnLevelEnd(Level.LEVEL_RESULT result)
    {
        if (result == Level.LEVEL_RESULT.SUCCESS)
        {
            // 检查是否已通关所有关卡
            if (this.currentLevelId >= LevelManager.Instance.levels.Count)
            {
                this.Status = GAME_STATE.GameOver;
                return;
            }
            this.currentLevelId++;
            //StartGame();
            this.LoadLevel();
        }
        else
        {
            this.Status = GAME_STATE.GameOver;
            //this.pipelineManager.Stop();
            //this.unitManager.Stop();
        }
    }

    // public void UpdateUI()
    // {
    //     this.panelReady.SetActive(this.status == GAME_STATE.Ready);
    //     this.panelIngame.SetActive(this.status == GAME_STATE.InGame);
    //     this.PanelGameOver.SetActive(this.status == GAME_STATE.GameOver);
    // }

    public void Restart()
    {
        this.currentLevelId = 1;
        this.Player.ResetLife();
        InitPlayer();
        UnitManager.Instance.Clear();
        this.Status = GAME_STATE.Ready;
        //this.pipelineManager.Init();
        this.Player.Init();
        //this.Score = 0;
        //this.hpBar.value = this.Player.HP;

    }

    void InitPlayer()
    {
        this.Player.Init();
    }
}
