using System;
using UnityEngine;

[CreateAssetMenu(fileName = "HealthEventSO", menuName = "Scriptable Objects/NewScriptableObjectScript")]
public class HealthEventSO : ScriptableObject
{
    //구독자를 저장할 리스너 (델리게이트)
    private event Action<int> listeners;

    //구독자를 추가하는 메서드 : 옵저버측에서 요청하는 메서드 값만저장
    public void Subscribe(Action<int> listener)
    {
        listeners += listener;
    }

    // 구독자 해지 메서드
    public void UnSubscribe(Action<int> listener)
    {
        listeners -= listener;
    }

    // 이벤트 발행 요청 메서드 호출&실행
    public void Raise(int hp)
    {
        listeners?.Invoke(hp);
    }
}