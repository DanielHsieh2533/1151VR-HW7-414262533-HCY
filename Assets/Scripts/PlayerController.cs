using System;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("移動參數")]
    [SerializeField] private float moveSpeed = 8f;
    [SerializeField] private float boundX = 7.5f;

    public event Action<int> OnCoinCaught;

    void Update()
    {
        float inputX = Input.GetAxis("Horizontal");
        Vector3 position = transform.position;
        position.x += inputX * moveSpeed * Time.deltaTime;
        position.x = Mathf.Clamp(position.x, -boundX, boundX);
        transform.position = position;
    }


    public void CatchCoin(int value)
    {
        OnCoinCaught?.Invoke(value);
    }
}