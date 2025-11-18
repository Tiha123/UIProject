using UnityEngine;
using UnityEngine.InputSystem;

public class MouseManager : MonoBehaviour
{
    public InputActionReference clickAction;
    public ParticleSystem particle;
    
    private Mouse currentMouse;
    
    private void Awake()
    {
        currentMouse = Mouse.current;
    }

    private void OnClickAction(InputAction.CallbackContext context)
    {
        if (particle.isPlaying)
        {
            particle.Stop();
        }
        particle.transform.position = currentMouse.position.ReadValue();
        particle.Play();
    }
}
