    using UnityEngine;

    public class CameraController : MonoBehaviour
    {
        //Room camera
        [SerializeField] private float speed;
        private float currentPosX;
        private float currentPosY;
        private Vector3 velocity = Vector3.zero;

        //Follow player
        [SerializeField] private Transform player;
        [SerializeField] private float aheadDistance;
        [SerializeField] private float cameraSpeed;
        private float lookAhead;
        private bool camerafree=false;
        private void Update()
        {
            if(!camerafree){
                transform.position = Vector3.SmoothDamp(transform.position, new Vector3(currentPosX, currentPosY, transform.position.z), ref velocity, speed);
            }
            else{
            //Follow player
            transform.position = new Vector3(player.position.x + lookAhead, player.position.y, transform.position.z);
            lookAhead = Mathf.Lerp(lookAhead, (aheadDistance * player.localScale.x), Time.deltaTime * cameraSpeed);}
        }

        public void MoveToNewRoom(Transform _newRoom)
        {
            print("here");
            currentPosX = _newRoom.position.x;
            currentPosY=_newRoom.position.y;
        }
        public void setcamerafree(bool pandolfi){
            camerafree=pandolfi;
        }

    }