using UnityEngine;

public class ArmController : MonoBehaviour
{
    public float speed = 50f;
    public float minAngle = -30f;
    public float maxAngle = 60f;
    private bool movingUp = true;

    void Update()
    {
        float angle = transform.localEulerAngles.z;
        if (angle > 180) angle -= 360;

        if (movingUp)
        {
            transform.Rotate(Vector3.forward * speed * Time.deltaTime);
            if (angle >= maxAngle) movingUp = false;
        }
        else
        {
            transform.Rotate(Vector3.back * speed * Time.deltaTime);
            if (angle <= minAngle) movingUp = true;
        }
    }
}
