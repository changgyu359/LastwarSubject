using UnityEngine;
using System.Collections.Generic;

public class Players : MonoBehaviour
{
    private static Players instance;
    public static Players Instance { get { return instance; } }


    [SerializeField]
    private int maxSlots = 100;
    private List<Vector3> slotPositions = new List<Vector3>();

    private List<Character> characters = new List<Character>();

    [SerializeField]
    private Character characterPF;

    private int activeCharacterCount = 0;
    public int ActiveCharacterCount
    { get { return activeCharacterCount; } }

    public int Att
    { get; private set; }
    


    private void Awake()
    {
        if (instance == null)
            instance = this;
        else
            Destroy(gameObject);

        GenerateSlots();

        GetCharacter();
    }

    public void GetCharacter()
    {
        if(ActiveCharacterCount>=maxSlots) return;
        Character targetChar = null;

        for(int i=0; i<characters.Count; i++)
            if (!characters[i].gameObject.activeSelf)
            {
                targetChar = characters[i];
                break;
            }

        if(targetChar==null)
        {
            targetChar = Instantiate(characterPF, this.transform);
            characters.Add(targetChar);
        }

        targetChar.gameObject.SetActive(true);
        
        targetChar.SetTargetPosition(slotPositions[activeCharacterCount]);
        activeCharacterCount++;

    }

    public void DeacttiveCharacter()
    {
        if (activeCharacterCount <= 0) return;
        
        for (int i = characters.Count - 1; i >= 0; i--)
        {
            if(characters[i].gameObject.activeSelf)
            {
                characters[i].gameObject.SetActive(false);
                activeCharacterCount--;
                return;

            }
               
        }
    }

    public void AllShoot()
    {
        for(int i = 0;i < characters.Count; i++)
        {
            if (characters[i].gameObject.activeSelf)
                characters[i].Shoot();
        }   

    }
    
    //배치 위치를 미리 선정하고 리스트에 저장
    private void GenerateSlots()
    {
        slotPositions.Add(Vector3.zero);
        int elementsInLayer = 6;
        int layer = 0;
        int countInCurrentLayer = 0;

        for(int i = 1; i<maxSlots;i++)
        {
            if(countInCurrentLayer>=elementsInLayer)
            {
                layer++;
                countInCurrentLayer = 0;
                elementsInLayer += 6;
            }

            float angle = countInCurrentLayer * (2f * Mathf.PI / elementsInLayer);
            float radius = (layer + 1) * 1.5f;

            Vector3 pos = new Vector3(Mathf.Cos(angle)*radius,0,Mathf.Sin(angle)*radius);
            slotPositions.Add(pos);
            countInCurrentLayer++;
        }
    }


}
