using UnityEngine;

public class Rotator : MonoBehaviour
{
    public float rotationSpeed = 60f; // 회전 속도(각속도)를 조절하는 변수, public으로 선언하여 Unity 에디터에서 쉽게 조절할 수 있도록 함  
    //private Rigidbody rigidbody;

    private void Start()
    {
        //rigidbody = GetComponent<Rigidbody>(); // Rigidbody 컴포넌트를 가져와서 rigidbody 변수에 할당, 회전과 관련된 물리적 상호작용을 위해 필요할 수 있음


    }

    private void Update()
    {
        //rigidbody.angularVelocity = new Vector3(0f, rotationSpeed * Mathf.Deg2Rad, 0f); // radian 단ㅇ로 회전 속도를 설정, 1초에 rotationSpeed 만큼 회전하도록 설정, Rigidbody의 angularVelocity는 물리 엔진에서 회전을 처리하는 데 사용됨  
                                                                       
        transform.Rotate(0f, rotationSpeed * Time.deltaTime, 0f); // transform.Rotate()는 게임 오브젝트의 회전을 변경하는 함수, 매 프레임마다 호출되어 게임 오브젝트가 계속 회전하도록 함
                                                                        // 현재 각도에서 += rotationSpeed * Time.deltaTime 만큼 회전 -> 1초에 60도 회전
    }
}
