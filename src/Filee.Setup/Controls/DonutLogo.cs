// DS Filee's logo, the Shivam Dynamic "DS" mark (src/Filee.App/Assets/Icons/filee.svg), drawn from its paths so it
// can assemble itself: the navy tile springs in, the cream ring fades in, then the cream "D" and the orange "S" rise
// into place one after the other. Without animations (or after 1.4 s) it is simply the logo. The class keeps its old
// name so the views and CheckBurst (which shares the easing functions) need no change.

using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Media.Immutable;

namespace Filee.Setup.Controls;

public sealed class DonutLogo : Control
{
    /// <summary>Plays the entrance when shown; off draws the finished logo.</summary>
    public static readonly StyledProperty<bool> AnimateProperty =
        AvaloniaProperty.Register<DonutLogo, bool>(nameof(Animate), true);

    private const double ViewBox = 512;
    private static readonly TimeSpan Duration = TimeSpan.FromMilliseconds(1400);

    // filee.svg: the tile (a rounded square), the ring, and the monogram. The S is drawn twice: a wider navy stroke
    // under it keeps it apart from the D where they cross.
    private static readonly Geometry Tile = new RectangleGeometry(new Rect(0, 0, 512, 512), 112, 112);
    private static readonly Geometry Ring = new EllipseGeometry(new Rect(60, 60, 392, 392));
    private static readonly Geometry LetterD = Geometry.Parse("M172 150 H186 A106 106 0 0 1 186 362 H172 Z");
    private static readonly Geometry LetterS = Geometry.Parse("M341 179 A50 50 0 1 0 300 258 A50 50 0 1 1 259 337");

    private static readonly IBrush Navy = new ImmutableSolidColorBrush(Color.Parse("#1B3A8C"));
    private static readonly IBrush Cream = new ImmutableSolidColorBrush(Color.Parse("#F1EBE1"));
    private static readonly IBrush Orange = new ImmutableSolidColorBrush(Color.Parse("#FFAE21"));
    private static readonly IPen RingPen = new Pen(Cream, 10);
    private static readonly IPen LetterDPen = RoundPen(Cream, 30);
    private static readonly IPen LetterSOutline = RoundPen(Navy, 56);
    private static readonly IPen LetterSPen = RoundPen(Orange, 30);

    private readonly FrameLoop _loop;
    private double _progress;

    static DonutLogo()
    {
        AffectsRender<DonutLogo>(AnimateProperty);
    }

    public DonutLogo()
    {
        // The logo is never mirrored, also in Arabic.
        FlowDirection = FlowDirection.LeftToRight;
        _progress = SetupMotion.Enabled ? 0 : 1;
        _loop = new FrameLoop(this, elapsed =>
        {
            _progress = Math.Min(1, elapsed / Duration);
            InvalidateVisual();
            return _progress < 1;
        });
    }

    public bool Animate { get => GetValue(AnimateProperty); set => SetValue(AnimateProperty, value); }

    /// <summary>Plays the entrance again.</summary>
    public void Replay()
    {
        if (!SetupMotion.Enabled || !Animate)
            return;
        _progress = 0;
        _loop.Restart();
    }

    private static IPen RoundPen(IBrush brush, double width) =>
        new Pen(brush, width, lineCap: PenLineCap.Round, lineJoin: PenLineJoin.Round);

    protected override Size MeasureOverride(Size availableSize)
    {
        var side = Math.Min(double.IsInfinity(availableSize.Width) ? 96 : availableSize.Width,
            double.IsInfinity(availableSize.Height) ? 96 : availableSize.Height);
        return new Size(side, side);
    }

    public override void Render(DrawingContext context)
    {
        var progress = Animate && SetupMotion.Enabled ? _progress : 1;
        var side = Math.Min(Bounds.Width, Bounds.Height);
        if (side <= 0)
            return;
        var scale = side / ViewBox;
        var origin = new Point((Bounds.Width - side) / 2, (Bounds.Height - side) / 2);
        var center = new Point(ViewBox / 2, ViewBox / 2);
        var view = Matrix.CreateScale(scale, scale) * Matrix.CreateTranslation(origin.X, origin.Y);

        // The tile grows from the middle with a little overshoot.
        var tile = Math.Clamp(progress / 0.45, 0, 1);
        if (tile <= 0)
            return;
        var grow = 0.6 + 0.4 * BackOut(tile);
        var tileTransform = Matrix.CreateTranslation(-center.X, -center.Y)
                            * Matrix.CreateScale(grow, grow)
                            * Matrix.CreateTranslation(center.X, center.Y);
        using (context.PushTransform(tileTransform * view))
        using (context.PushOpacity(Math.Min(1, tile * 1.6)))
        {
            context.DrawGeometry(Navy, null, Tile);

            // The ring fades in (the SVG draws it at 90 % opacity).
            var ring = Math.Clamp((progress - 0.3) / 0.35, 0, 1);
            if (ring > 0)
            {
                using (context.PushOpacity(0.9 * EaseOut(ring)))
                    context.DrawGeometry(null, RingPen, Ring);
            }

            // Then the letters rise into place, the S a moment after the D.
            DrawLetter(context, Math.Clamp((progress - 0.45) / 0.35, 0, 1), c => c.DrawGeometry(null, LetterDPen, LetterD));
            DrawLetter(context, Math.Clamp((progress - 0.58) / 0.35, 0, 1), c =>
            {
                c.DrawGeometry(null, LetterSOutline, LetterS);
                c.DrawGeometry(null, LetterSPen, LetterS);
            });
        }
    }

    private static void DrawLetter(DrawingContext context, double t, Action<DrawingContext> draw)
    {
        if (t <= 0)
            return;
        using (context.PushTransform(Matrix.CreateTranslation(0, 40 * (1 - BackOut(t)))))
        using (context.PushOpacity(t))
            draw(context);
    }

    internal static double EaseOut(double t) => 1 - Math.Pow(1 - t, 3);

    internal static double BackOut(double t)
    {
        const double c1 = 1.70158;
        const double c3 = c1 + 1;
        return 1 + c3 * Math.Pow(t - 1, 3) + c1 * Math.Pow(t - 1, 2);
    }
}
