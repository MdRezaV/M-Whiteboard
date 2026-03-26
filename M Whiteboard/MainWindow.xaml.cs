using iText.IO.Image;
using iText.Kernel.Geom;
using iText.Kernel.Pdf;
using iText.Layout;
using iText.Layout.Element;
using Microsoft.Win32;
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Ink;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using Color = System.Windows.Media.Color;
using Path = System.IO.Path;
using Point = System.Windows.Point;

namespace M_Whiteboard;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{
  public MainWindow()
  {
    InitializeComponent();

    try
    {
      var arg = Environment.GetCommandLineArgs()[1];
      //var arg = @"C:\Users\Mmdre\Desktop\Untitled.swb";
      if (File.Exists(arg))
      {
        file_name = arg;
        using (var fs = new FileStream(file_name, FileMode.Open, FileAccess.Read)) DrawingBoard.Strokes.Add(new StrokeCollection(fs));
      }
    }
    catch
    {
      file_name = null;
    }

    try
    {
      using var file = File.OpenRead("my_config.json");
      options = JsonSerializer.Deserialize<Options>(file) ?? new();
    }
    catch
    {
      options = new();
    }

    ApplyTheme();

    AddHistory();

    DrawingBoard.Background = null;
    DrawingBoard.DefaultDrawingAttributes.Width = options.PenSize;
    DrawingBoard.DefaultDrawingAttributes.Height = options.PenSize;
    PenSizeValueText.Text = options.PenSize.ToString();
    SmoothnessValueText.Text = options.SmoothnessLevel.ToString();
    DrawingBoard.IsEnabled = true;

    new Thread(() =>
    {
      while (true)
      {
        try
        {
          Thread.Sleep(5000);
          using var file = File.OpenWrite("my_config.json");
          JsonSerializer.Serialize(file, options);
        }
        catch
        {
        }
      }
    }).Start();
  }

  Options options;

  #region toolbar buttons

  ToolbarButton selected_button = ToolbarButton.Pen;
  ToolbarButton last_selected_button = ToolbarButton.Pen;
  Dialog shown_dialog = Dialog.None;

  private void PenButton_Click(object? sender, RoutedEventArgs? e)
  {
    if (shown_dialog == Dialog.Pen)
      ShowDialog(Dialog.None);
    else if (selected_button != ToolbarButton.Pen)
    {
      switch (selected_button)
      {
        case ToolbarButton.Highlight:
          HighlightButton.Background = ((SolidColorBrush)Resources["Toolbar_Button_Back"]).Clone();
          break;
        case ToolbarButton.Eraser:
          EraserButton.Background = ((SolidColorBrush)Resources["Toolbar_Button_Back"]).Clone();
          break;
        case ToolbarButton.Select:
          SelectButton.Background = ((SolidColorBrush)Resources["Toolbar_Button_Back"]).Clone();
          break;
      }

      PenButton.Background = ((SolidColorBrush)Resources["Toolbar_Button_Active_Back"]).Clone();

      DrawingBoard.EditingMode = InkCanvasEditingMode.Ink;
      DrawingBoard.DefaultDrawingAttributes.IsHighlighter = false;
      DrawingBoard.DefaultDrawingAttributes.Color = pen_color;
      DrawingBoard.DefaultDrawingAttributes.Width = options.PenSize;
      DrawingBoard.DefaultDrawingAttributes.Height = options.PenSize;

      last_selected_button = selected_button;
      selected_button = ToolbarButton.Pen;
    }
    else
      ShowDialog(Dialog.Pen);
  }

  private void HighlightButton_Click(object? sender, RoutedEventArgs? e)
  {
    if (shown_dialog == Dialog.Highlight)
      ShowDialog(Dialog.None);
    else if (selected_button != ToolbarButton.Highlight)
    {
      switch (selected_button)
      {
        case ToolbarButton.Pen:
          PenButton.Background = ((SolidColorBrush)Resources["Toolbar_Button_Back"]).Clone();
          break;
        case ToolbarButton.Eraser:
          EraserButton.Background = ((SolidColorBrush)Resources["Toolbar_Button_Back"]).Clone();
          break;
        case ToolbarButton.Select:
          SelectButton.Background = ((SolidColorBrush)Resources["Toolbar_Button_Back"]).Clone();
          break;
      }

      HighlightButton.Background = ((SolidColorBrush)Resources["Toolbar_Button_Active_Back"]).Clone();

      DrawingBoard.EditingMode = InkCanvasEditingMode.Ink;
      DrawingBoard.DefaultDrawingAttributes.IsHighlighter = true;
      DrawingBoard.DefaultDrawingAttributes.Color = highlight_color;
      DrawingBoard.DefaultDrawingAttributes.Width = highlight_size;
      DrawingBoard.DefaultDrawingAttributes.Height = highlight_size;

      last_selected_button = selected_button;
      selected_button = ToolbarButton.Highlight;
    }
    else
      ShowDialog(Dialog.Highlight);
  }

  private void EraserButton_Click(object? sender, RoutedEventArgs? e)
  {
    ShowDialog(Dialog.None);
    if (selected_button != ToolbarButton.Eraser)
    {
      switch (selected_button)
      {
        case ToolbarButton.Pen:
          PenButton.Background = ((SolidColorBrush)Resources["Toolbar_Button_Back"]).Clone();
          break;
        case ToolbarButton.Highlight:
          HighlightButton.Background = ((SolidColorBrush)Resources["Toolbar_Button_Back"]).Clone();
          break;
        case ToolbarButton.Select:
          SelectButton.Background = ((SolidColorBrush)Resources["Toolbar_Button_Back"]).Clone();
          break;
      }

      EraserButton.Background = ((SolidColorBrush)Resources["Toolbar_Button_Active_Back"]).Clone();

      if (sender is null)
        DrawingBoard.EditingMode = InkCanvasEditingMode.EraseByStroke;
      else
        DrawingBoard.EditingMode = InkCanvasEditingMode.EraseByPoint;

      last_selected_button = selected_button;
      selected_button = ToolbarButton.Eraser;
    }
  }

  private void SelectButton_Click(object? sender, RoutedEventArgs? e)
  {
    ShowDialog(Dialog.None);
    if (selected_button != ToolbarButton.Select)
    {
      switch (selected_button)
      {
        case ToolbarButton.Pen:
          PenButton.Background = ((SolidColorBrush)Resources["Toolbar_Button_Back"]).Clone();
          break;
        case ToolbarButton.Highlight:
          HighlightButton.Background = ((SolidColorBrush)Resources["Toolbar_Button_Back"]).Clone();
          break;
        case ToolbarButton.Eraser:
          EraserButton.Background = ((SolidColorBrush)Resources["Toolbar_Button_Back"]).Clone();
          break;
      }

      SelectButton.Background = ((SolidColorBrush)Resources["Toolbar_Button_Active_Back"]).Clone();

      DrawingBoard.EditingMode = InkCanvasEditingMode.Select;

      last_selected_button = selected_button;
      selected_button = ToolbarButton.Select;
    }
  }

  void ShowDialog(Dialog dialog)
  {
    switch (dialog)
    {
      case Dialog.None:
        if (shown_dialog == Dialog.Pen)
          ToggleDialog(false, PenDialog);
        else if (shown_dialog == Dialog.Highlight) ToggleDialog(false, HighlightDialog);
        break;
      case Dialog.Pen:
        if (shown_dialog == Dialog.Highlight) ToggleDialog(false, HighlightDialog);
        ToggleDialog(true, PenDialog);
        break;
      case Dialog.Highlight:
        if (shown_dialog == Dialog.Pen) ToggleDialog(false, PenDialog);
        ToggleDialog(true, HighlightDialog);
        break;
      default:
        break;
    }

    shown_dialog = dialog;
  }

  static void ToggleDialog(bool toggle, Border dialog)
  {
    const double duration = 0.3;
    var fadeTo = 1;
    var heightTo = 144;
    if (!toggle)
    {
      fadeTo = 0;
      heightTo = 0;
    }

    var ease = new CubicEase() { EasingMode = EasingMode.EaseInOut };
    var fadeAnimation = new DoubleAnimation() { To = fadeTo, Duration = TimeSpan.FromSeconds(duration), EasingFunction = ease, };
    var heightAnimation = new DoubleAnimation() { To = heightTo, Duration = TimeSpan.FromSeconds(duration - 0.1), EasingFunction = ease, };

    Storyboard.SetTarget(fadeAnimation, dialog);
    Storyboard.SetTarget(heightAnimation, dialog);
    Storyboard.SetTargetProperty(fadeAnimation, new PropertyPath(OpacityProperty));
    Storyboard.SetTargetProperty(heightAnimation, new PropertyPath(HeightProperty));

    var sb = new Storyboard();
    sb.Children.Add(fadeAnimation);
    sb.Children.Add(heightAnimation);
    sb.Begin();
  }

  enum ToolbarButton
  {
    Pen,
    Highlight,
    Eraser,
    Select,
  }

  enum Dialog
  {
    None,
    Pen,
    Highlight,
  }

  #endregion

  #region select colors

  Color pen_color = Color.FromRgb(31, 31, 31);
  Color highlight_color = Color.FromRgb(248, 255, 65);
  (int col, int row) pressed_item_coord = (-1, -1);

  private void ItemBorder_PreviewMouseDown(object sender, MouseButtonEventArgs e)
  {
    var item = (Border)sender;
    pressed_item_coord = ((int)item.GetValue(Grid.ColumnProperty), (int)item.GetValue(Grid.RowProperty));
  }

  private void HighlightBorder_PreviewMouseUp(object sender, MouseButtonEventArgs e)
  {
    var item = (Border)sender;
    (int col, int row) coord = ((int)item.GetValue(Grid.ColumnProperty), (int)item.GetValue(Grid.RowProperty));
    if (coord == pressed_item_coord)
    {
      highlight_color = ((SolidColorBrush)item.Background).Color;
      DrawingBoard.DefaultDrawingAttributes.Color = highlight_color;

      var icon = new BitmapImage();
      icon.BeginInit();
      icon.UriSource = new Uri($"pack://application:,,,/M Whiteboard;component/img/highlight/{coord.row * 4 + coord.col}.png");
      icon.EndInit();
      HighlightImage.Source = icon;
      HighlightButton_Click(sender, null);
    }

    pressed_item_coord = (-1, -1);
  }

  private void PenBorder_PreviewMouseUp(object sender, MouseButtonEventArgs e)
  {
    var item = (Border)sender;
    (int col, int row) coord = ((int)item.GetValue(Grid.ColumnProperty), (int)item.GetValue(Grid.RowProperty));
    if (coord == pressed_item_coord)
    {
      pen_color = ((SolidColorBrush)item.Background).Color;
      DrawingBoard.DefaultDrawingAttributes.Color = pen_color;

      var icon = new BitmapImage();
      icon.BeginInit();
      icon.UriSource = new Uri($"pack://application:,,,/M Whiteboard;component/img/pen/{coord.row * 4 + coord.col}.png");
      icon.EndInit();
      PenImage.Source = icon;
      PenButton_Click(sender, null);
    }

    pressed_item_coord = (-1, -1);
  }

  #endregion

  #region history

  string? file_name = null;
  int history_index = 0;
  readonly StrokeCollection[] history = new StrokeCollection[200];

  private void AddHistory(bool save = false)
  {
    if (!ignore_stroke_change)
    {
      history_index++;
      if (history_index > history.Length - 1) history_index = 0;
      history[history_index] = DrawingBoard.Strokes.Clone();
      max_redo = 0;
      max_undo++;
    }

    if (save && file_name != null) SaveCommandBinding_Executed(null, null);
  }

  bool ignore_stroke_change = false;
  int max_undo = 0;
  int max_redo = 0;

  private void UndoCommandBinding_Executed(object sender, ExecutedRoutedEventArgs e)
  {
    ignore_stroke_change = true;
    try
    {
      if (max_undo > 1)
      {
        history_index--;
        if (history_index < 0) history_index = history.Length - 1;
        DrawingBoard.Strokes = history[history_index].Clone();
        max_redo++;
        max_undo--;
      }
    }
    catch
    {
    }

    ignore_stroke_change = false;
    if (file_name != null) SaveCommandBinding_Executed(sender, null);
  }

  private void RedoCommandBinding_Executed(object sender, ExecutedRoutedEventArgs e)
  {
    ignore_stroke_change = true;
    try
    {
      if (max_redo > 0)
      {
        max_redo--;
        max_undo++;
        history_index++;
        if (history_index > history.Length - 1) history_index = 0;
        DrawingBoard.Strokes = history[history_index].Clone();
      }
    }
    catch
    {
    }

    ignore_stroke_change = false;
    if (file_name != null) SaveCommandBinding_Executed(sender, null);
  }

  #endregion

  #region commands

  private void SaveAsCommandBinding_Executed(object? sender, ExecutedRoutedEventArgs? e)
  {
    var dialog = new SaveFileDialog() { Title = "Save As", Filter = "Whiteboard File|*.swb|All Files|*.*", FileName = "Untitled.swb" };
    if (dialog.ShowDialog() == true)
    {
      using (var fs = new FileStream(dialog.FileName, FileMode.Create))
      {
        file_name = dialog.FileName;
        DrawingBoard.Strokes.Save(fs, false);
      }
    }
  }

  private void SaveCommandBinding_Executed(object? sender, ExecutedRoutedEventArgs? e)
  {
    if (string.IsNullOrEmpty(file_name))
      SaveAsCommandBinding_Executed(sender, e);
    else
      using (var fs = new FileStream(file_name, FileMode.Create))
        DrawingBoard.Strokes.Save(fs, false);
  }

  private void PrintCommandBinding_Executed(object sender, ExecutedRoutedEventArgs e)
  {
    const float TH_ML = 0.5F;
    var dialog = new SaveFileDialog() { Title = "Print As", Filter = "PNG File|*.png|PDF File|*.pdf", FileName = "Untitled.png" };
    if (dialog.ShowDialog() == true)
    {
      if (string.IsNullOrEmpty(dialog.FileName)) return;
      if (Path.GetExtension(dialog.FileName).ToLower() == ".pdf")
      {
        using var pdf = new PdfDocument(new PdfWriter(dialog.FileName));
        using var document = new Document(pdf, PageSize.A5);

        using var bmp = new DirectBitmap((int)DrawingBoard.ActualWidth, (int)DrawingBoard.ActualHeight);
        using var g = System.Drawing.Graphics.FromImage(bmp.Bitmap);

        //g.Clear(System.Drawing.Color.White);
        foreach (var stroke in DrawingBoard.Strokes)
        {
          if (stroke.DrawingAttributes.IsHighlighter)
          {
            var pen = new System.Drawing.Pen(PrepareColor(System.Drawing.Color.FromArgb(255, stroke.DrawingAttributes.Color.R,
              stroke.DrawingAttributes.Color.G, stroke.DrawingAttributes.Color.B))) { StartCap = LineCap.Round, EndCap = LineCap.Round, };
            for (var i = 0; i < stroke.StylusPoints.Count - 1; i++)
            {
              var pt1 = stroke.StylusPoints[i];
              var pt2 = stroke.StylusPoints[i + 1];
              pen.Width = (float)stroke.DrawingAttributes.Width * pt1.PressureFactor * TH_ML;
              g.DrawLine(pen, (float)pt1.X, (float)pt1.Y, (float)pt2.X, (float)pt2.Y);
            }
          }
        }

        foreach (var stroke in DrawingBoard.Strokes)
        {
          if (!stroke.DrawingAttributes.IsHighlighter)
          {
            var pen = new System.Drawing.Pen(System.Drawing.Color.FromArgb(255, stroke.DrawingAttributes.Color.R, stroke.DrawingAttributes.Color.G,
              stroke.DrawingAttributes.Color.B)) { StartCap = LineCap.Round, EndCap = LineCap.Round, };
            for (var i = 0; i < stroke.StylusPoints.Count - 1; i++)
            {
              var pt1 = stroke.StylusPoints[i];
              var pt2 = stroke.StylusPoints[i + 1];
              pen.Width = (float)stroke.DrawingAttributes.Width * pt1.PressureFactor * TH_ML;
              g.DrawLine(pen, (float)pt1.X, (float)pt1.Y, (float)pt2.X, (float)pt2.Y);
            }
          }
        }

        using var fs = new MemoryStream();
        bmp.Bitmap.Save(fs, ImageFormat.Png);
        byte[] tArr = fs.ToArray();

        var image = new iText.Layout.Element.Image(ImageDataFactory.CreatePng(tArr));
        image.SetFixedPosition(1, 0, 0);
        document.Add(image);
      }
      else
      {
        int mult = 10;
        const int margin = 50;
        var allPoints = DrawingBoard.Strokes.SelectMany(x => x.StylusPoints).ToArray();
        var minX = (int)Math.Floor(allPoints.Min(x => x.X)) - margin;
        var minY = (int)Math.Floor(allPoints.Min(x => x.Y)) - margin;
        var maxX = (int)Math.Ceiling(allPoints.Max(x => x.X)) + margin;
        var maxY = (int)Math.Ceiling(allPoints.Max(x => x.Y)) + margin;
        var w = maxX - minX;
        var h = maxY - minY;
        if (w <= 0 || h <= 0) return;
        const int maxW = 3508 * 2;
        const int maxH = 4961 * 2;

        while (w * mult > maxW) mult--;
        while (h * mult > maxH) mult--;
        if (mult <= 0) return;

        using (var bmp = new DirectBitmap(w * mult, h * mult))
        {
          using (var g = Graphics.FromImage(bmp.Bitmap))
          {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            var c = ((SolidColorBrush)Resources["Back"]).Color;
            g.Clear(System.Drawing.Color.FromArgb(c.A, c.R, c.G, c.B));
            foreach (var stroke in DrawingBoard.Strokes)
            {
              if (stroke.DrawingAttributes.IsHighlighter)
              {
                var pen = new System.Drawing.Pen(PrepareColor(System.Drawing.Color.FromArgb(255, stroke.DrawingAttributes.Color.R,
                  stroke.DrawingAttributes.Color.G, stroke.DrawingAttributes.Color.B))) { StartCap = LineCap.Round, EndCap = LineCap.Round, };
                for (var i = 0; i < stroke.StylusPoints.Count - 1; i++)
                {
                  var pt1 = stroke.StylusPoints[i];
                  var pt2 = stroke.StylusPoints[i + 1];
                  pen.Width = (float)stroke.DrawingAttributes.Width * pt1.PressureFactor + TH_ML * mult;
                  g.DrawLine(pen, (float)(pt1.X - minX) * mult, (float)(pt1.Y - minY) * mult, (float)(pt2.X - minX) * mult,
                    (float)(pt2.Y - minY) * mult);
                }
              }
            }

            foreach (var stroke in DrawingBoard.Strokes)
            {
              if (!stroke.DrawingAttributes.IsHighlighter)
              {
                var pen = new System.Drawing.Pen(System.Drawing.Color.FromArgb(255, stroke.DrawingAttributes.Color.R,
                  stroke.DrawingAttributes.Color.G, stroke.DrawingAttributes.Color.B)) { StartCap = LineCap.Round, EndCap = LineCap.Round, };
                for (var i = 0; i < stroke.StylusPoints.Count - 1; i++)
                {
                  var pt1 = stroke.StylusPoints[i];
                  var pt2 = stroke.StylusPoints[i + 1];
                  pen.Width = (float)stroke.DrawingAttributes.Width * pt1.PressureFactor * 5 + TH_ML * mult;
                  g.DrawLine(pen, (float)(pt1.X - minX) * mult, (float)(pt1.Y - minY) * mult, (float)(pt2.X - minX) * mult,
                    (float)(pt2.Y - minY) * mult);
                }
              }
            }

            bmp.Bitmap.Save(dialog.FileName, ImageFormat.Png);
          }
        }
      }
    }

    System.Drawing.Color PrepareColor(System.Drawing.Color c) =>
      System.Drawing.Color.FromArgb((byte)(c.R * 0.5 + 127.5), (byte)(c.G * 0.5 + 127.5), (byte)(c.B * 0.5 + 127.5));
  }

  #endregion

  #region change values

  int highlight_size = 50;

  private void PenSizeValueText_PreviewMouseWheel(object sender, MouseWheelEventArgs e)
  {
    if (e.Delta > 0)
    {
      if (options.PenSize < 25) options.PenSize++;
    }
    else if (options.PenSize > 1) options.PenSize--;

    DrawingBoard.DefaultDrawingAttributes.Width = options.PenSize;
    DrawingBoard.DefaultDrawingAttributes.Height = options.PenSize;
    PenSizeValueText.Text = options.PenSize.ToString();
  }

  private void SmoothnessValueText_PreviewMouseWheel(object sender, MouseWheelEventArgs e)
  {
    if (e.Delta > 0)
    {
      if (options.SmoothnessLevel < 25) options.SmoothnessLevel++;
    }
    else if (options.SmoothnessLevel > 0) options.SmoothnessLevel--;

    SmoothnessValueText.Text = options.SmoothnessLevel.ToString();
  }

  #endregion

  #region shortcuts

  private void Window_PreviewKeyDown(object sender, KeyEventArgs e)
  {
    if ((Keyboard.Modifiers & ModifierKeys.Control) == ModifierKeys.Control && e.Key == Key.V)
    {
      e.Handled = true;
      if (!e.IsRepeat)
      {
        DrawingBoard.Paste(new Point(MainScrollViewer.HorizontalOffset + MainScrollViewer.ViewportWidth / 2 - 300,
          MainScrollViewer.VerticalOffset + MainScrollViewer.ViewportHeight / 2 - 300));
        AddHistory(true);
      }
    }
    else if ((Keyboard.Modifiers & ModifierKeys.Control) == ModifierKeys.Control && e.Key == Key.F)
    {
      e.Handled = true;
      if (selected_button == ToolbarButton.Eraser)
      {
        switch (last_selected_button)
        {
          case ToolbarButton.Pen:
            PenButton_Click(null, null);
            break;
          case ToolbarButton.Highlight:
            HighlightButton_Click(null, null);
            break;
          case ToolbarButton.Select:
            SelectButton_Click(null, null);
            break;
        }
      }
      else
      {
        EraserButton_Click(null, null);
      }
    }
    else if ((Keyboard.Modifiers & ModifierKeys.Control) == ModifierKeys.Control && e.Key == Key.N)
    {
      e.Handled = true;
      if (selected_button == ToolbarButton.Pen)
      {
        HighlightButton_Click(null, null);
      }
      else
      {
        PenButton_Click(null, null);
      }
    }
    else if ((Keyboard.Modifiers & ModifierKeys.Control) == ModifierKeys.Control && e.Key == Key.G)
    {
      e.Handled = true;
      if (DrawingBoard.Strokes.Count > 0) DrawingBoard.Strokes.RemoveAt(DrawingBoard.Strokes.Count - 1);
      AddHistory(true);
    }
    else if ((Keyboard.Modifiers & ModifierKeys.Control) == ModifierKeys.Control && e.Key == Key.O)
    {
      if (DrawingBoard.Background is null)
      {
        var image = new BitmapImage();
        image.BeginInit();
        var t = options.Theme == Theme.White ? "white" : "black";
        image.UriSource = new Uri($"pack://application:,,,/M Whiteboard;component/img/bg.{t}.png");
        image.EndInit();
        DrawingBoard.Background = new ImageBrush(image);
        GC.Collect();
      }
      else
        DrawingBoard.Background = null;
    }
    else if ((Keyboard.Modifiers & ModifierKeys.Control) == ModifierKeys.Control && e.Key == Key.I)
    {
      if (options.Theme == Theme.Black)
        options.Theme = Theme.White;
      else
        options.Theme = Theme.Black;
      ApplyTheme();
    }
  }

  public void ApplyTheme()
  {
    if (options.Theme == Theme.White)
    {
      ((SolidColorBrush)Resources["Fore"]).Color = Color.FromRgb(0, 0, 0);
      ((SolidColorBrush)Resources["Back"]).Color = Color.FromRgb(255, 255, 255);
    }
    else
    {
      ((SolidColorBrush)Resources["Fore"]).Color = Color.FromRgb(255, 255, 255);
      ((SolidColorBrush)Resources["Back"]).Color = Color.FromRgb(0, 0, 0);
    }
  }

  #endregion

  #region drawingboard

  #region history

  private void DrawingBoard_StrokeErased(object sender, RoutedEventArgs e)
  {
    AddHistory(true);
  }

  private void DrawingBoard_StrokesReplaced(object sender, InkCanvasStrokesReplacedEventArgs e)
  {
    AddHistory(true);
  }

  private void DrawingBoard_SelectionChanged(object sender, EventArgs e)
  {
    AddHistory(true);
  }

  private void DrawingBoard_SelectionMoved(object sender, EventArgs e)
  {
    AddHistory(true);
  }

  private void DrawingBoard_SelectionResized(object sender, EventArgs e)
  {
    AddHistory(true);
  }

  #endregion

  private void DrawingBoard_StrokeCollected(object sender, InkCanvasStrokeCollectedEventArgs e)
  {
    InkSpaceToPixel(e.Stroke);

    AddHistory(true);

    Point Midpoint(Point a, Point b) => new Point((a.X + b.X) / 2, (a.Y + b.Y) / 2);

    StylusPointCollection NoiseReduction(StylusPointCollection source)
    {
      if (source.Count < 3)
      {
        for (int i = 0; i < source.Count; i++)
        {
          source[i] = new StylusPoint(source[i].X, source[i].Y, 1f);
        }

        return source;
      }

      var smoothlvlChanged = options.SmoothnessLevel;
      while (smoothlvlChanged >= source.Count + 5)
      {
        smoothlvlChanged /= 2;
      }

      var output = new StylusPointCollection();
      source.Insert(0, source[0]);
      for (int i = 1; i < source.Count; i++)
      {
        var start = (i - smoothlvlChanged > 0 ? i - smoothlvlChanged : 0);
        var end = (i + smoothlvlChanged < source.Count ? i + smoothlvlChanged : source.Count);

        var sum1 = 0.0D;
        var sum2 = 0.0D;

        for (int j = start; j < end; j++)
        {
          sum1 += source[j].X;
          sum2 += source[j].Y;
        }

        var avg1 = sum1 / (end - start);
        var avg2 = sum2 / (end - start);
        output.Add(new StylusPoint(avg1, avg2, source[i].PressureFactor));
      }

      output.Add(source[source.Count - 1]);
      return output;
    }

    void InkSpaceToPixel(Stroke s)
    {
      const double PIby180 = 0.01745329251;
      const float default_pressure = 0.3f;

      var points = s.StylusPoints;
      var pointsex = new StylusPointCollection(s.StylusPoints.Count);

      if (DrawingBoard.DefaultDrawingAttributes.IsHighlighter)
      {
        DrawingBoard.DefaultDrawingAttributes.Width = highlight_size;
        DrawingBoard.DefaultDrawingAttributes.Height = highlight_size;
      }
      else
      {
        DrawingBoard.DefaultDrawingAttributes.Width = options.PenSize;
        DrawingBoard.DefaultDrawingAttributes.Height = options.PenSize;
      }

      if (Keyboard.IsKeyDown(Key.Q)) // circle
      {
        var another = new StrokeCollection();
        var p1 = points[0].ToPoint();
        var p2 = points[points.Count - 1].ToPoint();
        var o = Midpoint(p1, p2);
        var r = Point.Subtract(p1, p2).Length / 2;
        for (var i = 0; i <= 360; i += 1)
          pointsex.Add(new StylusPoint(o.X + r * Math.Cos(i * PIby180), o.Y + r * Math.Sin(i * PIby180), default_pressure));
        DrawingBoard.Strokes[DrawingBoard.Strokes.Count - 1].StylusPoints = pointsex;
        DrawingBoard.Strokes[DrawingBoard.Strokes.Count - 1].DrawingAttributes.Width = DrawingBoard.DefaultDrawingAttributes.Width;
        DrawingBoard.Strokes[DrawingBoard.Strokes.Count - 1].DrawingAttributes.Height = DrawingBoard.DefaultDrawingAttributes.Height;
        another.Add(new Stroke(new StylusPointCollection { new StylusPoint(o.X, o.Y, default_pressure) },
          DrawingBoard.DefaultDrawingAttributes.Clone()));
        another.Add(new Stroke(
          new StylusPointCollection
          {
            new StylusPoint(o.X + r * Math.Cos(90 * PIby180), o.Y + r * Math.Sin(90 * PIby180), default_pressure),
            new StylusPoint(o.X + r * Math.Cos(270 * PIby180), o.Y + r * Math.Sin(270 * PIby180), default_pressure)
          }, DrawingBoard.DefaultDrawingAttributes.Clone()));
        another.Add(new Stroke(
          new StylusPointCollection
          {
            new StylusPoint(o.X + r * Math.Cos(180 * PIby180), o.Y + r * Math.Sin(180 * PIby180), default_pressure),
            new StylusPoint(o.X + r * Math.Cos(0), o.Y + r * Math.Sin(0), default_pressure)
          }, DrawingBoard.DefaultDrawingAttributes.Clone()));
        DrawingBoard.Strokes.Add(another);
      }
      else if (Keyboard.IsKeyDown(Key.W)) // sin
      {
        var another = new StrokeCollection();
        var p1 = points[0].ToPoint();
        var p2 = points[points.Count - 1].ToPoint();
        var defY = Math.Abs(p2.Y - p1.Y);
        var defX = Math.Abs(p2.X - p1.X);
        var minY = Math.Max(p1.Y, p2.Y);
        var step = 1;
        for (var i = 0; i <= defX; i += step)
          pointsex.Add(new StylusPoint(i + p1.X, minY - defY / 2 + defY / 2 * -Math.Sin(i * PIby180), default_pressure));
        DrawingBoard.Strokes[DrawingBoard.Strokes.Count - 1].StylusPoints = pointsex;
        DrawingBoard.Strokes[DrawingBoard.Strokes.Count - 1].DrawingAttributes.Width = DrawingBoard.DefaultDrawingAttributes.Width;
        DrawingBoard.Strokes[DrawingBoard.Strokes.Count - 1].DrawingAttributes.Height = DrawingBoard.DefaultDrawingAttributes.Height;
        DrawingBoard.Strokes.Add(another);
      }
      else if (Keyboard.IsKeyDown(Key.E)) // rectangle
      {
        var another = new StrokeCollection();
        var p1 = points[0].ToPoint();
        var p2 = points[points.Count - 1].ToPoint();
        pointsex.Add(new StylusPoint(p1.X, p1.Y, default_pressure));
        pointsex.Add(new StylusPoint(p2.X, p2.Y, default_pressure));
        DrawingBoard.Strokes[DrawingBoard.Strokes.Count - 1].StylusPoints = pointsex;
        DrawingBoard.Strokes[DrawingBoard.Strokes.Count - 1].DrawingAttributes.Width = DrawingBoard.DefaultDrawingAttributes.Width;
        DrawingBoard.Strokes[DrawingBoard.Strokes.Count - 1].DrawingAttributes.Height = DrawingBoard.DefaultDrawingAttributes.Height;
        another.Add(new Stroke(new StylusPointCollection { new StylusPoint(Math.Abs(p2.X + p1.X) / 2, Math.Abs(p2.Y + p1.Y) / 2, default_pressure) },
          DrawingBoard.DefaultDrawingAttributes.Clone()));
        another.Add(new Stroke(new StylusPointCollection { new StylusPoint(p2.X, p1.Y), new StylusPoint(p1.X, p2.Y, default_pressure) },
          DrawingBoard.DefaultDrawingAttributes.Clone()));
        another.Add(new Stroke(new StylusPointCollection { new StylusPoint(p1.X, p1.Y), new StylusPoint(p2.X, p1.Y, default_pressure) },
          DrawingBoard.DefaultDrawingAttributes.Clone()));
        another.Add(new Stroke(new StylusPointCollection { new StylusPoint(p2.X, p1.Y), new StylusPoint(p2.X, p2.Y, default_pressure) },
          DrawingBoard.DefaultDrawingAttributes.Clone()));
        another.Add(new Stroke(new StylusPointCollection { new StylusPoint(p2.X, p2.Y), new StylusPoint(p1.X, p2.Y, default_pressure) },
          DrawingBoard.DefaultDrawingAttributes.Clone()));
        another.Add(new Stroke(new StylusPointCollection { new StylusPoint(p1.X, p2.Y), new StylusPoint(p1.X, p1.Y, default_pressure) },
          DrawingBoard.DefaultDrawingAttributes.Clone()));
        DrawingBoard.Strokes.Add(another);
      }
      else if (Keyboard.IsKeyDown(Key.LeftCtrl)) // line
      {
        var p1 = points[0];
        p1.PressureFactor = default_pressure;
        var p2 = points[points.Count - 1];
        p2.PressureFactor = default_pressure;
        pointsex.Add(p1);
        pointsex.Add(p2);
        DrawingBoard.Strokes[DrawingBoard.Strokes.Count - 1].StylusPoints = pointsex;
        DrawingBoard.Strokes[DrawingBoard.Strokes.Count - 1].DrawingAttributes.Width = DrawingBoard.DefaultDrawingAttributes.Width;
        DrawingBoard.Strokes[DrawingBoard.Strokes.Count - 1].DrawingAttributes.Height = DrawingBoard.DefaultDrawingAttributes.Height;
      }
      else
      {
        if (!DrawingBoard.DefaultDrawingAttributes.IsHighlighter && options.SmoothnessLevel != 0)
        {
          pointsex = NoiseReduction(points);
          DrawingBoard.Strokes[DrawingBoard.Strokes.Count - 1].StylusPoints = pointsex;
          DrawingBoard.Strokes[DrawingBoard.Strokes.Count - 1].DrawingAttributes.Width = DrawingBoard.DefaultDrawingAttributes.Width;
          DrawingBoard.Strokes[DrawingBoard.Strokes.Count - 1].DrawingAttributes.Height = DrawingBoard.DefaultDrawingAttributes.Height;
        }
      }
    }
  }

  #endregion

  #region zoom

  double zoom_value = 1;

  private void MainScrollViewer_PreviewMouseWheel(object sender, MouseWheelEventArgs e)
  {
    if (Keyboard.Modifiers == ModifierKeys.Shift)
    {
      if (e.Delta < 0)
        for (int i = 0; i < 5; i++)
          MainScrollViewer.LineRight();
      else
        for (int i = 0; i < 5; i++)
          MainScrollViewer.LineLeft();
      e.Handled = true;
      return;
    }

    const int minZoomlevel = -8;
    const int maxZoomlevel = 20;
    const double factor = 0.10;

    if (Keyboard.Modifiers == ModifierKeys.Control)
    {
      if (e.Delta > 0)
      {
        if (options.ZoomLevel >= maxZoomlevel) return;
        options.ZoomLevel++;
      }
      else
      {
        if (options.ZoomLevel <= minZoomlevel) return;
        options.ZoomLevel--;
      }

      zoom_value = 1 + options.ZoomLevel * factor;
      ZoomValueText.Text = options.ZoomLevel.ToString();
      var scale = new ScaleTransform(zoom_value, zoom_value);
      DrawingBorder.LayoutTransform = scale;
      e.Handled = true;
      return;
    }
  }

  #endregion

  #region window

  private void Window_Closed(object sender, EventArgs e)
  {
    Environment.Exit(0);
  }

  #endregion
}

public enum Theme
{
  White,
  Black
}

public class Options
{
  public Theme Theme { get; set; } = Theme.White;
  public int PenSize { get; set; } = 3;
  public int SmoothnessLevel { get; set; } = 5;
  public int ZoomLevel { get; set; } = 0;
}

public class ScrollViewerWithTouch : ScrollViewer
{
  /// <summary>
  /// Original panning mode.
  /// </summary>
  private PanningMode panningMode;

  /// <summary>
  /// Set panning mode only once.
  /// </summary>
  private bool panningModeSet;

  /// <summary>
  /// Initializes static members of the <see cref="ScrollViewerWithTouch"/> class.
  /// </summary>
  static ScrollViewerWithTouch()
  {
    DefaultStyleKeyProperty.OverrideMetadata(typeof(ScrollViewerWithTouch), new FrameworkPropertyMetadata(typeof(ScrollViewerWithTouch)));
  }

  protected override void OnManipulationCompleted(ManipulationCompletedEventArgs e)
  {
    base.OnManipulationCompleted(e);

    // set it back
    this.PanningMode = this.panningMode;
  }

  protected override void OnManipulationStarted(ManipulationStartedEventArgs e)
  {
    // figure out what has the user touched
    var result = VisualTreeHelper.HitTest(this, e.ManipulationOrigin);
    if (result != null && result.VisualHit != null)
    {
      var hasButtonParent = this.HasButtonParent(result.VisualHit);

      // if user touched a button then turn off panning mode, let style bubble down, in other case let it scroll
      this.PanningMode = hasButtonParent ? PanningMode.None : this.panningMode;
    }

    base.OnManipulationStarted(e);
  }

  protected override void OnTouchDown(TouchEventArgs e)
  {
    // store panning mode or set it back to it's original state. OnManipulationCompleted does not do it every time, so we need to set it once more.
    if (this.panningModeSet == false)
    {
      this.panningMode = this.PanningMode;
      this.panningModeSet = true;
    }
    else
    {
      this.PanningMode = this.panningMode;
    }

    base.OnTouchDown(e);
  }

  private bool HasButtonParent(DependencyObject obj)
  {
    var parent = VisualTreeHelper.GetParent(obj);

    if ((parent != null) && (parent is ButtonBase) == false)
    {
      return HasButtonParent(parent);
    }

    return parent != null;
  }
}