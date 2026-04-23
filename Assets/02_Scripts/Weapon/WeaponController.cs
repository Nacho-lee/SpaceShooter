using System.Collections;
using _02_Scripts.ObjectPool;
using _02_Scripts.Weapon;
using UnityEngine;
using UnityEngine.InputSystem;
using Random = UnityEngine.Random;

[RequireComponent(typeof(AudioSource))]
[RequireComponent(typeof(Animator))]
[RequireComponent(typeof(MeshRenderer))]

//오디오 소스 컴포넌트 
public class WeaponController : MonoBehaviour
{
    [SerializeField] private Transform _firePos;
    [SerializeField] private GameObject _BulletPrefap;
    [SerializeField] private AudioClip _fireSfx;
    [SerializeField] private AudioClip _expSfx;
    [SerializeField] private MeshRenderer _muzzleFlash;
    [SerializeField] private LayerMask _fireMask;

    [SerializeField] private float _fireRate = 0.1f; //연사속도


    private AudioSource _audio;

    private float _nextFire; //다음 발사 시각

    // Start is called once before the first execution of Update after the MonoBehaviour is created

    private void Start()
    {
        _audio = GetComponent<AudioSource>();
        _audio.minDistance = 10;
        _audio.maxDistance = 20;

        _firePos = transform.Find("FirePos").transform;

        _muzzleFlash = transform.Find("FirePos/MuzzleFlash").GetComponent<MeshRenderer>(); //경로 
        _muzzleFlash.enabled = false; //컴포넌트를 끈 채로 시작! 
        //_muzzleFlash = _firePos.GetComponentInChildren<MeshRenderer>();

        //_firePos = GameObject.Find("FirePos").transform;
        // _firePos + GetComponentInChildren<Transform>().position //Player의 transform도 가져옴.
    }


    private void Update()
    {
        Firebullet();
        Debug.DrawRay(_firePos.position, _firePos.forward * 10, Color.red);
    }

    private void Firebullet()
    {
        // if (Input.GetMouseButtonDown(0))
        // {
        //     //총밣사로직 Instantiate(객체, 위치, 각도 , 부모오브젝트)
        //     Instantiate(_BulletPrefap, _firePos.position, _firePos.rotation);
        // }

        //New InputSystem 사용한 방법
        if (Mouse.current.leftButton.isPressed)
            if (Time.time > _nextFire)
            {
                _nextFire = Time.time + _fireRate; // Time.time 흘러가는 시간 


                //싱글턴 메서드 실행
                //TODO : 풀에서 사용가능한 총알을 꺼내오기
                var bullet = BulletPool.Instance.Get();
                bullet.Fire(_firePos.position, _firePos.rotation);


                //Instantiate(_BulletPrefap, _firePos.position, _firePos.rotation);
                //음원재생
                //AudioSource.Play("음원이름") 이전의 소리가 끊어짐. BGM, 
                //AudioSource.PlayOneShot(AudioClip,볼륨); 반복에서 
                _audio.PlayOneShot(_fireSfx, 0.8f);
                //총구 화염 효과
                StartCoroutine(ShowMuzzleFlash());


                if (Physics.Raycast(_firePos.position, _firePos.forward, out var hit, 10f, _fireMask))
                {
                    Debug.Log($"Hit {hit.collider.name}");
                    hit.collider.GetComponent<IDamageable>()?.TakeDamage(25);
                }
            }
    }
/*동기방식 (sync)
함수 1->5초
함수2-> 1초

비동기방식 (async)
함수 1->시작되면 기다리지 않고 함수2를 실행,
함수2-> 1초

Multi-Thread
1. Thread프로그래밍  하나의 프로그램안에 multi Thread가 작동
2. async/await/Task
3.멀티스레드를 편하게 하기위해 유니티에서 도입된방식,Co-routine(코루틴)
 */


    private IEnumerator ShowMuzzleFlash() //코루틴 IEnumerator는 yeild 꼭필요,
    {
        //랜덤으로 텍스처 오프셋 변경
        //Random .Range(정수,정수) Random .Range(1,10)  1~9
        //Random,Range (실수 , 실수)  Random .Range(1.0f,10.0f)  1.0~10.0

        // (0,0), (0.5,0),(0.5,0.5), (0.5,0)
        var offset = new Vector2(Random.Range(0, 2), Random.Range(0, 2)) * 0.5f;
        _muzzleFlash.material.mainTextureOffset = offset; //.mainTextureOffset : 머티리얼의 offset값을 바꿔주는 기능

        //크기 조절
        var scale = Random.Range(1.2f, 2.5f);
        _muzzleFlash.transform.localScale = Vector3.one * scale;
        // 꼭 차일드로컬스케일을 적용해야함

        //화전 각도 설정
        float angle = Random.Range(0, 360);
        _muzzleFlash.transform.localRotation = Quaternion.Euler(0, 0, angle);

        _muzzleFlash.enabled = true; //


        //Waiting
        //yeild retrun 조건 조건을 만족하면제어권을 양보함
        yield return new WaitForSeconds(0.2f);
        _muzzleFlash.enabled = false;
    }
}