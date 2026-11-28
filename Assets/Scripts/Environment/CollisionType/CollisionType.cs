using Environment.Data;
using UnityEngine;

namespace Environment.Collision
{
    [RequireComponent(typeof(EnvironmentData))]
    public abstract class CollisionType : MonoBehaviour  //WIP, don't know if I need it to be an abstract class
    {
        protected EnvironmentData environmentData;
        protected EnvironmentData.EnvironmentCollisionType environmentCollisionType;

        protected virtual void Awake()
        {
            environmentData = GetComponent<EnvironmentData>();
            environmentCollisionType = environmentData.CollisionType;
        }
    }
}
