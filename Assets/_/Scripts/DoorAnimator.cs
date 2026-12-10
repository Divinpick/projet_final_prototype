using UnityEngine;

public class DoorAnimator : MonoBehaviour
{
    public Animator animator;
    public string triggerName = "Open";

    public void OpenDoor()
    {
        animator.SetTrigger(triggerName);
    }
}