using UnityEngine;

namespace ProjectSystems.MathEnums
{
    public static class MathEnums
    {
        public enum MathOperation
        {
            Add,
            Subtract,
            Multiply,
            Divide,
            Percentage,
            Override
        }

        public static void ApplyMathOperation(ref float value, float amount, MathOperation operation)
        {
            switch (operation)
            {
                case MathOperation.Add:
                    value += amount;
                    break;

                case MathOperation.Subtract:
                    value -= amount;
                    break;

                case MathOperation.Multiply:
                    value *= amount;
                    break;

                case MathOperation.Divide:
                    if (amount != 0)
                        value /= amount;
                    else
                        Debug.LogError("Cannot divide by zero.");
                    break;

                case MathOperation.Percentage:
                    value += (value * (amount / 100f));
                    break;

                case MathOperation.Override:
                    value = amount;
                    break;

                default:
                    Debug.LogError("Unknown or blank modifier");
                    break;
            }
        }
    }
}