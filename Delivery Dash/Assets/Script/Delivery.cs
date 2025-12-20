using NUnit.Framework;
using UnityEngine;

public class Delivery : MonoBehaviour
{
    [SerializeField] float delay = 1f;
  bool hasPackage = false;
    void Start()
    {
        Debug.Log("아이스크림 없음");
    }
    void OnTriggerEnter2D(Collider2D collision)
    {

        if (collision.CompareTag("Package")&&!hasPackage)
        {
        Debug.Log("아이스크림 수령!");
        hasPackage=true;
        GetComponent<ParticleSystem>().Play();
        Destroy(collision.gameObject,delay);
        }
        if (collision.CompareTag("Customer")&&hasPackage)
        {
                
        Debug.Log("배달완료!");
        GetComponent<ParticleSystem>().Stop();
        hasPackage=false;
        Destroy(collision.gameObject);
        }
      
    }
    
}
