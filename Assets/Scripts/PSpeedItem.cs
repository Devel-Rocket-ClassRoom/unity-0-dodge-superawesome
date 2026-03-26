using UnityEngine;

public class PSpeedItem : MonoBehaviour
{
    private float buffTime = 4f;
    private bool isBuffed = false;
    private PlayerController player;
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
            player.speed -= 8f; // 플레이어의 속도를 원래대로 되돌림
            Destroy(gameObject);
        }

    }
    private void OnTriggerEnter(Collider other) // Unity 이벤트 함수 총알이 다른 콜라이더와 충돌했을 때 호출됨, other는 충돌한 콜라이더를 나타냄
    {
        if (other.CompareTag("Player"))
        {
            isBuffed = true;
            player = other.GetComponent<PlayerController>(); // 충돌한 콜라이더가 "Player" 태그를 가지고 있다면, 해당 콜라이더의 PlayerController 컴포넌트를 가져와서 Die() 함수를 호출하여 플레이어가 죽도록 함
            player.speed += 8f; // 플레이어의 속도를 증가시킴

            GetComponent<Collider>().enabled = false; // 아이템의 콜라이더를 비활성화하여 더 이상 충돌하지 않도록 함>
            GetComponent<MeshRenderer>().enabled = false; // 아이템의 MeshRenderer를 비활성화하여 아이템이 보이지 않도록 함
         
        }
    }
}
