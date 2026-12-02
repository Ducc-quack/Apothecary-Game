using UnityEngine;
using System.Collections.Generic;

public class MailSelector : MonoBehaviour
{
    public List<MailData>[] _itemsets;
    
    public List<MailData> GetRandomSet()
    {
        return _itemsets[Random.Range(0, _itemsets.Length)];
    }
}