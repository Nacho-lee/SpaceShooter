using _02_Scripts.Weapon;
using Unity.Cinemachine;
using UnityEngine;

public class Barrel : MonoBehaviour, IDamageable
{
    // [SerializeField] private GameObject _expEffect;
    // [SerializeField] private AudioClip _expSFX;

    private const string TAG_BULLET = "BULLET";

    //변수 타입이 BarrelDataSO
    [SerializeField] private BarrelDataSO _barrelData;
    private AudioSource _audio;

    private int _hitCount;
    private CinemachineImpulseSource _impulseSource;
    private Rigidbody _rb;


// Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        _rb = GetComponent<Rigidbody>();
        _audio = GetComponent<AudioSource>();
        _impulseSource = GetComponent<CinemachineImpulseSource>();
    }

    public void TakeDamage(int damage)
    {
        _hitCount++;
        if (_hitCount == 3) ExpBarrel();
    }


    // private void OnCollisionEnter(Collision coll)
    // {
    //     if (coll.collider.CompareTag(TAG_BULLET))
    //     {
    //         _hitCount++;
    //         if (_hitCount == 3) ExpBarrel();
    //     }
    // }

    private void ExpBarrel()
    {
        //폭발원점
        var expPos = transform.position + Random.insideUnitSphere * 2.0f; //랜덤값으로 


        //주변 배럴에 폭발력 전달
        // 1<<8 레이어를 옆으로 8번 이동한다(bit연산) 1<<8 | 1<<10 도 가능
        // Collider [] barrels = Physics.OverlapSphere(expPos, _barrelData.radius, 1<<8 );
        // Collider [] barrels = Physics.OverlapSphere(expPos, _barrelData.radius, 1<<LayerMask.NameToLayer("Barrel"));
        var barrels = Physics.OverlapSphere(expPos, _barrelData.radius, _barrelData.layerMask);

        // for (int i = 0; i < barrels.Length; i++)
        // {
        //     Collider coll = barrels[i];
        // }
        foreach (var coll in barrels)
        {
            var rb = coll.GetComponent<Rigidbody>();

            // 폭발효과
            // RigidBody.AddExplosionForce(폭발력, 폭발원점, 반경, (계수)위로솟구치는힘)


            rb.mass = 1.0f;
            // _rb.AddExplosionForce(1500f, transform.position, 10.0f, 1000f);
            rb.AddExplosionForce(_barrelData.force
                , expPos
                , _barrelData.radius
                , _barrelData.upwardForce);
        }

        //폭발 파티클 
        var effect = Instantiate(_barrelData.expEffect, transform.position, transform.rotation);

        Destroy(effect, 5.0f);
        _audio.PlayOneShot(_barrelData.expSfx);
        _impulseSource.GenerateImpulse();

        //드럼통 소멸처리
        Destroy(gameObject, 3.0f);
    }
}