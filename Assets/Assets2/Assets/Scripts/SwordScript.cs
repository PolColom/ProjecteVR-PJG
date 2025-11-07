using UnityEngine;
using EzySlice;

public class SwordScript : MonoBehaviour
{
    [Header("Slice Settings")]
    public Material crossSectionMaterial; // Material per la secció tallada
    public float slicedObjectLifetime = 2f; // Temps abans de destruir les parts
    public float separationForce = 3f; // Força per separar les parts

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Espasa") || other.gameObject.name.Contains("Sword"))
        {
            SliceCube(other.transform);

            int puntuacioActual = PlayerPrefs.GetInt("puntuacio", 0);
            puntuacioActual += 10;
            PlayerPrefs.SetInt("puntuacio", puntuacioActual);
            print("Cub tallat! Puntuació: " + puntuacioActual);
        }
    }

    void SliceCube(Transform sword)
    {
        Vector3 planePosition = sword.position;
        Vector3 planeNormal = sword.up; 

        SlicedHull hull = gameObject.Slice(planePosition, planeNormal);

        if (hull != null)
        {
            GameObject upperHull = hull.CreateUpperHull(gameObject, crossSectionMaterial);
            SetupSlicedObject(upperHull);

            GameObject lowerHull = hull.CreateLowerHull(gameObject, crossSectionMaterial);
            SetupSlicedObject(lowerHull);

            Destroy(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void SetupSlicedObject(GameObject slicedObject)
    {
        Rigidbody originalRb = GetComponent<Rigidbody>();
        Rigidbody rb = slicedObject.AddComponent<Rigidbody>();

        if (originalRb != null)
        {
            rb.linearVelocity = originalRb.linearVelocity;
            rb.angularVelocity = originalRb.angularVelocity;
        }

        rb.interpolation = RigidbodyInterpolation.Interpolate;

        Vector3 randomDirection = new Vector3(
            Random.Range(-1f, 1f),
            Random.Range(0.5f, 1f),
            Random.Range(-1f, 1f)
        );
        rb.AddForce(randomDirection * separationForce, ForceMode.Impulse);
        rb.AddTorque(Random.insideUnitSphere * 2f, ForceMode.Impulse);

        MeshCollider collider = slicedObject.AddComponent<MeshCollider>();
        collider.convex = true;

        Destroy(slicedObject, slicedObjectLifetime);
    }
}