namespace AppDataEditor;

public partial class MainForm : Form
{
    private AppDataRepository? _repo;

    // ── AppData tab state ──────────────────────────────────────────────────────
    private BindingSource _appDataSource  = new();
    private List<AppData> _appDataRecords = new();
    private HashSet<int>  _appDirtyIdx    = new();
    private List<int>     _appPendingDel  = new();

    // ── OriginHost tab state ───────────────────────────────────────────────────
    private BindingSource    _originSource     = new();
    private List<OriginHost> _originRecords    = new();
    private HashSet<int>     _originDirtyIdx   = new();
    private List<int>        _originPendingDel = new();

    public MainForm()
    {
        InitializeComponent();
    }

    // ─── Menu: Load ────────────────────────────────────────────────────────────

    private void menuLoad_Click(object sender, EventArgs e)
    {
        using var dlg = new OpenFileDialog
        {
            Title  = "Open AppData Database",
            Filter = "SQLite Database (*.db)|*.db|All Files (*.*)|*.*"
        };

        if (dlg.ShowDialog() != DialogResult.OK) return;

        _repo = new AppDataRepository(dlg.FileName);
        LoadAllTables();
        lblDatabase.Text = dlg.FileName;
        menuSave.Enabled = true;
    }

    private void LoadAllTables()
    {
        LoadAppDataRecords();
        LoadOriginHostRecords();
        UpdateTitle();
    }

    // ─── AppData tab ───────────────────────────────────────────────────────────

    private void LoadAppDataRecords()
    {
        _appDataRecords = _repo!.LoadAll();
        _appDirtyIdx   .Clear();
        _appPendingDel .Clear();

        _appDataSource.DataSource = null;
        _appDataSource.DataSource = _appDataRecords;
        gridAppData.DataSource    = _appDataSource;

        ConfigureAppDataGrid();
    }

    private void ConfigureAppDataGrid()
    {
        if (gridAppData.Columns.Count == 0) return;

        gridAppData.Columns["Id"]!       .ReadOnly = true;
        gridAppData.Columns["Id"]!       .Width    = 45;
        gridAppData.Columns["AppGuid"]!  .Width    = 220;
        gridAppData.Columns["DllName"]!  .Width    = 160;
        gridAppData.Columns["ClassName"]!.Width    = 160;
        gridAppData.Columns["VoiceId"]!  .Width    = 120;
    }

    // ─── OriginHost tab ────────────────────────────────────────────────────────

    private void LoadOriginHostRecords()
    {
        _originRecords    = _repo!.LoadAllOriginHosts();
        _originDirtyIdx  .Clear();
        _originPendingDel.Clear();

        _originSource.DataSource = null;
        _originSource.DataSource = _originRecords;
        gridOrigin.DataSource    = _originSource;

        ConfigureOriginGrid();
    }

    private void ConfigureOriginGrid()
    {
        if (gridOrigin.Columns.Count == 0) return;

        gridOrigin.Columns["Id"]!            .ReadOnly     = true;
        gridOrigin.Columns["Id"]!            .AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
        gridOrigin.Columns["Id"]!            .Width        = 45;
        gridOrigin.Columns["OriginHostName"]!.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
        gridOrigin.Columns["OriginHostName"]!.Width        = 400;
        gridOrigin.Columns["OriginHostName"]!.HeaderText   = "OriginHost";
    }

    // ─── Menu: Save ────────────────────────────────────────────────────────────

    private void menuSave_Click(object sender, EventArgs e)
    {
        gridAppData.EndEdit();
        gridOrigin .EndEdit();

        if (_repo == null) return;

        // AppData
        foreach (var id in _appPendingDel)
            _repo.Delete(id);

        foreach (var rec in _appDataRecords)
        {
            if (rec.Id == 0)
                _repo.Insert(rec);
            else if (_appDirtyIdx.Contains(_appDataRecords.IndexOf(rec)))
                _repo.Update(rec);
        }

        // OriginHost
        foreach (var id in _originPendingDel)
            _repo.DeleteOriginHost(id);

        foreach (var rec in _originRecords)
        {
            if (rec.Id == 0)
                _repo.InsertOriginHost(rec);
            else if (_originDirtyIdx.Contains(_originRecords.IndexOf(rec)))
                _repo.UpdateOriginHost(rec);
        }

        LoadAllTables();
        MessageBox.Show("Saved successfully.", "Save", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    // ─── Grid: track changes ───────────────────────────────────────────────────

    private void gridAppData_CellValueChanged(object sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0) return;
        _appDirtyIdx.Add(e.RowIndex);
        UpdateTitle();
    }

    private void gridOrigin_CellValueChanged(object sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0) return;
        _originDirtyIdx.Add(e.RowIndex);
        UpdateTitle();
    }

    // ─── Delete buttons ────────────────────────────────────────────────────────

    private void btnDeleteAppData_Click(object sender, EventArgs e)
    {
        DeleteSelectedRows(
            gridAppData, _appDataSource,
            row => row.DataBoundItem is AppData r && r.Id > 0 ? r.Id : (int?)null,
            _appPendingDel);
    }

    private void btnDeleteOrigin_Click(object sender, EventArgs e)
    {
        DeleteSelectedRows(
            gridOrigin, _originSource,
            row => row.DataBoundItem is OriginHost r && r.Id > 0 ? r.Id : (int?)null,
            _originPendingDel);
    }

    private void DeleteSelectedRows(
        DataGridView grid,
        BindingSource source,
        Func<DataGridViewRow, int?> getId,
        List<int> pendingDeletes)
    {
        if (grid.SelectedRows.Count == 0) return;

        var confirmed = MessageBox.Show(
            $"Delete {grid.SelectedRows.Count} selected row(s)?",
            "Confirm Delete",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning);

        if (confirmed != DialogResult.Yes) return;

        foreach (DataGridViewRow row in grid.SelectedRows)
        {
            if (row.IsNewRow) continue;
            var id = getId(row);
            if (id.HasValue) pendingDeletes.Add(id.Value);
            source.Remove(row.DataBoundItem);
        }

        UpdateTitle();
    }

    // ─── Helpers ───────────────────────────────────────────────────────────────

    private void UpdateTitle()
    {
        int pending = _appDirtyIdx.Count    + _appPendingDel.Count
                    + _originDirtyIdx.Count + _originPendingDel.Count;
        Text = pending > 0
            ? $"AppData Editor  [{pending} unsaved change(s)]"
            : "AppData Editor";
    }
}
