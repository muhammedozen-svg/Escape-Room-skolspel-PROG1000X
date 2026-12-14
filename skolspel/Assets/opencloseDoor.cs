using UnityEngine;

public class opencloseDoor : MonoBehaviour
{
    public bool dooropen = false;
    [SerializeField] float rotationspeed;

    Vector3 swing = new Vector3(0f, 0f, 0f);
    void Update()
    {
        // 270f
        if (dooropen && transform.rotation != Quaternion.Euler(0f, -90f, 0f))
        {
            Debug.Log ("not it");
            swing.y += -2;
            transform.rotation = Quaternion.Euler(swing);
        }
    }
}
