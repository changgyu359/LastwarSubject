using UnityEngine;

public class Obstacle : MonoBehaviour,IDamageable
{
    private int m_hp;
    private Weapon m_weapon;

    public void TakeDamge(int _att)
    {
        m_hp -= _att;
        if(m_hp <= 0 )
        {
            //대충 플레이어에게 아이템을 건네주는 로직
            gameObject.SetActive(false);
        }    
    }

    private void OnCollisionEnter(Collision collision)
    {
        collision.gameObject.SetActive(false);
    }

}
