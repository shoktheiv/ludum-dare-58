using UnityEngine;

public class ScoreCalc : MonoBehaviour
{
    private Vector3 startPos;

    public void setStartPos(Vector3 pos)
    {
        startPos = pos;
    }
    
    public int getDistance()
    {
        return Mathf.RoundToInt(Vector3.Distance(startPos, transform.position));
    }
}
