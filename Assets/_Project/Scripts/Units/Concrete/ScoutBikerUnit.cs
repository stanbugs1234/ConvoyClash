using System.Collections;
using UnityEngine;
using ConvoyClash.Cards;
using ConvoyClash.Battle;

namespace ConvoyClash.Units.Concrete
{
    public class ScoutBikerUnit : GroundUnit
    {
        const float NitroSpeed = 5.0f;
        const float NitroDuration = 2f;

        public override void Initialize(UnitCardData data, Lane lane, string ownerId)
        {
            base.Initialize(data, lane, ownerId);
            StartCoroutine(NitroBurst());
        }

        IEnumerator NitroBurst()
        {
            SetSpeedOverride(NitroSpeed);
            yield return new WaitForSeconds(NitroDuration);
            ClearSpeedOverride();
        }
    }
}
