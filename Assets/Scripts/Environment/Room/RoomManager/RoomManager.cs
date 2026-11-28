using UnityEngine;
using Singleton.SingletonN;
using RoomN.RoomInfo;
using Player.Respawn.Owner;
using DebugHelper.DebugListManagerN;

namespace RoomN.Manager
{
    public class RoomManager : Singleton<RoomManager>
    {
        public Room CurrentActiveRoom { get; private set; }
        [SerializeField] Camera mainCamera;
        protected override void Awake()
        {
            base.Awake();
            if (mainCamera == null)
            {
                mainCamera = Camera.main;
            }
        }

        public void SetCurrentRoom(Room newRoom, Transform targetSpawnPoint,
            Collider2D collider, Transform cameraTransform)
        {
            if (!collider.CompareTag("Player"))
                return;

            if (!collider.TryGetComponent(out RespawnOwner respawnOwner))
                return;

            if (CurrentActiveRoom == newRoom) return;

            CurrentActiveRoom = newRoom;

            mainCamera.transform.position = cameraTransform.position;
            mainCamera.orthographicSize = newRoom.Size;

            respawnOwner.SetRespawnPoint(targetSpawnPoint);
            respawnOwner.PlayerTransition();

            DebugListManager.Instance.SendDebugMessage(new DebugMessageStruct
            {
                message = $"Entered room: {newRoom.name}",
                category = DebugListManager.DebugCategory.Info,
                channelName = "RoomManager",
                sourceComponent = this,
                gameObject = null
            });
        }
    }
}