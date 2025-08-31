using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class SaderVariableController : MonoBehaviour
{
    [SerializeField] string _variableName;

    MaterialPropertyBlock _values;

    MeshRenderer _mesh;
    
    // Start is called before the first frame update
    void Start()
    {
        _values = new MaterialPropertyBlock();
        _mesh = GetComponent<MeshRenderer>();

        UpdateVariableValue(0);
    }

    public void UpdateVariableValue (float val)
    {
        _values.SetFloat(_variableName, val);
        _mesh.SetPropertyBlock(_values);
    }

}
