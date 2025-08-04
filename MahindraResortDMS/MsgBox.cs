using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace MHImageAudit
{

    public class MsgBox : Form
    {
        private const int CS_DROPSHADOW = 0x00020000;
        private static MsgBox _msgBox;
        private Panel _plHeader = new Panel();
        private Panel _plFooter = new Panel();
        private Panel _plIcon = new Panel();
        private PictureBox _picIcon = new PictureBox();
        private FlowLayoutPanel _flpButtons = new FlowLayoutPanel();

        private Label _lblTitle;
        private Label _lblMessage;
        private List<Button> _buttonCollection = new List<Button>();
        private static DialogResult _buttonResult = new DialogResult();
        private static Timer _timer;
        private Button btnClose = new Button();

        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        private static extern bool MessageBeep(uint type);

        private MsgBox()
        {
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.BackColor = Color.FromArgb(222, 216, 217);
            //this.BackgroundImage = global::GARRONT.DMS.UI.Properties.Resources.fbRZBqA;
            //this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Padding = new System.Windows.Forms.Padding(3);
            this.Width = 310;
            this.Height = 120;


            btnClose.Dock = DockStyle.Top;
            btnClose.Width = 30;
            btnClose.Height = 30;
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.Dock = DockStyle.Right;
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.Image = global::MahindraResortDMS.UI.Properties.Resources.Close;
            btnClose.ImageAlign = ContentAlignment.MiddleCenter;
            btnClose.UseVisualStyleBackColor = true;
            btnClose.Click += btnClose_Click;

            _lblTitle = new Label();
            _lblTitle.ForeColor = Color.White;
            _lblTitle.Font = new System.Drawing.Font("Verdana", 11, FontStyle.Bold);
            _lblTitle.Dock = DockStyle.Top;
            _lblTitle.BackColor = Color.Transparent;
            _lblTitle.Height = 30;
            _lblTitle.Dock = DockStyle.Fill;
            _lblTitle.TextAlign = ContentAlignment.MiddleCenter;

            _lblMessage = new Label();
            _lblMessage.ForeColor = Color.Black;
            _lblMessage.Font = new System.Drawing.Font("Verdana", 11);
            _lblMessage.Dock = DockStyle.Fill;
            _lblMessage.TextAlign = ContentAlignment.TopCenter;

            _flpButtons.FlowDirection = FlowDirection.LeftToRight;
            _flpButtons.BackColor = Color.FromArgb(222, 216, 217);
            _flpButtons.Padding = new System.Windows.Forms.Padding(0, 0, 0, 0);
            _flpButtons.Height = 50;
            _flpButtons.Dock = DockStyle.Bottom;
            // _plHeader.Dock = DockStyle.Fill;
            _plHeader.Dock = DockStyle.Top;
            _plHeader.Height = 28;
            // _plHeader.Padding = new Padding(20);
            _plHeader.BackColor = Color.FromArgb(57, 20, 25);
            //_plHeader.BackgroundImage = global::AWB_Scanning_Crop.Properties.Resources.strip;
            _plHeader.BackgroundImageLayout = ImageLayout.Stretch;
            //_plHeader.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            // _plHeader.Controls.Add(_lblMessage);
            _plHeader.Controls.Add(_lblTitle);
            _plHeader.Controls.Add(btnClose);
            _plFooter.Dock = DockStyle.Fill;
            //  _plFooter.Anchor = (AnchorStyles.Left & AnchorStyles.Top & AnchorStyles.Bottom & AnchorStyles.Right);
            _plFooter.Padding = new Padding(38, 42, 0, 0);
            _plFooter.BackColor = Color.FromArgb(222, 216, 217);
            // _plFooter.BackColor = Color.White;
            // _plFooter.Height = 80;

            _plFooter.Controls.Add(_lblMessage);
            this.Controls.Add(_flpButtons);

            _picIcon.Width = 32;
            _picIcon.Height = 32;

            _picIcon.Location = new Point(2, 2);

            // _plIcon.Dock = DockStyle.Left;
            // _plIcon.Padding = new Padding(20);
            _plIcon.Width = 35;
            _plIcon.Top = 36;
            _plIcon.Left = 5;
            _plIcon.Height = 35;
            _plIcon.BackColor = Color.FromArgb(222, 216, 217);
            _plIcon.Controls.Add(_picIcon);

            this.Controls.Add(_plHeader);
            this.Controls.Add(_plIcon);
            this.Controls.Add(_plFooter);

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        public static void Show(string message)
        {
            _msgBox = new MsgBox();
            _msgBox._lblMessage.Text = message;
            _msgBox.ShowDialog();
            MessageBeep(0);
        }

        public static void Show(string message, string title)
        {
            _msgBox = new MsgBox();
            _msgBox._lblMessage.Text = message;
            _msgBox._lblTitle.Text = title;
            _msgBox.Size = MsgBox.MessageSize(message);
            var controls = _msgBox._flpButtons.Controls;
            if (controls.Count == 2)
                _msgBox._flpButtons.Padding = new Padding(((_msgBox.Size.Width / 2) - 115), 4, 0, 12);
            else
                _msgBox._flpButtons.Padding = new Padding(((_msgBox.Size.Width / 2) - 65), 4, 0, 12);

            _msgBox.ShowDialog();
            MessageBeep(0);
        }

        public static DialogResult Show(string message, string title, Buttons buttons)
        {
            _msgBox = new MsgBox();
            _msgBox._lblMessage.Text = message;
            _msgBox._lblTitle.Text = title;
            _msgBox._plIcon.Hide();
            _msgBox.StartPosition = FormStartPosition.CenterScreen;
            MsgBox.InitButtons(buttons);

            _msgBox.Size = MsgBox.MessageSize(message);
            var controls = _msgBox._flpButtons.Controls;
            if (controls.Count == 2)
                _msgBox._flpButtons.Padding = new Padding(((_msgBox.Size.Width / 2) - 115), 4, 0, 12);
            else
                _msgBox._flpButtons.Padding = new Padding(((_msgBox.Size.Width / 2) - 65), 4, 0, 12);

            _msgBox.ShowDialog();
            MessageBeep(0);
            return _buttonResult;
        }

        public static DialogResult Show(string message, string title, Buttons buttons, Icon icon)
        {
            _msgBox = new MsgBox();
            _msgBox.StartPosition = FormStartPosition.CenterParent;
            _msgBox._lblMessage.Text = message;
            _msgBox.StartPosition = FormStartPosition.CenterParent;
            /*
            int number = Math.Abs(messageText.Length / 30);
            if (number != 0)
                this.lblMessageText.Height = number * 25;
            this.lblMessageText.Text = messageText;
            */


            _msgBox._lblTitle.Text = title;

            MsgBox.InitButtons(buttons);
            MsgBox.InitIcon(icon);

            _msgBox.Size = MsgBox.MessageSize(message);

            var controls = _msgBox._flpButtons.Controls;
            if (controls.Count == 2)
                _msgBox._flpButtons.Padding = new Padding(((_msgBox.Size.Width / 2) - 115), 4, 0, 12);
            else
                _msgBox._flpButtons.Padding = new Padding(((_msgBox.Size.Width / 2) - 65), 4, 0, 12);


            _msgBox.ShowDialog();
            MessageBeep(0);
            return _buttonResult;
        }
        //public static DialogResult Show(string message, string title, Buttons buttons, Icon icon)
        //{
        //    _msgBox = new MsgBox();
        //    _msgBox._lblMessage.Text = message;
        //    _msgBox._lblTitle.Text = title;
        //    _msgBox.StartPosition = FormStartPosition.CenterScreen;
        //    MsgBox.InitButtons(buttons);
        //    MsgBox.InitIcon(icon);

        //    _msgBox.Size = MsgBox.MessageSize(message);

        //    var controls = _msgBox._flpButtons.Controls;
        //    if (controls.Count == 2)
        //        _msgBox._flpButtons.Padding = new Padding(((_msgBox.Size.Width / 2) - 115), 0, 0, 10);
        //    else
        //        _msgBox._flpButtons.Padding = new Padding(((_msgBox.Size.Width / 2) - 45), 0, 0, 10);


        //    _msgBox.Show();
        //    MessageBeep(0);
        //    return _buttonResult;
        //}

        public static DialogResult Show(string message, string title, Buttons buttons, Icon icon, AnimateStyle style)
        {
            _msgBox = new MsgBox();
            _msgBox._lblMessage.Text = message;
            _msgBox._lblTitle.Text = title;
            _msgBox.Height = 0;
            _msgBox.StartPosition = FormStartPosition.CenterScreen;
            MsgBox.InitButtons(buttons);
            MsgBox.InitIcon(icon);

            _timer = new Timer();
            Size formSize = MsgBox.MessageSize(message);
            var controls = _msgBox._flpButtons.Controls;
            switch (style)
            {
                case MsgBox.AnimateStyle.SlideDown:
                    _msgBox.Size = new Size(formSize.Width, 0);
                    controls = _msgBox._flpButtons.Controls;
                    if (controls.Count == 2)
                        _msgBox._flpButtons.Padding = new Padding(((_msgBox.Size.Width / 2) - 115), 4, 0, 12);
                    else
                        _msgBox._flpButtons.Padding = new Padding(((_msgBox.Size.Width / 2) - 65), 4, 0, 12);

                    _timer.Interval = 1;
                    _timer.Tag = new AnimateMsgBox(formSize, style);
                    break;

                case MsgBox.AnimateStyle.FadeIn:
                    _msgBox.Size = formSize;
                    controls = _msgBox._flpButtons.Controls;
                    if (controls.Count == 2)
                        _msgBox._flpButtons.Padding = new Padding(((_msgBox.Size.Width / 2) - 115), 4, 0, 12);
                    else
                        _msgBox._flpButtons.Padding = new Padding(((_msgBox.Size.Width / 2) - 65), 4, 0, 12);

                    _msgBox.Opacity = 0;
                    _timer.Interval = 20;
                    _timer.Tag = new AnimateMsgBox(formSize, style);
                    break;

                case MsgBox.AnimateStyle.ZoomIn:
                    _msgBox.Size = new Size(formSize.Width + 100, formSize.Height + 100);
                    controls = _msgBox._flpButtons.Controls;
                    if (controls.Count == 2)
                        _msgBox._flpButtons.Padding = new Padding(((_msgBox.Size.Width / 2) - 115), 4, 0, 12);
                    else
                        _msgBox._flpButtons.Padding = new Padding(((_msgBox.Size.Width / 2) - 65), 4, 0, 12);

                    _timer.Tag = new AnimateMsgBox(formSize, style);
                    _timer.Interval = 1;
                    break;
            }

            _timer.Tick += timer_Tick;
            _timer.Start();

            _msgBox.ShowDialog();
            MessageBeep(0);
            return _buttonResult;
        }

        static void timer_Tick(object sender, EventArgs e)
        {
            Timer timer = (Timer)sender;
            AnimateMsgBox animate = (AnimateMsgBox)timer.Tag;

            switch (animate.Style)
            {
                case MsgBox.AnimateStyle.SlideDown:
                    if (_msgBox.Height < animate.FormSize.Height)
                    {
                        _msgBox.Height += 17;
                        _msgBox.Invalidate();
                    }
                    else
                    {
                        _timer.Stop();
                        _timer.Dispose();
                    }
                    break;

                case MsgBox.AnimateStyle.FadeIn:
                    if (_msgBox.Opacity < 1)
                    {
                        _msgBox.Opacity += 0.1;
                        _msgBox.Invalidate();
                    }
                    else
                    {
                        _timer.Stop();
                        _timer.Dispose();
                    }
                    break;

                case MsgBox.AnimateStyle.ZoomIn:
                    if (_msgBox.Width > animate.FormSize.Width)
                    {
                        _msgBox.Width -= 17;
                        _msgBox.Invalidate();
                    }
                    if (_msgBox.Height > animate.FormSize.Height)
                    {
                        _msgBox.Height -= 17;
                        _msgBox.Invalidate();
                    }
                    break;
            }
        }

        private static void InitButtons(Buttons buttons)
        {
            switch (buttons)
            {
                case MsgBox.Buttons.AbortRetryIgnore:
                    _msgBox.InitAbortRetryIgnoreButtons();
                    break;

                case MsgBox.Buttons.OK:
                    _msgBox.InitOKButton();
                    break;

                case MsgBox.Buttons.OKCancel:
                    _msgBox.InitOKCancelButtons();
                    break;

                case MsgBox.Buttons.RetryCancel:
                    _msgBox.InitRetryCancelButtons();
                    break;

                case MsgBox.Buttons.YesNo:
                    _msgBox.InitYesNoButtons();
                    break;

                case MsgBox.Buttons.YesNoCancel:
                    _msgBox.InitYesNoCancelButtons();
                    break;
            }
            if (_msgBox._buttonCollection.Count == 2)
            {
                foreach (Button btn in _msgBox._buttonCollection)
                {
                    btn.ForeColor = Color.Black;
                    btn.Font = new System.Drawing.Font("Verdana", 10, FontStyle.Bold);
                    btn.ForeColor = Color.Black;
                    btn.Padding = new Padding(3);
                    btn.Margin = new Padding(25, 0, 0, 0);
                    btn.FlatStyle = FlatStyle.Flat;
                    btn.Height = 30;
                    // btn.BackgroundImage = global::AWB_Scanning_Crop.Properties.Resources.toolstripbg;
                    btn.BackgroundImageLayout = ImageLayout.Stretch;
                    btn.FlatAppearance.BorderColor = Color.Black;

                    _msgBox._flpButtons.Controls.Add(btn);
                }
            }
            else
            {
                foreach (Button btn in _msgBox._buttonCollection)
                {
                    btn.ForeColor = Color.Black;
                    btn.Font = new System.Drawing.Font("Verdana", 10, FontStyle.Bold);
                    btn.ForeColor = Color.Black;
                    btn.Padding = new Padding(3);
                    btn.Margin = new Padding(25, 0, 0, 0);
                    btn.FlatStyle = FlatStyle.Standard;
                    btn.Height = 30;
                    //btn.BackgroundImage = global::AWB_Scanning_Crop.Properties.Resources.toolstripbg;
                    btn.BackgroundImageLayout = ImageLayout.Stretch;
                    btn.FlatAppearance.BorderColor = Color.Black;

                    _msgBox._flpButtons.Controls.Add(btn);
                }

            }
        }

        private static void InitIcon(Icon icon)
        {
            switch (icon)
            {
                case MsgBox.Icon.Application:
                    _msgBox._picIcon.Image = SystemIcons.Application.ToBitmap();
                    break;

                case MsgBox.Icon.Exclamation:
                    _msgBox._picIcon.Image = SystemIcons.Exclamation.ToBitmap();
                    break;

                case MsgBox.Icon.Error:
                    _msgBox._picIcon.Image = SystemIcons.Error.ToBitmap();
                    break;

                case MsgBox.Icon.Info:
                    _msgBox._picIcon.Image = SystemIcons.Information.ToBitmap();
                    break;

                case MsgBox.Icon.Question:
                    _msgBox._picIcon.Image = SystemIcons.Question.ToBitmap();
                    break;

                case MsgBox.Icon.Shield:
                    _msgBox._picIcon.Image = SystemIcons.Shield.ToBitmap();
                    break;

                case MsgBox.Icon.Warning:
                    _msgBox._picIcon.Image = SystemIcons.Warning.ToBitmap();
                    break;
            }
        }

        private void InitAbortRetryIgnoreButtons()
        {
            Button btnAbort = new Button();
            btnAbort.Text = "Abort";
            btnAbort.Click += ButtonClick;

            Button btnRetry = new Button();
            btnRetry.Text = "Retry";
            btnRetry.Click += ButtonClick;

            Button btnIgnore = new Button();
            btnIgnore.Text = "Ignore";
            btnIgnore.Click += ButtonClick;

            this._buttonCollection.Add(btnAbort);
            this._buttonCollection.Add(btnRetry);
            this._buttonCollection.Add(btnIgnore);
        }

        private void InitOKButton()
        {
            Button btnOK = new Button();
            btnOK.Text = "OK";
            btnOK.Click += ButtonClick;

            this._buttonCollection.Add(btnOK);
        }

        private void InitOKCancelButtons()
        {
            Button btnOK = new Button();
            btnOK.Text = "OK";
            btnOK.Click += ButtonClick;

            Button btnCancel = new Button();
            btnCancel.Text = "Cancel";
            btnCancel.Click += ButtonClick;


            this._buttonCollection.Add(btnOK);
            this._buttonCollection.Add(btnCancel);
        }

        private void InitRetryCancelButtons()
        {
            Button btnRetry = new Button();
            btnRetry.Text = "OK";
            btnRetry.Click += ButtonClick;

            Button btnCancel = new Button();
            btnCancel.Text = "Cancel";
            btnCancel.Click += ButtonClick;


            this._buttonCollection.Add(btnRetry);
            this._buttonCollection.Add(btnCancel);
        }

        private void InitYesNoButtons()
        {
            Button btnYes = new Button();
            btnYes.Text = "Yes";
            btnYes.Click += ButtonClick;

            Button btnNo = new Button();
            btnNo.Text = "No";
            btnNo.Click += ButtonClick;


            this._buttonCollection.Add(btnYes);
            this._buttonCollection.Add(btnNo);
        }

        private void InitYesNoCancelButtons()
        {
            Button btnYes = new Button();
            btnYes.Text = "Abort";
            btnYes.Click += ButtonClick;

            Button btnNo = new Button();
            btnNo.Text = "Retry";
            btnNo.Click += ButtonClick;

            Button btnCancel = new Button();
            btnCancel.Text = "Cancel";
            btnCancel.Click += ButtonClick;

            this._buttonCollection.Add(btnYes);
            this._buttonCollection.Add(btnNo);
            this._buttonCollection.Add(btnCancel);
        }

        private static void ButtonClick(object sender, EventArgs e)
        {
            Button btn = (Button)sender;

            switch (btn.Text)
            {
                case "Abort":
                    _buttonResult = DialogResult.Abort;
                    break;

                case "Retry":
                    _buttonResult = DialogResult.Retry;
                    break;

                case "Ignore":
                    _buttonResult = DialogResult.Ignore;
                    break;

                case "OK":
                    _buttonResult = DialogResult.OK;
                    break;

                case "Cancel":
                    _buttonResult = DialogResult.Cancel;
                    break;

                case "Yes":
                    _buttonResult = DialogResult.Yes;
                    break;

                case "No":
                    _buttonResult = DialogResult.No;
                    break;
            }

            _msgBox.Dispose();
        }

        private static Size MessageSize(string message)
        {
            Graphics g = _msgBox.CreateGraphics();
            int width = 300;
            int height = 90, h = 0;

            SizeF size = g.MeasureString(message, new System.Drawing.Font("Verdana", 10));

            if (message.Length < 10)
            {
                if ((int)size.Width > 300)
                {
                    width = (int)size.Width;
                }
            }
            else
            {
                string[] groups = (from Match m in Regex.Matches(message, ".{1,180}") select m.Value).ToArray();
                int lines = groups.Length;
                if ((int)size.Width > 75)
                {
                    width = (int)size.Width + 90;
                }
                h = (int)(size.Height + 10) + (9 * lines);

                height = height + h;

            }




            return new Size(width, height);
        }

        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams cp = base.CreateParams;
                cp.ClassStyle |= CS_DROPSHADOW;
                return cp;
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            Graphics g = e.Graphics;
            Rectangle rect = new Rectangle(new Point(0, 0), new Size(this.Width - 1, this.Height - 1));
            Pen pen = new Pen(Color.Black);

            g.DrawRectangle(pen, rect);
        }

        public enum Buttons
        {
            AbortRetryIgnore = 1,
            OK = 2,
            OKCancel = 3,
            RetryCancel = 4,
            YesNo = 5,
            YesNoCancel = 6
        }

        public enum Icon
        {
            Application = 1,
            Exclamation = 2,
            Error = 3,
            Warning = 4,
            Info = 5,
            Question = 6,
            Shield = 7,
            Search = 8,
            Scanner = 9
        }

        public enum AnimateStyle
        {
            SlideDown = 1,
            FadeIn = 2,
            ZoomIn = 3
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            // 
            // MsgBox
            // 
            this.ClientSize = new System.Drawing.Size(289, 182);
            this.Name = "MsgBox";
            this.Load += new System.EventHandler(this.MsgBox_Load);
            this.ResumeLayout(false);

        }

        private void MsgBox_Load(object sender, EventArgs e)
        {

        }

    }

    class AnimateMsgBox
    {
        public Size FormSize;
        public MsgBox.AnimateStyle Style;

        public AnimateMsgBox(Size formSize, MsgBox.AnimateStyle style)
        {
            this.FormSize = formSize;
            this.Style = style;
        }
    }
}
