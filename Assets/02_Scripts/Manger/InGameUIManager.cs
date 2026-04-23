using UnityEngine;
using UnityEngine.UI;

public class InGameUIManager : MonoBehaviour
{
    [SerializeField] private Image _hpBar;
    [SerializeField] private HealthEventSO _healthEventSo;

    private void OnEnable()
    {
        _healthEventSo.Subscribe(OnHpChanged);
    }

    private void OnDisable()
    {
        _healthEventSo.UnSubscribe(OnHpChanged);
    }


    //주인공 피격시 발행되는 이벤트를 수신받았을 때, 호출(연결) 할 메서드 선언
    private void OnHpChanged(int hp)
    {
        _hpBar.fillAmount = hp / 100f;
    }
}