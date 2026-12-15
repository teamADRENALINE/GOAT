using System;
using System.Diagnostics;
using Unity.VisualScripting;
using UnityEngine;

public class BGLoop : MonoBehaviour
{
    [SerializeField] private GameObject bgPrefab;

    private BoxCollider2D bgCollider;
    private float bgWidth;
    private float bgHeight;

    void Awake()
    {
        bgCollider = GetComponent<BoxCollider2D>();

        if (bgCollider != null)
        {
            bgWidth = bgCollider.size.x * Mathf.Abs(transform.lossyScale.x);
            bgHeight = bgCollider.size.y * Mathf.Abs(transform.lossyScale.y);
        }
    }

    void OnTriggerStay2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            if (!gameObject.CompareTag("CurrentBG"))
            {
                gameObject.tag = "CurrentBG";
            }
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            if (!bgCollider.OverlapPoint(other.transform.position))
            {
                gameObject.tag = "NotCurrentBG";
            }
        }
    }

    public void SensorNumber(int number)
    {
        Vector3 bgPosition = transform.position; 

        if (number == 0) //左上のセンサー
        {
            // Debug.Log("Heyyy");
            
            SpawnBG(new Vector3(bgPosition.x - bgWidth, bgPosition.y, bgPosition.z)); //左
            SpawnBG(new Vector3(bgPosition.x - bgWidth, bgPosition.y + bgHeight, bgPosition.z)); //左上
            SpawnBG(new Vector3(bgPosition.x, bgPosition.y + bgHeight, bgPosition.z)); //上
        }
        else if (number == 1) //右上のセンサー
        {
            SpawnBG(new Vector3(bgPosition.x + bgWidth, bgPosition.y, bgPosition.z)); //右
            SpawnBG(new Vector3(bgPosition.x + bgWidth, bgPosition.y + bgHeight, bgPosition.z)); //右上
            SpawnBG(new Vector3(bgPosition.x, bgPosition.y + bgHeight, bgPosition.z)); //上
        }
        else if (number == 2) //左下のセンサー
        {
            SpawnBG(new Vector3(bgPosition.x - bgWidth, bgPosition.y, bgPosition.z)); //左
            SpawnBG(new Vector3(bgPosition.x - bgWidth, bgPosition.y - bgHeight, bgPosition.z)); //左下
            SpawnBG(new Vector3(bgPosition.x, bgPosition.y - bgHeight, bgPosition.z)); //下
        }
        else if (number == 3) //右下のセンサー
        {
            SpawnBG(new Vector3(bgPosition.x + bgWidth, bgPosition.y, bgPosition.z)); //右
            SpawnBG(new Vector3(bgPosition.x + bgWidth, bgPosition.y - bgHeight, bgPosition.z)); //右下
            SpawnBG(new Vector3(bgPosition.x, bgPosition.y - bgHeight, bgPosition.z)); //下
        }
    }

    // foreach:配列の中身をひとつずつ取り出し何らかの処理を繰り返すforの亜種みたいな関数
    private void SpawnBG(Vector3 targetPosition)
    {
        float checkRadius = Mathf.Min(bgWidth, bgHeight) * 0.4f;
        BGLoop[] allBGs = FindObjectsByType<BGLoop>();

        foreach (BGLoop bg in allBGs)
        {
            if (Vector2.Distance(bg.transform.position, targetPosition) < checkRadius)
            {
                return; //すでにBGLoop.csのスクリプトを持った背景がある場合処理キャンセル界隈
            }
        }

        GameObject newBG = Instantiate(bgPrefab, targetPosition, transform.rotation, transform.parent);
        newBG.name = bgPrefab.name;
        newBG.tag = "NotCurrentBG";
    }

    // cam.orthographicSize:画面の中心から上端までの距離(＝半分)
    void LateUpdate()
    {
        if (gameObject.CompareTag("CurrentBG")) return;
        Camera cam = Camera.main;
        
        float camHalfHeight = cam.orthographicSize;
        float camHalfWidth = camHalfHeight * cam.aspect; //半高さ*アスペクト比＝半幅

        //これくらい離れると背景消すっていうライン
        float limitX = camHalfWidth + (bgWidth * 0.5f) + 20f;
        float limitY = camHalfHeight + (bgHeight * 0.5f) + 20f;

        //カメラと背景の実際の距離
        float diffX = Mathf.Abs(cam.transform.position.x - transform.position.x);
        float diffY = Mathf.Abs(cam.transform.position.y - transform.position.y);

        if (diffX > limitX || diffY > limitY)
        {
            Destroy(gameObject);
        }
    }
}

