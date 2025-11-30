using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BoardManager : MonoBehaviour
{
    public static BoardManager instance;
    public List<Sprite> characters = new List<Sprite>();
    public GameObject tile;
    public int xSize = 8, ySize = 12;
    private GameObject[,] tiles;
    public bool IsShifting { get; set; }

    void Start()
    {
        instance = this;
        Vector2 offset = tile.GetComponent<SpriteRenderer>().bounds.size;
        CreateBoard(offset.x, offset.y);
    }

    private void CreateBoard(float xOffset, float yOffset)
    {
        tiles = new GameObject[xSize, ySize];
        float startX = transform.position.x;
        float startY = transform.position.y;

        Sprite[] previousLeft = new Sprite[ySize];
        Sprite previousBelow = null;

        for (int x = 0; x < xSize; x++)
        {
            for (int y = 0; y < ySize; y++)
            {
                GameObject newTile = Instantiate(tile, new Vector3(startX + (xOffset * x), startY + (yOffset * y), 0), Quaternion.identity);
                tiles[x, y] = newTile;
                newTile.transform.parent = transform;

                // Избегаем стартовых матчей
                List<Sprite> possible = new List<Sprite>(characters);
                if (y < ySize) possible.Remove(previousLeft[y]);
                if (previousBelow != null) possible.Remove(previousBelow);
                if (possible.Count == 0) possible.Add(characters[0]);

                Sprite newSprite = possible[Random.Range(0, possible.Count)];
                newTile.GetComponent<SpriteRenderer>().sprite = newSprite;

                previousLeft[y] = newSprite;
                previousBelow = newSprite;
            }
            previousBelow = null;
        }
    }

    public IEnumerator FindNullTiles()
    {
        for (int x = 0; x < xSize; x++)
        {
            for (int y = 0; y < ySize; y++)
            {
                if (tiles[x, y].GetComponent<SpriteRenderer>().sprite == null)
                {
                    yield return StartCoroutine(ShiftTilesDown(x, y));
                    break;
                }
            }
        }

        // После сдвига — проверяем на новые матчи (комбо)
        for (int x = 0; x < xSize; x++)
        {
            for (int y = 0; y < ySize; y++)
            {
                tiles[x, y].GetComponent<Tile>().ClearAllMatches();
            }
        }
    }

    private IEnumerator ShiftTilesDown(int x, int yStart, float shiftDelay = 0.03f)
    {
        IsShifting = true;
        List<SpriteRenderer> renders = new List<SpriteRenderer>();
        int nullCount = 0;

        for (int y = yStart; y < ySize; y++)
        {
            SpriteRenderer r = tiles[x, y].GetComponent<SpriteRenderer>();
            if (r.sprite == null)
                nullCount++;
            renders.Add(r);
        }

        for (int i = 0; i < nullCount; i++)
        {
            yield return new WaitForSeconds(shiftDelay);
            for (int k = 0; k < renders.Count - 1; k++)
            {
                renders[k].sprite = renders[k + 1].sprite;
                renders[k + 1].sprite = GetNewSprite(x, ySize - 1);
            }
            GUIManager.instance.Score += 50; // +50 очков за каждую упавшую плитку
        }

        IsShifting = false;
    }

    private Sprite GetNewSprite(int x, int y)
    {
        List<Sprite> possible = new List<Sprite>(characters);

        // Избегаем случайных матчей при генерации
        if (x > 0)
            possible.Remove(tiles[x - 1, y].GetComponent<SpriteRenderer>().sprite);
        if (x < xSize - 1)
            possible.Remove(tiles[x + 1, y].GetComponent<SpriteRenderer>().sprite);
        if (y > 0)
            possible.Remove(tiles[x, y - 1].GetComponent<SpriteRenderer>().sprite);

        if (possible.Count == 0)
            return characters[Random.Range(0, characters.Count)];

        return possible[Random.Range(0, possible.Count)];
    }
}