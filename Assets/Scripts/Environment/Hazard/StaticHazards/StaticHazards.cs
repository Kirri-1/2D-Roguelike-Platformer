using Environment.Hazards;
using UnityEngine;

namespace Hazard.Static
{
    public class StaticHazards : RespawnCheck //this class was made in order to allow for MoveableHazards by making RespawnCheck an abstract class
                                              //MoveableHazards can now take the same idea but put it's own spin (i.e., moving around and detecting player), while StaticHazards keeps the original "something hit me, respawn
                                              //without anything moving, hence the name "static hazards"
    {
        protected override void Awake()
        {
            base.Awake();
        }

        protected override void OnTriggerEnter2D(Collider2D collision)
        {
            base.OnTriggerEnter2D(collision);
        }

        protected override void OnTriggerExit2D(Collider2D collision)
        {
            base.OnTriggerExit2D(collision);
        }
    }
}
