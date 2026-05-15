using TMPro;
using UnityEngine;

public class Obstacle : MonoBehaviour,IDamageable
{
    private int m_hp;
    private Weapon m_weapon;
    [SerializeField]
    private TextMeshPro hpText;

    private Rigidbody rb;


    private void Awake()
    {
        rb=GetComponent<Rigidbody>();
    }

    public void ToForward(float _speed)
    {
        rb.linearVelocity = new Vector3(0, 0, _speed);
    }

    public void TakeDamge(int _att)
    {
        m_hp -= _att;
        UpdateHp();
        if(m_hp <= 0 )
        {
            //대충 플레이어에게 아이템을 건네주는 로직
            gameObject.SetActive(false);
        }    
    }

    private void OnEnable()
    {
        if (UiManager.Instance.CurTime > 50)
            m_hp = Random.Range(10, 21);
        else
            m_hp = Random.Range(20, 201);
        UpdateHp();
    }

    private void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag("Player"))
        {
            Character character = other.gameObject.GetComponent<Character>();

            if (character != null)
            {
                character.PhysicDie();
            }
        }
    }


    private void UpdateHp()
    {
        hpText.text = m_hp.ToString();
    }

}
