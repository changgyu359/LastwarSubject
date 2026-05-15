using TMPro;
using UnityEngine;


public enum EnumOperator
{
    plus,
    minus,
    multiple,
    divide
}

public class Gate : MonoBehaviour
{
    [SerializeField]
    private TextMeshPro m_text;

    private int m_num;
    private EnumOperator enumOperator;

    private Rigidbody rb;
    private bool isApplied;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    private void OnEnable()
    {
        enumOperator = (EnumOperator)Random.Range(0, 4);
        if (enumOperator == EnumOperator.plus || enumOperator == EnumOperator.minus)
            m_num = Random.Range(1, 11);
        else
            m_num = Random.Range(2, 4);

        UpdateGateText();
        isApplied = false;
    }

    private void UpdateGateText()
    {
        if(m_text==null) return;

        string text = "";
        switch (enumOperator)
        {
            case EnumOperator.plus: text = "+"; break;
            case EnumOperator.minus: text = "-"; break;
            case EnumOperator.multiple: text = "×"; break; 
            case EnumOperator.divide: text = "÷"; break;   
        }
        m_text.text = text+m_num.ToString();
    }

    public void ToForward(float _speed)
    {
        rb.linearVelocity = new Vector3(0, 0, _speed);
    }


    //게이트는 플레이어하고만 충돌하게
    private void OnTriggerEnter(Collider other)
    {
        if(!isApplied)
        {
            Character character = other.GetComponent<Character>();
            if (character != null)
            {
                isApplied = true;
                switch (enumOperator)
                {
                    case EnumOperator.plus:
                        for (int i = 0; i < m_num; i++)
                            Players.Instance.GetCharacter(); break;
                    case EnumOperator.minus:
                        for (int i = 0; i < m_num; i++)
                            Players.Instance.DeacttiveCharacter(); break;
                    case EnumOperator.multiple:
                        int mulitple = Players.Instance.ActiveCharacterCount;
                        for (int i = 0; i < mulitple * (m_num - 1); i++)
                            Players.Instance.GetCharacter(); break;
                    case EnumOperator.divide:
                        int divide = Players.Instance.ActiveCharacterCount;
                        for (int i = 0; i < divide / m_num * (m_num - 1); i++)
                            Players.Instance.DeacttiveCharacter(); break;
                    default: break;
                }
                gameObject.SetActive(false);
                
            }

           
        }
        
        
    }

    
    
}
