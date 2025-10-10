using UnityEngine;

using UnityEngine.InputSystem;

public class CubePhysicsScript : MonoBehaviour
{

    public Transform[] positions;

    public GameObject gunCube;

    public float countdownTime = 2f;
    public float shootForce = 10f;

    public GameObject bullet;



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
       
    }

    // Update is called once per frame
    void Update()
    {
    

        if (countdownTime > 0)
        {
            countdownTime -= Time.deltaTime;
        }
        else
        {
            countdownTime = 2f;
            int randomIndex = Random.Range(0, positions.Length);
            Transform randomPosition = positions[randomIndex];
            GameObject cube = Instantiate(gunCube, randomPosition.position, randomPosition.rotation);
            cube.transform.GetChild(0).gameObject.SetActive(false);
            Rigidbody rb = cube.GetComponent<Rigidbody>();
            rb.AddForce(randomPosition.forward * shootForce, ForceMode.Impulse);
        }
    }

}
