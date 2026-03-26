using UnityEngine;

public class SlowRotateItem : MonoBehaviour
{
    private float buffTime = 4f;
    private bool isBuffed = false;
    private GameObject Level;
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
            isBuffed = false;
            Level.GetComponent<Rotator>().rotationSpeed += 20f;
            Destroy(gameObject);
        }

    }
    private void OnTriggerEnter(Collider other) // Unity 이벤트 함수 총알이 다른 콜라이더와 충돌했을 때 호출됨, other는 충돌한 콜라이더를 나타냄
    {
        if (other.CompareTag("Player"))
        {
            isBuffed = true;
            Level = GameObject.FindWithTag("Level");
            Level.GetComponent<Rotator>().rotationSpeed -= 20f;

            GetComponent<Collider>().enabled = false; // 아이템의 콜라이더를 비활성화하여 더 이상 충돌하지 않도록 함>
            GetComponent<MeshRenderer>().enabled = false; // 아이템의 MeshRenderer를 비활성화하여 아이템이 보이지 않도록 함

        }
    }
}
