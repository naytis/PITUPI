using Unity.Netcode;
using UnityEngine;

public class Movement : NetworkBehaviour
{
    [SerializeField] private float speed = 5f;

    private Rigidbody rb;
    private Vector3 input;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    private void Update()
    {
        if (!IsOwner)
        {
            input = Vector3.zero;
            return;
        }

        input = new Vector3(Input.GetAxisRaw("Horizontal"), 0f, Input.GetAxisRaw("Vertical"));
        input = Vector3.ClampMagnitude(input, 1f);
    }

    private void FixedUpdate()
    {
        // Apply movement in physics step for stable Rigidbody control.
        if (!IsOwner) return;

        rb.MovePosition(rb.position + input * speed * Time.fixedDeltaTime);
    }
}
