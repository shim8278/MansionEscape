using UnityEngine;

public class PlayerInteraction : MonoBehaviour
{
    [Header("상호작용 설정")]
    public Camera playerCamera;
    public float interactionDistance = 1.5f;

    private DoorInteraction currentDoor;
    private InspectableObject currentObject;
    private KeyItem currentKey;
    private SeasonBook currentSeasonBook;
    private PaintingPuzzle currentPainting;
    private TeaCupInteraction currentCup;
    private ClockInteraction currentClock;
    private PhoneInteraction currentPhone;
    private ExitDoorInteraction currentExitDoor;
    private GramophoneInteraction currentGramophone;

    private string interactionText = "";

    void Update()
    {
        // UI가 열려 있을 때 상호작용 방지
        if (IsUIOpen())
        {
            interactionText = "";
            return;
        }

        CheckInteraction();

        if (Input.GetKeyDown(KeyCode.E))
        {
            if (currentExitDoor != null)
            {
                currentExitDoor.Interact();
            }
            else if (currentKey != null)
            {
                currentKey.Interact();
            }
            else if (currentSeasonBook != null)
            {
                currentSeasonBook.Interact();
            }
            else if (currentPainting != null)
            {
                currentPainting.Interact();
            }
            else if (currentCup != null)
            {
                currentCup.Interact();
            }
            else if (currentClock != null)
            {
                currentClock.Interact();
            }
            else if (currentPhone != null)
            {
                currentPhone.Interact();
            }
            else if (currentGramophone != null)
            {
                currentGramophone.Interact();
            }
            else if (currentDoor != null)
            {
                currentDoor.Interact();
            }
            else if (currentObject != null)
            {
                currentObject.Interact();
            }
        }
    }

    // UI 활성화 여부 확인
    bool IsUIOpen()
    {
        if (InspectUIManager.Instance != null &&
            InspectUIManager.Instance.IsOpen)
            return true;

        if (PasswordUIManager.Instance != null &&
            PasswordUIManager.Instance.IsOpen)
            return true;

        if (TeaCupUIManager.Instance != null &&
            TeaCupUIManager.Instance.IsOpen)
            return true;

        if (ClockUIManager.Instance != null &&
            ClockUIManager.Instance.IsOpen)
            return true;

        if (DialogueUIManager.Instance != null &&
            DialogueUIManager.Instance.isTalking)
            return true;

        if (PhoneUIManager.Instance != null &&
            PhoneUIManager.Instance.IsOpen)
            return true;

        if (ExitPasswordUIManager.Instance != null &&
            ExitPasswordUIManager.Instance.IsOpen)
            return true;

        return false;
    }

    // 바라보고 있는 물체 확인
    void CheckInteraction()
    {
        currentDoor = null;
        currentObject = null;
        currentKey = null;
        currentSeasonBook = null;
        currentPainting = null;
        currentCup = null;
        currentClock = null;
        currentPhone = null;
        currentExitDoor = null;
        currentGramophone = null;

        interactionText = "";

        if (playerCamera == null)
            return;

        Ray ray = new Ray(
            playerCamera.transform.position,
            playerCamera.transform.forward
        );

        RaycastHit hit;

        if (Physics.Raycast(
            ray, out hit, interactionDistance))
        {
            // 현관문
            currentExitDoor =
                hit.collider.GetComponentInParent<ExitDoorInteraction>();

            if (currentExitDoor != null)
            {
                interactionText =
                    currentExitDoor.GetInteractionText();

                return;
            }

            // 열쇠
            currentKey =
                hit.collider.GetComponentInParent<KeyItem>();

            if (currentKey != null)
            {
                interactionText =
                    currentKey.GetInteractionText();

                return;
            }

            // 계절 책
            currentSeasonBook =
                hit.collider.GetComponentInParent<SeasonBook>();

            if (currentSeasonBook != null)
            {
                interactionText =
                    currentSeasonBook.GetInteractionText();

                return;
            }

            // 액자 퍼즐
            currentPainting =
                hit.collider.GetComponentInParent<PaintingPuzzle>();

            if (currentPainting != null)
            {
                interactionText =
                    currentPainting.GetInteractionText();

                return;
            }

            // 찻잔 퍼즐
            currentCup =
                hit.collider.GetComponentInParent<TeaCupInteraction>();

            if (currentCup != null)
            {
                interactionText =
                    currentCup.GetInteractionText();

                return;
            }

            // 시계 퍼즐
            currentClock =
                hit.collider.GetComponentInParent<ClockInteraction>();

            if (currentClock != null)
            {
                interactionText =
                    currentClock.GetInteractionText();

                return;
            }

            // 전화기
            currentPhone =
                hit.collider.GetComponentInParent<PhoneInteraction>();

            if (currentPhone != null)
            {
                interactionText =
                    currentPhone.GetInteractionText();

                return;
            }

            // 축음기
            currentGramophone =
                hit.collider.GetComponentInParent<GramophoneInteraction>();

            if (currentGramophone != null)
            {
                interactionText =
                    currentGramophone.GetInteractionText();

                return;
            }

            // 일반 문
            currentDoor =
                hit.collider.GetComponentInParent<DoorInteraction>();

            if (currentDoor != null)
            {
                interactionText =
                    currentDoor.GetInteractionText();

                return;
            }

            // 일반 조사 물체
            currentObject =
                hit.collider.GetComponentInParent<InspectableObject>();

            if (currentObject != null)
            {
                interactionText =
                    currentObject.GetInteractionText();
            }
        }
    }

    void OnGUI()
    {
        if (playerCamera == null)
            return;

        if (IsUIOpen())
            return;

        // 중앙 십자가
        GUIStyle crosshairStyle =
            new GUIStyle(GUI.skin.label);

        crosshairStyle.alignment =
            TextAnchor.MiddleCenter;

        crosshairStyle.fontSize = 24;
        crosshairStyle.normal.textColor = Color.white;

        GUI.Label(
            new Rect(
                Screen.width / 2f - 15,
                Screen.height / 2f - 15,
                30,
                30
            ),
            "+",
            crosshairStyle
        );

        // E키 상호작용 안내
        if (!string.IsNullOrEmpty(interactionText))
        {
            GUIStyle textStyle =
                new GUIStyle(GUI.skin.label);

            textStyle.alignment =
                TextAnchor.MiddleCenter;

            textStyle.fontSize = 20;
            textStyle.normal.textColor = Color.white;

            GUI.Label(
                new Rect(
                    Screen.width / 2f - 200,
                    Screen.height / 2f + 35,
                    400,
                    40
                ),
                interactionText,
                textStyle
            );
        }
    }
}