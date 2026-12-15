using System.Collections;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// One vertical reel made of 4 recycled Images: one below the window, one on the
/// payline (centre), and two above.
/// </summary>
public class Reel : MonoBehaviour
{
    [SerializeField] private Image[] cells;          // exactly 4
    [SerializeField] private float cellHeight = 96f;
    [SerializeField] private float bounceDistance = 12f;
    [SerializeField] private float bounceTime = 0.25f;

    private float scroll;   // how many cells the strip has moved during this spin

    public void Initialise(SymbolRandomizer randomizer)
    {
        foreach (Image cell in cells) cell.sprite = randomizer.Next().sprite;
        Layout(0f);
    }

    /// <summary>Spins "steps" cells (minimum 4) and stops with "target" on the payline.</summary>
    public IEnumerator Spin(SymbolData target, int steps, float duration, SymbolRandomizer randomizer)
    {
        scroll = 0f;
        for (float time = 0f; scroll < steps; )
        {
            time += Time.deltaTime;
            float next = Mathf.SmoothStep(0f, steps, time / duration);
            Move(next, steps, target, randomizer);
            yield return null;
        }

        // Small overshoot and settle, so the stop feels mechanical.
        for (float time = 0f; time < bounceTime; time += Time.deltaTime)
        {
            Layout(-Mathf.Sin(Mathf.PI * time / bounceTime) * bounceDistance);
            yield return null;
        }

        // Cells are back at their starting slots after re-indexing for the next spin.
        Reindex(steps);
        Layout(0f);
    }

    private void Move(float next, int steps, SymbolData target, SymbolRandomizer randomizer)
    {
        for (int i = 0; i < cells.Length; i++)
        {
            float before = Slot(i, scroll);
            float after = Slot(i, next);
            if (after <= before) continue;   // did not wrap from bottom to top

            // Where will this cell be when the reel stops? 0 means the payline.
            int finalSlot = Mathf.RoundToInt(after - (steps - next));
            cells[i].sprite = finalSlot == 0 ? target.sprite : randomizer.Next().sprite;
        }
        scroll = next;
        Layout(0f);
    }

    // Vertical slot of a cell in cell units, in the range [-1, 3).
    private float Slot(int index, float offset) => Mathf.Repeat(index - offset, cells.Length) - 1f;

    private void Layout(float extraY)
    {
        for (int i = 0; i < cells.Length; i++)
            cells[i].rectTransform.anchoredPosition = new Vector2(0f, Slot(i, scroll) * cellHeight + extraY);
    }

    // Rotate the array so that the current layout corresponds to scroll = 0.
    private void Reindex(int steps)
    {
        var rotated = new Image[cells.Length];
        for (int i = 0; i < cells.Length; i++)
            rotated[i] = cells[(i + steps) % cells.Length];
        cells = rotated;
        scroll = 0f;
    }
}
