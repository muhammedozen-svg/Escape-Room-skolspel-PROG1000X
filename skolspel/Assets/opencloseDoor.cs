using UnityEngine;

public class opencloseDoor : MonoBehaviour
{
    public bool dooropen = false;
    [SerializeField] float doorswingspeed;
    void Update()
    {
        
        Vector3 doorrotation = new Vector3(0f, doorswingspeed, 0f);

        transform.rotation = Quaternion.Euler(0f, 270f, 0f);
    }
}
