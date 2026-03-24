using UnityEngine;

public class UpDown : MonoBehaviour
{
    [Header("Cài đặt chuyển động")]
    public float amplitude = 1f;   // biên độ (cao bao nhiêu)
    public float speed = 2f;       // tốc độ lên xuống

    private Vector3 startPos;

    void Start()
    {
        startPos = transform.localPosition; // lưu vị trí ban đầu
    }

    void Update()
    {
        // Dùng hàm sin để tạo chuyển động mượt
        float newY = startPos.y + Mathf.Sin(Time.time * speed) * amplitude;
        transform.localPosition = new Vector3(startPos.x, newY, startPos.z);
    }
}
