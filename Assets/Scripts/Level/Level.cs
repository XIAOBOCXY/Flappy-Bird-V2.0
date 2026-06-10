using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;

public class Level : MonoBehaviour
{
    public int LevelID;
    public string Name;
    // public class SpawnRule
    // {
    //     public Unit Monster;
    //     public float InitTime;
    //     public float Period;
    //     public int MaxNum;

    //     public int HP;
    //     public int Attack;
    // }
    public Boss Boss;
    public List<SpawnRule> Rules = new List<SpawnRule>();

    //public UnitManager unitManager;
    float timeSinceLevelStart =0;
    float levelStartTime = 0;
    public float bossTime = 60f;
    float time = 0;
    //public Player currentPlayer;
    Boss boss = null;
    
    public enum LEVEL_RESULT
    {
        DONE,
        SUCCESS,
        FAILD
    }
    public LEVEL_RESULT result = LEVEL_RESULT.DONE;
    public UnityAction<LEVEL_RESULT> OnLevelEnd;
    

    // Start is called before the first frame update
    void Start()
    {
        this.levelStartTime = Time.realtimeSinceStartup;
        StartCoroutine(RunLevel());
        // for (int i = 0; i < Rules.Count; i++)
        // {
        //     SpawnRule rule = Instantiate<SpawnRule>(Rules[i]);
        //     //rule.unitManager = this.unitManager;
        // }
    }

    IEnumerator RunLevel()
    {
        UIManager.Instance.ShowLevelStart(string.Format("LEVEL {0} {1}", this.LevelID, this.Name));
        yield return new WaitForSeconds(2f);

        for (int i = 0; i < Rules.Count; i++)
        {
            SpawnRule rule = Instantiate<SpawnRule>(Rules[i]);
        }
    }

    // Update is called once per frame
    void Update()
    {
        timeSinceLevelStart = Time.realtimeSinceStartup - this.levelStartTime;

        if (result != LEVEL_RESULT.DONE)
        {
            return;
        }
        if (timeSinceLevelStart > bossTime)
        {
            if (boss == null)
            {
                //boss = (Boss)unitManager.CreateEnemy(this.Boss.gameObject);
                boss = (Boss)UnitManager.Instance.CreateEnemy(this.Boss.gameObject);
                boss.target = Game.Instance.Player;
                boss.Fly();
                boss.OnDeath += Boss_OnDeath;
            }
        }
    }
    private void Boss_OnDeath(Unit sender)
    {
        this.result = LEVEL_RESULT.SUCCESS;
        if(this.OnLevelEnd!= null)
        {
            this.OnLevelEnd.Invoke(this.result);
        }
    }
}
