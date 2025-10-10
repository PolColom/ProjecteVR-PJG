using UnityEngine;

public class Pistola : MonoBehaviour
{
    [SerializeField] private CubeExplodeScript testCube; // <-- es pot assignar des de l'inspector
    public Rigidbody body;

    public Transform barrelTip;
    public float hitPower = 1;
    public float recoilPower = 1;
    public float range = 100;
    public LayerMask layer;
    public AudioClip shootSound;
    public float shootVolume = 1f;

    private void Start()
    {
        if (body == null)
            body = GetComponent<Rigidbody>();
    }

    public void Shoot()
    {
        if (shootSound)
            AudioSource.PlayClipAtPoint(shootSound, transform.position, shootVolume);

        RaycastHit hit;
        if (Physics.Raycast(barrelTip.position, barrelTip.forward, out hit, range, layer))
        {
            Debug.DrawRay(barrelTip.position, (hit.point - barrelTip.position), Color.green, 5);

            var hitBody = hit.transform.GetComponent<Rigidbody>();
            var cube = hit.transform.GetComponent<CubeExplodeScript>();

            if (cube != null)
            {
                cube.Explode();
            }

            if (hitBody != null)
            {
                hitBody.AddForceAtPosition(
                    (hit.point - barrelTip.position).normalized * hitPower * 10,
                    hit.point,
                    ForceMode.Impulse
                );
            }
        }
    }
}
