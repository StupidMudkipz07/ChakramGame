using UnityEngine;

public static class KättarMath
{

    //takes normalized input and returns closest eighth direction 
    public static Vector2 GetClosestEightDirection(Vector2 input)
    {
        // check 1,1
        if ((input.x < 1 && input.x > 0)
            && input.y < 1 && input.y > 0)
        {
            return new(1, 1);
        }
        //check 1,0
        else if((input.x < 1 && input.x > 0)
                && input.y < 1 && input.y > 0)
        {
            
        }
        else if((input.x > -1 && input.x < 0)
                && (input.y > -1 && input.y < 0))
        {
            return new(-1, -1);
        }


        return new();
    }
}