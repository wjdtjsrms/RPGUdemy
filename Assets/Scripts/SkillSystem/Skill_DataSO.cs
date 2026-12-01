namespace SSunSoft.RPGUdemy
{
    using UnityEngine;

    [CreateAssetMenu(menuName = "RPG Setup/Skill Data", fileName = "Skill data - ")]
    public class Skill_DataSO : ScriptableObject
    {
        public int cost;
        public SkillType skillType;
        public SkillUpgradType upgradType;

        [Header("Skill Description")]
        public string displayName;
        [TextArea]
        public string description;
        public Sprite icon;

    }
}