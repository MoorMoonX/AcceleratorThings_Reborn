using System.Collections.Generic;
using HarmonyLib;
using Il2Cpp;
using Il2CppMonomiPark.SlimeRancher.Player.CharacterController;
using MelonLoader;
using UnityEngine;

namespace AcceleratorThings
{
    // The player is moved by the kinematic character controller, which ignores Unity's
    // Physics.IgnoreCollision pairs. While the ring's launch cooldown is running, reject the
    // ring's own mesh in the controller's collision validity check so the launched player
    // does not hit the accelerator they just came out of.
    [HarmonyPatch(typeof(SRCharacterController), nameof(SRCharacterController.IsColliderValidForCollisions))]
    internal static class PlayerAcceleratorCollisionPatch
    {
        private static void Postfix(SRCharacterController __instance, Collider coll, ref bool __result)
        {
            if (__result && PlayerAccelerator.ShouldIgnoreRing(__instance, coll))
                __result = false;
        }
    }

    [RegisterTypeInIl2Cpp]
    public class PlayerAccelerator : SRBehaviour
    {
        public PlayerAccelerator(IntPtr ptr) : base(ptr) { }

        public static SECTR_AudioCue launchedCue;

        public double timeBetweenLaunches = 1;

        private struct IgnoredRing
        {
            public SRCharacterController controller;
            public MeshCollider collider;
            public PlayerAccelerator owner;
        }

        private static readonly Dictionary<int, IgnoredRing> ignoredRings = new Dictionary<int, IgnoredRing>();

        private double nextLaunch = 0.0;
        private Collider currPlayerCol;

        internal static bool ShouldIgnoreRing(SRCharacterController controller, Collider coll)
        {
            if (ignoredRings.Count == 0)
                return false;
            try
            {
                if (controller == null || coll == null)
                    return false;
                int id = controller.GetInstanceID();
                IgnoredRing entry;
                if (!ignoredRings.TryGetValue(id, out entry))
                    return false;
                if (entry.owner == null || entry.owner.nextLaunch <= 0.0 ||
                    entry.controller == null || entry.collider == null)
                {
                    ignoredRings.Remove(id);
                    return false;
                }
                return coll.GetInstanceID() == entry.collider.GetInstanceID();
            }
            catch
            {
                return false;
            }
        }

        private static void ReleaseRings(PlayerAccelerator owner)
        {
            List<int> keys = null;
            foreach (KeyValuePair<int, IgnoredRing> pair in ignoredRings)
            {
                if (ReferenceEquals(pair.Value.owner, owner))
                {
                    if (keys == null)
                        keys = new List<int>();
                    keys.Add(pair.Key);
                }
            }
            if (keys != null)
                for (int i = 0; i < keys.Count; i++)
                    ignoredRings.Remove(keys[i]);
        }

        private void IgnoreRing(SRCharacterController controller, MeshCollider ring)
        {
            if (controller == null || ring == null)
                return;
            ignoredRings[controller.GetInstanceID()] = new IgnoredRing
            {
                controller = controller,
                collider = ring,
                owner = this
            };
        }

        public void OnDisable()
        {
            ReleaseRings(this);
        }

        public void OnDestroy()
        {
            ReleaseRings(this);
        }

        public void Update()
        {
            if (nextLaunch > 0.0)
            {
                nextLaunch -= Time.deltaTime;
                if (nextLaunch <= 0.0)
                {
                    nextLaunch = 0.0;
                    ReleaseRings(this);
                    Physics.IgnoreCollision(currPlayerCol, GetComponentInParent<MeshCollider>(), false);
                }
            }
        }

        public void OnTriggerEnter(Collider other)
        {
            if (nextLaunch > 0.0)
                return;

            IdentifiableActor ident = other.GetComponent<IdentifiableActor>();
            if (ident == null || !ident.identType.IsPlayer)
                return;

            // Co-op: only the local player reported by Lycoreia's SDK may be launched.
            // Any unresolved lookup counts as "cannot confirm" and skips the player.
            if (CoopGuard.InSession && !CoopGuard.IsLocalPlayer(ident.transform))
                return;

            if (currPlayerCol)
                Physics.IgnoreCollision(currPlayerCol, GetComponentInParent<MeshCollider>(), false);
            currPlayerCol = other;
            Physics.IgnoreCollision(other, GetComponentInParent<MeshCollider>());

            SRCharacterController controller = ident.GetComponent<SRCharacterController>();
            nextLaunch = timeBetweenLaunches;
            IgnoreRing(controller, GetComponentInParent<MeshCollider>());

            controller.BaseVelocity = transform.forward * 600;

            SECTR_AudioSystem.Play(launchedCue, transform.position, false);
        }
    }
}
