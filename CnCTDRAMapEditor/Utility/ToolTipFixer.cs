//         DO WHAT THE FUCK YOU WANT TO PUBLIC LICENSE
//                     Version 2, December 2004
//
//  Copyright (C) 2004 Sam Hocevar<sam@hocevar.net>
//
//  Everyone is permitted to copy and distribute verbatim or modified
//  copies of this license document, and changing it is allowed as long
//  as the name is changed.
//
//             DO WHAT THE FUCK YOU WANT TO PUBLIC LICENSE
//    TERMS AND CONDITIONS FOR COPYING, DISTRIBUTION AND MODIFICATION
//
//   0. You just DO WHAT THE FUCK YOU WANT TO.
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace MobiusEditor.Utility
{
    public class ToolTipFixer: IDisposable
    {
        private ToolTip tooltip;
        private bool horizontal;
        private Dictionary<Type, int> extraWidths;
        private int showDuration;
        private List<Control> attachedControls;

        /// <summary>
        /// Allows instant tooltips, with a type-based filter to add extra widths to specific control types.
        /// Note that this class is typically meant for static tooltips that do not change and are defined in the UI editor.
        /// </summary>
        /// <param name="form">Form this tooltip fixer is active on.</param>
        /// <param name="tooltip">Tooltip to use.</param>
        /// <param name="showDuration">The duration to show the tooltip. Set to 0 to never hide unless explicitly called.</param>
        /// <param name="horizontal">True if the tooltip is shown to the right of the control, rather than below it.</param>
        /// <param name="extraWidths">Extra width to add to the tooltip's X-coordinate in horizontal mode, per control.</param>
        public ToolTipFixer(Form form, ToolTip tooltip, int showDuration, bool horizontal, Dictionary<Type, int> extraWidths = null)
        {
            this.tooltip = tooltip;
            this.horizontal = horizontal;
            this.showDuration = showDuration;
            this.extraWidths = extraWidths;
            FixToolTips(form, null);
        }

        private void FixToolTips(Control control, List<Control> tooltipOwners)
        {
            // Allows tooltips that remain open for longer than 5 seconds.
            bool mainCall = tooltipOwners == null;
            if (mainCall)
                tooltipOwners = new List<Control>();
            // Recursively fill list with all controls that have a tooltip to show.
            foreach (Control c in control.Controls)
            {
                string s = tooltip.GetToolTip(c);
                if (!String.IsNullOrEmpty(s))
                    tooltipOwners.Add(c);
                if (c.Controls.Count > 0)
                    FixToolTips(c, tooltipOwners);
            }
            if (mainCall)
            {
                foreach (Control ctrl in tooltipOwners)
                {
                    string tooltip = this.tooltip.GetToolTip(ctrl);
                    this.tooltip.SetToolTip(ctrl, null);
                    if (String.IsNullOrEmpty(tooltip))
                        continue;
                    ctrl.Tag = tooltip;
                    // Avoid double bindings.
                    ctrl.MouseHover -= ShowToolTip;
                    ctrl.MouseLeave -= HideToolTip;
                    // Attach listeners.
                    ctrl.MouseHover += ShowToolTip;
                    ctrl.MouseLeave += HideToolTip;
                }
                attachedControls = tooltipOwners;
            }
        }

        private void ShowToolTip(object sender, EventArgs e)
        {
            Control target = sender as Control;
            string tooltipText;
            if (target == null || (tooltipText = target.Tag as string) == null)
                return;
            int offsetY = horizontal ? 0 : target.Height;
            int offsetX = horizontal ? target.Width : 0;
            // If in column mode, add width of the next column.
            if (horizontal && extraWidths != null && extraWidths.TryGetValue(sender.GetType(), out int extraWidth))
                offsetX += extraWidth;
            if (showDuration <= 0)
            {
                tooltip.Show(tooltipText, target, offsetX, offsetY);
            }
            else
            {
                tooltip.Show(tooltipText, target, offsetX, offsetY, showDuration);
            }
        }

        private void HideToolTip(object sender, EventArgs e)
        {
            Control target = sender as Control;
            if (target != null)
                tooltip.Hide(target);
        }

        public void Dispose()
        {
            if (attachedControls != null)
            {
                foreach (Control control in attachedControls)
                {
                    if (control == null || control.IsDisposed)
                        continue;
                    try
                    {
                        control.MouseHover -= ShowToolTip;
                        control.MouseLeave -= HideToolTip;
                    }
                    catch
                    {
                        // Ignore
                    }
                }
            }
            attachedControls.Clear();
            tooltip = null;
        }

        /// <summary>
        /// Call this on a listbox's MouseMove event.
        /// </summary>
        /// <param name="lbSender"></param>
        /// <param name="formMousePosition"></param>
        /// <param name="tooltip"></param>
        /// <param name="itemDescriptions"></param>
        /// <param name="defaultVal"></param>
        public static void ToolTipForListBox(ListBox lbSender, Point formMousePosition, ToolTip tooltip, Dictionary<string, string> itemDescriptions, string defaultVal)
        {
            if (lbSender == null || tooltip == null || itemDescriptions == null)
                return;
            //Point formMousePosition = lbSender.FindForm().MousePosition;
            Point listBoxClientAreaPosition = lbSender.PointToClient(formMousePosition);
            int hoveredIndex = lbSender.IndexFromPoint(listBoxClientAreaPosition);
            string hoveredItem = hoveredIndex == -1 ? null : lbSender.Items[hoveredIndex] as string;
            if (hoveredItem == null)
            {
                tooltip.Active = false;
                tooltip.Tag = null;
                tooltip.SetToolTip(lbSender, null);
            }
            else
            {
                if (tooltip.Tag as string == hoveredItem)
                    return;
                string toolTipText = itemDescriptions.TryGetValue(hoveredItem, out toolTipText) ? toolTipText : defaultVal;
                tooltip.Active = false;
                tooltip.SetToolTip(lbSender, toolTipText);
                tooltip.Active = true;
                tooltip.Tag = hoveredItem;
            }
        }
    }

    /// <summary>
    /// Allows instantly showing tooltips with variable content when hovering over the tooltip.
    /// </summary>
    public class QuickToolTipTool
    {
        public Control TooltipShownOn { get; private set; }
        public String TooltipShown { get; private set; }

        /// <summary>Checks if the mouse is currently hovering over this control.</summary>
        /// <param name="target">Control to check for mouseover.</param>
        /// <returns>True if the mouse is currently hovering over this control.</returns>
        public static bool MouseOnControl(Control target)
        {
            return target.ClientRectangle.Contains(target.PointToClient(Cursor.Position));
        }

        /// <summary>
        /// Show the tooltip below a specified control.
        /// </summary>
        /// <param name="toolTip">Tooltip to show</param>
        /// <param name="target">Control to show the tooltip on.</param>
        /// <param name="message">Message to show on the tooltip.</param>
        /// <param name="right">Show tooltip to the right of the control, rather than below.</param>
        /// <returns></returns>
        public bool ShowToolTip(ToolTip toolTip, Control target, string message, bool right = false)
        {
            if (target == null || message == null || !MouseOnControl(target))
            {
                HideToolTip(toolTip, target, true);
                return false;
            }
            if (!message.Equals(TooltipShown))
            {
                HideToolTip(toolTip, target, true);
            }
            toolTip.Show(message, target, right ? target.Width : 0, right ? 0 : target.Height);
            TooltipShownOn = target;
            TooltipShown = message;
            return true;
        }

        /// <summary>
        /// Hides the tooltip.
        /// </summary>
        /// <param name="toolTip">Tooltip to hide.</param>
        /// <param name="target">Target causing this action.</param>
        /// <param name="hideIfNotcurrent">True to also hide the tooltip if the current control the tooltip is shown on is not <paramref name="target"/>.</param>
        public void HideToolTip(ToolTip toolTip, Control target, bool hideIfNotcurrent)
        {
            try
            {
                if (hideIfNotcurrent && TooltipShownOn != target && TooltipShownOn != null)
                {
                    toolTip.Hide(TooltipShownOn);
                }
                if (target != null)
                {
                    toolTip.Hide(target);
                }
            }
            catch { /* ignore */ }
            TooltipShownOn = null;
            TooltipShown = null;
        }
    }
}
