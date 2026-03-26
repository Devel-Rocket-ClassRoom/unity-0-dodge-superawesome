using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic;

public class BulletSpawner : MonoBehaviour
{
    public GameObject bulletPrefab;
    public float spawnRateMin = 0.5f;
    public float spawnRateMax = 3f;

    private Transform target;
    private float spawnRate;
    private float timeAfterSpawn;

    public bool isDebuffed;

    void Start()
    {
        GameObject go = GameObject.FindWithTag("Player"); // "Player" 태그를 가진 게임 오브젝트를 찾아서 리턴, 없으면 null 반환, 같은 태그를 가진 오브젝트가 여러 개이면 랜덤으로 리턴됨

        if (go != null)
        {
            target = go.transform;
        }

        spawnRate = Random.Range(spawnRateMin, spawnRateMax); // spawnRateMin과 spawnRateMax 사이의 랜덤한 값을 spawnRate에 할당
    }

    void Update()
    {
        timeAfterSpawn += Time.deltaTime; // timeAfterSpawn에 매 프레임마다 경과한 시간을 누적
        if (timeAfterSpawn >= spawnRate) // timeAfterSpawn이 spawnRate보다 크거나 같으면 총알을 생성
        {
            timeAfterSpawn = 0f;
            spawnRate = Random.Range(spawnRateMin, spawnRateMax); 

            int randomindex = Random.Range(0, 10); 

            if (randomindex < 7)
            {
                bulletPrefab = Resources.Load<GameObject>("Bullet"); 
                if (isDebuffed)
                {
                    bulletPrefab.GetComponent<Bullet>().speed = 5f;
                    bulletPrefab.GetComponent<Bullet>().isDebuffed = true;
                }
            }
            else if (randomindex < 9)
            {
                bulletPrefab = Resources.Load<GameObject>("GuidedBullet"); 
                if (isDebuffed)
                {
                    bulletPrefab.GetComponent<GuidedBullet>().speed = 4f;
                    bulletPrefab.GetComponent<GuidedBullet>().isDebuffed = true;
                }
            }
            else
            {
                bulletPrefab = Resources.Load<GameObject>("FragmentBullet"); 
                if (isDebuffed)
                {
                    bulletPrefab.GetComponent<FragmentBullet>().speed = 3f;
                    bulletPrefab.GetComponent<FragmentBullet>().isDebuffed = true;
                }
            }


            GameObject bulletGo = Instantiate(bulletPrefab, transform.position, transform.rotation); // bulletPrefab을 인스턴스화하여 새로운 총알 게임 오브젝트를 생성, 생성된 총알은 씬에 나타나게 됨        
                                                                                                   // 씬에 게임 오브젝트를 만들고 게임 오브젝트의 참조를 리턴해줌

            bulletGo.transform.LookAt(target); // bulletGo의 transform을 target의 위치를 바라보도록 설정, 총알이 플레이어를 향하도록 함
        }
    }



}
