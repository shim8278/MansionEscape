using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("열쇠 보유 여부")]
    public bool hasRoom1Key = false;
    public bool hasRoom2Key = false;

    [Header("시간 단서 획득 여부")]
    public bool hasTime0820 = false;
    public bool hasTime0915 = false;
    public bool hasTime1045 = false;
    public bool hasTime1130 = false;

    void Awake()
    {
        Instance = this;
    }

    public void GetRoom1Key()
    {
        hasRoom1Key = true;
    }

    public void GetRoom2Key()
    {
        hasRoom2Key = true;
    }

    public void CollectTimeClue(string time)
    {
        switch (time)
        {
            case "08:20":
                if (hasTime0820) return;
                hasTime0820 = true;
                break;

            case "09:15":
                if (hasTime0915) return;
                hasTime0915 = true;
                break;

            case "10:45":
                if (hasTime1045) return;
                hasTime1045 = true;
                break;

            case "11:30":
                if (hasTime1130) return;
                hasTime1130 = true;
                break;

            default:
                return;
        }
    }
}