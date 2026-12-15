using System;
using UnityEngine;

public class BGParallax : MonoBehaviour
{
    [Header("Main Camera")]
    [SerializeField] private Transform cameraTransform;

    [Header("Parallax")]
    [Range(0f, 1f)]
    [SerializeField] private float parallax_x = 0.5f;
    [Range(0f, 1f)]
    [SerializeField] private float parallax_y = 0.5f;

    private Vector3 lastCamPositon;

    void Start()
    {
        if (cameraTransform == null)
        {
            cameraTransform = Camera.main.transform;
            lastCamPositon = cameraTransform.position;
        }
    }

    void LateUpdate()
    {
    // 背景を動かす
        Vector3 deltaCamMove = cameraTransform.position - lastCamPositon;

        transform.position = transform.position + new Vector3(deltaCamMove.x * parallax_x, deltaCamMove.y * parallax_y, 0f);
        lastCamPositon = cameraTransform.position;
    }
}
