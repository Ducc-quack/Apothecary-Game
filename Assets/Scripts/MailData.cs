using UnityEngine;

[CreateAssetMenu(fileName = "New Mail", menuName = "Mail/MailData")]
public class MailData : ScriptableObject
{
    public string id;
    public string MailName;
    public string Message;
    public ItemData itemData;
    public Sprite icon;
}
