using UnityEngine;
using UnityEngine.Serialization;

namespace CodeBase.CameraLogic
{
    public class CameraFollow : MonoBehaviour
    {
        private float offsetY = 0.0f;
        public float distanse = -10;

        [SerializeField] private Transform _following;

        private void LateUpdate()
        {
            if(_following == null)
                return;
            Vector3 targetPosition = new Vector3(_following.position.x, _following.position.y, distanse);
            targetPosition.z = transform.position.z;
            transform.position = Vector3.Lerp(transform.position, targetPosition, Time.deltaTime * 10f);

        }

        public void Follow(GameObject follow) => 
            _following = follow.transform;
    }
}