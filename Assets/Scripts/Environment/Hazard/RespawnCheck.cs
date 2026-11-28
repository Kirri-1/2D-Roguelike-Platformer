using Player.HurtBox;
using UnityEngine;
using Player.Respawn.Owner;

namespace Environment.Hazards
{
    [RequireComponent(typeof(Collider2D))]
    public abstract class RespawnCheck : MonoBehaviour //changed to abstract class to allow for MoveableHazards and StaticHazards to inherit from this. StaticHazards has no changes from this
                                                           //However, MoveableHazards now has their own movement system built while also doing the same thing
                                                           //this allows me to also expand upon different types of Hazards, if I wish to do so
    {
        Collider2D objectCollider;
        protected bool hitHurtBox = false;
        protected virtual void Awake()
        {
            if (objectCollider == null)
                objectCollider = GetComponent<Collider2D>();
            objectCollider.isTrigger = true;
        }

        protected virtual void OnTriggerEnter2D(Collider2D collision)
        {
            if (!collision.TryGetComponent(out HurtBoxComponent hurtBox))
            {
                hitHurtBox = false;
                return;
            }
            hitHurtBox = true;
            RespawnOwner owner = collision.GetComponentInParent<RespawnOwner>();
            if (owner == null)
            {
                hitHurtBox = false;
                return;
            }

            //later on I can do sounds, animations, etc. Although that may be within the RespawnOwner script instead,
            //with each Respawn having it's own animation and sounds that I pass in through the parameters.
            //may be cool to do a randomized pool of animation/sounds. would make dying not as boring
            owner.Respawn(true);
        }
        protected virtual void OnTriggerExit2D(Collider2D collision)
        {
            hitHurtBox = false; //this was added to allow MoveableHazards to continue functions within it's OnTriggerExit2D, but only if it was hit by a hurtbox
        }
    }
}
