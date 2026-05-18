using TMPro;
using UnityEngine;

public class Obstacle : MonoBehaviour,IDamageable
{
    private int m_hp;
    [SerializeField]
    private TextMeshPro hpText;

    private Rigidbody rb;
    private bool isApplied;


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
        if(m_hp <= 0&&!isApplied )
        {
            isApplied = true;
            if(Players.Instance!=null)
                Players.Instance.RankUp();

            gameObject.SetActive(false);
        }    
    }

    private void OnEnable()
    {
        isApplied=false;
        if (UiManager.Instance.CurTime > 44)
            m_hp = Random.Range(1, 10);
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
