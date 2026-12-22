using System.Collections;
using SlotMachine.Core;
using UnityEngine;

namespace SlotMachine.Reels
{
    /// <summary>Cycles symbols quickly, eases the timing, then reveals a preselected result.</summary>
    public class ReelSpinAnimator : MonoBehaviour
    {
        public IEnumerator Spin(System.Action<SlotSymbol> showSymbol, SlotSymbol result, float duration)
        {
            float elapsed = 0f;
            while (elapsed < duration)
            {
                float progress = elapsed / duration;
                showSymbol((SlotSymbol)Random.Range(0, 5));
                float delay = Mathf.Lerp(0.045f, 0.18f, progress * progress);
                yield return new WaitForSeconds(delay);
                elapsed += delay;
            }

            showSymbol(result);
        }
    }
}
