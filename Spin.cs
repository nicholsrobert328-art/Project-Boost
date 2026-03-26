using UnityEngine;

public class Spin : MonoBehaviour
{
    [SerializeField] float xAngle = 0f;
    [SerializeField] float yAngle = 0f; 
    [SerializeField] float zAngle = 0f;

    [SerializeField] float spinSpeed = 100f;

    void Start()
    {
        
    }

    
    void Update()
    {
        transform.Rotate(xAngle, yAngle, zAngle * spinSpeed * Time.deltaTime);       
        
    }
}
