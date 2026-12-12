using System.Collections.Generic;
using KluJam.Content;
using KluJam.Core;
using KluJam.Crafting;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace KluJam.UI
{
    public class RecipeView : MonoBehaviour
    {
        public GameSession session;
        public TMP_Text title, transmission, threat, gadgetName, feedback;
        public Image threatIcon, gadgetIcon;
        public RectTransform slotRow;
        public IngredientSlotView slotPrefab;

        readonly List<IngredientSlotView> slots = new List<IngredientSlotView>();

        void OnEnable()
        {
            session.PhaseStarted += Show;
            session.MaterialCollected += OnCollected;
            session.BoardReset += ClearCollected;
            session.Feedback += OnFeedback;
            session.StateChanged += OnState;
        }

        void OnDisable()
        {
            session.PhaseStarted -= Show;
            session.MaterialCollected -= OnCollected;
            session.BoardReset -= ClearCollected;
            session.Feedback -= OnFeedback;
            session.StateChanged -= OnState;
        }

        void Show(int index, PhaseDefinition p)
        {
            title.text = p.title;
            transmission.text = p.transmission;
            threat.text = "THREAT: " + p.threat;
            gadgetName.text = p.countermeasure;
            SetIcon(threatIcon, p.attackIcon);
            SetIcon(gadgetIcon, p.gadgetIcon);

            foreach (var s in slots) Destroy(s.gameObject);
            slots.Clear();
            for (int i = 0; i < p.recipe.Count; i++)
            {
                var s = Instantiate(slotPrefab, slotRow);
                s.Show(i, p.recipe[i], session.content);
                slots.Add(s);
            }
            feedback.text = "Rotate the tracks, then press DISPATCH.";
        }

        void OnCollected(int slot, MaterialId m)
        {
            // For Evgeniy to figure out: which slot a collected material belongs to,
            // and what a wrong/extra one should look like. Right now it just lights the slot up.
            if (slot >= 0 && slot < slots.Count) slots[slot].SetCollected(true);
        }

        void ClearCollected()
        {
            foreach (var s in slots) s.SetCollected(false);
        }

        void OnFeedback(string text) => feedback.text = text;

        void OnState(GameState s)
        {
            if (s == GameState.WarpReady) feedback.text = "Warp drive ready! Press WARP NOW.";
            else if (s == GameState.Failed) feedback.text = "Out of time.";
        }

        static void SetIcon(Image img, Sprite s)
        {
            img.sprite = s;
            img.enabled = s != null;
        }
    }
}
