using UnityEngine;

public class Bullet : MonoBehaviour
{
    [Header("***Effect Setting***")]
    public GameObject hitEffectPrehub;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        MakeRaycast();
    }

    public void MakeRaycast()
    {
        Vector3 rayPoint = transform.position;
        Vector3 rayDirection = GetComponent<Rigidbody>().linearVelocity;
        Vector3 nextPosition = GetComponent<Rigidbody>().linearVelocity + transform.position;
        float rayDistance = Vector3.Distance(transform.position, nextPosition) * Time.fixedDeltaTime;
        bool isHit = Physics.Raycast(rayPoint, -rayDirection, out var hit, rayDistance);
        if (isHit == true)
        {
            if(hit.transform.tag == "Enemy")
            {
                transform.position = hit.transform.position;
            }
            
        }
        Debug.DrawRay(rayPoint,rayDirection.normalized * -rayDistance, Color.red);
    }
    private void OnTriggerEnter(Collider collision)
    {
        if(collision.transform. tag == "Enemy")
        {
            Debug.Log($"[Bullet.cs]ìGÇ∆è’ìÀÇµÇ‹ÇµÇΩ");

            GameObject effect = Instantiate(hitEffectPrehub, transform.position, Quaternion.identity);
            Destroy(effect, 1f);

            Destroy(gameObject);
            Destroy(collision.gameObject);
        }
    }
}
