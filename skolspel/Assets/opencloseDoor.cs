using UnityEngine;

public class opencloseDoor : MonoBehaviour
{
    public bool dooropen = false;

    Vector3 swing = new Vector3(0f, 0f, 0f);
    void Update()
    {
        if (dooropen && transform.rotation != Quaternion.Euler(0f, -90f, 0f))
        {
            Debug.Log (swing.y);
            swing.y += -2;
            transform.rotation = Quaternion.Euler(swing);
        }
    }
}
