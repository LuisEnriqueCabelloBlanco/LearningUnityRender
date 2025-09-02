using System.Collections;
using System.Collections.Generic;
using System.Linq.Expressions;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.VFX;
using UnityEngine.VFX.Utility;

[CustomEditor(typeof(ScannerComponent))]
class ScannerEditor : Editor
{
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();
        if (GUILayout.Button("Test"))
        {
            ScannerComponent tmp = (ScannerComponent)target;
            tmp.Play();
        }
    }
}

[ExecuteInEditMode]
public class ScannerComponent : MonoBehaviour
{
    Transform _mTransform;
    TopographicEffectVolume _volume;
    EdgeDetectionVolume _edgevolume;
    VisualEffect _vfx;
    ExposedProperty _scanProperty;

    Color colorEdge;
    Color colorLine;

    bool _startPulse = false;
    bool _startDecay = false;
    float _time = 0;
    float _decayTime = 1;

    [SerializeField]
    float _pulseTime = 2;
    [SerializeField]
    float _pulseSpeed = 1;
    [SerializeField]
    float _maxDecayTime = 1;

    // Start is called before the first frame update
    void Start()
    {
        _mTransform = transform;
        _volume = VolumeManager.instance.stack.GetComponent<TopographicEffectVolume>();
        _edgevolume = VolumeManager.instance.stack.GetComponent<EdgeDetectionVolume>();
        _vfx = GetComponent<VisualEffect>();
        _scanProperty = "ScanRadious";
    }

    // Update is called once per frame
    void Update()
    {
#if UNITY_EDITOR
        _mTransform = transform;
        _volume = VolumeManager.instance.stack.GetComponent<TopographicEffectVolume>();
        _edgevolume = VolumeManager.instance.stack.GetComponent<EdgeDetectionVolume>();
        colorEdge = _edgevolume.edgeColor.value;
        colorLine = _volume.scanColor.value;
#endif

        _volume.objectPosition = new Vector3Parameter(_mTransform.position);
        _volume.objectLookatDirection = new Vector3Parameter(_mTransform.forward);

        if (_startPulse)
        {
            _volume.scanRadious.value += _pulseSpeed*Time.deltaTime;
            _time -= Time.deltaTime;
            _startPulse = _time > 0.0f;
        }

        if (_startDecay)
        {
            float aux = Mathf.LerpUnclamped(0, 1, _decayTime);
            colorEdge.a = aux+0.1f;
            colorLine.a = aux;
            _edgevolume.edgeColor.value=colorEdge;
            _volume.scanColor.value = colorLine;
            _decayTime -= Time.deltaTime;
            _startDecay = _decayTime > 0.0f;
        }

        _vfx.SetFloat(_scanProperty,_volume.scanRadious.value);
        _vfx.Reinit();
    }

    public void Play()
    {
        StopAllCoroutines();
        _volume.scanRadious = new MinFloatParameter(0,0);
        _startPulse = true;
        _edgevolume.enabled = new BoolParameter(true);
        _time = _pulseTime;
        _decayTime = _maxDecayTime;

        _edgevolume.edgeColor = new ColorParameter(_edgevolume.edgeColor.value);
        _volume.scanColor = new ColorParameter(_volume.scanColor.value);
        
        colorEdge.a = 1;
        colorLine.a = 1;

        _edgevolume.edgeColor.value = colorEdge;
        _volume.scanColor.value = colorLine;
        StartCoroutine(Off());
    }

    private IEnumerator Off()
    {
        yield return new WaitForSeconds(_time+1);
        _startDecay = true;
        yield return new WaitForSeconds(_maxDecayTime);
        _volume.scanRadious.value = 0.0f;
        _edgevolume.enabled.value = false;
    }
}
