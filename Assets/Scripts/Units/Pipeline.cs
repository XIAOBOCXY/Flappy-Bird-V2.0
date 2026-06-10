using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Pipeline : MonoBehaviour
{
    public float speed;
    public float minRange;
    public float maxRange;
    // Start is called before the first frame update
    float t = 0;
    void Start()
    {
        this.Init();
    }

    public void Init()
    {
        float y = Random.Range(this.minRange, this.maxRange);
        this.transform.localPosition = new Vector3(0,y,0); //设置当前游戏对象相对于父物体的位置坐标
    }

    // Update is called once per frame
    void Update()
    {
        this.transform.position += new Vector3(-1, 0, 0) * this.speed * Time.deltaTime;
        t += Time.deltaTime;
        if (t > 6f)
        {
            t = 0;
            this.Init();
        }
    }
}
