using UnityEngine;

namespace ActionAdventure.Enemies
{
    /// <summary>
    /// Anything the player's attack can damage. One mechanism, several bodies: the sentry prototype and the
    /// radial pursuer both answer to it, so <see cref="ActionAdventure.Player.PlayerCombat"/> never names a body.
    /// </summary>
    public interface IDamageable
    {
        bool IsAlive { get; }

        /// <summary>Applies damage. Returns whether the target is still alive; <paramref name="wasFinal"/> marks the killing blow.</summary>
        bool TakeDamage(float amount, out bool wasFinal);
    }
}
