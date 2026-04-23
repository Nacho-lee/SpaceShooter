using _02_Scripts.ObjectPool;
using UnityEngine;

public class RemoveBullet : MonoBehaviour
{
    private const string TAG_BULLET = "BULLET";

    //스파클 파티클 프리팹 저장할 변수
    [SerializeField] private GameObject _SparkEffect;

    private void OnCollisionEnter(Collision coll)
    {
        if (coll.gameObject.CompareTag(TAG_BULLET))
        {
            // 충돌 정보 추출 
            var cp = coll.GetContact(0);
            //충돌지점이 여러곳이 생길경우,,,충돌콜백함수가 기능할경우 0번쨰 충돌지점     
            var point = cp.point;
            //법선 벡터
            var normal = -1.0f * cp.normal;

            //법선 벡터가 바로 보는 각도 산출 (Quaternion)
            var rot = Quaternion.LookRotation(normal);

            //스파크생성
            var spark = Instantiate(_SparkEffect, point, rot); // 각도 :쿼터니언 타잉의 각도
            Destroy(spark, 0.5f); //지연 삭제,

            //TODO :풀에 환원하는 코드 release
            BulletPool.Instance.Return(coll.gameObject.GetComponent<Bullet>());

            // Destroy(coll.gameObject); //충돌한 게임오브젝트
            // Destroy(this.gameObject); //벽이 삭제 게임오브젝트
        }
    }
}