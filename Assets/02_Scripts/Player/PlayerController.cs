using System;
using UnityEngine;

public class PlayerController : MonoBehaviour

{
    // public static event Action<T1,T2,T3,.....,T16> : Type ,int,string,float....


    [SerializeField] private float _speed = 8.0f;
    [SerializeField] private float _rotateSpeed = 200.0f;

    //이벤트 채널 스크립터블 오브젝트
    [SerializeField] private HealthEventSO _healthEventSo;
    [SerializeField] private InputEventSO _inputEventSo;


    //에니메이션 파라미터 해시값추출
    private readonly int _hashSpeed = Animator.StringToHash("Speed");
    private readonly int _hashStrafe = Animator.StringToHash("Strafe");


    private Animator _animator;
    private float _currHp = 100.0f; // 현재체력 UI처리할때 편함
    private float _initHp = 100.0f; //최대체력


    private float h;
    private float r;
    private float v;


    // public PlayerDieHandler OnPlayerDead2
    // {
    //     get => OnPlayerDead;
    //     set => OnPlayerDead = value;
    // }
    //
    // public PlayerDieHandler OnPlayerDead1
    // {
    //     get => OnPlayerDead;
    //     set => OnPlayerDead = value;
    // }


    private void OnTriggerEnter(Collider coll)
    {
        if (_currHp > 0.0f && coll.CompareTag("PUNCH"))
            //Debug.Log(coll.gameObject.name); 
            PlayerDamaged(10.0f);
    }


    //델리게이트 대리자 함수를 저장하기 위한 데이터 정의?????????????????????
    // int hp = 100;
    //public void Sum(int a, int b) 
    //델리게이트 변수명 = Sum;

    // 옵저버 패턴
    // 델리게이트 선언
    // public delegate 함수원형
    // public delegate void PlayerDieHandler(); //Handler???-> Delegate 여기서 함수원형: void Pl~Delegate();
    //델리게이트 정의
    // public static event PlayerDieHandler OnPlayerDead; //event 키워드의 의미??????????????????? static: Data area가 메모리 상단에 고정, 

    //2.Action : NET 미리 정의된 델리게이트
    public static event Action OnPlayerDead;

    //델리게이트 정의


    #region 애니메이션 설정

    private void Animate()
    {
        _animator.SetFloat(_hashSpeed, v);
        _animator.SetFloat(_hashStrafe, h);
    }

    #endregion

    private void PlayerDamaged(float damage)
    {
        _currHp -= damage;
        //hpBar.fillAmount  = _currHp / _initHp; //플레이어 현재 체력 ui

        //이벤트 채널에게 데미지 이벤트를 호출
        _healthEventSo.Raise((int)_currHp);


        if (_currHp <= 0.0f)
        {
            Debug.Log("플레이어 사망");
            //PlayerDead();

            //이벤트 발생
            OnPlayerDead?.Invoke(); //null일 때 ,실행X
            // if (OnPlayerDead != null)delegate
            //     OnPlayerDead.Invoke(); //null일 때 ,실행X

            //GameManager IsGameOver 
            GameManager.Instance.IsGameOver = true;
        }
    }

    private void PlayerDead()
    {
        var monsters = GameObject.FindGameObjectsWithTag("MONSTER");

        foreach (var monster in monsters)
            // monster.SendMessage("OnPlayerDead", SendMessageOptions.DontRequireReceiver); //monster.SendMessage 몬스터 오브젝트에 붙은 스크립트에 "OnPlayerDead" 가 있음 실행 ,해당메시지가 없을때 return안받는 옵션
            monster.GetComponent<MonsterController>().OnPlayerDead();
    }

    #region 이동처리

    private void Movement()
    {
        // 전진방향 y axis, 좌표 += 방향  * 속도 * 변위 *시간보정값
        // transform.position = transform.position + Vector3.forward * 5.0f * v * Time.deltaTime; // vector *스칼러깞???
        // transform.position += Vector3.right * 5.0f * h * Time.deltaTime; // vector *스칼러깞???


        // 방향벡터계산
        var moveDir = Vector3.forward * v + Vector3.right * h;
        //magnitude 벡터 크기 비교할때는 쓰면 안됨,,,???sqr매그니튜드????루트연산???????????????
        // Debug.Log($"정규화 이전 벡터{moveDir.magnitude}");
        // Debug.Log($"정규화 이후 벡터{moveDir.normalized.magnitude}");
        //이동처리
        transform.Translate(moveDir.normalized * (_speed * Time.deltaTime));
        //회천처리
        transform.Rotate(Vector3.up * _rotateSpeed * r * Time.deltaTime);
    }
    /* 정규화벡터, 단위벡터 Unit Vector
     * Vector3.forward = Vector3.

     */

    #endregion


    #region 입력처리

    private void OnMoveInput(Vector2 input)
    {
        v = input.y;
        h = input.x;
    }


    private void OnLookInput(Vector2 input)
    {
        r = input.x * 0.25f; //look값이 커서 계수 곲함
        // v = Input.GetAxis("Vertical"); // -1.0f ~ 0.0f ~ +1.0f
        // h = Input.GetAxis("Horizontal");
        // r = Input.GetAxis("Mouse X");

        //  Debug.Log($"전후={v} / 좌우 = {h}");
    }

    #endregion

    #region 유니티 콜백 메서드

    private void OnEnable()
    {
        _inputEventSo.SubscribeMove(OnMoveInput);
        _inputEventSo.SubscribeMove(value =>
        {
            v = value.y;
            h = value.x;
        });
        _inputEventSo.SubscribeLook(OnLookInput);
    }

    private void OnDisable()
    {
        _inputEventSo.UnsubscribeMove(OnMoveInput);
        _inputEventSo.UnsubscribeLook(OnLookInput);
    }


    private void Start()
    {
        //this.gameObject생략가능
        _animator = gameObject.GetComponent<Animator>();
    }

    private void Start2() => _animator = gameObject.GetComponent<Animator>();
    
    private void Update() //초당 60 번씩 업데잍
    {
        // InPutHandler();
        Movement();
        Animate();
    }

    #endregion
}