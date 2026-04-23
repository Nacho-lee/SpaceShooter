using System.Collections.Generic;
using UnityEngine;

public class ObjectPool<T> : MonoBehaviour where T : Component //T에 들어있는 컴포넌트만 사용할수 있음
{
    [SerializeField] private T _prefab; //타입 안정함 나중에 결정, monster가 될수도 bullet이 될수도
    [SerializeField] private int _initialSize = 10;

    //큐 자료형 선입선출 FIFO first input first out <==>  스택 자료형 (후입선출 LIFO last input first out )
    private readonly Queue<T> _pool = new();

    public virtual void Awake() //버추얼 뭔지
    {
        //초기 풀 채우기
        for (var i = 0; i < _initialSize; i++)
        {
            //생성
            var obj = Instantiate(_prefab);
            //큐에 넣기 전에 비활성화
            obj.gameObject.SetActive(false); // Awake, OnEnable, OnDisable 만 호출
            //큐에 적제
            _pool.Enqueue(obj);
        }
    }

    public T Get()
    {
        // _pool 갯수가 남아있는지 확인
        if (_pool.Count > 0)
        {
            //풀에서 가져오기
            var obj = _pool.Dequeue();
            //넘겨주기 전에 활성화
            obj.gameObject.SetActive(true);
            return obj;
        }

        // _pool 이 비어있으면 미리 만들어 둔 객체를 다 사용했음
        return Instantiate(_prefab);
    }


    public void Return(T obj)
    {
        //비활성화 시킨 후 재활용처리
        obj.gameObject.SetActive(false);
        _pool.Enqueue(obj);
    }
}