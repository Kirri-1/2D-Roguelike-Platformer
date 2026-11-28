using System.Collections.Generic;
using UnityEngine;
using RoomN.Manager;

namespace RoomN.RoomInfo
{
    public class Room : MonoBehaviour
    {
        [Header("Settings")]
        [SerializeField] private List<Transform> spawnPoints = new();
        [SerializeField] private Transform cameraPosition;
        [SerializeField] private Vector2 spawnOffset;

        [SerializeField]
        [Tooltip("How close/far the camera is per room")] //We can now set the distance of the camera per room. useful so future rooms can be bigger/smaller/whatever is needed for this, although I'm not sure how good this idea is
        private float size = 15f; //default size

        [SerializeField] private string roomName;
        [SerializeField] private AudioClip roomMusic;


        public List<Transform> SpawnPoints => spawnPoints;
        public Transform CameraPosition => cameraPosition;
        public Vector2 SpawnOffset => spawnOffset;
        public float Size => size;
        public string RoomName => roomName;
        public AudioClip RoomMusic => roomMusic;


        public bool IsActive => RoomManager.Instance?.CurrentActiveRoom == this;

        private void OnDrawGizmos()
        {
            // Visual aids for the editor
            Gizmos.color = Color.green;
            foreach (var point in spawnPoints)
            {
                if (point != null) Gizmos.DrawSphere(point.position, 0.3f);
            }

            if (cameraPosition != null)
            {
                Gizmos.color = Color.blue;
                Gizmos.DrawWireCube(cameraPosition.position, new Vector3(2, 2, 0));
            }
        }
    }
}