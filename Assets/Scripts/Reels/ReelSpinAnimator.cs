using UnityEngine;
using System.Collections;
using SlotMachine.Core;
namespace SlotMachine.Reels {
public class ReelSpinAnimator : MonoBehaviour {
 public IEnumerator Spin(System.Action<SlotSymbol> show,SlotSymbol result,float duration){float elapsed=0;while(elapsed<duration){show((SlotSymbol)Random.Range(0,5));elapsed+=Time.deltaTime;yield return new WaitForSeconds(.055f);}show(result);}
}
}
using System.Collections;



