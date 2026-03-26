using UnityEngine;

public class BabyBullet : MonoBehaviour
{
    public float speed = 8f;


    private Rigidbody rigidbody;
    public bool isDebuffed = false;    
    void Start() // 첫 번째 업데이트 직전에 호출되는 Unity 이벤트 함수, 총알이 생성될 때 한 번 실행됨
    {
        rigidbody = GetComponent<Rigidbody>();
        if (isDebuffed ) { speed -= 2f; } // isDebuffed가 true인 경우 speed를 절반으로 줄임
        rigidbody.linearVelocity = transform.forward * speed; // 총알이 발사되는 방향으로 속도를 설정,
                                                              // transform.forward는 총알이 바라보는 방향을 나타냄(크기가 1인 vector3), speed는 총알의 속도
        Destroy(gameObject, 3f); // 총알이 3초 후에 자동으로 파괴되도록 설정, 게임 오브젝트가 사라지면서 메모리에서 해제됨
    }

    private void OnTriggerEnter(Collider other) // Unity 이벤트 함수 총알이 다른 콜라이더와 충돌했을 때 호출됨, other는 충돌한 콜라이더를 나타냄
    {
        if (other.CompareTag("Player"))
        {
            PlayerController player = other.GetComponent<PlayerController>(); // 충돌한 콜라이더가 "Player" 태그를 가지고 있다면, 해당 콜라이더의 PlayerController 컴포넌트를 가져와서 Die() 함수를 호출하여 플레이어가 죽도록 함
            player.TakeDamage();

            Destroy(gameObject); // 총알이 충돌한 후 즉시 파괴됨
        }
    }
}
