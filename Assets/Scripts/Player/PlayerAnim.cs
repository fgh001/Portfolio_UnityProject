using Game;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Game
{
    public class PlayerAnim : MonoBehaviour
    {
        private Animator animator;
        private Player player;

        private int idleHash;
        private int fallHash;
        private int walkHash;
        private int jumpHash;
        private int climbUpHash;

        private void Awake()
        {
            animator = GetComponent<Animator>();
            player = GetComponentInParent<Player>(true);
        }

        private void Start()
        {
            idleHash = Animator.StringToHash("Idle");
            fallHash = Animator.StringToHash("Fall");
            walkHash = Animator.StringToHash("Walk");
            jumpHash = Animator.StringToHash("Jump");
            climbUpHash = Animator.StringToHash("ClimbUp");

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
                case "ClimbUp":
                    hash = climbUpHash;
                    break;
            }

            if(hash != -1) animator.CrossFadeInFixedTime(name, 0.25f, 0);
        }
    }
}
