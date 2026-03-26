using UnityEngine;
using UnityEngine.UI; // UI 요소를 사용하기 위해 UnityEngine.UI 네임스페이스를 포함
using TMPro; // TextMeshPro 요소를 사용하기 위해 TMPro 네임스페이스를 포함
using UnityEngine.SceneManagement; // 씬 관리를 위해 UnityEngine.SceneManagement 네임스페이스를 포함

public class GameManager : MonoBehaviour // GameManager: Player가 죽었을 때 게임 매니저에게 알리고 GameOver message 띄워주는 역할 & 게임을 재시작하는 역할
{
    public GameObject gameOverText; // 게임 오버 메시지를 표시하는 UI 요소, public으로 선언하여 Unity 에디터에서 할당할 수 있도록 함
    public TextMeshProUGUI timeText; // 게임 시간을 표시하는 TextMeshPro UI 요소, public으로 선언하여 Unity 에디터에서 할당할 수 있도록 함
    public TextMeshProUGUI recordText; // 점수를 표시하는 TextMeshPro UI 요소, public으로 선언하여 Unity 에디터에서 할당할 수 있도록 함
    public TextMeshProUGUI HealthText; 

    private float survivalTime; // 플레이어가 생존한 시간을 추적하는 변수, private으로 선언하여 외부에서 접근할 수 없도록 함
    private bool isGameOver; // 게임 오버 상태를 추적하는 변수, private으로 선언하여 외부에서 접근할 수 없도록 함  
   

    private void Start()
    {
        survivalTime = 0f;
        isGameOver = false;
       
    }

    private void Update()
    {
        if (isGameOver)
        { 
            if (Input.GetKeyDown(KeyCode.R)) // R 키를 눌렀을 때 게임을 재시작하는 기능, 게임 오버 상태에서만 작동하도록 함
            {
                SceneManager.LoadScene("Dodge"); // "Dodge"라는 이름의 씬을 로드하여 게임을 재시작, 현재 씬이 "Dodge"인 경우에는 씬을 다시 로드하는 효과가 있음
            } 
            return;
        }
        survivalTime += Time.deltaTime;
        timeText.text = $"Time: {survivalTime:F1}";
        HealthText.text = FindObjectOfType<PlayerController>().GetHealth(); // PlayerController 스크립트를 찾아서 GetHealth() 메서드를 호출하여 플레이어의 체력을 표시, FindObjectOfType<T>()는 현재 씬에서 T 타입의 컴포넌트를 가진 게임 오브젝트를 찾아 반환하는 Unity 메서드

    }

    public void EndGame()
    {
        isGameOver=true;
        gameOverText.SetActive(true); // 게임 오버 메시지를 활성화하여 화면에 표시

        float bestRecord = PlayerPrefs.GetFloat("BestTime");

        if (survivalTime > bestRecord)
        {
            bestRecord = survivalTime;
            PlayerPrefs.SetFloat("BestTime", bestRecord); // survivalTime이 bestRecord보다 크면 bestRecord를 survivalTime으로 업데이트하고 PlayerPrefs에 저장, PlayerPrefs는 게임 데이터를 저장하는 간단한 방법을 제공하는 Unity의 클래스
        }

        recordText.text = $"Best Record: {bestRecord}"; // survivalTime을 소수점 한 자리까지 표시하여 최고 기록으로 설정, 게임 오버 시 현재 생존 시간을 최고 기록으로 표시
        HealthText.text = "Health: "; // 게임 오버 시 체력 텍스트를 빈 문자열로 설정하여 체력 정보를 숨김

    }
}
