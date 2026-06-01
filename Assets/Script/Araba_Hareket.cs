using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Araba_Hareket : MonoBehaviour
{
    bool oyunbitti = false;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (oyunbitti == false)
            GetComponent<Rigidbody>().AddForce(Vector3.left * 5, ForceMode.Force);
        else if (oyunbitti == true)
            GetComponent<Rigidbody>().velocity = Vector3.zero;
        if (Input.GetKey("d"))
        {
            GetComponent<Rigidbody>().AddForce(0, 0, 10, ForceMode.Force);
        }
        if (Input.GetKey("a"))
        {
            GetComponent<Rigidbody>().AddForce(0, 0, -10, ForceMode.Force);
        }
    }
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.collider.CompareTag ("engel"))
        {
            Invoke("restart", 3f);
            oyunbitti = true;
        }
    }
    private void restart()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        oyunbitti = false;
    }
}
