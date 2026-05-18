using UnityEngine;

public class Bullet : MonoBehaviour
{
    private bool isAplly = false;
    private int m_att;
    
    private float m_speed=15f;

    private Rigidbody rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    public void SetInit(Vector3 _shootPos)
    {
        transform.position = _shootPos;
    }

    private void OnTriggerEnter(Collider other)
    {
        if(!isAplly)
        {
            IDamageable damageable = other.GetComponent<IDamageable>();

            if (damageable != null)
            {
                damageable.TakeDamge(m_att);
                isAplly=true;
                gameObject.SetActive(false);

            }
        }

        

    }

    public void Launch(int _att)
    {
        m_att = _att;
        rb.linearVelocity = new Vector3(0, 0, m_speed);
        

    }

    //3초까지 아무것도 안맞으면 디액티브
    private void OnEnable()
    {
        isAplly=false;
        Invoke("Deactive", 3);
    }

    private void Deactive()
    {
        gameObject.SetActive(false);
    }

    private void OnDisable()
    {
        CancelInvoke();
    }
}
