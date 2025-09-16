using UnityEngine;

public class NewMonoBehaviourScript : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        gameObject.SetActive(true);
        transform.position = Vector3.one;
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
