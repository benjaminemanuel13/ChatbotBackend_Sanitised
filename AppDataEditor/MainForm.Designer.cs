namespace AppDataEditor;

partial class MainForm
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
            components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();

        menuStrip        = new MenuStrip();
        menuFile         = new ToolStripMenuItem();
        menuLoad         = new ToolStripMenuItem();
        menuSave         = new ToolStripMenuItem();
        lblDatabase      = new Label();
        statusStrip      = new StatusStrip();
        statusLabel      = new ToolStripStatusLabel();
        tabs             = new TabControl();
        tabAppData       = new TabPage();
        tabOriginHost    = new TabPage();
        gridAppData      = new DataGridView();
        btnDeleteAppData = new Button();
        gridOrigin       = new DataGridView();
        btnDeleteOrigin  = new Button();

        // ── MenuStrip ──────────────────────────────────────────────────────────
        menuStrip.Items.Add(menuFile);
        menuStrip.Dock = DockStyle.Top;

        menuFile.Text = "&File";
        menuFile.DropDownItems.Add(menuLoad);
        menuFile.DropDownItems.Add(menuSave);

        menuLoad.Text         = "&Load…";
        menuLoad.ShortcutKeys = Keys.Control | Keys.O;
        menuLoad.Click       += menuLoad_Click;

        menuSave.Text         = "&Save";
        menuSave.ShortcutKeys = Keys.Control | Keys.S;
        menuSave.Enabled      = false;
        menuSave.Click       += menuSave_Click;

        // ── Status strip ───────────────────────────────────────────────────────
        statusStrip.Items.Add(statusLabel);
        statusStrip.Dock = DockStyle.Bottom;
        statusLabel.Text = "No database loaded.";

        // ── Database path label ────────────────────────────────────────────────
        lblDatabase.Dock      = DockStyle.Top;
        lblDatabase.Height    = 22;
        lblDatabase.Padding   = new Padding(4, 4, 0, 0);
        lblDatabase.ForeColor = SystemColors.GrayText;
        lblDatabase.Text      = string.Empty;

        // ── AppData grid ───────────────────────────────────────────────────────
        gridAppData.Dock                  = DockStyle.Fill;
        gridAppData.AllowUserToAddRows    = true;
        gridAppData.AllowUserToDeleteRows = false;
        gridAppData.MultiSelect           = true;
        gridAppData.SelectionMode         = DataGridViewSelectionMode.FullRowSelect;
        gridAppData.AutoSizeColumnsMode   = DataGridViewAutoSizeColumnsMode.Fill;
        gridAppData.BackgroundColor       = SystemColors.Window;
        gridAppData.BorderStyle           = BorderStyle.None;
        gridAppData.RowHeadersWidth       = 24;
        gridAppData.CellValueChanged     += gridAppData_CellValueChanged;

        btnDeleteAppData.Text   = "Delete Selected";
        btnDeleteAppData.Dock   = DockStyle.Bottom;
        btnDeleteAppData.Height = 32;
        btnDeleteAppData.Click += btnDeleteAppData_Click;

        tabAppData.Text = "AppData";
        tabAppData.Controls.Add(gridAppData);
        tabAppData.Controls.Add(btnDeleteAppData);

        // ── OriginHost grid ────────────────────────────────────────────────────
        gridOrigin.Dock                  = DockStyle.Fill;
        gridOrigin.AllowUserToAddRows    = true;
        gridOrigin.AllowUserToDeleteRows = false;
        gridOrigin.MultiSelect           = true;
        gridOrigin.SelectionMode         = DataGridViewSelectionMode.FullRowSelect;
        gridOrigin.AutoSizeColumnsMode   = DataGridViewAutoSizeColumnsMode.Fill;
        gridOrigin.BackgroundColor       = SystemColors.Window;
        gridOrigin.BorderStyle           = BorderStyle.None;
        gridOrigin.RowHeadersWidth       = 24;
        gridOrigin.CellValueChanged     += gridOrigin_CellValueChanged;

        btnDeleteOrigin.Text   = "Delete Selected";
        btnDeleteOrigin.Dock   = DockStyle.Bottom;
        btnDeleteOrigin.Height = 32;
        btnDeleteOrigin.Click += btnDeleteOrigin_Click;

        tabOriginHost.Text = "OriginHosts";
        tabOriginHost.Controls.Add(gridOrigin);
        tabOriginHost.Controls.Add(btnDeleteOrigin);

        // ── TabControl ─────────────────────────────────────────────────────────
        tabs.Dock = DockStyle.Fill;
        tabs.TabPages.Add(tabAppData);
        tabs.TabPages.Add(tabOriginHost);

        // ── Form ───────────────────────────────────────────────────────────────
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode       = AutoScaleMode.Font;
        ClientSize          = new Size(900, 580);
        MinimumSize         = new Size(700, 420);
        Text                = "AppData Editor";

        Controls.Add(tabs);
        Controls.Add(lblDatabase);
        Controls.Add(menuStrip);
        Controls.Add(statusStrip);

        MainMenuStrip = menuStrip;
        ResumeLayout(false);
        PerformLayout();
    }

    // Controls
    private MenuStrip            menuStrip;
    private ToolStripMenuItem    menuFile;
    private ToolStripMenuItem    menuLoad;
    private ToolStripMenuItem    menuSave;
    private Label                lblDatabase;
    private StatusStrip          statusStrip;
    private ToolStripStatusLabel statusLabel;
    private TabControl           tabs;
    private TabPage              tabAppData;
    private TabPage              tabOriginHost;
    private DataGridView         gridAppData;
    private Button               btnDeleteAppData;
    private DataGridView         gridOrigin;
    private Button               btnDeleteOrigin;
}
