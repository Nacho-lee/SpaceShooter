using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    // 싱글턴을 접근하기 위한 변수
    // 인스턴스를 생성 ,
    // 전역 접근 static 프로그램이 시작-끝 항상 ???

    public static GameManager Instance; //instance는 GameManager클래스를 통째로   타입 

    [SerializeField] private List<Transform> _points = new();
    [SerializeField] private GameObject _monsterPrefab;
    [SerializeField] private float _creatTime = 2.0f;

    // 필드 멤버변수: 외부에 공개하지 않는 변수- private 선언
    private bool _isGameOver; //camelCase :private 네이밍 처음에는 소문자 다음 워드는 대문자 camel Case 대소문자르 어떻게 쓰는지 규칙 단봉낙타
    //클래스명 네이밍 파스칼 케이스 PascalCase,프로퍼티

    /// 프로퍼티: 외부에 공개하지 않는 필드를 외부에서 접근가능하도록 허용하는 일종의 변수
    public bool IsGameOver
    {
        //외부에서 접근할떄 get 영역 실행, return으로 값 반환
        get => _isGameOver; //람다식
        set
        {
            _isGameOver = value;
            if (_isGameOver)
                //인보크 리피팅으로 호출한 메서드 정지
                CancelInvoke(nameof(CreateMonster));
        }
    }


    private void Awake() //싱글턴 디자인패턴의 기본
    {
        if (Instance == null)
        {
            // getter -setter샘플예제
            // bool temp = GameManager.Instance.IsGameOver; //getter영역이 실행
            // GameManager.Instance.IsGameOver = true; // setter영역이 실행

            Instance = this; //인스턴스에 자신을 
            DontDestroyOnLoad(gameObject); //다른씬을 로딩하면 기존 씬을 없애고 새로운 씬을 로딩
            //다른 씬이 로딩되더라도 이 게임오브젝트의 값을 삭제X
        }
        else if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
        }
    }


    private void Start()
    {
        var spawnPointGroup = GameObject.Find("SpawnPointGroup").transform;
        spawnPointGroup.GetComponentsInChildren(_points);
        //몬스터 프리팹 로드
        _monsterPrefab = Resources.Load<GameObject>("Monster"); // path에 "경로명/파일명"

        // 델리게이트 함수.Invoke();
        // Invoke("함수명",지연시간);
        // InvokeRepeating("함수명",지연시간,반복간격);

        // InvokeRepeating("CreateMonster", 1.0f, _creatTime); //함수명 오탈자 가능성이 있으니 n
        InvokeRepeating(nameof(CreateMonster), 1.0f, _creatTime); //nameof
    }


    // Update is called once per frame
    private void CreateMonster()
    {
        //난수 발생 Seed로 난수발생 매번 같은 순서로 난수 발생
        // Random.state = 
        var idx = Random.Range(1, _points.Count); //마지막값 < n
        // var monster = Instantiate(_monsterPrefab);
        var monster = MonsterPool.Instance.pool.Get();
        monster.name = $"Monster_{idx}";

        monster.transform.position = _points[idx].position;
        monster.transform.rotation = Quaternion.identity;
    }
}