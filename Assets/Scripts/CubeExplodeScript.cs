using UnityEngine;

public class CubeExplodeScript : MonoBehaviour{
    
    public void Explode() {
        // Mostrem el model trencat i ocultem el sencer
        transform.GetChild(0).gameObject.SetActive(true);
        transform.GetChild(1).gameObject.SetActive(false);

        // Reproduïm l’animació de trencament
        transform.GetChild(0).GetComponent<Animation>().Play("shatter");

        // Destruïm el cub després d’un temps curt
        Destroy(gameObject, 2f);
    }
    

    private void OnTriggerEnter(Collider other){


        if (other.gameObject.CompareTag("Finish"))
        {
            Destroy(gameObject);
        }
        else{
            Destroy(gameObject);
        }
    }
    

}
