using UnityEngine;

public class Bullet : MonoBehaviour
{
    [SerializeField] private Rigidbody _rb;
    [SerializeField] private float _force = 1200;
    private TrailRenderer _trail;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody>();
        _trail = GetComponent<TrailRenderer>();
    }

    public void Fire(Vector3 pos, Quaternion rot)
    {
        // transform.position = pos;
        // transform.rotation = rot;
        transform.SetPositionAndRotation(pos, rot);

        //물리 속성 초기화 회전과 직선이동의 속성을 초기화
        _rb.linearVelocity = _rb.angularVelocity = Vector3.zero;
        _rb.rotation = rot;

        //트레일 렌더러 초기화
        _trail.Clear();

        //뉴튼(N)
        _rb.AddRelativeForce(Vector3.forward * _force);
        //GetComponent<Rigidbody>().AddRelativeForce(Vector3.up * _force);
    }
}