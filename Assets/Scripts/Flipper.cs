using UnityEngine;

public class Flipper : MonoBehaviour
{
    private readonly Vector3 facingRight = new Vector3(1, 1, 1);
    private readonly Vector3 facingLeft = new Vector3(-1, 1, 1);

    public void CheckAndFlip(float direction)
    {
        if (direction > 0)
        {
            transform.localScale = facingRight;
        }
        else if (direction < 0)
        {
            transform.localScale = facingLeft;
        }
    }
}