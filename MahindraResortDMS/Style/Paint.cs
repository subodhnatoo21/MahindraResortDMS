using System;
using System.Drawing;
using System.Collections.Generic;
using System.Text;
using System.Windows.Forms;

namespace MahindraResortDMS.UI.Style
{
    public class Painter
    {
        public static ToolTip toolTip = new ToolTip();
        public static bool applyUpper = false;
        public static void PaintMDI(Control control)
        {

            switch (control.GetType().Name)
            {
                case "Panel":
                    Panel panel = (Panel)control;
                    panel.BackColor = Color.LavenderBlush;
                    break;

                case "MenuStrip":

                    break;

                case "Button":
                    Button btnMDI = (Button)control;

                    break;

            }

            if (control.HasChildren)
            {
                // Recursively call this method for each child control.
                foreach (Control childControl in control.Controls)
                {
                    PaintMDI(childControl);
                }
            }
        }

        // Reset all the controls to the user's default Control color. 
        public static void Paint(Control control)
        {
            switch (control.GetType().BaseType.Name)
            {

                case "UserControl":

                    UserControl uc = (UserControl)control;
                    uc.BackColor = Color.FromArgb(222, 239, 255);
                    if (uc.Name == "ucDataEntry")
                    {
                        applyUpper = true;
                    }
                    else
                    {
                        applyUpper = false;
                    }
                    break;

                case "Form":
                    Form frm = (Form)control;
                    frm.BackColor = Color.FromArgb(222, 239, 255);

                    //frm.BackgroundImage = Image.FromFile(Application.StartupPath + "\\Resources\\scan.png");
                    // frm.BackgroundImageLayout = ImageLayout.Stretch;
                    if (frm.IsMdiContainer == false && frm.WindowState != FormWindowState.Maximized)
                    {
                        //frm.BackColor = Color.FromArgb(208, 239, 255);
                        //frm.ControlBox = true;
                        ////frm.FormBorderStyle = FormBorderStyle.None;
                        //frm.StartPosition = FormStartPosition.CenterScreen;

                        //frm.Text = "";
                    }
                    else if (frm.IsMdiContainer == false && frm.WindowState == FormWindowState.Maximized)
                    {
                        //frm.BackColor = Color.Gainsboro;
                        //frm.ControlBox = true;
                        ////frm.FormBorderStyle = FormBorderStyle.None;
                        //frm.StartPosition = FormStartPosition.CenterScreen;

                        //frm.Text = "";

                    }

                    break;



            }

            switch (control.GetType().Name)
            {
                //case "ToolStrip":
                //    ToolStrip tool = (ToolStrip)control;
                //    tool.BackColor = Color.FromArgb(0,102,204);
                //    //tool.BackgroundImage = QTMS.Properties.Resources.button_darkpink;
                //    tool.BackgroundImageLayout = ImageLayout.Stretch;
                //    tool.GripStyle = ToolStripGripStyle.Hidden;

                //    foreach (ToolStripItem toolitem in tool.Items)
                //    {
                //        if (toolitem.GetType().Name == "ToolStripLabel")
                //        {
                //            toolitem.ForeColor = Color.White;
                //            toolitem.Margin = new System.Windows.Forms.Padding(10, 1, 0, 2);
                //            toolitem.Font = new Font("Calibri", 14, FontStyle.Regular);
                //        }
                //        if (toolitem.GetType().Name == "ToolStripButton")
                //        {
                //            toolitem.BackColor = Color.Transparent;
                //            //toolitem.BackgroundImage = QTMS.Properties.Resources.cancel;
                //            toolitem.ToolTipText = "Close";
                //        }
                //    }
                //    //ToolStripButton toolbtn = new ToolStripButton();
                //    //toolbtn.Text = "&Close";
                //    //toolbtn.BackColor = Color.White;
                //    //toolbtn.Alignment = ToolStripItemAlignment.Right;
                //    //tool.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {toolbtn});
                //    //toolbtn.Click +=new EventHandler(toolbtn_Click);
                // break;


                case "Panel":
                    Panel pnl = (Panel)control;
                    pnl.BackColor = Color.FromArgb(222, 239, 255);
                    break;


                case "SplitContainer":
                    SplitContainer spl = (SplitContainer)control;
                    spl.BackColor = Color.FromArgb(222, 239, 255);
                    spl.MouseLeave += new EventHandler(Spliteer_Leave);
                    spl.MouseEnter += new EventHandler(Spliteer_enter);
                    break;
                case "FlowLayoutPanel":
                    FlowLayoutPanel Fpnl = (FlowLayoutPanel)control;
                    Fpnl.BackColor = Color.FromArgb(222, 239, 255);
                    break;

                case "ToolStrip":
                    ToolStrip Tls = (ToolStrip)control;
                    Tls.BackColor = Color.White;

                    break;

                case "GroupBox":
                    GroupBox grp = (GroupBox)control;
                    grp.Font=new Font("Verdana", 10, FontStyle.Regular);
                    break;

                case "TabControl":
                    TabControl tab = (TabControl)control;
                    //tab.DrawMode = TabDrawMode.OwnerDrawFixed;
                    //tab.AllowDrop = true;                    
                    //tab.Appearance = TabAppearance.Normal;
                    //tab.HotTrack = true;
                    //tab.Invalidate(tab.ClientRectangle);


                    tab.DrawItem += new DrawItemEventHandler(tab_DrawItem);
                    foreach (TabPage tabpage in tab.TabPages)
                    {
                        //tabpage.BackColor = Color.Gainsboro;
                        //tabpage.ForeColor = Color.Black;
                        //tabpage.BorderStyle = BorderStyle.FixedSingle;
                        //tabpage.UseVisualStyleBackColor = false;
                        //tabpage.Font = new Font("verdana", tabpage.Font.Size, FontStyle.Regular);                        
                    }
                    break;

                case "Label":
                    Label lbl = (Label)control;
                    if (lbl.Name.EndsWith("Form"))
                    {
                        lbl.ForeColor = Color.IndianRed;
                        lbl.Font = new Font("Verdana", 10, FontStyle.Bold);
                    }
                    else
                        lbl.Font = new Font("Verdana", 10, FontStyle.Regular);
                    break;

                case "UserControl":

                    UserControl user = (UserControl)control;
                    user.BackColor = Color.FromArgb(222, 239, 255);
                    break;
                case "MenuStrip":

                    MenuStrip ms = (MenuStrip)control;
                    ms.BackColor = Color.White;
                    break;

                case "Button":
                    Button btn = (Button)control;
                    btn.BackColor = Color.FromArgb(33, 142, 198);
                    btn.ForeColor = Color.White;
                    btn.Font = new Font("Verdana", 8, FontStyle.Regular);
                    btn.EnabledChanged += new EventHandler(btn_EnabledChanged);
                    btn.MouseEnter += new EventHandler(Button_MouseEnter);
                    btn.MouseLeave += new EventHandler(Button_MouseLeave);
                    btn.Enter += new EventHandler(Button_MouseEnter1);
                    btn.Leave += new EventHandler(Button_MouseLeave1);
                    break;

                case "TextBox":
                    TextBox txt = (TextBox)control;
                    if (txt.Enabled == false || txt.ReadOnly == true)
                    {
                        //txt.BackColor = SystemColors.Control;
                        // txt.BackColor = Color.FromArgb(242, 246, 252);  
                    }
                    else
                    {
                        //  txt.BackColor = SystemColors.Window;                        
                    }
                    //txt.ForeColor = Color.FromArgb(0,0,0);
                    //txt.BorderStyle = BorderStyle.FixedSingle;
                    //txt.Font = new Font("Verdana", txt.Font.Size, FontStyle.Regular);
                    txt.Enter += new EventHandler(TextBox_Enter);
                    txt.Leave += new EventHandler(TextBox_Leave);
                    break;

                case "NumberTextBox":
                    KaireeSystemsNumberTextBox.NumberTextBox txt1 = (KaireeSystemsNumberTextBox.NumberTextBox)control;
                    if (txt1.Enabled == false || txt1.ReadOnly == true)
                    {
                        //txt.BackColor = SystemColors.Control;
                        // txt.BackColor = Color.FromArgb(242, 246, 252);  
                    }
                    else
                    {
                        //  txt.BackColor = SystemColors.Window;                        
                    }
                    //txt.ForeColor = Color.FromArgb(0,0,0);
                    //txt.BorderStyle = BorderStyle.FixedSingle;
                    //txt.Font = new Font("Verdana", txt.Font.Size, FontStyle.Regular);
                    txt1.Enter += new EventHandler(TextBox_Enter);
                    txt1.Leave += new EventHandler(TextBox_Leave);
                    break;

                case "ComboBox":
                    ComboBox cmb = (ComboBox)control;
                    cmb.BackColor = Color.White;
                    //cmb.DrawMode = DrawMode.OwnerDrawFixed;
                    //cmb.DrawItem += new DrawItemEventHandler(cmb_DrawItem);
                    cmb.MouseEnter += new EventHandler(cmb_Enter);
                    cmb.MouseLeave += new EventHandler(cmb_Leave);


                    break;

                case "TabPage":
                    TabPage tabp = (TabPage)control;
                    tabp.BackColor = Color.FromArgb(241, 230, 254);
                    break;
                case "ListBox":
                    //ListBox lst = (ListBox)control;
                    //lst.BackColor = Color.FromArgb(242, 246, 252);
                    //lst.ForeColor = Color.FromArgb(0,0,0);
                    //lst.BorderStyle = BorderStyle.FixedSingle;
                    //lst.Font = new Font("Verdana", lst.Font.Size, FontStyle.Regular);
                    break;

                case "CheckedListBox":
                    CheckedListBox chkLst = (CheckedListBox)control;
                    //chkLst.BackColor = Color.White;
                    //chkLst.ForeColor = Color.FromArgb(0,0,0);
                    //chkLst.BorderStyle = BorderStyle.FixedSingle;
                    //chkLst.Font = new Font("Verdana", chkLst.Font.Size, FontStyle.Regular);
                    break;

                case "CheckBox":
                    CheckBox chk = (CheckBox)control;
                    //chk.BackColor = Color.Transparent;
                    //chk.ForeColor = Color.FromArgb(0,0,0);

                    chk.Font = new Font("Verdana", 10, FontStyle.Regular);
                    break;

                case "RadioButton":
                    RadioButton rdb = (RadioButton)control;
                    //rdb.BackColor = Color.Transparent;
                    //rdb.ForeColor = Color.FromArgb(0,0,0);
                    //rdb.Font = new Font("Verdana", rdb.Font.Size, FontStyle.Regular);
                    break;


                case "DateTimePicker":
                    DateTimePicker dtp = (DateTimePicker)control;

                    break;

                case "DataGridView":
                    DataGridView dgv = (DataGridView)control;

                    dgv.BackgroundColor = Color.FromArgb(222, 239, 255);
                    dgv.SelectionChanged += new EventHandler(dgv_SelectionChanged);
                    dgv.EnableHeadersVisualStyles = false;

                    dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(203, 174, 218);
                    dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.Black;
                    dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Microsoft Sans Serif", 9, FontStyle.Regular);
                    dgv.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(93, 123, 157);
                    dgv.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.White;

                    dgv.DefaultCellStyle.BackColor = Color.FromArgb(239, 243, 251);
                    dgv.DefaultCellStyle.ForeColor = Color.Black;
                    dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(223, 199, 235);
                    dgv.DefaultCellStyle.SelectionForeColor = Color.Black;

                    dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.White;
                    dgv.AlternatingRowsDefaultCellStyle.ForeColor = Color.Black;
                    dgv.AlternatingRowsDefaultCellStyle.SelectionBackColor = Color.FromArgb(223, 199, 235);
                    dgv.AlternatingRowsDefaultCellStyle.SelectionForeColor = Color.Black;

                    // dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(0, 102, 204);




                    break;
            }

            if (control.HasChildren)
            {

                foreach (Control childControl in control.Controls)
                {
                    Paint(childControl);
                }
            }
        }

        private static void cmb_Enter(object sender, EventArgs e)
        {

            ComboBox cmb = (ComboBox)sender;
            cmb.BackColor = Color.Pink;

        }
        private static void cmb_Leave(object sender, EventArgs e)
        {

            ComboBox cmb = (ComboBox)sender;
            cmb.BackColor = Color.White;
        }

        private static void dgv_SelectionChanged(object sender, EventArgs e)
        {

            if (((System.Windows.Forms.DataGridView)(sender)).Rows.Count > 0)
            {
                ((System.Windows.Forms.DataGridView)(sender)).DefaultCellStyle.SelectionBackColor = Color.Plum;
            }
        }

        private static void Spliteer_enter(object sender, EventArgs e)
        {

            SplitContainer spt = (SplitContainer)sender;
            spt.BackColor = Color.Transparent;
        }
        private static void Spliteer_Leave(object sender, EventArgs e)
        {

            SplitContainer spt = (SplitContainer)sender;
            spt.BackColor = Color.Transparent;
        }
        private static void btn_EnabledChanged(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            if (btn.Enabled == true)
            {


                btn.BackColor = Color.White;
                btn.ForeColor = Color.Black;

            }
            else
            {

                btn.BackColor = Color.Empty;

            }
        }

        private static void Button_MouseEnter(object sender, EventArgs e)
        {
            //Button btn = (Button)sender;

            //if (((System.Windows.Forms.ButtonBase)(sender)).Parent.GetType().Name == "GroupBox")
            //{
            //    ((System.Windows.Forms.ButtonBase)(sender)).Parent.BackColor =Color.White;//"{Name=ffceeaff, ARGB=(255, 206, 234, 255)}";

            //}
            //if (btn.Enabled == true)
            //{


            //    btn.BackColor = Color.Plum;

            //}
            //else
            //{

            //    btn.BackColor = Color.Empty;

            //}


        }
        private static void Button_MouseLeave(object sender, EventArgs e)
        {
            //Button btn = (Button)sender;

            //if (((System.Windows.Forms.ButtonBase)(sender)).Parent.GetType().Name == "GroupBox")
            //{
            //    ((System.Windows.Forms.ButtonBase)(sender)).Parent.BackColor = Color.LavenderBlush;

            //}

            //if (btn.Enabled == true)
            //{


            //    btn.BackColor = Color.White;

            //}
            //else
            //{

            //    btn.BackColor = Color.Empty;

            //}

        }
        private static void Button_MouseEnter1(object sender, EventArgs e)
        {
            //Button btn = (Button)sender;
            //if (btn.Enabled == true)
            //{


            //    btn.BackColor = Color.Plum;

            //}
            //else
            //{

            //    btn.BackColor = Color.Empty;

            //}


        }
        private static void Button_MouseLeave1(object sender, EventArgs e)
        {
            //Button btn = (Button)sender;
            //if (btn.Enabled == true)
            //{


            //    btn.BackColor = Color.White;

            //}
            //else
            //{

            //    btn.BackColor = Color.Empty;

            //}

        }

        private static void DateTimePicker_Enter(object sender, EventArgs e)
        {
            DateTimePicker datetimepicker = (DateTimePicker)sender;

            datetimepicker.BackColor = Color.FromArgb(253, 244, 253);
        }

        public static void cmb_DrawItem(object sender, DrawItemEventArgs e)
        {

            if (e.Index >= 0)
            {
                string text = ((System.Windows.Forms.ComboBox)(sender)).GetItemText(((System.Windows.Forms.ComboBox)(sender)).Items[e.Index]);
                e.DrawBackground();
                using (SolidBrush br = new SolidBrush(e.ForeColor))
                {
                    e.Graphics.DrawString(text, e.Font, br, e.Bounds);
                }

                if ((e.State & DrawItemState.Selected) == DrawItemState.Selected)
                {

                    toolTip.Show(text, ((System.Windows.Forms.ComboBox)(sender)), e.Bounds.Right, e.Bounds.Bottom);
                    toolTip.BackColor = Color.Plum;
                    toolTip.ForeColor = Color.Brown;
                }
                else
                {
                    toolTip.Hide(((System.Windows.Forms.ComboBox)(sender)));
                    e.DrawFocusRectangle();
                }

            }
        }

        private static void DateTimePicker_Leave(object sender, EventArgs e)
        {
            DateTimePicker datetimepicker = (DateTimePicker)sender;
            datetimepicker.BackColor = Color.White;
        }

        private static void ComboBox_Enter(object sender, EventArgs e)
        {
            ComboBox combo = (ComboBox)sender;
            combo.BackColor = Color.FromKnownColor(KnownColor.InactiveBorder);

        }

        private static void ComboBox_Leave(object sender, EventArgs e)
        {
            ComboBox combo = (ComboBox)sender;
            combo.BackColor = Color.FromKnownColor(KnownColor.Control);
        }



        private static void TextBox_Enter(object sender, EventArgs e)
        {
            TextBox textbox = (TextBox)sender;
            textbox.BackColor = Color.FromArgb(255, 255, 224);
        }

        private static void TextBox_Leave(object sender, EventArgs e)
        {
            TextBox textbox = (TextBox)sender;
            textbox.BackColor = Color.White;
            if (applyUpper)
                textbox.Text = UppercaseFirst(textbox.Text);
        }
        static string UppercaseFirst(string s)
        {
            // Check for empty string.
            if (string.IsNullOrEmpty(s))
            {
                return string.Empty;
            }
            // Return char and concat substring.
            return char.ToUpper(s[0]) + s.Substring(1);
        }

        private static void tab_DrawItem(object sender, DrawItemEventArgs e)
        {
            TabControl tab = (TabControl)sender;
            //e.Graphics.FillRectangle(Brushes.Gainsboro,new Rectangle(0,0,tab.Width,tab.Height));
            //TabControl tab = (TabControl)sender;

            Graphics g = e.Graphics;
            TabPage tp = tab.TabPages[e.Index];
            Brush br;
            StringFormat sf = new StringFormat();
            Rectangle r = new Rectangle(e.Bounds.X, e.Bounds.Y + 2, e.Bounds.Width, e.Bounds.Height - 2);
            sf.Alignment = StringAlignment.Center;
            string strTitle = tp.Text;

            //If the current index is the Selected Index, change the color
            if (tab.SelectedIndex == e.Index)
            {
                br = new SolidBrush(Color.Pink);
                g.FillRectangle(br, e.Bounds);
                br = new SolidBrush(Color.Black);
                g.DrawString(strTitle, tab.Font, br, r, sf);
            }
            else
            {
                //these are the standard colors for the unselected tab pages
                br = new SolidBrush(Color.FromArgb(163, 225, 252));
                g.FillRectangle(br, e.Bounds);
                br = new SolidBrush(Color.Black);
                g.DrawString(strTitle, tab.Font, br, r, sf);
            }
        }


        //private static void dgv_RowsAdded(object sender, DataGridViewRowsAddedEventArgs e)
        //{         
        //    DataGridView dgv = (DataGridView)sender;
        //    if (dgv.Rows[e.RowIndex].ReadOnly == true)
        //    {
        //        dgv.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.FromArgb(242, 246, 252);
        //        dgv.Rows[e.RowIndex].DefaultCellStyle.ForeColor = Color.FromArgb(0, 0, 0);
        //        dgv.Rows[e.RowIndex].DefaultCellStyle.SelectionBackColor = Color.FromArgb(242, 246, 252);
        //        dgv.Rows[e.RowIndex].DefaultCellStyle.SelectionForeColor = Color.FromArgb(0, 0, 0);
        //    }
        //    else
        //    {
        //        dgv.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.White;
        //        dgv.Rows[e.RowIndex].DefaultCellStyle.ForeColor = Color.FromArgb(0, 0, 0);
        //        //dgv.Rows[e.RowIndex].DefaultCellStyle.SelectionBackColor = Color.White;
        //        //dgv.Rows[e.RowIndex].DefaultCellStyle.SelectionForeColor = Color.FromArgb(0,0,0);
        //    }
        //}

        //private static void dgv_ColumnDefaultCellStyleChanged(object sender, DataGridViewColumnEventArgs e)
        //{
        //    if (e.Column.ReadOnly == true)
        //    {
        //        e.Column.DefaultCellStyle.BackColor = Color.FromArgb(242, 246, 252);
        //        e.Column.DefaultCellStyle.ForeColor = Color.FromArgb(0, 0, 0);
        //        e.Column.DefaultCellStyle.SelectionBackColor = Color.FromArgb(242, 246, 252);
        //        e.Column.DefaultCellStyle.SelectionForeColor = Color.FromArgb(0, 0, 0);
        //    }
        //    else
        //    {
        //        e.Column.DefaultCellStyle.BackColor = Color.White;
        //        e.Column.DefaultCellStyle.ForeColor = Color.FromArgb(0, 0, 0);
        //        //e.Column.DefaultCellStyle.SelectionBackColor = Color.White;
        //        //e.Column.DefaultCellStyle.SelectionForeColor = Color.FromArgb(0,0,0);
        //    }
        //}

    }

}

