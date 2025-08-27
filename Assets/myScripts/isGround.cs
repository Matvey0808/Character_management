using UnityEngine;

public class isGround : MonoBehaviour
{
    public bool Grounds { get; private set; }
    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            Grounds = true;
        }
    }

    void OnCollisionExit(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            Grounds = false;
        }
    }
}
