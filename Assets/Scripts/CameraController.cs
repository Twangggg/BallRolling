using UnityEngine;

public class CameraController : MonoBehaviour
{
    public Transform playerTransform; 
    private Vector3 offset;          

    void Start()
    {
        // Tự động tính toán khoảng cách ban đầu giữa Camera và Player khi vừa bấm Play
        offset = transform.position - playerTransform.position;
    }

    // Dùng LateUpdate để Camera di chuyển SAU KHI Player đã di chuyển ở Update, giúp chống giật hình
    void LateUpdate()
    {
        // Tính toán vị trí mới
        Vector3 newPosition = new Vector3(transform.position.x, transform.position.y, playerTransform.position.z + offset.z);

        // Cập nhật vị trí cho Camera
        transform.position = newPosition;
    }
}