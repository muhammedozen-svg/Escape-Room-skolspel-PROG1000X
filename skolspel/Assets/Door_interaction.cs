using UnityEngine;
using UnityEngine.InputSystem;

public class Door_interaction : MonoBehaviour
{

    [SerializeField] private InputActionReference controls;
    [SerializeField] private LayerMask mask;
    [SerializeField] private Transform button;
    [SerializeField] private Transform door;

    void start()
    {

    }
    
    void Update()
    {
        bool dooropen;

        Vector3 buttonmove = new Vector3(0.161f, 0f, 0f);

        bool input = controls.action.WasPressedThisFrame();
        if (input && Physics.Raycast(transform.position, transform.forward, out RaycastHit hit, maxDistance: 3f, mask))
        {
            button.position += (buttonmove);
            Debug.Log("Träff");
            door.rotation = Quaternion.Euler(0f, 270f, 0f);

        }

    }
}
