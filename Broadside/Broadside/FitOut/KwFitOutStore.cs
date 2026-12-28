using System;
using System.Collections.Generic;
using UnityEngine;

namespace Broadside
{
    /// <summary>
    /// A launched ship's fit-out in its ZDO, until all of it is placed: the pieces of the design's fit-out in the ship's frame
    /// (<see cref="Key"/>, packed as the ship's own blueprint is, <see cref="KwShipData"/>; written once, at launch) and which of
    /// them are done (<see cref="DoneKey"/>, <see cref="KwFitOutMarks"/>). Both are cleared when the last is done or the crew
    /// forgets it. The ship's own blueprint (<c>kw_ship</c>) never holds it, so it is in no price and no sea edit touches it.
    /// </summary>
    public static class KwFitOutStore
    {
        public const string Key = "bs_fitout", DoneKey = "bs_fitout_done";
        public static readonly int Hash = Key.GetStableHashCode(), DoneHash = DoneKey.GetStableHashCode();

        /// <summary>A ship just launched, on the launching game: the design's fit-out, if it has one, moved into the ship's frame; the pictures on it given to the server.</summary>
        public static void Launched(ZDO ship, KwBlueprint design, Vector3 origin)
        {
            if (design.FitOut.Count > 0)
                ship.Set(Hash, Pack(Moved(design.FitOut, -origin)));
            KwPictures.Share(design);
        }

        /// <summary>The same pieces, each moved.</summary>
        public static List<KwBpPiece> Moved(List<KwBpPiece> pieces, Vector3 by) =>
            pieces.ConvertAll(p => new KwBpPiece(p.Prefab, p.Position + by, p.Rotation, p.Data));

        public static string Pack(List<KwBpPiece> pieces)
        {
            KwBlueprint carrier = new KwBlueprint("fitout");
            carrier.Pieces.AddRange(pieces);
            return KwShipData.Pack(carrier);
        }

        /// <summary>The pieces a ship's text holds, at most <see cref="KwBpFile.MostFitOut"/>; none when it does not read.</summary>
        public static List<KwBpPiece> Unpack(string text)
        {
            try
            {
                List<KwBpPiece> pieces = KwShipData.Unpack(text)?.Pieces ?? new List<KwBpPiece>();
                return pieces.Count > KwBpFile.MostFitOut ? pieces.GetRange(0, KwBpFile.MostFitOut) : pieces;
            }
            catch (Exception e) when (e is FormatException || e is System.IO.IOException || e is System.IO.InvalidDataException)
            {
                Log.Warn($"Broadside: a ship's fit-out could not be read: {e.Message}");
                return new List<KwBpPiece>();
            }
        }

        /// <summary>On the ship's owner: nothing left to place.</summary>
        public static void Clear(ZDO ship)
        {
            ship.Set(Hash, "");
            ship.Set(DoneHash, "");
        }
    }
}
