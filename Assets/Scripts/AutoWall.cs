using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class AutoWall : MonoBehaviour
{
    [SerializeField] private float scaleSpeed = 2f;
    [SerializeField] private float maxscale = 4.18f;
    [SerializeField] private float originalSize = 0.2f;

    bool increasing = true;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (increasing)
        {
            transform.localScale += new Vector3(0f, 0f, scaleSpeed * Time.deltaTime);
            if (transform.localScale.z >= maxscale)
            {
                increasing = false;
            }

        }
        else
        {
            transform.localScale -= new Vector3(0f, 0f, scaleSpeed * Time.deltaTime);
            if(transform.localScale.z <= originalSize)
            {
                increasing = true;
            }
        }
    }
}
