using UnityEngine;

namespace DominJgon.Crowd
{
    [CreateAssetMenu(fileName = "CrowdColorDefinition", menuName = "DominJgon/Crowd/new CrowdColorDefinition",
        order = 0)]
    public class CrowdColorDefinitionSO : ScriptableObject
    {
        [SerializeField] private Color[] _skinColors = { Color.burlywood };
        [SerializeField] private Color[] _shirtColors = { Color.whiteSmoke };
        [SerializeField] private Color[] _pantsColors = { Color.lightSlateGray };

        public Color GetSkinColorByIndex(int index) => _skinColors[index % _skinColors.Length];
        public int GetSkinColorCount() => _skinColors.Length;
        public Color GetShirtColorByIndex(int index) => _shirtColors[index % _shirtColors.Length];
        public int GetShirtColorCount() => _shirtColors.Length;
        public Color GetPantsColorByIndex(int index) => _pantsColors[index % _pantsColors.Length];
        public int GetPantsColorCount() => _pantsColors.Length;
    }
}