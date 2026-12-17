using UnityEngine;

namespace Jam.Core.Interaction
{
    /// <summary>3D ofisteki HER etkileşimli obje bunu uygular (kapı, otomat, mühür, telefon, kaset, hayalet).</summary>
    public interface IInteractable
    {
        /// <summary>Inspector'dan gelir. Örn. "[E] Mühürle"</summary>
        string Prompt { get; }

        /// <summary>Beat'e/duruma göre şu an etkileşime uygun mu?</summary>
        bool CanInteract(GameObject interactor);

        void Interact(GameObject interactor);
    }
}
