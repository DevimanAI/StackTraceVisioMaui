using System;
using System.Collections.Generic;
using Microsoft.Maui.Graphics;
using StackTraceVisioMaui.Models;

namespace StackTraceVisioMaui.Components
{
    public class VisualizerDrawable : IDrawable
    {
        public TraceStep? CurrentStep { get; set; }
        public Color PrimaryColor { get; set; } = Color.FromArgb("#7C3AED");
        public Color AccentColor { get; set; } = Color.FromArgb("#22D3EE");
        public Color SuccessColor { get; set; } = Color.FromArgb("#10B981");

        public void Draw(ICanvas canvas, RectF dirtyRect)
        {
            if (CurrentStep == null) return;

            if (CurrentStep.TreeData != null)
            {
                DrawTree(canvas, dirtyRect, CurrentStep.TreeData);
            }
            else if (CurrentStep.Array != null && CurrentStep.Array.Count > 0)
            {
                DrawArray(canvas, dirtyRect, CurrentStep.Array, CurrentStep.Highlights ?? new List<int>());
            }
        }

        private void DrawArray(ICanvas canvas, RectF dirtyRect, List<int> array, List<int> highlights)
        {
            float width = dirtyRect.Width;
            float height = dirtyRect.Height;
            float margin = 4;
            
            float barWidth = (width - (array.Count + 1) * margin) / array.Count;
            int maxVal = array.Max();
            if (maxVal == 0) maxVal = 1;

            for (int i = 0; i < array.Count; i++)
            {
                float x = margin + i * (barWidth + margin);
                float valHeight = (array[i] / (float)maxVal) * (height - 30);
                float y = height - valHeight;

                bool isHighlighted = highlights.Contains(i);
                canvas.FillColor = isHighlighted ? AccentColor : PrimaryColor;
                canvas.FillRoundedRectangle(x, y, barWidth, valHeight, 4);

                canvas.FontColor = Colors.White;
                canvas.FontSize = 10;
                float textY = y - 15;
                if (textY < 0) textY = y + 5;
                canvas.DrawString(array[i].ToString(), x, textY, barWidth, 15, HorizontalAlignment.Center, VerticalAlignment.Center);
            }
        }

        private void DrawTree(ICanvas canvas, RectF dirtyRect, TreeData tree)
        {
            float width = dirtyRect.Width;
            
            // Draw Edges
            if (tree.Edges != null)
            {
                canvas.StrokeColor = Color.FromArgb("#2D2D3B");
                canvas.StrokeSize = 2;
                foreach (var edge in tree.Edges)
                {
                    var source = tree.Nodes?.FirstOrDefault(n => n.Id == edge.Source);
                    var target = tree.Nodes?.FirstOrDefault(n => n.Id == edge.Target);
                    if (source != null && target != null)
                    {
                        canvas.DrawLine((float)(source.X * width / 100), (float)source.Y, (float)(target.X * width / 100), (float)target.Y);
                    }
                }
            }

            // Draw Nodes
            if (tree.Nodes != null)
            {
                foreach (var node in tree.Nodes)
                {
                    float x = (float)(node.X * width / 100);
                    float y = (float)node.Y;
                    float radius = 20;

                    canvas.FillColor = node.Active ? AccentColor : (node.Highlight ? SuccessColor : PrimaryColor);
                    canvas.FillCircle(x, y, radius);

                    canvas.FontColor = Colors.White;
                    canvas.FontSize = 12;
                    string label = node.Value?.ToString() ?? (node.N.HasValue ? node.N.Value.ToString() : "?");
                    canvas.DrawString(label, x - radius, y - radius, radius * 2, radius * 2, HorizontalAlignment.Center, VerticalAlignment.Center);
                }
            }
        }

    }
}
