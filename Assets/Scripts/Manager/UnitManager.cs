using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class UnitManager : MonoSingleton<UnitManager>
{
    // public GameObject enemyTemplate;
    // public GameObject enemy2Template;
    // public GameObject enemy3Template;

    // Coroutine coroutine = null;
    // public float speed = 1f;
    // public float speed2 = 6f;
    // public float speed3 = 9f;

    public List<Enemy> enemies = new List<Enemy>();

    // public float minRange;
    // public float maxRange;

    // Start is called before the first frame update
    // void Start()
    // {
        
    // }

    // // Update is called once per frame
    // void Update()
    // {
        
    // }

    // public void Begin()
    // {
    //     //coroutine = StartCoroutine(GenerateEnemies());
    // }

    // public void Stop()
    // {
    //     //StopCoroutine(coroutine);
    //     this.enemis.Clear();
    //     timer1 = 0;
    //     timer2 = 0;
    //     timer3 = 0;
    // }
    public void Clear()
    {
        foreach (Enemy enemy in enemies)
        {
            if (enemy != null)
            {
                Destroy(enemy.gameObject);
            }
        }
        this.enemies.Clear();
    }

    // int timer1 = 0;
    // int timer2 = 0;
    // int timer3 = 0;
    // IEnumerator GenerateEnemies()
    // {
    //     while (true)
    //     {
    //         if (timer1 > speed)
    //         {
    //             CreateEnemy(enemyTemplate);
    //             timer1 = 0;
    //         }
    //         if (timer2 > speed2)
    //         {
    //             CreateEnemy(enemy2Template);
    //             timer2 = 0;
    //         }
    //         if (timer3 > speed3)
    //         {
    //             CreateEnemy(enemy3Template);
    //             timer3 = 0;
    //         }
    //         //CreateEnemy();
    //         timer1++;
    //         timer2++;
    //         timer3++;
    //         //yield return new WaitForSeconds(speed); // Example delay
    //         yield return new WaitForSeconds(1f);
    //     }
    // }

    public Enemy CreateEnemy(GameObject template)
    {
        if(template == null)
        {
            return null;
        }
        GameObject enemyObj = Instantiate(template, this.transform);
        Enemy enemy = enemyObj.GetComponent<Enemy>();
        enemies.Add(enemy);
        return enemy;

        // float randomY = Random.Range(minRange, maxRange); // Example range for random Y position
        // enemyObj.transform.localPosition = new Vector3(0, randomY, 0);
    }

}
