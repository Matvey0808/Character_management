using System.Threading;
using UnityEngine;

public class HeadBob : MonoBehaviour
{
    public float bobbingSpeed = 10f;
    public float bobbingAmount = 0.1f;
    public MovePlayer movePlayerScript;
    private float _defaultPosition;
    private float _time = 0;

    private void Start()
    {
        _defaultPosition = transform.localPosition.y;
    }

    private void Update()
    {
        if (Mathf.Abs(movePlayerScript.rb.linearVelocity.x) > 0.1f || Mathf.Abs(movePlayerScript.rb.linearVelocity.z) > 0.1f)
        {
            _time += Time.deltaTime * bobbingSpeed;
            transform.localPosition = new Vector3(transform.localPosition.x, _defaultPosition + Mathf.Sin(_time) * bobbingAmount, transform.localPosition.z);
        }
        else
        {
            _time = 0;
            transform.localPosition = Vector3.Lerp(transform.localPosition, new Vector3(transform.localPosition.x, _defaultPosition, transform.localPosition.z), Time.deltaTime * bobbingSpeed);
        }
    }
}
