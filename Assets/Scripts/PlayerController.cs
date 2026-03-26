using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float speed = 8f; // 플레이어의 이동 속도, public으로 선언 시 Unity 에디터에서 조정 가능

    private Rigidbody rigidbody; // private으로 선언 시 component에서 접근 불가능, public으로 선언 시 component에서 접근 가능  

    public GameManager gameManager;
    public float jumpForce = 7f;
    private bool isGrounded = true; 
    private int health = 3; 


    void Start()
    {
        rigidbody = GetComponent<Rigidbody>(); // private 선언 시 Rigidbody 컴포넌트를 가져와서 rigidbody 변수에 할당
                                               // rigidbody.GetComponent<Rigidbody>() (-> 이렇게 써도 됨)는 현재 게임 오브젝트에 Rigidbody 컴포넌트가 있는지 확인하고, 있다면 해당 컴포넌트를 반환합니다.(없으면 null)
    }

    void Update()
    {
        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");

        float xSpeed = h * speed; 
        float zSpeed = v * speed;

        Vector3 newVelocity = new Vector3(xSpeed, rigidbody.linearVelocity.y, zSpeed); 
        rigidbody.linearVelocity = newVelocity;

        //Vector3 direction = new Vector3(h, 0f, v);

        //direction.Normalize(); // 방향 벡터를 정규화하여 크기를 1로 만듦 (이동 방향만 유지하고 속도는 일정하게 유지), 대각선으로 이동 시 두 축을 사용해서 속도가 느려짐
        //Debug.Log("h: " + h + ", v: " + v); // 입력된 수평과 수직 값 출력

        //direction = Vector3.ClampMagnitude(direction, 1f); // 방향 벡터의 크기를 1로 제한하여 대각선 이동 시 속도가 느려지는 문제 해결, 보통 이렇게 사용
        //rigidbody.linearVelocity = direction * speed; // 속도 할당 (1초당 움직이는 UNITY 단위, Scene에서의 그리드 한 칸)

        if (Input.GetKeyDown(KeyCode.Space) && isGrounded) 
        {
            rigidbody.linearVelocity = new Vector3(rigidbody.linearVelocity.x, 0f, rigidbody.linearVelocity.z); // 현재 수평 속도를 유지하면서 수직 속도를 초기화하여 점프할 때 기존의 수평 이동이 영향을 받지 않도록 함
            rigidbody.AddForce(Vector3.up * jumpForce, ForceMode.Impulse); 
            isGrounded = false; 
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ground")) 
        {
            isGrounded = true;
        }
    }

    public string GetHealth()
    {
        switch (health)
        {
            case 3:
                return $"Health: ♥ ♥ ♥";
            case 2:
                return $"Health: ♥ ♥";
            case 1:
                return $"Health: ♥";
            default:
                return $"Health: ";

        }

    }

    public void TakeDamage()
    {
        health -= 1;

        if (health == 0)
        {
            health = 0;
            Die();  
        }
    }

    public void Die()
    {
        gameObject.SetActive(false); // 게임 오브젝트를 비활성화하여 플레이어가 죽었을 때 보이지 않도록 함
        gameManager.EndGame(); // 게임 매니저의 EndGame() 함수를 호출하여 게임 오버 상태로 전환, 게임 매니저가 게임 오버 메시지를 표시하고 게임을 재시작할 수 있도록 함
    }
}
