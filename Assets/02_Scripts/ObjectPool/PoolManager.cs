using System;
using UnityEngine;
using UnityEngine.Pool;
using Object = UnityEngine.Object;


public class PoolManager<T> : IDisposable where T : MonoBehaviour
{
    //풀변수 선언
    private readonly IObjectPool<T> _pool; //constant 


    private bool _isDisposed; //메모리해제여부 <summary>

    //생성자 선언
    public PoolManager(T prefab, int defaultCapacity = 5, int maxSize = 10)
    {
        //풀 초기화
        _pool = new UnityEngine.Pool.ObjectPool<T>
        (
            () => Object.Instantiate(prefab), //풀에서 사용가능한 오브젝트가  없으면 호출 리턴타입이 있는 델리게이트 
            obj => obj.gameObject.SetActive(true), //풀에서 오브젝트 꺼낼때 호출
            obj => obj.gameObject.SetActive(false), // 풀에 환원될때 호출
            obj => Object.Destroy(obj.gameObject),
            true, //같은 오브젝트를 중복 반납여부확인
            defaultCapacity, //초기생성 
            maxSize
        );
    }

    public void Dispose()
    {
        if (_isDisposed) return;

        _pool.Clear();
        _isDisposed = true;
    }

    //  외부에서 접근할 메서드 
    //  풀에서 가져오기
    public T Get()
    {
        return _pool.Get();
    }

    //  객체 반납
    public void Release(T obj)
    {
        _pool.Release(obj);
    }
}