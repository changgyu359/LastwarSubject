using UnityEngine;

public class Character : MonoBehaviour
{

    [SerializeField]
    private Weapon weapon;
    
    public bool IsApplied
    { get; set; }

    private void OnEnable()
    {
        IsApplied = false;

        if (Players.Instance != null && weapon != null)
            weapon.SetWeaponRank(Players.Instance.CurrentWeaponRank);
                
    }

   
    public void SetTargetPosition(Vector3 _localPos)
    {
        transform.localPosition = _localPos;
    }


    public void Shoot()
    {
        weapon.Launch();
    }

    public void PhysicDie()
    {
        gameObject.SetActive(false);
        --Players.Instance.ActiveCharacterCount;
        UiManager.Instance.curActiveCountUpdate(Players.Instance.ActiveCharacterCount);
        
    }

    public void UpgradeWeapon(EnumWeapon _rank)
    {
        weapon.SetWeaponRank(_rank);
    }


}
