using UnityEngine;

public class SpriteFlipper : MonoBehaviour
{
    private Quaternion _leftRotation;
    private Quaternion _rightRotation;

    private void Start()
    {
        _leftRotation = Quaternion.Euler(0, 0, 0);
        _rightRotation = Quaternion.Euler(0, 180, 0);
    }

    public void FaceLeft() => transform.rotation = _leftRotation;
    public void FaceRight() => transform.rotation = _rightRotation;
}