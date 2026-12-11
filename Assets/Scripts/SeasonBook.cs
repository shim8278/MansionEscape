using UnityEngine;

public class SeasonBook : MonoBehaviour
{
    public enum Season
    {
        Spring,
        Summer,
        Autumn,
        Winter
    }

    [Header("계절 설정")]
    public Season season;

    public string GetSeasonName()
    {
        switch (season)
        {
            case Season.Spring:
                return "봄";

            case Season.Summer:
                return "여름";

            case Season.Autumn:
                return "가을";

            case Season.Winter:
                return "겨울";

            default:
                return "";
        }
    }

    public string GetInteractionText()
    {
        // 퍼즐 완료 시 E키 문구 숨기기
        if (SeasonPuzzleManager.Instance != null &&
            SeasonPuzzleManager.Instance.isSolved)
        {
            return "";
        }

        return "[E] " + GetSeasonName() + " 선택";
    }

    public void Interact()
    {
        if (SeasonPuzzleManager.Instance != null)
        {
            SeasonPuzzleManager.Instance.SelectSeason(
                GetSeasonName()
            );
        }
    }
}