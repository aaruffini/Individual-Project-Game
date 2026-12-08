using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using JetBrains.Annotations;
using Vector3 = UnityEngine.Vector3;
using UnityEngine.Networking;
using System.Numerics;

public class Motor2Controller : MonoBehaviour
{
    // pretty much same exact code as motor 1 except this time only happens when motor 2 is
    public Transform motor;
    public string api = "http://localhost:8080/api/state";

    public Vector3 rotationSpeed = new Vector3(0f, 0f, -100f);

    void Start()
    {
        StartCoroutine(PollPLCState());
    }

    IEnumerator PollPLCState()
    {
        while (true)
        {
            using (UnityEngine.Networking.UnityWebRequest request = UnityEngine.Networking.UnityWebRequest.Get(api))
            {
                yield return request.SendWebRequest();

                if (request.result == UnityWebRequest.Result.Success)
                {
                    string json = request.downloadHandler.text;

                    
                    PlcState state = JsonUtility.FromJson<PlcState>(json);

                    if (state.DC_Motor_2)
                    {
                        motor.Rotate(rotationSpeed * Time.deltaTime, Space.World);
                    }

                    Debug.Log($"DC Motor 2: {state.DC_Motor_2} → DC Motor 2: {(state.DC_Motor_2 ? "ON" : "OFF")}");
                }
                else
                {
                    Debug.LogError($"Failed to connect to middleware: {request.error}");
                }
            }
            yield return new WaitForSeconds(0.05f); // Poll every 50ms
        }
    }
    // Helper class for JSON parsing
    [System.Serializable]
    public class PlcState
    {
        public bool DC_Motor_2;
    }
}


