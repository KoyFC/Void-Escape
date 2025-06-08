using UnityEngine;

[CreateAssetMenu(fileName = "Color Data", menuName = "Scriptable Objects/Color Data", order = 1)]
public class ColorDataSO : ItemDataSO
{
    [SerializeField] private ShipColor m_Color;

    public override ItemType Type => ItemType.Color;
    public override int ID => (int)m_Color;
}