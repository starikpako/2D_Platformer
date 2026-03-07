using UnityEngine;

public class Flipper : MonoBehaviour
{
    private bool _isFacingRight = true;

    public void Flip(float direction)
    {
        if (direction > 0 && !_isFacingRight || direction < 0 && _isFacingRight)
        {
            _isFacingRight = !_isFacingRight;
            Vector3 scaler = transform.localScale;
            scaler.x *= -1;
            transform.localScale = scaler;
        }
    }
}