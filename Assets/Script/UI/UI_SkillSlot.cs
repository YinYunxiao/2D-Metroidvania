using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;


public class UI_SkillSlot : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] private SkillName skillName;
    [SerializeField] private SkillName[] precondition;
    [SerializeField] private SkillName[] banned;
    [SerializeField] private Skill skill;
    private UI_SkillInfo skillInfo;

    private void Start()
    {
        SkillManager.instance.Initialize();
        skill = SkillManager.instance.GetSkill(skillName);
        CheckUnlock();
    }

    private void CheckUnlock()
    {
        if (skill.skillUnlocked)
        {
            GetComponentInChildren<TextMeshProUGUI>().color = Color.white;
        }
        else
        {
            GetComponentInChildren<TextMeshProUGUI>().color = Color.gray;
        }
    }

    public void UnlockSkill()
    {
        foreach (SkillName _skill in precondition)
        {
            if (!SkillManager.instance.GetSkill(_skill).skillUnlocked)
            {
                return;
            }
        }
        foreach (SkillName _skill in banned)
        {
            if (SkillManager.instance.GetSkill(_skill).skillUnlocked)
            {
                return;
            }
        }
        skill.skillUnlocked = true;
        CheckUnlock();
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        skillInfo = Instantiate(SkillManager.instance.skillInfoPrefab, transform.parent).GetComponent<UI_SkillInfo>();
        skillInfo.transform.position = transform.position + new Vector3(5f, 0, 0);
        skillInfo.SetSkill(skill);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        Destroy(skillInfo.gameObject);
    }
}
