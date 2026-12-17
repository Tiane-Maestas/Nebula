using System;
using System.IO;
using System.Collections;
using UnityEngine;
using TMPro;


namespace Nebula
{
    public static class Utils
    {
        // Needs testing in 3D.
        public static GameObject DisplayInfo(Transform transform, string message, float time = 0.0f, Vector3? offset = null, Vector3? rotation = null, Vector3? velocity = null, float fontSize = 4.0f, Color? color = null, TMP_FontAsset font = null, bool parentToTransform = true) 
        {
            // Create a canvas to put text onto at the transform passed in.
            GameObject canvasObject = new GameObject("Custom Canvas: " + message);
            if (parentToTransform)
            {
                canvasObject.transform.SetParent(transform);
                canvasObject.transform.localPosition = (offset != null) ? (Vector3)offset : Vector3.zero;
            }
            else
            {
                Vector3 basePos = transform != null ? transform.position : Vector3.zero;
                canvasObject.transform.position = basePos + ((offset != null) ? (Vector3)offset : Vector3.zero);
            }

            Canvas textCanvas = canvasObject.AddComponent<Canvas>();
            textCanvas.renderMode = RenderMode.WorldSpace;
            textCanvas.worldCamera = Camera.main;

            // Create text and place it in the canvas.
            GameObject textObject = new GameObject("Custom Text: " + message);
            textObject.transform.SetParent(canvasObject.transform);

            TextMeshPro text = textObject.AddComponent<TextMeshPro>();
            text.GetComponent<RectTransform>().localPosition = Vector3.zero;
            text.alignment = TextAlignmentOptions.Center;
            text.textWrappingMode = TextWrappingModes.NoWrap;
            text.autoSizeTextContainer = true;
            text.text = message;
            text.fontSize = fontSize;
            text.sortingOrder = 1;
            if (color.HasValue)
                text.color = color.Value;
            if (font != null)
                text.font = font;

            if (velocity.HasValue && velocity.Value != Vector3.zero)
            {
                Rigidbody canvasBody = canvasObject.AddComponent<Rigidbody>();
                canvasBody.useGravity = false;
                canvasBody.linearVelocity = velocity.Value;
            }

            if (rotation != null)
                canvasObject.transform.rotation = Quaternion.Euler((Vector3)rotation);

            if (time == 0.0f)
                time = Time.fixedDeltaTime; // Destroy it after 1 physics call.

            if (time > 0.0f)
                GameObject.Destroy(canvasObject, time);
            return canvasObject;
        }

        public static Vector3 RotateVector3ByDegInWorldCoordinates(Vector3 vector, Vector3 angles)
        {
            return Quaternion.Euler(angles.x, angles.y, angles.z) * vector;
        }

        // Type T must be marked as "[System.Serializable]".
        public static void SaveToJson<T>(T saveData, string path) where T : class
        {
            try
            {
                string directory = Path.GetDirectoryName(path);
                if (!string.IsNullOrEmpty(directory))
                    Directory.CreateDirectory(directory);

                string json = JsonUtility.ToJson(saveData, true);
                File.WriteAllText(path, json);
            }
            catch (Exception e)
            {
                Debug.Log("File Stream Failed!");
                Debug.Log(e);
            }
        }

        // Type T must be marked as "[System.Serializable]".
        public static T LoadFromJson<T>(string path) where T : class
        {
            if (File.Exists(path))
            {
                try
                {
                    string json = File.ReadAllText(path);
                    return JsonUtility.FromJson<T>(json);
                }
                catch (Exception e)
                {
                    Debug.Log("File Stream Failed!");
                    Debug.Log(e);
                    return default(T);
                }
            }
            else
            {
                Debug.Log("No Save Found!");
                return default(T);
            }
        }
    }
}