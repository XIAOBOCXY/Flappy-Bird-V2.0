using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class PipelineManager : MonoBehaviour
{
    public GameObject template;
    Coroutine coroutine = null;
    public List<Pipeline> pipelines = new List<Pipeline>();

    // Start is called before the first frame update
    void Start()
    {
        
    }
 
    // Update is called once per frame
    void Update()
    {
        
    }
    public void Init()
    {
        for(int i = 0; i < pipelines.Count; i++)
        {
            Destroy(pipelines[i].gameObject);
        }
        pipelines.Clear();
    }

    public void StartRun()
    {
        //coroutine = StartCoroutine(GeneratePipelines());
    }

    public void Stop()
    {
        StopCoroutine(coroutine);
        for(int i = 0; i < pipelines.Count; i++)
        {
            pipelines[i].enabled = false;
        }
    }

    IEnumerator GeneratePipelines()
    {
        for(int i=0;i<3;i++)
        {
            if(pipelines.Count < 3)
            {
                GeneratePipeline();
            }
            else
            {
                pipelines[i].enabled = true;
                pipelines[i].Init();
            }
            yield return new WaitForSeconds(2f);
        }
    }

    void GeneratePipeline()
    {   if(pipelines.Count <3)
        {
            GameObject pipelineObj = Instantiate(template, this.transform);
            Pipeline pipeline = pipelineObj.GetComponent<Pipeline>();
            pipelines.Add(pipeline);
        }
    }
}
 