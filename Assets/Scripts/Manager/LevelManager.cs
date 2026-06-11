using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LevelManager : MonoSingleton<LevelManager>
{
    public List<Level> levels;
    public int currentLevelId= 1;
    public Level level;
    //public Player currentPlayer;
    //public UnitManager unitManager;
    public void LoadLevel(int levelId)
    {
        // print("Loading level " + levelId);
        // print(levels);
        // 销毁旧关卡（只能销毁场景实例，不能销毁 Prefab 资产）
        if (this.level != null && this.level.gameObject.scene.IsValid())
        {
            Destroy(this.level.gameObject);
        }
        this.level = Instantiate(this.levels[levelId-1]);
        //this.level.unitManager = this.unitManager;
        //this.level.currentPlayer = this.currentPlayer;
    }
    // Start is called before the first frame update
    // void Start()
    // {
        
    // }

    // // Update is called once per frame
    // void Update()
    // {
        
    // }
}
