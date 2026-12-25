using UnityEngine;

namespace TheLastSignal.Player
{
    public sealed class PlayerAnimationController : MonoBehaviour
    {
        static readonly int Speed = Animator.StringToHash("Speed");
        static readonly int IsCrouching = Animator.StringToHash("IsCrouching");

        [SerializeField] Animator animator;
        [SerializeField] float speedDamping = 0.1f;

        public void Apply(float speed, bool crouching)
        {
            animator.SetFloat(Speed, speed, speedDamping, Time.deltaTime);
            animator.SetBool(IsCrouching, crouching);
        }
    }
}
