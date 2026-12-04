using UnityEngine;

[CreateAssetMenu(fileName = "NewPlantEntry", menuName = "Apothecary/Plant Entry")]
public class PlantData : ScriptableObject
{
    public string plantName;
    public Sprite plantImage;
    [TextArea(3, 6)]
    public string appearanceDescription;
    [TextArea(2, 4)]
    public string makesDescription;
}
