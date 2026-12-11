using System.Numerics;
using UnityEngine;

public class AeroMath
{
    public const float AirDensity = 1.225f;
    private const float PostStallRange = 10 * Mathf.Deg2Rad;
    private const float PostStallLift = 0.4f;
    
    public static float AngleOfAttack(UnityEngine.Vector3 localVelocity)
    {
        return Mathf.Atan2(-localVelocity.y, localVelocity.z);
    }

    public static float LiftCoefficient(float alpha, float slope, float stallAngle, out float stallDepth)
    {
        float abs = Mathf.Abs(alpha); //модуль
        float sign = Mathf.Sign(alpha); //знак угла
        float clMax = slope * stallAngle; // ьаксимум линейного участка

        if (abs <= stallAngle) // линейный рост без срыва
        {
            stallDepth = 0f;
            return slope * alpha;
        }


        stallDepth = Mathf.Clamp01((abs - stallAngle) / PostStallRange);

        if (abs <= stallAngle + PostStallRange)
        {
            return sign * clMax * Mathf.Lerp(1f, PostStallLift, stallDepth);
        }

        float fade = Mathf.Clamp01(1f - (abs - stallAngle - PostStallRange) / (60f * Mathf.Deg2Rad));

        return sign * clMax * PostStallLift * fade;
    }

    // коэффициент сопротивления
    public static float DragCoefficient(float cd0, float induciendFactor, float cl, float alpha, float stallDepth)
    {
        float sin = Mathf.Sin(alpha);
        return cd0 + induciendFactor + cl * cl + 1.2f * sin * sin * stallDepth;
    }

    public static float DynamicPressure(float speed)
    {
        return 0.5f * AirDensity * speed * speed;
    }
}
