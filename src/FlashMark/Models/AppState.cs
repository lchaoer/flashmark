namespace FlashMark.Models;

using System.Collections.Generic;

public class AppState
{
    public bool IsActive { get; set; }
    public List<Stroke> Strokes { get; } = new();
    public FadeConfig FadeConfig { get; set; } = new();

    public void Undo()
    {
        if (Strokes.Count > 0) Strokes.RemoveAt(Strokes.Count - 1);
    }

    public void ClearAll() => Strokes.Clear();
}
