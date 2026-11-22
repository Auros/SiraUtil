using HMUI;
using TMPro;
using UnityEngine;
using Zenject;

namespace SiraUtil.Submissions
{
    internal class SiraSubmissionViewController : ViewController
    {
        private MainMenuViewController _mainMenuViewController = null!;

        private CurvedTextMeshPro? _curvedText;

        public override void DidActivate(bool firstActivation, bool addedToHierarchy, bool screenSystemEnabling)
        {
            base.DidActivate(firstActivation, addedToHierarchy, screenSystemEnabling);
            if (firstActivation)
            {
                GameObject textGameObject = gameObject;
                _curvedText = textGameObject.AddComponent<CurvedTextMeshPro>();

                RectTransform transform = (RectTransform)textGameObject.transform;
                transform.SetParent(transform);
                transform.sizeDelta = new Vector2(-80f, 20f);

                _curvedText.alignment = TextAlignmentOptions.Center;
                _curvedText.font = _mainMenuViewController._soloButton.transform.Find("Text").GetComponent<TextMeshProUGUI>().font;
                _curvedText.fontSize = 3.5f;
                _curvedText.lineSpacing = -45f;
                _curvedText.gameObject.SetActive(false);
            }
        }

        public void Enabled(bool value)
        {
            if (_curvedText != null)
            {
                _curvedText.gameObject.SetActive(value);
            }
        }

        public void SetText(string text)
        {
            if (_curvedText != null)
            {
                _curvedText.text = text;
            }
        }

        [Inject]
        internal void Construct(MainMenuViewController mainMenuViewController)
        {
            _mainMenuViewController = mainMenuViewController;
        }
    }
}