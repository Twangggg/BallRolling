using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float forwardSpeed = 10f;
    private int currentLane = 1;
    private float laneDistance = 2f;
    private Rigidbody rb;

    public int score = 0;
    private bool isGameOver = false;

    // Kiểm tra game đã bắt đầu chưa
    private bool isStarted = false;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.constraints = RigidbodyConstraints.FreezeRotation;

        Debug.Log("Hệ thống vật lý của Player đã được cấu hình xong!");
    }

    void Start()
    {
        isStarted = false;
        score = 0;

        Debug.Log("Trạng thái game được đặt về Chờ đợi Click chuột.");
    }

    // Khi người chơi click chuột vào Quả bóng
    private void OnMouseDown()
    {
        if (!isStarted && !isGameOver)
        {
            isStarted = true;
            Debug.Log("OnMouseDown: Quả bóng bắt đầu lăn!");
        }
    }

    void FixedUpdate()
    {
        if (isGameOver) return;

        if (!isStarted)
        {
            rb.linearVelocity = new Vector3(0f, 0f, 0f);
            return;
        }

        // Cho bóng lao về phía trước
        rb.linearVelocity = new Vector3(rb.linearVelocity.x, 0f, forwardSpeed);

        // Chuyển làn đường 
        float targetX = (currentLane - 1) * laneDistance;
        float newX = Mathf.Lerp(transform.position.x, targetX, Time.fixedDeltaTime * 10f);
        transform.position = new Vector3(newX, transform.position.y, transform.position.z);
    }

    void Update()
    {
        if (!isStarted || isGameOver) return;

        if (Input.GetKeyDown(KeyCode.A) || Input.GetKeyDown(KeyCode.LeftArrow))
        {
            if (currentLane > 0) currentLane--;
        }
        if (Input.GetKeyDown(KeyCode.D) || Input.GetKeyDown(KeyCode.RightArrow))
        {
            if (currentLane < 2) currentLane++;
        }
    }

    // Ăn sao để nhận điểm
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Star"))
        {
            score += 10;
            Destroy(other.gameObject);
            Debug.Log("ĂN SAO! Điểm: " + score);
        }
    }

    // Đụng vào chướng ngại vật
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Obstacle"))
        {
            isGameOver = true;
            forwardSpeed = 0;
            Debug.Log("GAME OVER! Đang thoát game...");

            // THOÁT GAME hoàn toàn
            Application.Quit();

#if UNITY_EDITOR

            UnityEditor.EditorApplication.isPlaying = false;
#endif
        }
    }
}