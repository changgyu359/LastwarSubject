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


    public EnumWeapon CurrentWeaponRank
    {
        get; private set;
    }
    = EnumWeapon.gun;

 



    public Transform bulletParents;

    private int activeCharacterCount = 0;
    public int ActiveCharacterCount
    { get { return activeCharacterCount; }
        set { activeCharacterCount = value;
            if (activeCharacterCount <= 0)
                GameOver();
        } }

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

        Att = 1;
    }

    
    public List<Character> GetActiveCharacters()
    {
        List<Character> activeList = new List<Character>();
        for (int i = 0; i < characters.Count; i++)
        {
            if (characters[i].gameObject.activeSelf)
            {
                activeList.Add(characters[i]);
            }
        }
        return activeList;
    }
    public void GetCharacter()
    {
        if(ActiveCharacterCount>=maxSlots) return;
        Character targetChar = null;

        for(int i=0; i<characters.Count; i++)
        {
            if (!characters[i].gameObject.activeSelf)
            {
                targetChar = characters[i];
                targetChar.gameObject.SetActive(true);
                break;
            }
        }
           

        if(targetChar==null)
        {
            targetChar = Instantiate(characterPF, this.transform);
            characters.Add(targetChar);
            targetChar.SetTargetPosition(slotPositions[activeCharacterCount]);
        }

        
        
        
        activeCharacterCount++;
        UiManager.Instance.curActiveCountUpdate(activeCharacterCount);
        

    }

    public void DeacttiveCharacter()
    {
        if (ActiveCharacterCount <= 0) return;
        
        for (int i = characters.Count - 1; i >= 0; i--)
        {
            if(characters[i].gameObject.activeSelf)
            {
                characters[i].gameObject.SetActive(false);
                --ActiveCharacterCount;
                UiManager.Instance.curActiveCountUpdate(activeCharacterCount);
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

    public void RankUp()
    {
        if (CurrentWeaponRank != EnumWeapon.Bazooka)
        {
            CurrentWeaponRank = (EnumWeapon)((int)CurrentWeaponRank + 1);

            foreach (Character character in GetActiveCharacters())
                character.UpgradeWeapon(CurrentWeaponRank);
        }
        
        if(CurrentWeaponRank == EnumWeapon.Bazooka)
            Att++;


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
            float radius = (layer + 1) * 1f;

            Vector3 pos = new Vector3(Mathf.Cos(angle)*radius,0,Mathf.Sin(angle)*radius);
            slotPositions.Add(pos);
            countInCurrentLayer++;
        }
    }

    private void GameOver()
    {
        Time.timeScale = 0;
        UiManager.Instance.ShowResult();
    }





}
