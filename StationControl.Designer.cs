namespace App_511_Radio
{
    partial class StationControl
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            stationIcon = new PictureBox();
            playPauseButton = new Button();
            stationName = new Label();
            countryIcon = new PictureBox();
            audioInfoLabel = new Label();
            ((System.ComponentModel.ISupportInitialize)stationIcon).BeginInit();
            ((System.ComponentModel.ISupportInitialize)countryIcon).BeginInit();
            SuspendLayout();
            // 
            // stationIcon
            // 
            stationIcon.Location = new Point(18, 40);
            stationIcon.Margin = new Padding(3, 2, 3, 2);
            stationIcon.Name = "stationIcon";
            stationIcon.Size = new Size(56, 48);
            stationIcon.SizeMode = PictureBoxSizeMode.Zoom;
            stationIcon.TabIndex = 0;
            stationIcon.TabStop = false;
            // 
            // playPauseButton
            // 
            playPauseButton.Location = new Point(108, 67);
            playPauseButton.Margin = new Padding(3, 2, 3, 2);
            playPauseButton.Name = "playPauseButton";
            playPauseButton.Size = new Size(82, 22);
            playPauseButton.TabIndex = 1;
            playPauseButton.Text = "Play";
            playPauseButton.UseVisualStyleBackColor = true;
            playPauseButton.Click += playPauseButton_Click;
            // 
            // stationName
            // 
            stationName.AutoSize = true;
            stationName.Location = new Point(18, 8);
            stationName.Name = "stationName";
            stationName.Size = new Size(53, 15);
            stationName.TabIndex = 2;
            stationName.Text = "<name>";
            // 
            // countryIcon
            // 
            countryIcon.Location = new Point(147, 94);
            countryIcon.Name = "countryIcon";
            countryIcon.Size = new Size(43, 26);
            countryIcon.TabIndex = 3;
            countryIcon.TabStop = false;
            // 
            // audioInfoLabel
            // 
            audioInfoLabel.AutoSize = true;
            audioInfoLabel.Location = new Point(3, 105);
            audioInfoLabel.Name = "audioInfoLabel";
            audioInfoLabel.Size = new Size(38, 15);
            audioInfoLabel.TabIndex = 4;
            audioInfoLabel.Text = "label1";
            // 
            // StationControl
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.AppWorkspace;
            Controls.Add(audioInfoLabel);
            Controls.Add(countryIcon);
            Controls.Add(stationName);
            Controls.Add(playPauseButton);
            Controls.Add(stationIcon);
            Margin = new Padding(3, 2, 3, 2);
            Name = "StationControl";
            Size = new Size(200, 125);
            Load += StationControl_Load;
            ((System.ComponentModel.ISupportInitialize)stationIcon).EndInit();
            ((System.ComponentModel.ISupportInitialize)countryIcon).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox stationIcon;
        private PictureBox countryIcon;
        private Button playPauseButton;
        private Label stationName;
        private Label audioInfoLabel;
    }
}
