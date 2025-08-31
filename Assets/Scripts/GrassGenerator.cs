using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using static UnityEngine.GraphicsBuffer;

[CustomEditor(typeof(GrassGenerator))]
class GrassGeneratorEditor : Editor
{
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();
        if (GUILayout.Button("Test"))
        {
            GrassGenerator gen = (GrassGenerator) target;
            gen.GenerateGrass();
        }
    }
}

public class GrassGenerator : MonoBehaviour
{
    [SerializeField]
    private GameObject grassPrefab;

    [SerializeField]
    [Range(0,1)]
    private float threshold =0.5f;
    public void GenerateGrass()
    {
        //_road.Clear();
        while (transform.childCount > 0)
        {
            DestroyImmediate(transform.GetChild(0).gameObject);
        }



        for(int i = -9; i < 10; i++)
        {
            for(int j = -9; j < 10; j++)
            {
                float xRan = Random.Range(0.0f, 10.0f);
                float yRan = Random.Range(0.0f, 10.0f);

                float val = Mathf.PerlinNoise(xRan, yRan);
                Debug.Log("Positon: " +i+","+j+" Val: "+val);
                if (val >=threshold)
                {
                    Instantiate(grassPrefab,new Vector3(i/2,0,j/2)+transform.position,Quaternion.identity, transform);
                }
            }
        }
        Debug.Log("Grass");
    }
}
