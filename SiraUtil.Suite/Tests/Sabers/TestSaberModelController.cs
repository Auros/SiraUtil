using SiraUtil.Interfaces;
using SiraUtil.Services;
using UnityEngine;
using Zenject;

namespace SiraUtil.Suite.Tests.Sabers
{
    internal class TestSaberModelController : SaberModelController, IColorable, IPreSaberModelInit
    {
        [Inject]
        private readonly IMenuControllerAccessor _menuControllerAccessor = null!;

        private Renderer[]? _renderers;
        private Color _color;

        public Color Color
        {
            get => _color;
            set
            {
                _color = value;

                if (_renderers != null)
                {
                    MaterialPropertyBlock propertyBlock = new();
                    propertyBlock.SetColor("_Color", value * new Color(0.5f, 0.5f, 0.5f, 0f));
                    propertyBlock.SetColor("_RimLightColor", value);

                    foreach (Renderer renderer in _renderers)
                    {
                        renderer.SetPropertyBlock(propertyBlock);
                    }
                }
            }
        }

        public bool PreInit(Transform parent, Saber saber)
        {
            Material material = _menuControllerAccessor.LeftController.transform.Find("MenuHandle/Normal").GetComponent<Renderer>().sharedMaterial;

            _renderers =
            [
                // same dimensions as the base game's saber, which goes from z = -0.17 to z = 1
                CreatePrimitive(PrimitiveType.Cube, new Vector3(0f, 0f, 0.415f), new Vector3(0.035f, 0.035f, 1.17f), material),
                CreatePrimitive(PrimitiveType.Sphere, new Vector3(0f, 0f, 1f), new Vector3(0.1f, 0.1f, 0.1f), material),
            ];

            Color = _colorManager.ColorForSaberType(saber.saberType);

            return true;
        }

        private Renderer CreatePrimitive(PrimitiveType type, Vector3 position, Vector3 scale, Material material)
        {
            GameObject g = GameObject.CreatePrimitive(type);
            g.transform.SetParent(transform, false);
            g.transform.localPosition = position;
            g.transform.localScale = scale;

            Renderer renderer = g.GetComponent<Renderer>();
            renderer.sharedMaterial = material;
            return renderer;
        }
    }
}