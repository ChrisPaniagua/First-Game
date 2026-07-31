
using UnityEngine;

public class PlayerAttack : MonoBehaviour
{
    [SerializeField] private float attackCooldown;// this line represents how much time is needed to shoot the next shot
    private Animator anim;
    private PlayerMovement playerMovement;
    private float cooldownTimer;

    private void Awake()
    {
        anim = GetComponent<Animator>();
        playerMovement = GetComponent<PlayerMovement>();// both of these lines of code give references to the awake method

    }

    private void Update() // this updates the game everytimes something happens
    {
        if (Input.GetMouseButton(0) && cooldownTimer > attackCooldown)// this asks if the mouse button is pressed the attack will initiate... the cooldown timer variable shows if there was enough time to shoot again
            Attack();

        cooldownTimer += Time.deltaTime; 

    }
    private void Attack() // this is the attack code
    {
        cooldownTimer = 0;  
    }
// 2:11 was where i left off on the video 


}

