using UnityEngine;

public class Character : MonoBehaviour
{

    [SerializeField]
    private Weapon weapon;

    
    
    public void SetTargetPosition(Vector3 _localPos)
    {
        transform.localPosition = _localPos;
    }


    public void Shoot()
    {
        weapon.Launch();
    }

    
}
