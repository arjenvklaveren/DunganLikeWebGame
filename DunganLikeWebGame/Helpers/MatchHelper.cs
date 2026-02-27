using DunganLikeWebGame.Entities;
using DunganLikeWebGame.Objects.DTOs;
using DunganLikeWebGame.Objects.Enums;

namespace DunganLikeWebGame.Helpers
{
    public static class MatchHelper
    {
        static Dictionary<PuckType, List<PuckType>> typeMatchupMatrix = new Dictionary<PuckType, List<PuckType>>
        {
            { PuckType.Fire, new List<PuckType> { PuckType.Earth, PuckType.TwoPlaceHolder, PuckType.SpecialPlaceholder } },
            { PuckType.Earth, new List<PuckType> { PuckType.Water, PuckType.ThreePlaceHolder, PuckType.SpecialPlaceholder } },
            { PuckType.Water, new List<PuckType> { PuckType.Fire, PuckType.OnePlaceHolder, PuckType.SpecialPlaceholder } },

            { PuckType.OnePlaceHolder, new List<PuckType> { PuckType.Fire, PuckType.Earth, PuckType.TwoPlaceHolder } },
            { PuckType.TwoPlaceHolder, new List<PuckType> { PuckType.Earth, PuckType.Water, PuckType.ThreePlaceHolder } },
            { PuckType.ThreePlaceHolder, new List<PuckType> { PuckType.Water, PuckType.Fire, PuckType.OnePlaceHolder } },

            { PuckType.SpecialPlaceholder, new List<PuckType> { PuckType.OnePlaceHolder, PuckType.TwoPlaceHolder, PuckType.ThreePlaceHolder } }
        };

        public static MovesResult ResolveMoves(Move userMove, Move opponentMove)
        {
            PuckType userPuckType = userMove.UsedPuck!.PuckDefinition!.PuckType;
            PuckType opponentPuckType = opponentMove.UsedPuck!.PuckDefinition!.PuckType;

            if (userPuckType != opponentPuckType)
            {
                if (typeMatchupMatrix[userPuckType].Contains(opponentPuckType))
                {
                    return MovesResult.Win;
                }
                else if (typeMatchupMatrix[opponentPuckType].Contains(userPuckType))
                {
                    return MovesResult.Lost;
                }
                else return MovesResult.Draw;
            }
            else
            {
                int userPuckPower = userMove.UsedPuck!.PuckDefinition.PowerLevel;
                int opponentPuckPower = opponentMove.UsedPuck!.PuckDefinition.PowerLevel;

                if (userPuckPower == opponentPuckPower) return MovesResult.Draw;
                else return userPuckPower > opponentPuckPower ? MovesResult.Win : MovesResult.Lost;
            }
        }
        
        public static (int, int) GetMatchScore(MatchDTO match)
        {
            var score = (0, 0);
            List<Move> matchMoves = match.Moves.ToList();

            if (matchMoves.Count == 0) return (0, 0);
            if (matchMoves.Count % 2 != 0) matchMoves.RemoveAt(matchMoves.Count - 1);

            for (int i = 0; i < matchMoves.Count; i += 2)
            {
                MovesResult movesResult = ResolveMoves(matchMoves[i], matchMoves[i+1]);
                if (movesResult == MovesResult.Win) score.Item1++;
                else if (movesResult == MovesResult.Lost) score.Item2++;
            }

            return score;
        }
    };
}