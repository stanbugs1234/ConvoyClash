using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using TMPro;
using ConvoyClash.Battle;

namespace ConvoyClash.Cards
{
    public class CardView : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
    {
        [SerializeField] Image _cardArt;
        [SerializeField] TMP_Text _nameLabel;
        [SerializeField] TMP_Text _costLabel;
        [SerializeField] GameObject _dragGhost;
        [SerializeField] GameObject _insufficientFuelOverlay;

        CardData _data;
        CardDeploymentSystem _deploySystem;
        bool _isDragging;

        public void Bind(CardData data, CardDeploymentSystem deploySystem)
        {
            _data = data;
            _deploySystem = deploySystem;
            _cardArt.sprite = data.CardArt;
            _nameLabel.text = data.DisplayName;
            _costLabel.text = data.FuelCost.ToString();
        }

        public void SetFuelInsufficient(bool insufficient)
        {
            _insufficientFuelOverlay.SetActive(insufficient);
        }

        public void OnPointerDown(PointerEventData e)
        {
            _isDragging = true;
            _dragGhost.SetActive(true);
        }

        public void OnDrag(PointerEventData e)
        {
            if (!_isDragging) return;
            _dragGhost.transform.position = e.position;
        }

        public void OnPointerUp(PointerEventData e)
        {
            _isDragging = false;
            _dragGhost.SetActive(false);

            if (_data != null && _deploySystem != null)
                _deploySystem.TryDeploy(_data, e.position);
        }
    }
}
