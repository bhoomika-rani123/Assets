using UnityEngine;

public class MobileButtonActions : MonoBehaviour
{
    public PlayerController player;

    public void JumpButton()
    {
        if (player != null)
            player.Jump();
    }
}