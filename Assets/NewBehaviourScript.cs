using UnityEngine;
using UnityEngine.UIElements;

public class NewBehaviourScript : MonoBehaviour
{
    public float Timer = 5f;
    public float Speed = 5f;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        Timer -= Time.deltaTime;
        if (Timer < 0)
        {
            transform.rotation = Quaternion.Euler(0f, Random.Range(0, 360), 0f);
            Timer = 5;
        }
        transform.Translate(Vector3.forward * Speed * Time.deltaTime);

    }
}
