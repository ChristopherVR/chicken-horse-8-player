// Names and signatures only, for builds without the game. See docs/architecture.md.

namespace UnityEngine.EventSystems
{
    public abstract class UIBehaviour : UnityEngine.MonoBehaviour
    {
    }
}

namespace UnityEngine.UI
{
    public abstract class Graphic : UnityEngine.EventSystems.UIBehaviour
    {
    }

    public abstract class HorizontalOrVerticalLayoutGroup : UnityEngine.UI.LayoutGroup
    {
        public bool childScaleWidth { get => throw null; set => throw null; }
        public bool childScaleHeight { get => throw null; set => throw null; }
    }

    public class Image : UnityEngine.UI.MaskableGraphic
    {
    }

    public abstract class LayoutGroup : UnityEngine.EventSystems.UIBehaviour
    {
    }

    public abstract class MaskableGraphic : UnityEngine.UI.Graphic
    {
    }

    public class Text : UnityEngine.UI.MaskableGraphic
    {
    }
}
