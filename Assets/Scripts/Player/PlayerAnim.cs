using Game.Player.Control;
using UnityEngine;

namespace Game
{
    public class PlayerAnim : MonoBehaviour
    {
        private Animator animator;
        private PlayerController player;

        private int idleHash;
        private int fallHash;
        private int walkHash;
        private int jumpHash;
        private int climbUp1mHash;

        private void Awake()
        {
            animator = GetComponent<Animator>();
            player = GetComponentInParent<PlayerController>(true);
        }

        private void Start()
        {
            idleHash = Animator.StringToHash("Idle");
            fallHash = Animator.StringToHash("Fall");
            walkHash = Animator.StringToHash("Walk");
            jumpHash = Animator.StringToHash("Jump");
            climbUp1mHash = Animator.StringToHash("ClimbUp");

            player.OnStateChange += StateChange;
        }

        private void OnDestroy()
        {
            if(player != null) player.OnStateChange -= StateChange;
        }

        private void StateChange(string name)
        {
            int hash = -1;
            switch (name)
            {
                case "Idle":
                    hash = idleHash;
                    break;
                case "Jump":
                    hash = jumpHash;
                    break;
                case "Walk":
                    hash = walkHash;
                    break;
                case "ClimbUp1m":
                    hash = climbUp1mHash;
                    break;
            }

            if(hash != -1) animator.CrossFadeInFixedTime(name, 0.25f, 0);
        }
    }
}
