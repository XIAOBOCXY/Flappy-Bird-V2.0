using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UIManager : MonoSingleton<UIManager>
{
    public GameObject panelReady;
    public GameObject panelIngame;
    public GameObject PanelGameOver;

    public Slider hpBar;

    public TMP_Text uiLife;
    public TMP_Text uiLevelName;

    public TMP_Text uiLevelStartName;
    public GameObject uiLevelStart;
    //public GameObject uiLevelEnd;

    // Start is called before the first frame update
    void Start()
    {
        this.panelReady.SetActive(true);
    }

     public void UpdateLift(int score)
    {
        this.uiLife.text = score.ToString();
    }

    public void ShowLevelStart(string name)
    {
        this.uiLevelName.text = name;
        this.uiLevelStartName.text = name;

        uiLevelStart.SetActive(false);
        uiLevelStart.SetActive(true);
    }
	
	// Update is called once per frame
	void Update () {
        this.hpBar.value = Mathf.Lerp(this.hpBar.value, Game.Instance.Player.HP, 0.1f);
        if (Game.Instance.Player != null)
            this.uiLife.text = Game.Instance.Player.life.ToString();
    }

    public void UpdateUI()
    {
        this.panelReady.SetActive(Game.Instance.status == GAME_STATE.Ready);
        this.panelIngame.SetActive(Game.Instance.status == GAME_STATE.InGame);
        this.PanelGameOver.SetActive(Game.Instance.status == GAME_STATE.GameOver);
        this.hpBar.maxValue = Game.Instance.Player.maxHP;
        this.hpBar.value = Game.Instance.Player.HP;
    }
}
