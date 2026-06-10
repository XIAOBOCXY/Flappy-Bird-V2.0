using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting.Antlr3.Runtime.Tree;
using UnityEngine;

public class ItemDropRule : MonoBehaviour
{
    public Item item;
    public float dropRatio;

    // Start is called before the first frame update
    // void Start()
    // {
        
    // }

    // // Update is called once per frame
    // void Update()
    // {
        
    // }
    public void Execute(Vector3 pos)
    {
        Debug.Log("有几率掉掉落物");
        if (Random.Range(0f, 100f) < dropRatio)
        {
            Item rule = Instantiate<Item>(item);
            rule.transform.position = pos;
        }
    }


}
