using Unity.VisualScripting;
using UnityEngine;

public class FragmentBullet : MonoBehaviour
{
    public float speed = 4f;
    public float destroyTime = 2f; 
    public bool isDebuffed = false;

    private Rigidbody rigidbody;

    void Start() // 첫 번째 업데이트 직전에 호출되는 Unity 이벤트 함수, 총알이 생성될 때 한 번 실행됨
    {
        if (!isDebuffed) { speed = 4f; }

        rigidbody = GetComponent<Rigidbody>();
        rigidbody.linearVelocity = transform.forward * speed; // 총알이 발사되는 방향으로 속도를 설정,
                                                              // transform.forward는 총알이 바라보는 방향을 나타냄(크기가 1인 vector3), speed는 총알의 속도
        
    }

    void Update()
    {
        destroyTime -= Time.deltaTime;
        if (destroyTime <= 0)
        {
            Fragment();
        }
    }

    void Fragment()
    { 
        for (int i = 0; i < 3; i++)
        {
            GameObject fragmentGo = Instantiate(Resources.Load<GameObject>("BabyBullet"), transform.position, transform.rotation);
            fragmentGo.GetComponent<BabyBullet>().isDebuffed = isDebuffed;
            fragmentGo.transform.Rotate(0f, i * 120f, 0f); 
        }
        Destroy(gameObject);

    }

    private void OnTriggerEnter(Collider other) 
    {
        if (other.CompareTag("Player"))
        {
            PlayerController player = other.GetComponent<PlayerController>(); 
            player.TakeDamage();

            Destroy(gameObject); // 총알이 충돌한 후 즉시 파괴됨
        }
    }
}
