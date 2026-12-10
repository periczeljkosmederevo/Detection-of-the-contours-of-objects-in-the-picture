using System.Windows.Forms;

namespace Detection_of_the_contours_of_objects_in_the_picture.UI
{
    public static class ResponsiveLayoutHelper
    {
        public static void ArrangeDualPanelLayout(
            Form form,
            Control leftTop,
            Control rightTop,
            GroupBox leftBottom,
            GroupBox rightBottom,
            int margin = 12,
            int centerGap = 24,
            int verticalGap = 8)
        {
            if (form.WindowState == FormWindowState.Minimized)
                return;

            int groupBoxHeight = leftBottom.Height;
            int clientW = form.ClientSize.Width;
            int clientH = form.ClientSize.Height;

            int halfWidth = (clientW - (2 * margin) - centerGap) / 2;
            if (halfWidth < 100)
                return;

            int topHeight = clientH - (2 * margin) - verticalGap - groupBoxHeight;
            if (topHeight < 100)
                return;

            int leftX = margin;
            int rightX = margin + halfWidth + centerGap;
            int bottomY = margin + topHeight + verticalGap;

            leftTop.SetBounds(leftX, margin, halfWidth, topHeight);
            rightTop.SetBounds(rightX, margin, halfWidth, topHeight);

            leftBottom.SetBounds(leftX, bottomY, halfWidth, groupBoxHeight);
            rightBottom.SetBounds(rightX, bottomY, halfWidth, groupBoxHeight);

            CenterChildrenHorizontally(leftBottom);
            CenterChildrenHorizontally(rightBottom);
        }

        public static void CenterChildrenHorizontally(Control container)
        {
            if (container.Controls.Count == 0)
                return;

            int minLeft = int.MaxValue;
            int maxRight = int.MinValue;

            foreach (Control c in container.Controls)
            {
                if (c.Left < minLeft)
                    minLeft = c.Left;
                if (c.Right > maxRight)
                    maxRight = c.Right;
            }

            int contentWidth = maxRight - minLeft;
            int targetLeft = (container.ClientSize.Width - contentWidth) / 2;
            int deltaX = targetLeft - minLeft;

            if (deltaX != 0)
            {
                foreach (Control c in container.Controls)
                {
                    c.Left += deltaX;
                }
            }
        }
    }
}