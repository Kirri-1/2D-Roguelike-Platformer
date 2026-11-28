using UnityEngine;

namespace ProjectSystems.MathEnums
{
    //Added "ApplyMathOperationInt" for things that are ints. Percentages will be truncated for this specifically, however, I may decide to Ceil them in the future instead
    //Both "ApplyMathOperation" and "ApplyMathOperationInt" now include "doClamp, maxAmount, minAmount" for the ease of clamping stuff in the future at no extra cost to the caller, just put in...
    //...the parameters, and you automatically have it clamped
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

        public static void ApplyMathOperation(ref float value, float amount, MathOperation operation, bool doClamp = false, float maxAmount = 9999999, float minAmount = 0)
        {
            switch (operation)
            {
                case MathOperation.Add:
                    if (doClamp)
                        value = Mathf.Clamp(value + amount, minAmount, maxAmount);
                    else
                        value += amount;
                    break;

                case MathOperation.Subtract:
                    if (doClamp)
                        value = Mathf.Clamp(value - amount, minAmount, maxAmount);
                    else
                        value -= amount;
                    break;

                case MathOperation.Multiply:
                    if (doClamp)
                        value = Mathf.Clamp(value * amount, minAmount, maxAmount);
                    else
                        value *= amount;
                    break;

                case MathOperation.Divide:
                    if (amount != 0)
                    {
                        if (doClamp)
                            value = Mathf.Clamp(value / amount, minAmount, maxAmount);
                        else
                            value /= amount;
                    }
                    else
                        Debug.LogError("Cannot divide by zero.");
                    break;

                case MathOperation.Percentage:
                    if (doClamp)
                        value = Mathf.Clamp(value * (amount / 100f), minAmount, maxAmount);
                    else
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

        public static void ApplyMathOperationInt(ref int value, int amount, MathOperation operation, bool doClamp = false, int maxAmount = 99999, int minAmount = 0)
        {
            switch (operation)
            {
                case MathOperation.Add:
                    if (doClamp)
                        value = Mathf.Clamp(value + amount, minAmount, maxAmount);
                    else
                        value += amount;
                    break;

                case MathOperation.Subtract:
                    if (doClamp)
                        value = Mathf.Clamp(value - amount, minAmount, maxAmount);
                    else
                        value -= amount;
                    break;

                case MathOperation.Multiply:
                    if (doClamp)
                        value = Mathf.Clamp(value * amount, minAmount, maxAmount);
                    else
                        value *= amount;
                    break;

                case MathOperation.Divide:
                    if (amount != 0)
                    {
                        if (doClamp)
                            value = Mathf.Clamp(value / amount, minAmount, maxAmount);
                        else
                            value /= amount;
                    }
                    else
                        Debug.LogError("Cannot divide by zero.");
                    break;

                case MathOperation.Percentage:
                    if(doClamp)
                    { 
                        int percentageValue = (int)(value * amount / 100f);
                        value = Mathf.Clamp(percentageValue, minAmount, maxAmount);
                    }
                    else
                        value += (int)(value * (amount / 100f));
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