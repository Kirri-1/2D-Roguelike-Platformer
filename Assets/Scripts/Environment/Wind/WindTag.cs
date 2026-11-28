using UnityEngine;

public class WindTag : MonoBehaviour
{
    public enum WindDirectionEnum
    {
        Left,
        Right,
        Up,
        Down
    }
    [SerializeField]
    private WindDirectionEnum windDirection;
    public WindDirectionEnum WindDirection => windDirection;

    [SerializeField]
    [Range(0f, 10f)]
    private float windSpeed = 1.0f;
    public float WindSpeed => windSpeed;
}
