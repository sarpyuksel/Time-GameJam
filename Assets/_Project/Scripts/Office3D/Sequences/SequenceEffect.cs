using System.Collections;
using UnityEngine;

namespace Jam.Office3D.Sequences
{
    /// <summary>
    /// Dönüş sekansının tek adımı. ReturnSequence sırayla Run()'ı bekler. Alt sınıflar tek bir işi yapar
    /// (fatura at, ekran kes, telefon titret, lamba yak, ödül pop).
    /// </summary>
    public abstract class SequenceEffect : MonoBehaviour
    {
        public abstract IEnumerator Run();
    }
}
