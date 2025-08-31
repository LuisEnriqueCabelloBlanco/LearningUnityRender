using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using System.IO;
using System;
using Unity.VisualScripting;
using UnityEditor.Rendering;
using UnityEngine.UI;
public class MaterialToTextureBaker : EditorWindow
{
    private Material _imageMaterial;
    private string _filePath = "Assets/BakedTextures/MaterialImage.png";
    private Vector2Int _resolution;

    private bool _hasMaterial;
    private bool _hasResolution;
    private bool _hasImageFile;

    private void OnGUI()
    {
        EditorGUILayout.HelpBox("Set the material you want to bake as well as the size " +
        "and location of the texture you want to bake to, then press the \"Bake\" button.", MessageType.None);

        EditorGUI.BeginChangeCheck();

        var check = new EditorGUI.ChangeCheckScope();

        _imageMaterial = (Material)EditorGUILayout.ObjectField("Material", _imageMaterial, typeof(Material), false);
        _resolution = EditorGUILayout.Vector2IntField("Image resolution", _resolution);

        _filePath = FileField(_filePath);

  
        if (check.changed)
        {
            ChechInput();
        }

        EditorGUI.EndChangeCheck();

        if (!(_hasImageFile && _hasMaterial && _hasResolution))
        {
            if (!_hasMaterial)
            {
                EditorGUILayout.HelpBox("You're still missing a material to bake.", MessageType.Warning);
            }
            if (!_hasResolution)
            {
                EditorGUILayout.HelpBox("Please set a size bigger than zero.", MessageType.Warning);
            }
            if (!_hasImageFile)
            {
                EditorGUILayout.HelpBox("No file to save the image to given.", MessageType.Warning);
            }
        }

        GUI.enabled = _hasImageFile && _hasMaterial && _hasResolution;

        if (GUILayout.Button("Bake"))
        {
            BakeTexture();
            //bake the texture
        }
        GUI.enabled = true;


    }


    //function to open the window when the option is clicked
    [MenuItem ("Tools/Bake Material to texture")]
    static void OpenWindow()
    {
        MaterialToTextureBaker window = EditorWindow.GetWindow<MaterialToTextureBaker>();

        window.Show();
        window.ChechInput();
    }


    private void BakeTexture()
    {
        //generate temporal texture
        RenderTexture temp = RenderTexture.GetTemporary(_resolution.x, _resolution.y);

        Graphics.Blit(null, temp, _imageMaterial);

        //read texture
        Texture2D texture = new Texture2D(_resolution.x, _resolution.y);
        RenderTexture.active = temp;
        texture.ReadPixels(new Rect(Vector2.zero, _resolution), 0, 0);


        ///
        /// this could be used to save any type of coded asset
        ///
        //save image
        byte[] png = texture.EncodeToPNG();
        File.WriteAllBytes(_filePath, png);
        AssetDatabase.Refresh();

        RenderTexture.active = null;
        RenderTexture.ReleaseTemporary(temp);
        DestroyImmediate(texture);
    }

    void ChechInput()
    {
        _hasMaterial = _imageMaterial != null;
        _hasResolution = _resolution.x > 0 && _resolution.y > 0;
        _hasImageFile = false;
        try
        {
            string ext = Path.GetExtension(_filePath);
            _hasImageFile = ext.Equals(".png");
        }
        catch (ArgumentException)
        {
            Debug.LogError("INVALID ROUTE");
        }
    }

    string FileField(string path)
    {
        EditorGUILayout.BeginHorizontal();
        _filePath = EditorGUILayout.TextField("Image Path", _filePath);
        if (GUILayout.Button("Choose"))
        {
            string directory = "Assets";
            string fileName = "MaterialImage.png";

            try
            {
                directory = Path.GetDirectoryName(path);
                fileName = Path.GetFileName(path);
            }
            catch (ArgumentException) { }

            string chosenFile = EditorUtility.SaveFilePanelInProject(
                "Choose image file", fileName,"png", 
                "Please enter a file name to save the image to", directory);

            if (!string.IsNullOrEmpty(chosenFile))
            {
                path = chosenFile;
            }

            Repaint();
        }

        EditorGUILayout.EndHorizontal();

        return path;
    }

}
