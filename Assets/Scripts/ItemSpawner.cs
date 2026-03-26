using UnityEngine;

public class ItemSpawner : MonoBehaviour
{
    private GameObject itemPrefab;
    public GameObject itemPrefab1;
    public GameObject itemPrefab2;
    public GameObject itemPrefab3;
    private float spawnRateMin = 6f;
    private float spawnRateMax = 8f;

    private Vector3 spawnPosition;
    private float spawnRate;
    private float timeAfterSpawn;
    private GameObject parentLevel;


    void Start()
    {
        spawnRate = Random.Range(spawnRateMin, spawnRateMax); // spawnRateMin과 spawnRateMax 사이의 랜덤한 값을 spawnRate에 할당
        parentLevel = GameObject.FindWithTag("Level");
        spawnPosition = new Vector3(Random.Range(-10f, 10f), 0.5f, Random.Range(-10f, 10f));

    }

    void Update()
    {
        timeAfterSpawn += Time.deltaTime; // timeAfterSpawn에 매 프레임마다 경과한 시간을 누적
        if (timeAfterSpawn >= spawnRate)
        {
            timeAfterSpawn = 0f;
            spawnRate = Random.Range(spawnRateMin, spawnRateMax);
            spawnPosition = new Vector3(Random.Range(-5f, 5f), 0.5f, Random.Range(-5f, 5f));

            int randomindex = Random.Range(0, 10);

            if (randomindex < 4)
            {
                itemPrefab = Resources.Load<GameObject>("BSpeedDebuffItem");
            }
            else if (randomindex < 7)
            {
                
                itemPrefab = Resources.Load<GameObject>("SlowRotateItem");
            }
            else
            {
                itemPrefab = Resources.Load<GameObject>("PSpeedItem");    
            }
            GameObject itemGo = Instantiate(itemPrefab, parentLevel.transform);
            itemGo.transform.position = spawnPosition;

        }

    }
}
