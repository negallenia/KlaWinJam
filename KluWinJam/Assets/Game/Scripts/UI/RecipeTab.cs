using System;
using KluJam.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace KluJam.UI
{
    public class RecipeTab : MonoBehaviour
    {
        [Serializable]
        public class Recipe
        {
            public EnemyAttack attack;
            public string title;
            public Sprite picture;
            // public string transmission;
        }

        public GameSession session;
        public TMP_Text title;
        public Image picture;
        public Button tabButton;
        public Button closeArea;
        public GameObject overlay;
        public Graphic newRecipeGlow;
        public Recipe[] recipes;
        public GameObject emptyMessage;

        float blink;

        void OnEnable()
        {
            session.AttackTriggered += OnAttack;
            tabButton.onClick.AddListener(Toggle);
            // if closeArea is clicked, close the tab
            if (closeArea) closeArea.onClick.AddListener(Close);
            overlay.SetActive(false);
            Show(EnemyAttack.None);
        }

        void OnDisable()
        {
            session.AttackTriggered -= OnAttack;
            tabButton.onClick.RemoveListener(Toggle);
            if (closeArea) closeArea.onClick.RemoveListener(Close);
        }

        void Toggle()
        {
            overlay.SetActive(!overlay.activeSelf);
            blink = 0;
        }

        //close
        void Close()
        {
            overlay.SetActive(false);
        }

        //on  attack, show the recipe for that attack
        void OnAttack(EnemyAttack attack)
        {
            Show(attack);
            if (attack != EnemyAttack.None && !overlay.activeSelf)
            {
                blink = 3f;
            }
    


        }

        void Show(EnemyAttack attack)
        {
            var r = Array.Find(recipes, x => x.attack == attack);
            bool has = r != null && r.picture != null;
            picture.gameObject.SetActive(has);
            if (has) picture.sprite = r.picture;
            title.text = has ? r.title : "Recipe";
            if (emptyMessage) emptyMessage.SetActive(!has);
        }

        void Update()
        {
            if (!newRecipeGlow) return;
            if (blink > 0)
            {
                blink -= Time.unscaledDeltaTime;
                newRecipeGlow.enabled = Mathf.Repeat(blink, 0.5f) > 0.25f;
            }
            else
            {
                newRecipeGlow.enabled = false;
            }
        }

    }
}