using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using JetBrains.Annotations;

using UnityEngine.Networking;

public class Motor1Controller : MonoBehaviour
{
    public Transform motor;
    public string api = "http://localhost:8080/api/state";

    public float rotationSpeed;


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
                        motor.Rotate(rotationSpeed);
                    }


                    Debug.Log($"Tower Light Red: {state.DC_Motor_1} → Light: {(state.DC_Motor_1 ? "ON" : "OFF")}");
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


