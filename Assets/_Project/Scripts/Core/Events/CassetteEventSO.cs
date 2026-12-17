using Jam.Core.Data;
using UnityEngine;

namespace Jam.Core.Events
{
    [CreateAssetMenu(menuName = "Jam/Events/Cassette Event", fileName = "EVT_")]
    public sealed class CassetteEventSO : GameEventSO<CassetteDefinitionSO> { }
}
