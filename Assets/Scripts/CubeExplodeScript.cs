using UnityEngine;

public class CubeExplodeScript : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }

    private void OnTriggerEnter(Collider other)
    {
        transform.GetChild(0).gameObject.SetActive(true);
        transform.GetChild(1).gameObject.SetActive(false);
        if (other.gameObject.CompareTag("Finish"))
        {
            Destroy(gameObject);
        }
        else
        {
            transform.GetChild(0).GetComponent<Animation>().Play("shatter");
        }
    }
    

}
