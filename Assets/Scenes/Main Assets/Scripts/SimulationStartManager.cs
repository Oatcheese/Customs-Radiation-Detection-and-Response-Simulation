using UnityEngine;

namespace SimulationManagers
{
    public class SimulationStartManager : MonoBehaviour
    {
        public Vector3 startPosition; 
        public Vector3 endPosition; 
        public float timeToPosition = 6f;
        public bool finishedMoving {get; private set;}
        public GameObject vehicle;

        private float elapsedTime;

        void Update()
        {
            LerpMovement();
            if(vehicle.transform.position == endPosition) finishedMoving = true;
        }

        private void LerpMovement()
        {
            elapsedTime += Time.deltaTime;
            float percentageDone = elapsedTime / timeToPosition;
            vehicle.transform.position = Vector3.Lerp(startPosition, endPosition, percentageDone);
        }
    }
}
