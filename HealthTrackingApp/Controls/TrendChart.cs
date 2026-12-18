using HealthTrackingApp.Services;

namespace HealthTrackingApp.Controls;

/// <summary>
/// A line chart that can be bound to any list of points. The colours come from Styles.xaml.
/// Used on the Health overview and History pages.
/// </summary>
public sealed class TrendChart : GraphicsView, IDrawable
{
    public static readonly BindableProperty PointsProperty = BindableProperty.Create(
        nameof(Points), typeof(IReadOnlyList<ChartPoint>), typeof(TrendChart), propertyChanged: Redraw);

    public static readonly BindableProperty LineColorProperty = BindableProperty.Create(
        nameof(LineColor), typeof(Color), typeof(TrendChart), Colors.Black, propertyChanged: Redraw);

    public static readonly BindableProperty TextColorProperty = BindableProperty.Create(
        nameof(TextColor), typeof(Color), typeof(TrendChart), Colors.Black, propertyChanged: Redraw);

    public static readonly BindableProperty GridColorProperty = BindableProperty.Create(
        nameof(GridColor), typeof(Color), typeof(TrendChart), Colors.LightGray, propertyChanged: Redraw);

    private const float SideMargin = 24;
    private const float TopMargin = 26;
    private const float BottomMargin = 24;
    private const float LabelWidth = 48;
    private const float LabelHeight = 18;
    private const float FontSize = 11;
    private const int GridLines = 4;
    private const int MostLabels = 7;

    public TrendChart()
    {
        Drawable = this;
    }

    public IReadOnlyList<ChartPoint>? Points
    {
        get => (IReadOnlyList<ChartPoint>?)GetValue(PointsProperty);
        set => SetValue(PointsProperty, value);
    }

    public Color LineColor
    {
        get => (Color)GetValue(LineColorProperty);
        set => SetValue(LineColorProperty, value);
    }

    public Color TextColor
    {
        get => (Color)GetValue(TextColorProperty);
        set => SetValue(TextColorProperty, value);
    }

    public Color GridColor
    {
        get => (Color)GetValue(GridColorProperty);
        set => SetValue(GridColorProperty, value);
    }

    public void Draw(ICanvas canvas, RectF dirtyRect)
    {
        if (Points is not { Count: > 0 } points || dirtyRect.Width <= 2 * SideMargin)
        {
            return;
        }

        RectF plot = new(
            SideMargin,
            TopMargin,
            dirtyRect.Width - (2 * SideMargin),
            dirtyRect.Height - TopMargin - BottomMargin);
        PointF[] positions = CalculatePositions(points, plot);

        DrawGrid(canvas, plot);
        DrawLine(canvas, positions);
        DrawLabels(canvas, points, positions, plot);
    }

    private static PointF[] CalculatePositions(IReadOnlyList<ChartPoint> points, RectF plot)
    {
        double lowest = points.Min(point => point.Value);
        double highest = points.Max(point => point.Value);

        // Leave some space above and below. The 1 avoids dividing by zero when all values are equal.
        double padding = Math.Max((highest - lowest) * 0.15, 1);
        double bottom = lowest - padding;
        double range = highest + padding - bottom;
        float step = points.Count > 1 ? plot.Width / (points.Count - 1) : 0;
        float firstX = points.Count > 1 ? plot.Left : plot.Center.X;

        return points
            .Select((point, index) => new PointF(
                firstX + (step * index),
                plot.Bottom - (float)((point.Value - bottom) / range * plot.Height)))
            .ToArray();
    }

    private static void Redraw(BindableObject bindable, object oldValue, object newValue) =>
        ((TrendChart)bindable).Invalidate();

    private void DrawGrid(ICanvas canvas, RectF plot)
    {
        canvas.StrokeColor = GridColor;
        canvas.StrokeSize = 1;

        for (int line = 0; line < GridLines; line++)
        {
            float y = plot.Top + (plot.Height / (GridLines - 1) * line);
            canvas.DrawLine(plot.Left, y, plot.Right, y);
        }
    }

    private void DrawLine(ICanvas canvas, PointF[] positions)
    {
        canvas.StrokeColor = LineColor;
        canvas.FillColor = LineColor;
        canvas.StrokeSize = 3;

        for (int index = 1; index < positions.Length; index++)
        {
            canvas.DrawLine(positions[index - 1], positions[index]);
        }

        float radius = positions.Length > MostLabels ? 3 : 5;

        foreach (PointF position in positions)
        {
            canvas.FillCircle(position, radius);
        }
    }

    /// <summary>Labels every point in a week. Longer periods label about seven points so the text does not overlap.</summary>
    private void DrawLabels(ICanvas canvas, IReadOnlyList<ChartPoint> points, PointF[] positions, RectF plot)
    {
        canvas.FontColor = TextColor;
        canvas.FontSize = FontSize;

        int interval = (int)Math.Ceiling(points.Count / (double)MostLabels);

        for (int index = 0; index < points.Count; index += interval)
        {
            float left = positions[index].X - (LabelWidth / 2);
            string value = points[index].Value.ToString("#,0.#");

            DrawText(canvas, value, left, positions[index].Y - LabelHeight - 6);
            DrawText(canvas, points[index].Label, left, plot.Bottom + 6);
        }
    }

    private static void DrawText(ICanvas canvas, string text, float left, float top) =>
        canvas.DrawString(
            text, left, top, LabelWidth, LabelHeight, HorizontalAlignment.Center, VerticalAlignment.Center);
}