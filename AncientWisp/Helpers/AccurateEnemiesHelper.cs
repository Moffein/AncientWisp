using EntityStates.MoffeinAncientWispSkills;
using RoR2;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace AncientWisp.Helpers
{
    //Keep AccurateEnemies references out of EntityStates, since other mods may read the IL of every state method.
    internal static class AccurateEnemiesHelper
    {
        [MethodImpl(MethodImplOptions.NoInlining | MethodImplOptions.NoOptimization)]
        internal static Ray PredictAimRay(Ray aimRay, CharacterBody body, TeamIndex team)
        {
            if (body && !body.isPlayerControlled && (AccurateEnemies.AccurateEnemiesPlugin.alwaysAllowBosses || !AccurateEnemies.AccurateEnemiesPlugin.eliteOnly || body.isElite))
            {
                HurtBox targetHurtbox = AccurateEnemies.Util.GetMasterAITargetHurtbox(body.master);
                return AccurateEnemies.Util.PredictAimrayPS(aimRay, team, AccurateEnemies.AccurateEnemiesPlugin.basePredictionAngle, FireBarrage.projectilePrefab, targetHurtbox);
            }
            return aimRay;
        }
    }
}
