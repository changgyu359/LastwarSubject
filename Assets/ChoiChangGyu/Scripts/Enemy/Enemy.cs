using UnityEngine;

public class Enemy : MonoBehaviour,IDamageable
{
    private int m_hp;
    private int m_att;
    private float m_speed;

    [SerializeField]
    private EnemySO data;

    public void TakeDamge(int _att)
    {
        m_hp-=m_att;
        if(m_hp <= 0 )
            gameObject.SetActive(false);
    }

    void Start()
    {
        m_hp=data.hp;
        m_att=data.att;
        m_speed=data.speed;
    }

    private void Update()
    {
        if (Players.Instance == null) return;

        Vector3 direction = (Players.Instance.transform.position - transform.position).normalized;
        transform.position += direction * m_speed * Time.deltaTime;
    }
}
