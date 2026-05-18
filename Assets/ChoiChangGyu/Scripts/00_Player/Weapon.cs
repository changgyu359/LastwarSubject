using System.Collections.Generic;
using UnityEngine;

public enum EnumWeapon
{
    gun=0,
    smallRifle,
    bigRifle,
    Bazooka
}
public class Weapon : MonoBehaviour
{
    
    private float shootrate=0.5f;
    private float cooltime;
    private EnumWeapon myWeapon;
    [SerializeField]
    private GameObject[] weapons;
    private GameObject curWepon;

    [SerializeField]
    private Bullet bulletPF;
    [SerializeField]
    private Transform shootPos;

    private List<Bullet> bulletList = new List<Bullet> ();

  

    private void OnEnable()
    {
        ChangeWeapon();
        SetShootrate();
    }

    public void SetWeaponRank(EnumWeapon _rank)
    {
        myWeapon = _rank;
        ChangeWeapon();
        SetShootrate();
    }

    private void SetShootrate()
    {
        switch(myWeapon)
        {
            case EnumWeapon.gun:shootrate = 0.5f;break;
            case EnumWeapon.smallRifle: shootrate = 0.4f;break;
            case EnumWeapon.bigRifle:
            case EnumWeapon.Bazooka: shootrate = 0.3f;break;
            default:break;
        }
    }

    private void ChangeWeapon()
    {
        if (weapons == null || weapons.Length == 0) return;

        if (curWepon != null)
        {
            curWepon.SetActive(false);
        }

       
        int index = (int)myWeapon;
        if (index < weapons.Length)
        {
            curWepon = weapons[index];
            curWepon.SetActive(true);
        }

    }

    public void Launch()
    {
        if(cooltime>=shootrate)
        {
            for (int i = 0; i < bulletList.Count; i++)
            {
                //리스트 쫙 훑어보고 놀고있는애 있으면 발사
                if (!bulletList[i].gameObject.activeSelf)
                {
                    bulletList[i].gameObject.SetActive(true);
                    bulletList[i].SetInit(shootPos.position);
                    bulletList[i].Launch(Players.Instance.Att);
                    cooltime = 0;
                    return;
                }
            }
            //노는애 없으면 새로 만들어서 발사
            Bullet bullet = Instantiate(bulletPF,Players.Instance.bulletParents);
            bulletList.Add(bullet);
            bullet.SetInit(shootPos.position);
            bullet.Launch(Players.Instance.Att);
            cooltime = 0;

        }
        
    }
    private void Start()
    {
        cooltime = shootrate;
    }

    private void Update()
    {
        if(cooltime<shootrate)
        cooltime += Time.deltaTime;
        
    }
}
