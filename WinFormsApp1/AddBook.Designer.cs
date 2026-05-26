namespace WinFormsApp1
{
    partial class AddBook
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AddBook));
            pictureBox1 = new PictureBox();
            panel1 = new Panel();
            label1 = new Label();
            pictureBox2 = new PictureBox();
            panel2 = new Panel();
            dateTimePicker1 = new DateTimePicker();
            btnCancel = new Button();
            btnSave = new Button();
            txtPublication = new TextBox();
            txtAuthor = new TextBox();
            txtQuantity = new TextBox();
            txtPrice = new TextBox();
            Book_Quantity = new Label();
            label6 = new Label();
            label5 = new Label();
            Publication = new Label();
            label3 = new Label();
            txtBookName = new TextBox();
            label2 = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(0, 80);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(288, 398);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // panel1
            // 
            panel1.BackColor = Color.Wheat;
            panel1.Controls.Add(label1);
            panel1.Controls.Add(pictureBox2);
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(825, 77);
            panel1.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Calibri", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(425, 23);
            label1.Name = "label1";
            label1.Size = new Size(137, 37);
            label1.TabIndex = 1;
            label1.Text = "Add Book";
            label1.Click += label1_Click;
            // 
            // pictureBox2
            // 
            pictureBox2.Image = (Image)resources.GetObject("pictureBox2.Image");
            pictureBox2.Location = new Point(294, 3);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(125, 71);
            pictureBox2.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox2.TabIndex = 0;
            pictureBox2.TabStop = false;
            // 
            // panel2
            // 
            panel2.BackColor = Color.FromArgb(255, 192, 128);
            panel2.Controls.Add(dateTimePicker1);
            panel2.Controls.Add(btnCancel);
            panel2.Controls.Add(btnSave);
            panel2.Controls.Add(txtPublication);
            panel2.Controls.Add(txtAuthor);
            panel2.Controls.Add(txtQuantity);
            panel2.Controls.Add(txtPrice);
            panel2.Controls.Add(Book_Quantity);
            panel2.Controls.Add(label6);
            panel2.Controls.Add(label5);
            panel2.Controls.Add(Publication);
            panel2.Controls.Add(label3);
            panel2.Controls.Add(txtBookName);
            panel2.Controls.Add(label2);
            panel2.Location = new Point(294, 80);
            panel2.Name = "panel2";
            panel2.Size = new Size(531, 398);
            panel2.TabIndex = 2;
            panel2.Paint += panel2_Paint;
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.Font = new Font("Calibri", 10.8F);
            dateTimePicker1.Location = new Point(213, 169);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(285, 29);
            dateTimePicker1.TabIndex = 13;
            // 
            // btnCancel
            // 
            btnCancel.FlatStyle = FlatStyle.Popup;
            btnCancel.Font = new Font("Calibri", 12F, FontStyle.Bold);
            btnCancel.Location = new Point(370, 347);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(94, 29);
            btnCancel.TabIndex = 12;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click;
            // 
            // btnSave
            // 
            btnSave.FlatStyle = FlatStyle.Popup;
            btnSave.Font = new Font("Calibri", 12F, FontStyle.Bold);
            btnSave.Location = new Point(242, 347);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(94, 29);
            btnSave.TabIndex = 11;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // txtPublication
            // 
            txtPublication.Font = new Font("Calibri", 10.8F);
            txtPublication.Location = new Point(213, 120);
            txtPublication.Name = "txtPublication";
            txtPublication.Size = new Size(285, 29);
            txtPublication.TabIndex = 10;
            // 
            // txtAuthor
            // 
            txtAuthor.Font = new Font("Calibri", 10.8F);
            txtAuthor.Location = new Point(213, 67);
            txtAuthor.Name = "txtAuthor";
            txtAuthor.Size = new Size(285, 29);
            txtAuthor.TabIndex = 9;
            // 
            // txtQuantity
            // 
            txtQuantity.Font = new Font("Calibri", 10.8F);
            txtQuantity.Location = new Point(213, 271);
            txtQuantity.Name = "txtQuantity";
            txtQuantity.Size = new Size(285, 29);
            txtQuantity.TabIndex = 8;
            // 
            // txtPrice
            // 
            txtPrice.Font = new Font("Calibri", 10.8F);
            txtPrice.Location = new Point(213, 220);
            txtPrice.Name = "txtPrice";
            txtPrice.Size = new Size(285, 29);
            txtPrice.TabIndex = 7;
            // 
            // Book_Quantity
            // 
            Book_Quantity.AutoSize = true;
            Book_Quantity.Font = new Font("Calibri", 12F);
            Book_Quantity.Location = new Point(15, 274);
            Book_Quantity.Name = "Book_Quantity";
            Book_Quantity.Size = new Size(129, 24);
            Book_Quantity.TabIndex = 6;
            Book_Quantity.Text = "Book Quantity";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Calibri", 12F);
            label6.Location = new Point(15, 223);
            label6.Name = "label6";
            label6.Size = new Size(97, 24);
            label6.TabIndex = 5;
            label6.Text = "Book Price";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Calibri", 12F);
            label5.Location = new Point(15, 172);
            label5.Name = "label5";
            label5.Size = new Size(176, 24);
            label5.TabIndex = 4;
            label5.Text = "Book Purchase Date";
            label5.Click += label5_Click;
            // 
            // Publication
            // 
            Publication.AutoSize = true;
            Publication.Font = new Font("Calibri", 12F);
            Publication.Location = new Point(15, 123);
            Publication.Name = "Publication";
            Publication.Size = new Size(150, 24);
            Publication.TabIndex = 3;
            Publication.Text = "Book Publication";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Calibri", 12F);
            label3.Location = new Point(15, 70);
            label3.Name = "label3";
            label3.Size = new Size(170, 24);
            label3.TabIndex = 2;
            label3.Text = "Book Author Name";
            // 
            // txtBookName
            // 
            txtBookName.Font = new Font("Calibri", 10.8F);
            txtBookName.Location = new Point(213, 19);
            txtBookName.Name = "txtBookName";
            txtBookName.Size = new Size(285, 29);
            txtBookName.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Calibri", 12F);
            label2.Location = new Point(15, 22);
            label2.Name = "label2";
            label2.Size = new Size(106, 24);
            label2.TabIndex = 0;
            label2.Text = "Book Name";
            label2.Click += label2_Click;
            // 
            // AddBook
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(827, 482);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Controls.Add(pictureBox1);
            Name = "AddBook";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "AddBook";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private PictureBox pictureBox1;
        private Panel panel1;
        private Label label1;
        private PictureBox pictureBox2;
        private Panel panel2;
        private TextBox txtBookName;
        private Label label2;
        private TextBox txtAuthor;
        private TextBox txtQuantity;
        private TextBox txtPrice;
        private Label Book_Quantity;
        private Label label6;
        private Label label5;
        private Label Publication;
        private Label label3;
        private Button btnCancel;
        private Button btnSave;
        private TextBox txtPublication;
        private DateTimePicker dateTimePicker1;
    }
}