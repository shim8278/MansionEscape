using UnityEngine;

public class TeaCupInteraction : MonoBehaviour
{
    [Header("찻잔 정보")]
    public int cupNumber = 1;
    public string cupName = "찻잔";

    [TextArea(3, 10)]
    public string cupDescription;

    [Header("조사용 찻잔 모델")]
    public GameObject previewCup;

    public string GetInteractionText()
    {
        if (TeaCupPuzzleManager.Instance != null)
        {
            if (TeaCupPuzzleManager.Instance.isSelectionMode &&
                !TeaCupPuzzleManager.Instance.isSolved)
            {
                return "[E] " + cupName + " 선택하기";
            }
        }

        return "[E] " + cupName + " 조사하기";
    }

    public void Interact()
    {
        if (TeaCupPuzzleManager.Instance != null)
        {
            if (TeaCupPuzzleManager.Instance.isSelectionMode &&
                !TeaCupPuzzleManager.Instance.isSolved)
            {
                TeaCupPuzzleManager.Instance.SelectCup(cupNumber);
                return;
            }
        }

        if (TeaCupUIManager.Instance != null &&
            previewCup != null &&
            !TeaCupUIManager.Instance.IsOpen)
        {
            TeaCupUIManager.Instance.OpenUI(
                cupName,
                cupDescription,
                previewCup
            );

            if (TeaCupUIManager.Instance.IsOpen &&
                TeaCupPuzzleManager.Instance != null)
            {
                TeaCupPuzzleManager.Instance.InspectCup(cupNumber);
            }
        }
    }
}