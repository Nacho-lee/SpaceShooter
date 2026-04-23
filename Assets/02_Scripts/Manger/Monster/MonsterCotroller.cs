using System.Collections;
using System.Collections.Generic;
using _02_Scripts.ObjectPool;
using _02_Scripts.Weapon;
using UnityEngine;
using UnityEngine.AI;


//몬스터 캐릭터 컨트롤러 클래스
public class MonsterController : MonoBehaviour, IDamageable
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    // 몬스터 상태 정의 (Enum)
    public enum State
    {
        IDLE,
        TRACE,
        ATTACK,
        DEAD
    }

    //몬스터 상태 저장변수
    [SerializeField] private State _state; // Enum타입은 idle로 초기화

    //추적 사정거리
    [SerializeField] private float _traceDist = 10.0f;

    //공격 사정거리
    [SerializeField] private float _attackDist = 2.0f;
    [SerializeField] private bool _isDead;

    //몬스터 hp
    [SerializeField] private float _hp = 100.0f;

    private readonly List<Collider> _colliders = new(); // new(); 도 가능


    //애니메이터 파라메터 해시값추출
    private readonly int hashDead = Animator.StringToHash("Dead");
    private readonly int hashHit = Animator.StringToHash("Hit");
    private readonly int hashIsAttack = Animator.StringToHash("IsAttack");
    private readonly int hashIsTrace = Animator.StringToHash("IsTrace");
    private readonly int hashPlayerDead = Animator.StringToHash("PlayerDead");

    private NavMeshAgent _agent;
    private Animator _animator;
    private IDamageable _damageableImplementation;

    //컴포넌트 캐싱
    private Transform _monsterTr;
    private Transform _playerTr;

    // WaitForSeconds 캐싱
    private WaitForSeconds _ws;


    private State monsterState = State.IDLE; // 0 idle, 1 Trace, 2 Attack


    private void Awake()
    {
        monsterState = State.TRACE;
        _ws = new WaitForSeconds(0.3f);
        _monsterTr = GetComponent<Transform>();
        _playerTr = GameObject.FindGameObjectWithTag("PLAYER").GetComponent<Transform>();
        _agent = GetComponent<NavMeshAgent>();
        _animator = GetComponent<Animator>();

        //컬라이더 컴포넌트 추출 후 리스트에 저장 , 
        // Collider[] c = _monsterTr.GetComponentsInChildren<Collider>();
        // _monsterTr.GetComponentsInChildren<Collider>(_colliders);
        _monsterTr.GetComponentsInChildren(_colliders);
    }


    private void OnEnable()
    {
        //이벤트 구독(Subscribe)
        PlayerController.OnPlayerDead += OnPlayerDead; //이 스크립트에 있는 OnPlayerDead를 실행하겠다

        StartCoroutine(CheckMonsterState());
        StartCoroutine(MonsterAction());
    }

    private void OnDisable()
    {
        //이벤트 구독(UnSubscribe)
        PlayerController.OnPlayerDead -= OnPlayerDead; //이 스크립트에 있는 OnPlayerDead를 해지하겠다
    }


    private void OnCollisionEnter(Collision coll)
    {
        if (!_isDead && coll.collider.CompareTag("BULLET"))
            //오브젝트 풀로 반환
            BulletPool.Instance.Return(coll.gameObject.GetComponent<Bullet>());
        //  Destroy(coll.gameObject);
    }

    public void TakeDamage(int damage)
    {
        if (_state != State.DEAD) _animator.SetTrigger(hashHit);
        _hp -= damage;

        if (_hp <= 0.0f) _state = State.DEAD;
        //GetComponent<CapsuleCollider>().enabled = false;
    }

    private void ToggleColliders(bool active)
    {
        foreach (var coll in _colliders) coll.enabled = active;
    }

    public void OnPlayerDead()
    {
        //TODO 댄스에니메이션
        _animator.SetTrigger(hashPlayerDead);

        //TODO 네비메시 정지
        _agent.isStopped = true;
        //TODO 코루틴 정지 플레이어 죽었을떄 코루틴 강제정지
        // StopCoroutine(MonsterAction());
        // StopCoroutine(CheckMonsterState()); 코루틴 하나씩 정지

        StopAllCoroutines(); //모든 코루틴 정지
        //TODO 댄스에니메이션
    }


    //코루틴1 : 몬스터 상태 갱신 (0.3초)
    private IEnumerator CheckMonsterState()
    {
        //while (_isDead == false) 부정형으로 네이밍X
        while (!_isDead)
        {
            if (_state == State.DEAD)
                yield break;

            //벡터의 덧셈연산
            // float dist = Vector3.Distance(_monsterTr.position, _playerTr.position);
            // 벡터의 뺄셈연산 (A-B) :
            var dist = (_monsterTr.position - _playerTr.position).sqrMagnitude;


            if (dist < _attackDist * _attackDist)
                _state = State.ATTACK; //공격사정거리 이내의 경우
            else if (dist <= _traceDist * _traceDist)
                _state = State.TRACE; //추적 사정거리 이내의 경우
            else
                _state = State.IDLE; //공격사정거리 이내의 경우

            yield return _ws; //*****가장 중요! Co Routine에 반복문 사용할 때, 꼭 yeild return을 먼저 써야됨, 반복루프 걸리면 망함
        }
    }


    //몬스터 2 : 상태에 따라 행동하는 코루틴 (0.3초) 
    private IEnumerator MonsterAction()
    {
        while (!_isDead)
        {
            switch (_state)
            {
                case State.IDLE:
                    //아이들 로직
                    _agent.isStopped = true;
                    _animator.SetBool(hashIsTrace, false);


                    break;

                case State.TRACE:
                    //트레이스 로직
                    // _agent.SetDestination(_playerTr.position); //목적지를 세팅
                    _agent.destination = _playerTr.position;
                    _agent.isStopped = false; //이동이라고 판단
                    _animator.SetBool(hashIsTrace, true);
                    _animator.SetBool(hashIsAttack, false); //이미 공격상태로 전이된 경우 Trace:walk모드로 

                    break;

                case State.ATTACK:
                    //공격 로직
                    _agent.isStopped = true;
                    _animator.SetBool(hashIsAttack, true);
                    break;

                case State.DEAD:
                    _isDead = true;
                    _agent.isStopped = true;
                    _animator.SetTrigger(hashDead);

                    ToggleColliders(false);

                    //TODO :오브젝트 풀로 반환
                    yield return new WaitForSeconds(2.0f);
                    //각종 수치 초기화
                    _hp = 100.0f;
                    _state = State.IDLE;
                    _isDead = false;
                    ToggleColliders(true); //컬라이더 활성화

                    //오브젝트 풀 반납
                    MonsterPool.Instance.pool.Release(this);
                    break;
            }

            yield return _ws;
        }
    }
}