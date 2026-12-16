namespace TicketTracker;

partial class MainForm
{
    private System.ComponentModel.IContainer? components = null;
    private System.Windows.Forms.Label lblSignedInUser = null!;
    private System.Windows.Forms.Label lblVersion = null!;
    private System.Windows.Forms.GroupBox grpNewTicket = null!;
    private System.Windows.Forms.Label lblTitle = null!;
    private System.Windows.Forms.TextBox txtTitle = null!;
    private System.Windows.Forms.Label lblCategory = null!;
    private System.Windows.Forms.ComboBox cmbCategory = null!;
    private System.Windows.Forms.Label lblPriority = null!;
    private System.Windows.Forms.ComboBox cmbPriority = null!;
    private System.Windows.Forms.Label lblStepsInput = null!;
    private System.Windows.Forms.TextBox txtSteps = null!;
    private System.Windows.Forms.Button btnAddTicket = null!;
    private System.Windows.Forms.Label lblFilter = null!;
    private System.Windows.Forms.ComboBox cmbStatusFilter = null!;
    private System.Windows.Forms.Button btnMarkResolved = null!;
    private System.Windows.Forms.Button btnExportCsv = null!;
    private System.Windows.Forms.DataGridView dgvTickets = null!;
    private System.Windows.Forms.Label lblChecklistHeader = null!;
    private System.Windows.Forms.CheckedListBox clbSteps = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        lblSignedInUser = new System.Windows.Forms.Label();
        lblVersion = new System.Windows.Forms.Label();
        grpNewTicket = new System.Windows.Forms.GroupBox();
        btnAddTicket = new System.Windows.Forms.Button();
        txtSteps = new System.Windows.Forms.TextBox();
        lblStepsInput = new System.Windows.Forms.Label();
        cmbPriority = new System.Windows.Forms.ComboBox();
        lblPriority = new System.Windows.Forms.Label();
        cmbCategory = new System.Windows.Forms.ComboBox();
        lblCategory = new System.Windows.Forms.Label();
        txtTitle = new System.Windows.Forms.TextBox();
        lblTitle = new System.Windows.Forms.Label();
        lblFilter = new System.Windows.Forms.Label();
        cmbStatusFilter = new System.Windows.Forms.ComboBox();
        btnMarkResolved = new System.Windows.Forms.Button();
        btnExportCsv = new System.Windows.Forms.Button();
        dgvTickets = new System.Windows.Forms.DataGridView();
        lblChecklistHeader = new System.Windows.Forms.Label();
        clbSteps = new System.Windows.Forms.CheckedListBox();
        grpNewTicket.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvTickets).BeginInit();
        SuspendLayout();

        lblSignedInUser.AutoSize = true;
        lblSignedInUser.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
        lblSignedInUser.Location = new System.Drawing.Point(16, 12);
        lblSignedInUser.Name = "lblSignedInUser";
        lblSignedInUser.Size = new System.Drawing.Size(115, 19);
        lblSignedInUser.TabIndex = 0;
        lblSignedInUser.Text = "Signed in as: user";

        lblVersion.AutoSize = true;
        lblVersion.Location = new System.Drawing.Point(850, 14);
        lblVersion.Name = "lblVersion";
        lblVersion.Size = new System.Drawing.Size(76, 15);
        lblVersion.TabIndex = 1;
        lblVersion.Text = "Version: 1.1.0";

        grpNewTicket.Controls.Add(btnAddTicket);
        grpNewTicket.Controls.Add(txtSteps);
        grpNewTicket.Controls.Add(lblStepsInput);
        grpNewTicket.Controls.Add(cmbPriority);
        grpNewTicket.Controls.Add(lblPriority);
        grpNewTicket.Controls.Add(cmbCategory);
        grpNewTicket.Controls.Add(lblCategory);
        grpNewTicket.Controls.Add(txtTitle);
        grpNewTicket.Controls.Add(lblTitle);
        grpNewTicket.Location = new System.Drawing.Point(16, 42);
        grpNewTicket.Name = "grpNewTicket";
        grpNewTicket.Size = new System.Drawing.Size(310, 480);
        grpNewTicket.TabIndex = 2;
        grpNewTicket.TabStop = false;
        grpNewTicket.Text = "Create New Ticket & Action Steps";

        lblTitle.AutoSize = true;
        lblTitle.Location = new System.Drawing.Point(14, 28);
        lblTitle.Name = "lblTitle";
        lblTitle.Size = new System.Drawing.Size(65, 15);
        lblTitle.TabIndex = 0;
        lblTitle.Text = "Ticket Title";

        txtTitle.Location = new System.Drawing.Point(14, 48);
        txtTitle.Name = "txtTitle";
        txtTitle.Size = new System.Drawing.Size(280, 23);
        txtTitle.TabIndex = 1;

        lblCategory.AutoSize = true;
        lblCategory.Location = new System.Drawing.Point(14, 84);
        lblCategory.Name = "lblCategory";
        lblCategory.Size = new System.Drawing.Size(55, 15);
        lblCategory.TabIndex = 2;
        lblCategory.Text = "Category";

        cmbCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        cmbCategory.Location = new System.Drawing.Point(14, 104);
        cmbCategory.Name = "cmbCategory";
        cmbCategory.Size = new System.Drawing.Size(280, 23);
        cmbCategory.TabIndex = 3;

        lblPriority.AutoSize = true;
        lblPriority.Location = new System.Drawing.Point(14, 140);
        lblPriority.Name = "lblPriority";
        lblPriority.Size = new System.Drawing.Size(45, 15);
        lblPriority.TabIndex = 4;
        lblPriority.Text = "Priority";

        cmbPriority.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        cmbPriority.Location = new System.Drawing.Point(14, 160);
        cmbPriority.Name = "cmbPriority";
        cmbPriority.Size = new System.Drawing.Size(280, 23);
        cmbPriority.TabIndex = 5;

        lblStepsInput.AutoSize = true;
        lblStepsInput.Location = new System.Drawing.Point(14, 198);
        lblStepsInput.Name = "lblStepsInput";
        lblStepsInput.Size = new System.Drawing.Size(166, 15);
        lblStepsInput.TabIndex = 6;
        lblStepsInput.Text = "Action Steps (one per line)";

        txtSteps.Location = new System.Drawing.Point(14, 218);
        txtSteps.Multiline = true;
        txtSteps.Name = "txtSteps";
        txtSteps.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
        txtSteps.Size = new System.Drawing.Size(280, 196);
        txtSteps.TabIndex = 7;

        btnAddTicket.Location = new System.Drawing.Point(14, 428);
        btnAddTicket.Name = "btnAddTicket";
        btnAddTicket.Size = new System.Drawing.Size(280, 34);
        btnAddTicket.TabIndex = 8;
        btnAddTicket.Text = "Add Ticket";
        btnAddTicket.UseVisualStyleBackColor = true;
        btnAddTicket.Click += btnAddTicket_Click;

        lblFilter.AutoSize = true;
        lblFilter.Location = new System.Drawing.Point(344, 52);
        lblFilter.Name = "lblFilter";
        lblFilter.Size = new System.Drawing.Size(74, 15);
        lblFilter.TabIndex = 3;
        lblFilter.Text = "Status Filter:";

        cmbStatusFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        cmbStatusFilter.Location = new System.Drawing.Point(424, 49);
        cmbStatusFilter.Name = "cmbStatusFilter";
        cmbStatusFilter.Size = new System.Drawing.Size(145, 23);
        cmbStatusFilter.TabIndex = 4;
        cmbStatusFilter.SelectedIndexChanged += cmbStatusFilter_SelectedIndexChanged;

        btnMarkResolved.Location = new System.Drawing.Point(682, 47);
        btnMarkResolved.Name = "btnMarkResolved";
        btnMarkResolved.Size = new System.Drawing.Size(124, 28);
        btnMarkResolved.TabIndex = 5;
        btnMarkResolved.Text = "Mark Resolved";
        btnMarkResolved.UseVisualStyleBackColor = true;
        btnMarkResolved.Click += btnMarkResolved_Click;

        btnExportCsv.Location = new System.Drawing.Point(816, 47);
        btnExportCsv.Name = "btnExportCsv";
        btnExportCsv.Size = new System.Drawing.Size(124, 28);
        btnExportCsv.TabIndex = 6;
        btnExportCsv.Text = "Export CSV";
        btnExportCsv.UseVisualStyleBackColor = true;
        btnExportCsv.Click += btnExportCsv_Click;

        dgvTickets.AllowUserToAddRows = false;
        dgvTickets.AllowUserToDeleteRows = false;
        dgvTickets.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
        dgvTickets.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvTickets.Location = new System.Drawing.Point(344, 86);
        dgvTickets.MultiSelect = false;
        dgvTickets.Name = "dgvTickets";
        dgvTickets.ReadOnly = true;
        dgvTickets.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
        dgvTickets.Size = new System.Drawing.Size(596, 250);
        dgvTickets.TabIndex = 7;
        dgvTickets.SelectionChanged += dgvTickets_SelectionChanged;

        lblChecklistHeader.AutoSize = true;
        lblChecklistHeader.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        lblChecklistHeader.Location = new System.Drawing.Point(344, 348);
        lblChecklistHeader.Name = "lblChecklistHeader";
        lblChecklistHeader.Size = new System.Drawing.Size(212, 17);
        lblChecklistHeader.TabIndex = 8;
        lblChecklistHeader.Text = "Action Steps for Selected Ticket";

        clbSteps.CheckOnClick = true;
        clbSteps.FormattingEnabled = true;
        clbSteps.Location = new System.Drawing.Point(344, 370);
        clbSteps.Name = "clbSteps";
        clbSteps.Size = new System.Drawing.Size(596, 152);
        clbSteps.TabIndex = 9;
        clbSteps.ItemCheck += clbSteps_ItemCheck;

        AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        ClientSize = new System.Drawing.Size(960, 540);
        Controls.Add(clbSteps);
        Controls.Add(lblChecklistHeader);
        Controls.Add(dgvTickets);
        Controls.Add(btnExportCsv);
        Controls.Add(btnMarkResolved);
        Controls.Add(cmbStatusFilter);
        Controls.Add(lblFilter);
        Controls.Add(grpNewTicket);
        Controls.Add(lblVersion);
        Controls.Add(lblSignedInUser);
        Name = "MainForm";
        StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        Text = "Ticket & Action-Step Tracker";
        Load += MainForm_Load;
        grpNewTicket.ResumeLayout(false);
        grpNewTicket.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)dgvTickets).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }
}
