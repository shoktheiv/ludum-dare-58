using System;
using UnityEngine;

public class MoveCamera : MonoBehaviour {

    public Transform player;
    private bool hasTrash;
    public Transform hand;
    private Vector3 localHandPos;
    private float a;
    
    // Walking animation settings
    public float walkBobSpeed = 10f;
    public float walkBobAmount = 0.05f;
    public float smoothSpeed = 5f; // Smoothing factor
    
    private Vector3 targetHandPos;
    
    public static MoveCamera instance;
    

    private void Awake()
    {
        instance = this;
        localHandPos = hand.localPosition;
        targetHandPos = localHandPos;
    }

    void Update() {
        transform.position = player.transform.position;
        
        if (hasTrash && PlayerMovement.instance.isWalking()) {
            // Smooth acceleration of bob speed
            a += Time.deltaTime * walkBobSpeed;
            
            // Calculate target position with sine wave
            float bobOffset = Mathf.Sin(a) * walkBobAmount;
            targetHandPos = localHandPos + new Vector3(0, bobOffset, 0);
        }
        else {
            // Smoothly return to original position when not walking
            a = 0;
            targetHandPos = localHandPos;
        }
        
        // Smoothly interpolate to target position
        hand.localPosition = Vector3.Lerp(hand.localPosition, targetHandPos, Time.deltaTime * smoothSpeed);
    }
    
    public void setTrash(bool hasTrash) {
        this.hasTrash = hasTrash;
        if (hasTrash) {
            a = 0;
        }
    }

    
}