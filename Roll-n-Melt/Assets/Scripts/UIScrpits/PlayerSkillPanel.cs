using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PlayerSkillPanel : MonoBehaviour
{
    public GameObject[] skillButtons;
    public TextMeshProUGUI[] skillBtnLabels;

    void Awake()
    {
        this.Hide();

        foreach (var btn in this.skillButtons)
        {
            btn.SetActive(false);
        }
    }

    public void ConfigureButtons(int index, string actionName)
    {
        this.skillButtons[index].SetActive(true);
        this.skillBtnLabels[index].text = actionName;
    }

    public void Show()
    {
        this.gameObject.SetActive(true);

    }

    public void Hide()
    {
        this.gameObject.SetActive(false);
    }
}
