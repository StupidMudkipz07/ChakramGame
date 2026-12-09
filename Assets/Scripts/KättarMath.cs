using UnityEngine;

public static class KättarMath
{

    //takes normalized input and returns closest eighth direction 
    public static Vector2 GetClosestEightDirection(Vector2 input)
    {
      

        return input.normalized;
    }
}