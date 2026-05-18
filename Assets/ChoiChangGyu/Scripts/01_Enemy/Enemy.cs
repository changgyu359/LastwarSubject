using UnityEngine;

public class Enemy : MonoBehaviour,IDamageable
{
    private int m_hp;
    private float m_speed;
    private bool m_isBoss;

    [SerializeField]
    private EnemySO data;

    private bool isAplied;

    private Character currentTarget;

    public void TakeDamge(int _att)
    {
        m_hp-=_att;
       
        if(m_hp <= 0 )
            gameObject.SetActive(false);
    }

    private void OnEnable()
    {
        isAplied = false;
        m_hp=data.hp*GameData.difficultyMultiplyer;
        m_speed=data.speed;
        m_isBoss=data.isBoss;
    }

    private void Update()
    {
        if (Players.Instance == null) return;

        Vector3 direction = (Players.Instance.transform.position - transform.position).normalized;
        transform.position += direction * m_speed * Time.deltaTime;
    }

    private void FixedUpdate()
    {

        if (Players.Instance == null) return;

       
        if (currentTarget == null || !currentTarget.gameObject.activeSelf)
        {
            currentTarget = FindNearestTarget();
        }

        
        if (currentTarget != null)
        {
            Vector3 direction = (currentTarget.transform.position - transform.position).normalized;
            transform.position += direction * m_speed * Time.deltaTime;

            
            if (direction != Vector3.zero)
                transform.forward = direction;
        }
        else
        {
            
            Vector3 centerDir = (Players.Instance.transform.position - transform.position).normalized;
            transform.position += centerDir * m_speed * Time.deltaTime;
        }
    }

    private Character FindNearestTarget()
    {
        Character nearest = null;
        float minDistance = float.MaxValue;

       
        foreach (var character in Players.Instance.GetActiveCharacters())
        {
            float dist = Vector3.Distance(transform.position, character.transform.position);
            if (dist < minDistance)
            {
                minDistance = dist;
                nearest = character;
            }
        }
        return nearest;
    }

    private void OnTriggerEnter(Collider other)
    {
        if(!isAplied)
        {
            if (other.CompareTag("Player"))
            {
                Character character = other.GetComponent<Character>();
                if(!character.IsApplied)
                {
                    if (m_isBoss)
                    {
                        character.IsApplied = true;
                        character.PhysicDie();
                        m_hp -= 20;
                        if(m_hp<=0)
                        {
                            isAplied = true;
                            gameObject.SetActive(false);
                        }
                            
                    }
                    else
                    {
                        isAplied = true;
                        character.IsApplied = true;
                        character.PhysicDie();
                        gameObject.SetActive(false);
                    }
                     
                }
                

            }
        }
        
    }
}
