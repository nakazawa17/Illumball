using System.Collections;
using System.Collections.Generic;
using System.Numerics;
using UnityEngine;

public class GravityController : MonoBehaviour
{
    const float Gravity = 9.81f;
    // SerializeField:修飾子をpublicにせずにインスペクターからいじれる
    [SerializeField]
    float gravityScale = 1.0f;

    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        UnityEngine.Vector3 vector = new UnityEngine.Vector3();

        // カーソルキー(十字キーやWASD)
        vector.x = Input.GetAxis("Horizontal");
        vector.z = Input.GetAxis("Vertical");

        if (Input.GetKey("z"))
        {
            vector.y = 1.0f;
        }
        else
        {
            vector.y = -1.0f;
        }
        // normalized:両方向のベクトルを操作した時に重力が大きくなるのを防ぐ(斜め歩きが早くなるGステップ)
        Physics.gravity = Gravity * vector.normalized * gravityScale;
    }
}
