using UnityEngine;

public class CharacterController : MonoBehaviour
{
    [SerializeField] private Animator _animator;

    private AnimatorStateInfo _currentState;
    private int _step = 0;

    void Update()
    {
        _currentState = _animator.GetCurrentAnimatorStateInfo(0);

        if (_animator.IsInTransition(0)) return;

        if (_currentState.normalizedTime >= 1f)
        {
            if (_step == 0 && !_currentState.IsName("HavingFun"))
            {
                _animator.SetTrigger("HavingFun");
                _step = 1;
            }

            if(_step == 1 && !_currentState.IsName("Shoot"))
            {
                _animator.SetTrigger("Shoot");
                _step = 2;
            }
        }
    }

   
}
