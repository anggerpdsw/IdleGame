using UnityEngine;
using IdleDefenseSurvival.Manager;

namespace IdleDefenseSurvival.Pet.Behavior
{
    /// <summary>
    /// Basic projectile attack action.
    /// Spawns projectile from pool, applies modifiers to damage.
    /// Integrates with existing ProjectilePool system.
    /// </summary>
    public class BasicAttackAction : IAction
    {
        public bool Execute(IBehaviorContext context, ActionModifierData modifiers)
        {
            if (!context.HasValidTarget) return false;

            var projectilePool = ProjectilePool.Instance;
            if (projectilePool == null) return false;

            var projectile = projectilePool.Get();
            if (projectile == null) return false;

            // Position at pet location
            projectile.transform.position = context.PetPosition;

            projectile.InitializeFromPet(
                context.CurrentTarget,
                context.Pet,
                modifiers.DamageMultiplier);

            return true;
        }
    }
}
