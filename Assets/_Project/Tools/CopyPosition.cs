using UnityEngine;

public class CopyPosition : MonoBehaviour
{
    public Transform target;
    void Update()
    {
        if(target != null)
            transform.position = target.position;
    }
}
