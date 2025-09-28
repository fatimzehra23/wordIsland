using UnityEngine;

public class BlendSelector : MonoBehaviour
{
    public string blendText;
    public BlendBattleManager manager;

    public void OnClickBlend()
    {
        manager.CheckBlend(blendText);
    }
}
