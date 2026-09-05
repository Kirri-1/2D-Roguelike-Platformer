using UnityEngine;

public static class Cast2D
{
    public static int BoxCast(in BoxCastData data, RaycastHit2D[] hits)
    {
        return Physics2D.BoxCast(data.origin, data.size, data.angle, data.direction, data.contactFilter, hits, data.distance);
    }
}
public struct BoxCastData
{
    public Vector2 origin;
    public Vector2 size;
    public float angle;
    public Vector2 direction;
    public ContactFilter2D contactFilter;
    public float distance;
    public BoxCastData(Vector2 origin, Vector2 size, float angle, Vector2 direction, ContactFilter2D contactFilter, float distance)
    {
        this.origin = origin;
        this.size = size;
        this.angle = angle;
        this.direction = direction;
        this.contactFilter = contactFilter;
        this.distance = distance;
    }
}