using UnityEngine;

public class BackgroundManager : MonoBehaviour
{
    [SerializeField]
    private GameObject[] bgArray;

    [SerializeField]
    private float m_speed;



    [SerializeField]
    private float lastZ = -23f;

    private void Update()
    {
        for(int i = 0; i < bgArray.Length; i++)
        {
            bgArray[i].transform.position-=new Vector3(0,0,m_speed*Time.deltaTime);

            if (bgArray[i].transform.position.z <= lastZ)
                bgArray[i].transform.position = new Vector3(0, 0, bgArray[i].transform.position.z + 90f);
        }
    }
}
