using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using JetBrains.Annotations;
using Vector3 = UnityEngine.Vector3;
using UnityEngine.Networking;
using System.Numerics;

public class Motor1Controller : MonoBehaviour
{
    public Transform motor;
    public string api = "http://localhost:8080/api/state";

    public Vector3 rotationSpeed = new Vector3(180f, 0f, 0f);

    void Start()
    {
        StartCoroutine(PollPLCState());
    }

    // ai starting code has now been edited by me to add in every variable.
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

                    if (state.DC_Motor_1)
                    {
                        motor.Rotate(rotationSpeed * Time.deltaTime, Space.World);
                    }


                    Debug.Log($"DC Motor 1: {state.DC_Motor_1} → DC Motor 1: {(state.DC_Motor_1 ? "ON" : "OFF")}");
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
        public bool DC_Motor_1;
    }
}


