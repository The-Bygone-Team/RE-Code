using Mono.Cecil.Cil;
using MonoMod.Cil;
using System;

namespace ReclaimingEntropy;

public static class AntiGravHooks
{
    internal static void Register()
    {
        IL.AntiGravity.BrokenAntiGravity.Update += BrokenAntiGravity_Update;
    }

    private static void BrokenAntiGravity_Update(ILContext il)
    {
        try
        {
            ILCursor c = new(il);
            c.GotoNext(MoveType.After, x=>x.MatchCall("UnityEngine.Random", "Range") && x.Next.MatchStfld<AntiGravity.BrokenAntiGravity>("counter"));
            c.Emit(OpCodes.Ldarg_0);
            c.EmitDelegate<Func<int, AntiGravity.BrokenAntiGravity, int>>(static delegate (int orig, AntiGravity.BrokenAntiGravity self)
            {
                if(self.game.world is World wr && string.Equals(wr.name, "REMS", StringComparison.OrdinalIgnoreCase))
                {
                    return UnityEngine.Random.Range(120, 401);
                }
                else
                {
                    return orig;
                }
            });
        }
        catch (Exception ex)
        {
            Plugin.l.LogError("Broken Anti Grav hook failed\n" + ex);
        }
    }
}
