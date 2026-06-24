using System.Collections;
using UnityEngine;
using ConvoyClash.Cards;

namespace ConvoyClash.Units
{
    public abstract class SpellBase : MonoBehaviour
    {
        protected SpellCardData Data;
        protected string OwnerId;

        public virtual void Activate(SpellCardData data, Vector3 position, string ownerId)
        {
            Data = data;
            OwnerId = ownerId;
            transform.position = position;
            StartCoroutine(SpellLifetime());
        }

        IEnumerator SpellLifetime()
        {
            yield return new WaitForSeconds(Data.ActivationDelay);
            OnActivate();
            yield return new WaitForSeconds(Data.Duration);
            OnExpire();
            Destroy(gameObject);
        }

        protected abstract void OnActivate();

        protected virtual void OnExpire() { }
    }
}
