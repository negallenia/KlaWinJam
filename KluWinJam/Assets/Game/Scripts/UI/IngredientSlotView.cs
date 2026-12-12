using KluJam.Content;
using KluJam.Crafting;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace KluJam.UI
{
    // One recipe entry wth icon on top, name underneath, order number in the corner.
    public class IngredientSlotView : MonoBehaviour
    {
        public Image background, icon;
        public TMP_Text nameLabel, orderLabel, checkLabel;

        SpriteAnim anim;
        UiSkin skin;

        public void Show(int index, MaterialId id, GameContent content)
        {
            var m = content.FindMaterial(id);
            skin = content.skin;
            anim = m != null ? m.sprite : new SpriteAnim();
            nameLabel.text = content.MaterialName(id);
            orderLabel.text = (index + 1).ToString();
            icon.color = anim.HasFrames ? Color.white : m != null ? m.color : Color.white;
            icon.preserveAspect = true;
            SetCollected(false);
        }

        public void SetCollected(bool on)
        {
            checkLabel.enabled = on;
            if (skin == null) return;
            background.color = on ? skin.slotCollectedColor : skin.slotColor;
            nameLabel.color = orderLabel.color = on ? skin.onPrimary : skin.body;
        }

        void Update()
        {
            if (anim != null) icon.sprite = anim.At(Time.time);
        }
    }
}
