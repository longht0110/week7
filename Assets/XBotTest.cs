using UnityEngine;
using UnityEngine.InputSystem;

public class XBotTest : MonoBehaviour
{
    private Animator animator;
    private bool isDefeated = false;
    
    void Start()
    {
        // Lấy Animator component từ GameObject
        animator = GetComponent<Animator>();
        
        if (animator == null)
        {
            Debug.LogError("Không tìm thấy Animator component trên GameObject này!");
        }
    }
    
    void Update()
    {
        // Kiểm tra phím E được nhấn
        if (Keyboard.current.eKey.wasPressedThisFrame)
        {
            if (isDefeated)
            {
                // Trigger Taunt animation
                animator.SetTrigger("Taunt");
                isDefeated = false;
                Debug.Log("Taunt animation triggered");
            }
            else
            {
                // Trigger Defeated animation
                animator.SetTrigger("Defeated");
                isDefeated = true;
                Debug.Log("Defeated animation triggered");
            }
        }
    }
}
