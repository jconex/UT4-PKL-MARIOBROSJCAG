using System.Collections;
using System.Drawing;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerController : MonoBehaviour
{
    [SerializeField]
    float  motionVelocity = 1f,fuerzaSalto = 10f, lengthLine = 0.02f, offsetRaycast = 0.01f;
    [SerializeField] ParticleSystem jumpParticles;
    
    private int stars,coins, points;
    Vector3 puntoReaparicion;
    TMP_Text txtHUD; //Head up display
        bool saltar = true;
        bool takecoin, takestar;
        public Animator animator;
    
    void Setup()
    {
        animator.SetBool("jumping", false);
        animator.SetBool("running", false);
    }
    
    // Update is called once per frame
    void Update()
    {
        if (transform.position.y < -3f)
        {
            transform.position = puntoReaparicion;
        }
        
        float xMotion = Input.GetAxisRaw("Horizontal");

        if (xMotion == 0 ) animator.SetBool("running", false);
        else animator.SetBool("running", true);

        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        if (xMotion < 0) sr.flipX = true;
        else if (xMotion > 0) sr.flipX = false;

            Rigidbody2D rb = GetComponent<Rigidbody2D>();
            Vector2 speedVector = new(xMotion * motionVelocity, rb.linearVelocityY);
            GetComponent<Rigidbody2D>().linearVelocity = speedVector;
        
        if (Input.GetKeyDown(KeyCode.M))
            SceneManager.LoadScene("WorldMap",LoadSceneMode.Additive);  
        if (Input.GetKeyDown(KeyCode.Escape))
            SceneManager.UnloadSceneAsync("WorldMap"); 

        if (Input.GetKeyDown(KeyCode.Space) && saltar)
        {
            AudioManager.instance.PlaySFX("Jump");
            jumpParticles.Play();
            animator.SetBool("jumping", true);
            //Debug.Log("Pulsado barra espacio");
            rb.AddForce(Vector2.up * fuerzaSalto, ForceMode2D.Impulse);
        }
        float colliderSizeY = gameObject.GetComponent<Collider2D>().bounds.size.y + offsetRaycast;
        Vector2 raycastOrigin = new Vector2(gameObject.transform.position.x, transform.position.y-(colliderSizeY/2));

        RaycastHit2D raycastHit2D = Physics2D.Raycast(raycastOrigin, Vector2.down, lengthLine);

        if (raycastHit2D.collider != null)
        {
            if (raycastHit2D.collider.gameObject.CompareTag("Ground"))
            {
                saltar = true;
                 
            }
            saltar = true;
            if (GetComponent<Rigidbody2D>().linearVelocityX != 0) SetAnimation("running");
            else { SetAnimation("idle"); jumpParticles.Clear(); }
        } else {
            SetAnimation("jumping");
            saltar = false;
        }
               
    }
    void SetAnimation (string name)
    {
        AnimatorControllerParameter[] parametros = GetComponent<Animator>().parameters;
        foreach (var item in parametros)
        {
        GetComponent<Animator>().SetBool(item.name,false);
            
        }
        GetComponent<Animator>().SetBool(name, true);
        
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
         if (collision != null)
        {
            if (collision.CompareTag("Goomba"))
            {
            //Debug.Log("Tocaste a Goomba");
            jumpParticles.Play();
            AudioManager.instance.PlaySFX("Shoot");
            StartCoroutine(EsperarYActuar(1f, false));
            }

            if (collision.CompareTag("Coin"))
            {
            takecoin = true;    
            AudioManager.instance.PlaySFX("CollectCoin");
            //AudioManager.instance.PlayMusic("InvincibilityTheme");
            Destroy(collision.gameObject); // Quitamos la moneda
            coins++;
            points = points+20;
            ActualizarTexto();
            //Debug.Log ("Detectada colisión");
            }

             if (collision.CompareTag("Star"))
            {
            takestar = true;
            AudioManager.instance.PlaySFX("Hit");
            Destroy(collision.gameObject); // Quitamos la estrella
            stars++;
            points = points+10;
            ActualizarTexto();
            //Debug.Log ("Detectada colisión");
            }

              if (collision.CompareTag("Exit"))
            {
                
            if (takecoin && takestar)
                {
                AudioManager.instance.PlaySFX("Level_Complete");
                StartCoroutine(EsperarYActuar(3f, true));
                }            
            }

        }
        
        IEnumerator EsperarYActuar(float segundos,bool partida)
        {
        //Debug.Log("Iniciando espera...");
        yield return new WaitForSeconds(segundos);
        //Debug.Log("Ya pasaron los segundos.");
        
        if (partida)
            ManejadorDeEscenas.Instance.LoadScene("WinGame");
        else
            {
            ManejadorDeEscenas.Instance.LoadScene("LostGame");  
            }
        }
    }
    private void ActualizarTexto()
    {
        GameObject objetoTexto = GameObject.FindWithTag("txtHUD");
         if (objetoTexto != null)
        {
            txtHUD = objetoTexto.GetComponent<TextMeshProUGUI>();
            if (txtHUD != null)
                txtHUD.text = "Monedas "+ coins + " - Estrellas " + stars + " - Puntos " + points;
        }
    }
}
