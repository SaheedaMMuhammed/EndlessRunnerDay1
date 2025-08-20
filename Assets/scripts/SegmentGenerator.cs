using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SegmentGenerator : MonoBehaviour
{

    public GameObject[] segment;
    [SerializeField] int zPos=50;
    [SerializeField] bool creatingSegment=false;
    [SerializeField] int segmentNum;
    [SerializeField] int generateTime=21;


   
    // Update is called once per frame
    void Update()
    {
        if (creatingSegment == false)
        {
            creatingSegment = true;
            StartCoroutine(segmentGen());
        }
       
    }
    IEnumerator segmentGen()
    {
        segmentNum=Random.Range(0, 3);
        Instantiate(segment[segmentNum],new Vector3(0,0,zPos),Quaternion.identity);
        zPos += 100;
        if (generateTime >= 3)
        {
            generateTime -= 2;
        }
        else
        {
            generateTime = 1;
        }
        yield return new WaitForSeconds(generateTime);
        creatingSegment = false;

    }
}
