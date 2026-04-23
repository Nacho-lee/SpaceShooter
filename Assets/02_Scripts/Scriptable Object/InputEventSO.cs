using System;
using UnityEngine;

[CreateAssetMenu(fileName = "InputEventSO", menuName = "Scriptable Objects/InputEventSO")]
public class InputEventSO : ScriptableObject
{
    //리스너 정의
    private event Action<Vector2> onMove;
    private event Action<Vector2> onLook;

    /*
     *람다식 Lamda expression : 익명함수, 간단한 문법함수를 표현하는 방법
     * 람다식 문법:
     * -파라메터가 있는 경우 : (파라메터) =>  {함수의 로직} => goes to,Lamda
     * -파라메터가 없는 경우 : () => {함수 로직}
     *
     *Action <int> onDamage += 함수 ;
     *
     *
     */

    //Move 구독해지 처리
    public void SubscribeMove(Action<Vector2> listener)
    {
        onMove += listener;
    }

    public void UnsubscribeLook(Action<Vector2> listener)
    {
        onLook -= listener;
    }

    //Move-Raise 처리
    public void RaiseMove(Vector2 value)
    {
        onMove?.Invoke(value);
    }

    //Look 구독해지 처리
    public void SubscribeLook(Action<Vector2> listener)
    {
        onLook += listener;
    }

    public void UnsubscribeMove(Action<Vector2> listener)
    {
        onMove -= listener;
    }

    //Look-Raise 처리
    public void RaiseLook(Vector2 value)
    {
        onLook?.Invoke(value);
    }
}