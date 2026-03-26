using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class GuidedBullet : MonoBehaviour
{
    public float speed = 6f;
    private Transform target;
    public bool  isDebuffed = false;    

    private Rigidbody rigidbody;

    void Start() // 첫 번째 업데이트 직전에 호출되는 Unity 이벤트 함수, 총알이 생성될 때 한 번 실행됨
    {
        if (!isDebuffed) { speed = 6f; }

        GameObject go = GameObject.FindWithTag("Player"); // "Player" 태그를 가진 게임 오브젝트를 찾아서 리턴, 없으면 null 반환, 같은 태그를 가진 오브젝트가 여러 개이면 랜덤으로 리턴됨

        if (go != null)
        {
            target = go.transform;
        }

        rigidbody = GetComponent<Rigidbody>();
        rigidbody.linearVelocity = transform.forward * speed; // 총알이 발사되는 방향으로 속도를 설정,

        // transform.forward는 총알이 바라보는 방향을 나타냄(크기가 1인 vector3), speed는 총알의 속도
        Destroy(gameObject, 4f); // 총알이 3초 후에 자동으로 파괴되도록 설정, 게임 오브젝트가 사라지면서 메모리에서 해제됨
    }

    void Update()
    {
        transform.LookAt(target); // 총알이 매 프레임마다 target의 위치를 바라보도록 설정, 총알이 플레이어를 향하도록 함
        rigidbody.linearVelocity = transform.forward * speed; // 총알이 발사되는 방향으로 속도를 설정,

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
