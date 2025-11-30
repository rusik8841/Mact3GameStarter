using UnityEngine;
using System.Collections.Generic;

public class Tile : MonoBehaviour
{
    public static Tile previousSelected;
    public bool isSelected;
    public SpriteRenderer render;

    // Направления для поиска соседей и матчей
    public static Vector2[] adjacentDirections = {
        Vector2.up, Vector2.down, Vector2.left, Vector2.right
    };

    private bool matchFound = false;

    void Start()
    {
        render = GetComponent<SpriteRenderer>();
    }

    public void Select()
    {
        isSelected = true;
        render.color = Color.yellow;
        previousSelected = this;
    }

    public void Deselect()
    {
        isSelected = false;
        render.color = Color.white;
        previousSelected = null;
    }

    void OnMouseDown()
    {
        if (render.sprite == null || BoardManager.instance.IsShifting)
            return;

        if (isSelected)
        {
            Deselect();
        }
        else
        {
            if (previousSelected == null)
            {
                Select();
            }
            else
            {
                if (GetAllAdjacentTiles().Contains(previousSelected.gameObject))
                {
                    SwapSprite(previousSelected.render);

                    // Проверяем матч у обеих плиток
                    previousSelected.ClearAllMatches();
                    ClearAllMatches();

                    previousSelected.Deselect();
                }
                else
                {
                    previousSelected.Deselect();
                    Select();
                }
            }
        }
    }

    public void SwapSprite(SpriteRenderer render2)
    {
        if (render.sprite == render2.sprite)
            return;

        Sprite temp = render2.sprite;
        render2.sprite = render.sprite;
        render.sprite = temp;

        SFXManager.instance.PlaySFX(Clip.Swap);

        // Уменьшаем ходы при свайпе
        GUIManager.instance.MoveCounter--;
    }

    private GameObject GetAdjacent(Vector2 castDir)
    {
        RaycastHit2D hit = Physics2D.Raycast(transform.position, castDir, 1.1f);
        return hit.collider != null ? hit.collider.gameObject : null;
    }

    private List<GameObject> GetAllAdjacentTiles()
    {
        List<GameObject> adj = new List<GameObject>();
        foreach (Vector2 dir in adjacentDirections)
        {
            adj.Add(GetAdjacent(dir));
        }
        return adj;
    }

    private List<GameObject> FindMatch(Vector2 castDir)
    {
        List<GameObject> matchingTiles = new List<GameObject>();
        RaycastHit2D hit = Physics2D.Raycast(transform.position, castDir, 1.1f);
        while (hit.collider != null && hit.collider.GetComponent<SpriteRenderer>().sprite == render.sprite)
        {
            matchingTiles.Add(hit.collider.gameObject);
            hit = Physics2D.Raycast(hit.collider.transform.position, castDir, 1.1f);
        }
        return matchingTiles;
    }

    private void ClearMatch(Vector2[] paths)
    {
        List<GameObject> matchingTiles = new List<GameObject>();
        foreach (Vector2 dir in paths)
        {
            matchingTiles.AddRange(FindMatch(dir));
        }

        if (matchingTiles.Count >= 2) // +1 наша плитка = минимум 3
        {
            foreach (GameObject tile in matchingTiles)
            {
                tile.GetComponent<SpriteRenderer>().sprite = null;
            }
            matchFound = true;
        }
    }

    public void ClearAllMatches()
    {
        if (render.sprite == null)
            return;

        ClearMatch(new Vector2[] { Vector2.left, Vector2.right });
        ClearMatch(new Vector2[] { Vector2.up, Vector2.down });

        if (matchFound)
        {
            render.sprite = null;
            matchFound = false;

            // Перезапуск поиска пустых плиток
            BoardManager board = BoardManager.instance;
            if (board != null)
            {
                board.StopAllCoroutines();
                board.StartCoroutine(board.FindNullTiles());
            }

            SFXManager.instance.PlaySFX(Clip.Clear);
        }
    }
}