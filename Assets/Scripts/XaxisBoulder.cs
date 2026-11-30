using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class XaxisBoulder : MonoBehaviour
{
    [SerializeField] private float scaleSpeed = 2f;
    [SerializeField] private float maxSize = 2f;
    [SerializeField] private float originalSize = 0.2f;

    bool increasing = true;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        float change = scaleSpeed * Time.deltaTime;
        if (increasing)
        {
            if (transform.localScale.x <= maxSize)
            {
                transform.localScale += new Vector3(change, 0f, 0f);

                transform.position -= transform.right * (change / 2f);
            }
            else
            {
                increasing = false;
            }
        }
        else
        {
            if (transform.localScale.x >= originalSize)
            {
                transform.localScale -= new Vector3(change, 0f, 0f);

                transform.position += transform.right * (change / 2f);
            }

            else
            {
                increasing = true;
            }
        }
    }
}
