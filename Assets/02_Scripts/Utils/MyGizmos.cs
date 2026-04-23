using UnityEngine;

public class MyGizmos : MonoBehaviour
{
    public enum DrawType
    {
        Sphere,
        Icon
    }

    [SerializeField] private DrawType _drawType = DrawType.Sphere;
    [SerializeField] private Color _color = Color.red;

    [Range(1f, 5f)] [SerializeField] private float _radius = 1f;


    private void OnDrawGizmos() //유니티가 에디트 상태일때 호출되는 콜백
    {
        //기즈모 색상 설정
        Gizmos.color = _color;
        if (_drawType == DrawType.Sphere)
            //Sphere
            //Sphere
            Gizmos.DrawSphere(transform.position, _radius);
        else
            //아이콘 출력
            Gizmos.DrawIcon(transform.position, "Enemy");
    }
}