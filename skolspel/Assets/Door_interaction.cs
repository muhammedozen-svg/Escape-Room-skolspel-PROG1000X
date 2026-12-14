using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.InputSystem;

public class Door_interaction : MonoBehaviour
{

    [SerializeField] private InputActionReference controls;
    [SerializeField] private LayerMask mask;
    [SerializeField] private Transform button;
    
    [SerializeField] private opencloseDoor door;
    private bool buttonanimation = false;
    private float buttonAnimationStop;
    

    void start()
    {
        
    }
    
    void Update()
    {

        // 0.162f

        bool input = controls.action.WasPressedThisFrame();
        if (input && Physics.Raycast(transform.position, transform.forward, out RaycastHit hit, maxDistance: 3f, mask))
        {
            door.dooropen = true;
            buttonanimation = true;
        }

        if (buttonanimation && buttonAnimationStop < 0.162f)
        {
            button.Translate(0.02f, 0f, 0f);
            buttonAnimationStop += 0.02f;

        }

    }
}
