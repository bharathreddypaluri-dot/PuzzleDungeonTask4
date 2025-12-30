using UnityEngine;

public class Block1 : MonoBehaviour
{
 Vector3 StartPos;

  void Start()
    {
        StartPos = gameObject.transform.position;
    }

    public void Reset()
    {
        gameObject.transform.position = StartPos;
    }
}
