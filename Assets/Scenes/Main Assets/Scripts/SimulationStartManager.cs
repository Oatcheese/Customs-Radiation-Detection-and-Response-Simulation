using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace SimulationManagers
{
    public class SimulationStartManager : MonoBehaviour
    {
        [Header("Vehicle Start")]
        public bool finishedMoving {get; private set;}
        public Vector3 startPosition; 
        public Vector3 endPosition; 
        public float timeToPosition = 6f;
        public GameObject vehicle;

        [Header("Player Bindings")]
        public InputActionProperty RightTrigger;

        [Header("UI Elements")]
        public TMP_Text mainText;
        public TMP_Text subText; //Like press trigger to continue

        private float elapsedTime;

        void OnUIClick()
        {
            
        }

        void Start()
        {
            StartCoroutine(MoveVehicle());
        }

        IEnumerator MoveVehicle()
        {
            while (!finishedMoving)
            {
                elapsedTime += Time.deltaTime;
                float percentageDone = elapsedTime / timeToPosition;
                vehicle.transform.position = Vector3.Lerp(startPosition, endPosition, percentageDone);
                if(vehicle.transform.position == endPosition) finishedMoving = true;
                yield return null;
            }
        }
    }
}
