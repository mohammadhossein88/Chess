using System.Collections.Generic;
using UnityEngine;

public abstract class PlayerTakeTurn

{
    protected PlayerFeature PlayerFeature;

    public PlayerTakeTurn(PlayerFeature playerFeature)
    {
        PlayerFeature = playerFeature;
    }

    public abstract void PlayerChoosePieces();
    public abstract void PlayerMoveThePieces();
    public abstract void PlayerChangeTurn();
    

}
