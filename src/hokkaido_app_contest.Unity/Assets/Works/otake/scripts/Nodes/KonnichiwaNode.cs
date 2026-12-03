using Cysharp.Threading.Tasks;
using System.Threading;
using UnityEngine;

public class KonnichiwaNode : ExecuteNode
{
    [SerializeField] private GameObject AisatuText;
    [SerializeField] StageModeManager stageModeManager;

    private void Start()
    {
        AisatuText.SetActive(false);
    }
    public override UniTask Execute(Transform target, CancellationToken ct)
    {
       AisatuText.SetActive(true);
        stageModeManager.isClear = true;
        return UniTask.CompletedTask;
    }

    public override void RemoveNode(CalculationNode rmNode)
    { }

    public override bool AttachNode(object node)
    {
        return true;
    }
}
