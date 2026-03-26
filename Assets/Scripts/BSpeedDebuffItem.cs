using UnityEngine;

public class BSpeedDebuffItem : MonoBehaviour
{
    private float buffTime = 4f;
    private bool isBuffed = false;
    private GameObject[] bullets;
    private GameObject[] bullets2;
    private GameObject[] bulletSpawners;
    void Start()
    {

    }

    void Update()
    {
        if (isBuffed)
        {
            buffTime -= Time.deltaTime;

        }

        if (buffTime <= 0)
        {
            Debug.Log("dkanakf");
            isBuffed = false;
            bullets2 = GameObject.FindGameObjectsWithTag("Bullet");
            foreach (var bulletsps in bulletSpawners)
            {
                bulletsps.GetComponent<BulletSpawner>().isDebuffed = false;
            }
            foreach (var bullet in bullets2)
            {
                if (bullet.GetComponent<Bullet>() != null)
                {
                    bullet.GetComponent<Bullet>().speed += 3f;
                }
                else if (bullet.GetComponent<FragmentBullet>() != null)
                {
                    bullet.GetComponent<FragmentBullet>().speed += 1f;
                }
                else if (bullet.GetComponent<GuidedBullet>() != null)
                {
                    bullet.GetComponent<GuidedBullet>().speed += 2f;
                }
                else if (bullet.GetComponent<BabyBullet>() != null)
                {
                    bullet.GetComponent<BabyBullet>().speed += 2f;
                }
            }
            Destroy(gameObject);
        }

    }
    private void OnTriggerEnter(Collider other) 
    {
        if (other.CompareTag("Player"))
        {
            isBuffed = true;
            bullets = GameObject.FindGameObjectsWithTag("Bullet");

            foreach (var bullet in bullets)
            {
                if (bullet.GetComponent<Bullet>() != null)
                {
                    bullet.GetComponent<Bullet>().speed -= 3f; 
                }
                else if (bullet.GetComponent<FragmentBullet>() != null)
                {
                    bullet.GetComponent<FragmentBullet>().speed -= 1f; 
                }
                else if (bullet.GetComponent<GuidedBullet>() != null)
                {
                    bullet.GetComponent<GuidedBullet>().speed -= 2f; 
                }
                else if (bullet.GetComponent<BabyBullet>() != null)
                {
                    bullet.GetComponent<BabyBullet>().speed -= 2f; 
                }
            }
           
            bulletSpawners = GameObject.FindGameObjectsWithTag("BulletSpawner");
            foreach (var bulletsps in bulletSpawners)
            {
                bulletsps.GetComponent<BulletSpawner>().isDebuffed = true;  
            }

           



            GetComponent<Collider>().enabled = false; // 아이템의 콜라이더를 비활성화하여 더 이상 충돌하지 않도록 함>
            GetComponent<MeshRenderer>().enabled = false; // 아이템의 MeshRenderer를 비활성화하여 아이템이 보이지 않도록 함

        }
    }
}
