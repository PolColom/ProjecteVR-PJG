using UnityEngine;

using UnityEngine.InputSystem;

public class CubePhysicsScript : MonoBehaviour{

    public Transform[] positions;

    public GameObject gunCube;

    public float countdownTime = 2f;
    public float shootForce = 10f;

    public int puntuation = 0;


    void Start(){
       PlayerPrefs.SetInt("puntuacio", 0);
    }

    void Update(){
        if (countdownTime > 0){
            countdownTime -= Time.deltaTime;
        }
        else{
            countdownTime = 2f;
            int randomIndex = Random.Range(0, positions.Length);
            Transform randomPosition = positions[randomIndex];
            GameObject cube = Instantiate(gunCube, randomPosition.position, randomPosition.rotation);
            cube.transform.GetChild(0).gameObject.SetActive(false);
            Rigidbody rb = cube.GetComponent<Rigidbody>();
            rb.AddForce(randomPosition.forward * shootForce, ForceMode.Impulse);
        }
    }
    //detect collision from bullet to cube
}


<script> document.addEventListener("DOMContentLoaded", function() { // 🔧 CONFIGURACIÓ -------------------------------------------- const IMAGES = [ "https://upload.wikimedia.org/wikipedia/commons/thumb/b/b8/2021_Facebook_icon.svg/2048px-2021_Facebook_icon.svg.png", "https://upload.wikimedia.org/wikipedia/commons/thumb/0/09/YouTube_full-color_icon_%282017%29.svg/2560px-YouTube_full-color_icon_%282017%29.svg.png", "https://upload.wikimedia.org/wikipedia/commons/thumb/8/81/LinkedIn_icon.svg/1024px-LinkedIn_icon.svg.png", "https://upload.wikimedia.org/wikipedia/commons/thumb/9/95/Instagram_logo_2022.svg/1000px-Instagram_logo_2022.svg.png", "https://upload.wikimedia.org/wikipedia/commons/thumb/0/05/Meta_Platforms_Inc._logo_%28cropped%29.svg/2560px-Meta_Platforms_Inc._logo_%28cropped%29.svg.png", "https://www.pngmart.com/files/23/Shopify-Logo-PNG-HD.png", "https://pngimg.com/d/wordpress_PNG72.png", "https://static.vecteezy.com/system/resources/previews/042/712/671/non_2x/google-ads-icon-logo-symbol-free-png.png", "https://static.vecteezy.com/system/resources/previews/022/227/364/non_2x/openai-chatgpt-logo-icon-free-png.png", "https://ghlbuilds.com/wp-content/uploads/2025/09/677b9e2ab0a11fd516c77a05.svg" ]; // Radi mínim i màxim de les òrbites (px) const MIN_RADIUS = 100; const MAX_RADIUS = 550; // Contenidor principal const container = document.createElement('div'); container.className = 'orbit-container'; container.innerHTML = <div class="center"></div>; document.body.appendChild(container); // Crear planetes IMAGES.forEach((url, index) => { const planet = document.createElement('img'); planet.src = url; planet.className = 'orbit planet' + (index + 1); planet.style.setProperty('--radius', ${MIN_RADIUS + index * ((MAX_RADIUS - MIN_RADIUS) / IMAGES.length)}px); planet.style.animationDuration = ${25 + index * 4}s; container.appendChild(planet); }); // Injectar CSS directament al <head> const style = document.createElement('style'); style.textContent = .orbit-container { position: relative; width: 100vw; height: 100vh; display: flex; justify-content: center; align-items: center; overflow: hidden; background: radial-gradient(circle at center, #0b0b0f 60%, #000); } .center { width: 40px; height: 40px; background: radial-gradient(circle, #ffd700, #ff9900); border-radius: 50%; z-index: 10; } .orbit { position: absolute; top: 50%; left: 50%; width: 60px; height: 60px; transform-origin: center center; animation: spin 40s linear infinite; border-radius: 50%; object-fit: contain; filter: drop-shadow(0 0 10px rgba(255,255,255,0.2)); } @keyframes spin { from { transform: rotate(0deg) translateX(var(--radius)) rotate(0deg); } to { transform: rotate(360deg) translateX(var(--radius)) rotate(-360deg); } } ; document.head.appendChild(style); }); </script>