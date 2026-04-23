using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    [SerializeField] private Button _startButton;

    private void OnEnable()
    {
        //버튼 클릭이벤트 구독
        _startButton.onClick.AddListener(OnStartButtonClick);
    }

    private void OnDisable()
    {
        _startButton.onClick.RemoveListener(OnStartButtonClick);
    }

    public void OnStartButtonClick()
    {
        // Debug.Log("시작버튼 클릭");
        //Scene Loading
        SceneManager.LoadScene("Level01"); //무겁고 가장먼저 호출되어야 하는 씬부터 호출
        SceneManager.LoadScene("InGame", LoadSceneMode.Additive); //씬의 이름을 로딩
        SceneManager.LoadScene("UI", LoadSceneMode.Additive); //씬 인덱스로 로딩
    }
}