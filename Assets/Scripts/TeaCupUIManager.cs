using UnityEngine;
using TMPro;
using System.Collections;

public class TeaCupUIManager : MonoBehaviour
{
    public static TeaCupUIManager Instance;

    [Header("찻잔 조사 UI")]
    public GameObject teaCupPanel;
    public TMP_Text titleText;
    public TMP_Text contentText;

    [Header("3D 모델 조사 설정")]
    public Camera inspectCamera;
    public CupRotate cupRotate;

    [Header("조사용 찻잔 목록")]
    public GameObject[] previewCups;

    [Header("플레이어")]
    public PlayerMovement playerMovement;

    public bool IsOpen { get; private set; }

    private GameObject currentCup;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        teaCupPanel.SetActive(false);
        inspectCamera.enabled = false;

        HideAllCups();
    }

    void Update()
    {
        if (IsOpen && Input.GetKeyDown(KeyCode.Escape))
        {
            CloseUI();
        }
    }

    void HideAllCups()
    {
        foreach (GameObject cup in previewCups)
        {
            if (cup != null)
            {
                cup.SetActive(false);
            }
        }
    }

    public void OpenUI(
        string cupName,
        string cupDescription,
        GameObject previewCup)
    {
        if (IsOpen || previewCup == null)
            return;

        HideAllCups();

        currentCup = previewCup;

        titleText.text = cupName;
        contentText.text = cupDescription;

        currentCup.SetActive(true);

        cupRotate.SetTarget(currentCup.transform);

        teaCupPanel.SetActive(true);
        inspectCamera.enabled = true;

        IsOpen = true;

        if (playerMovement != null)
        {
            playerMovement.enabled = false;
        }

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void CloseUI()
    {
        if (!IsOpen)
            return;

        cupRotate.ResetRotation();

        HideAllCups();

        currentCup = null;

        teaCupPanel.SetActive(false);
        inspectCamera.enabled = false;

        IsOpen = false;

        StartCoroutine(RestorePlayer());
    }

    IEnumerator RestorePlayer()
    {
        yield return null;

        while (Input.GetKey(KeyCode.Escape))
        {
            yield return null;
        }

        if (IsOpen)
            yield break;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        if (playerMovement != null)
        {
            playerMovement.enabled = true;
        }

        // 모든 찻잔을 조사했는지 확인
        if (TeaCupPuzzleManager.Instance != null)
        {
            TeaCupPuzzleManager.Instance.CheckAllCups();
        }
    }
}