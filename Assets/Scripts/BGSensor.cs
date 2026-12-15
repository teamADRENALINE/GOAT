using UnityEngine;

public class BGSensor : MonoBehaviour
{
    [Header("Send Number(UpLeft:0, UpRight:1, DownLeft:2, DownRight:3)")]
    [SerializeField] private int sendNum;

    private BGLoop bGLoop;

    void Start()
    {
        bGLoop = GetComponentInParent<BGLoop>();
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            // Debug.Log("nyonyonyo: " + sendNum);
            bGLoop.SensorNumber(sendNum);
        }
    }
}
