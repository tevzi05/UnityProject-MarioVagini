using UnityEngine;

public class PlayerVisual : MonoBehaviour
{
    private Animator animator;

    private const string IS_RUNNING = "IsRunning";
    private const string IS_JUMPING = "IsJumping";

    private void Awake()
    {
        animator = GetComponent<Animator>();
    }

    private void Update()
    {
        animator.SetBool(IS_RUNNING, Mario.Instance.IsRunning()); //анимация бега
        animator.SetBool(IS_JUMPING, Mario.Instance.IsJumping()); //анимация прыжка
    }
}
