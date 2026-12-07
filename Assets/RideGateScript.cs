using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using JetBrains.Annotations;
using UnityEngine.AI;
using UnityEngine.Networking;
public class RideGateScript : MonoBehaviour{
    public MeshRenderer GateToControl; // target the gate
    public string api = "http://localhost:8080/api/state";
    void Start()
    {
        // similar code to the light logic, but this time its the gate..
        if (GateToControl == null)
        {
            Debug.LogError("PlcLightController: assign the Gate in the Inspector.");
            return;
        }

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
                    // yes this is very basic but we are just seeing if the gate will appear, dissapear as a full animation was not part of the spec
                    GateToControl.enabled = state.SW_2;
                    Debug.Log($"SW2 State: {state.SW_2} → Gate: {(state.SW_2 ? "CLOSED" : "OPEN")}");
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
        public bool SW_2; //SW2 is what controls our ride gate
    }
}



