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
    private int m_num;
    private EnumOperator enumOperator;

    private void Start()
    {
        enumOperator = (EnumOperator)Random.Range(0, 4);
        if (enumOperator == EnumOperator.plus || enumOperator == EnumOperator.minus)
            m_num = Random.Range(1, 11);
        else
            m_num = Random.Range(1, 4);
    }

    //게이트는 플레이어하고만 충돌하게
    private void OnTriggerEnter(Collider other)
    {
        Character character = other.GetComponent<Character>();
        if (character != null)
        {
            switch(enumOperator)
            {
                case EnumOperator.plus:
                    for (int i = 0; i < m_num; i++)
                        Players.Instance.GetCharacter(); break;
                case EnumOperator.minus:
                    for(int i = 0;i < m_num; i++)
                        Players.Instance.DeacttiveCharacter(); break;
                case EnumOperator.multiple:
                    for (int i = 0; i < Players.Instance.ActiveCharacterCount * (m_num - 1); i++)
                        Players.Instance.GetCharacter(); break;
                case EnumOperator.divide:
                    for (int i = 0; i < Players.Instance.ActiveCharacterCount/m_num*(m_num-1); i++)
                        Players.Instance.DeacttiveCharacter(); break;
                default:break;
            }

        }
    }

    
    
}
