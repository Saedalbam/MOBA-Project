using Game.Teams;
using Game.Units.Health;
using UnityEngine;

namespace Game.Units
{
    public interface IUnit
    {
        Transform Transform { get; }

        TeamType Team { get; }

        bool IsAlive { get; }

        UnitStats Stats { get; }

        IHealthProvider Health { get; }
    }
}