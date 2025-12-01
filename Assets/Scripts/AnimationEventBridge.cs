using UnityEngine;

public class AnimationEventBridge : MonoBehaviour
{
    public Unit unitParent;
    
    public void HitFrame()
    {
        unitParent.HitFrame();
    }

    public void HealFrame()
    {
        unitParent.HealFrame();
    }
}
