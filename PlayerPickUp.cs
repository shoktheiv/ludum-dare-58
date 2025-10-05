
using UnityEngine;
using UnityEngine.UI;

public class PlayerPickUp : MonoBehaviour
{
    private Transform pickedUpTrash;
    private bool pickedUp = false;
    
    public float throwForce = 20f;
    private float changedThrowForce;
    public Transform hand;
    public AudioClip throwSFX;
    
    [Header("Trajectory")]
    public LineRenderer lineRenderer;
    public int linePoints = 175;
    public float timeIntervalInPoints = 0.01f;
    public LayerMask trajectoryHittable;
    public RectTransform collisionRect;


    private void OnTriggerEnter(Collider other)
    {
        if(other.gameObject.layer == LayerMask.NameToLayer("Trash"))
        {
            pickedUpTrash = other.transform;
            pickedUp = true;
            MoveCamera.instance.setTrash(true);
            other.transform.parent = hand;
            other.transform.localPosition = Vector3.zero;
            changedThrowForce = throwForce;

            other.GetComponent<MeshRenderer>().material = GameManager.instance.trashNormalMaterial;
            
            
            lineRenderer.gameObject.SetActive(true);
            collisionRect.gameObject.SetActive(true);
        }
    }

    private void Update()
    {
        if (pickedUpTrash != null)
        {
            if (Input.GetButton("Fire1"))
            {
                Throw();
            }
            
            changedThrowForce += Input.mouseScrollDelta.y * 2f;

            DrawTrajectory();
        }

    }

    private void Throw()
    {
        AudioManager.PlaySound(throwSFX);
        pickedUpTrash.GetComponent<ScoreCalc>().setStartPos(transform.position);
        pickedUpTrash.parent = null;
        pickedUpTrash.gameObject.layer = LayerMask.NameToLayer("ThrownTrash");
        pickedUpTrash.position = hand.position;
        Rigidbody rb = pickedUpTrash.GetComponent<Rigidbody>();
        rb.AddForce(MoveCamera.instance.transform.forward * changedThrowForce, ForceMode.Impulse);
        rb.useGravity = true;
        pickedUpTrash.GetComponent<SphereCollider>().isTrigger = false;
        pickedUpTrash = null;
        changedThrowForce = throwForce;
        lineRenderer.gameObject.SetActive(false);
        collisionRect.gameObject.SetActive(false);
    }

    
    private void DrawTrajectory()
    {
        if(pickedUpTrash == null) return;
        Vector3 origin = hand.position;
        Vector3 startVelocity = changedThrowForce * MoveCamera.instance.transform.forward;
        lineRenderer.positionCount = linePoints;
        float time = 0;
        Vector3 previousPoint = origin;
        for (int i = 0; i < linePoints; i++)
        {
            var x = (startVelocity.x * time) + (Physics.gravity.x / 2 * time * time);
            var y = (startVelocity.y * time) + (Physics.gravity.y / 2 * time * time);
            var z = (startVelocity.z * time) + (Physics.gravity.z / 2 * time * time);

            Vector3 point = origin + new Vector3(x, y, z);
            if (i > 0)
            {
                Vector3 direction = point - previousPoint;
                float distance = direction.magnitude;
                Physics.Raycast(previousPoint, direction.normalized, out RaycastHit hit, distance, trajectoryHittable);
                if (distance > 0.001f && hit.collider)
                {
                    lineRenderer.positionCount = i + 1;
                    lineRenderer.SetPosition(i, hit.point);
                    
                    // Position the collision rect at the collision point
                    collisionRect.gameObject.SetActive(true);
                    collisionRect.position = hit.point + hit.normal * 0.05f;
                    
                    // Make it parallel to the surface by aligning it with the surface normal
                    collisionRect.rotation = Quaternion.LookRotation(hit.normal);
                    
                    break;
                }else if (!hit.collider)
                {
                    collisionRect.gameObject.SetActive(false);
                }

            }
            lineRenderer.SetPosition(i, point);
            time += timeIntervalInPoints;
            previousPoint = point;
        }

    }

}
