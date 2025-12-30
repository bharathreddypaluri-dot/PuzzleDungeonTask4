using UnityEngine;

public class PlayerPull : MonoBehaviour
{
    private PullableBlock currentBlock;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.E) && currentBlock != null)
        {
            currentBlock.StartPull(transform);
        }

        if (Input.GetKeyUp(KeyCode.E) && currentBlock != null)
        {
            currentBlock.StopPull();
        }
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        PullableBlock block = collision.GetComponent<PullableBlock>();
        if (block != null)
        {
            currentBlock = block;
        }
    }

    void OnTriggerExit2D(Collider2D collision)
    {
        PullableBlock block = collision.GetComponent<PullableBlock>();
        if (block != null && block == currentBlock)
        {
            currentBlock.StopPull();
            currentBlock = null;
        }
    }
}

