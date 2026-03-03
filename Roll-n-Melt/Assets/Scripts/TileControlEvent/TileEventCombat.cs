using UnityEngine;
using UnityEngine.Tilemaps;


public class TileEventCombat : MonoBehaviour
{
    public Tilemap GroundTilemap;
    public Tilemap EncounterTile;

    [Range(0.1f, 100f)]
    public float EncounterChance = 2f;

    public void CheckTileEvent(Vector3 WorldPosition)
    {
        Vector3Int CellPosition = GroundTilemap.WorldToCell(WorldPosition);

        TileBase SteppedTile = EncounterTile.GetTile(CellPosition);

        if (SteppedTile == EncounterTile)
        {
            Debug.Log("Jugador ha pisado un tile de encuentro. Tirando para combate...");
            RollForCombat();
        }else
        {
            Debug.Log("Jugador ha pisado un tile sin evento de combate." + CellPosition);
        }
    }

    private void RollForCombat()
    {
        if (Random.Range(0f, 100f) <= EncounterChance)
        {
            Debug.Log("Combate Encontrado!");
            GameManager.Instance.EnterCombat("BattleScene");
        }
        else
        {
            Debug.Log("No hay combate esta vez.");
        }
    }
}
