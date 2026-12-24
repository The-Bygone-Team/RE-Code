using Mono.Cecil.Cil;
using MonoMod.Cil;
using UnityEngine;

namespace ReclaimingEntropy.GraphicStuff;

public static class Rot
{
    public static void Register()
    {
        IL.DangleFruit.ApplyPalette += DangleFruit_ApplyPalette;
    }
    public delegate Color RotColorHandler(Color rippleColor, DangleFruit self, RoomPalette palette);
    private static void DangleFruit_ApplyPalette(ILContext il)
    {
        try
        {
            ILCursor c = new(il);
            c.GotoNext(MoveType.After, x => x.MatchCall<RainWorld>("get_RippleColor"));
            c.Emit(OpCodes.Ldarg_0);
            c.Emit(OpCodes.Ldarg_3);
            c.EmitDelegate<RotColorHandler>(static delegate (Color rippleColor, DangleFruit self, RoomPalette palette)
            {
                return self.room?.world?.region.name == "RECL" ? palette.texture.GetPixel(31, 5) : rippleColor;
            });
        }
        catch(System.Exception ex)
        {
            Plugin.Log(ex.ToString());
        }
    }
}
