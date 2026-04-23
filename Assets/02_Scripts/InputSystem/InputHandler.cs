//전처리기 preprocessor 컴파일 전 처리
// #define INPUTACTION_REF
// #define WRAPPER_CLASS


using UnityEngine;
using UnityEngine.InputSystem;

public class InputHandler : MonoBehaviour
{
#if INPUTACTION_REF
    [Header("InputActionReference")] [SerializeField]
    private InputActionReference _moveAction;


    private void OnEnable()
    {
        //모든 액션은 스타티드 속성이있음,  
        //액션의 페이즈에 따라서 다른 로직을 수행
        _moveAction.action.started += OnMove;
        _moveAction.action.performed += OnMove;
        _moveAction.action.canceled += OnMove;
        //액션을 활성화
        _moveAction.action.Enable();
    }

    private void OnMove(InputAction.CallbackContext ctx) //context => 변수명 ctx
    {
        //페이즈에 따라 다른 로직으로 분기
        switch (ctx.action.phase)
        {
            case InputActionPhase.Started:
                Debug.Log($"OnMove Started: {ctx.started}"); //started 값이 bool 타입으로 넘어옴,
                break;
            case InputActionPhase.Performed:
                Debug.Log($"OnMove Performed: {ctx.ReadValue<Vector2>()}"); //started 값이 bool 타입으로 넘어옴, Vector 2값을 Player Controller로
                break;
            case InputActionPhase.Canceled:
                Debug.Log($"OnMove Canceled: {ctx.canceled}");
                break;
        }
 
    }

    private void OnDisable()
    {
        _moveAction.action.started -= OnMove;
        _moveAction.action.performed -= OnMove;
        _moveAction.action.canceled -= OnMove;
        
        
        //액션 비활성화
        _moveAction.action.Disable();
        
    }
#endif

#if WRAPPER_CLASS

    [SerializeField] private InputEventSO _inputEventSO;
    private InputSystem_Actions _inputSystemActions;

    private void Awake()
    {
        //Wrapper클래스 생성 및 활성화
        _inputSystemActions = new InputSystem_Actions();
        _inputSystemActions.Enable();
    }

    private void OnEnable()
    {
        //이동 액션 바인딩

        _inputSystemActions.Player.Move.performed += OnMove;
        _inputSystemActions.Player.Move.canceled += OnMove;

        //회전 액션 바인딩
        _inputSystemActions.Player.Look.performed += OnLook;
        // _inputSystemActions.Player.Look.canceled += (ctx) => _inputEventSO.RaiseLook(Vector2.zero)d;
    }

    private void OnDisable()
    {
        _inputSystemActions.Player.Move.performed -= OnMove;
        _inputSystemActions.Player.Move.canceled -= OnMove;

        //회전 액션 바인딩
        _inputSystemActions.Player.Look.performed -= OnLook;

        _inputSystemActions.Disable();
    }


    private void OnLook(InputAction.CallbackContext ctx)
    {
        Debug.Log($"OnLook Performed: {ctx.ReadValue<Vector2>()}");
        //이벤트 채널에게 Look이벤트를 발행 요청
        if (ctx.action.phase == InputActionPhase.Performed)
        {
            _inputEventSO.RaiseLook(ctx.ReadValue<Vector2>());
        }
        else if (ctx.action.phase == InputActionPhase.Canceled)
        {
            _inputEventSO.RaiseLook(Vector2.zero);
        }
        _inputEventSO.RaiseLook(ctx.ReadValue<Vector2>());
    }

    private void OnMove(InputAction.CallbackContext ctx)
    {
        Debug.Log($"OnMove Performed: {ctx.ReadValue<Vector2>()}");
        //이벤트 채널에게 Move 이벤트를 발행 요청
        _inputEventSO.RaiseMove(ctx.ReadValue<Vector2>());
    }


#endif
}