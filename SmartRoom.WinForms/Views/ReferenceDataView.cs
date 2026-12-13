using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using SmartRoom.Domain.Entities;
using SmartRoom.Services;
using SmartRoom.WinForms.UI;

namespace SmartRoom.WinForms.Views
{
    public partial class ReferenceDataView : UserControl
    {
        private readonly DepartmentService _departmentService;
        private readonly StudentGroupService _studentGroupService;
        private readonly EquipmentService _equipmentService;
        private List<Department> _departments;
        private List<StudentGroup> _studentGroups;
        private List<Equipment> _equipments;
        private int? _selectedId;
        private bool _bindingGrid;

        public ReferenceDataView()
        {
            InitializeComponent();

            _departmentService = new DepartmentService();
            _studentGroupService = new StudentGroupService();
            _equipmentService = new EquipmentService();
            _departments = new List<Department>();
            _studentGroups = new List<StudentGroup>();
            _equipments = new List<Equipment>();

            Theme.StyleGrid(dataGridViewDepartments);
            Theme.StyleGrid(dataGridViewGroups);
            Theme.StyleGrid(dataGridViewEquipments);
            Theme.StylePrimaryButton(buttonNew);
            Theme.StylePrimaryButton(buttonSave);
            Theme.StyleDangerButton(buttonDelete);
            Theme.StylePrimaryButton(buttonCancel);

            tabControlReference.SelectedIndexChanged += tabControlReference_SelectedIndexChanged;
            textBoxSearchDepartments.TextChanged += textBoxSearch_TextChanged;
            textBoxSearchGroups.TextChanged += textBoxSearch_TextChanged;
            textBoxSearchEquipments.TextChanged += textBoxSearch_TextChanged;
            dataGridViewDepartments.SelectionChanged += dataGridView_SelectionChanged;
            dataGridViewGroups.SelectionChanged += dataGridView_SelectionChanged;
            dataGridViewEquipments.SelectionChanged += dataGridView_SelectionChanged;
            buttonNew.Click += buttonNew_Click;
            buttonSave.Click += buttonSave_Click;
            buttonDelete.Click += buttonDelete_Click;
            buttonCancel.Click += buttonCancel_Click;

            RefreshData();
        }

        public void RefreshData()
        {
            _departments = _departmentService.GetAll()
                .OrderBy(department => department.Name)
                .ToList();
            _studentGroups = _studentGroupService.GetAll()
                .OrderBy(studentGroup => studentGroup.Name)
                .ToList();
            _equipments = _equipmentService.GetAll()
                .OrderBy(equipment => equipment.Name)
                .ToList();

            ApplySearch();
            ResetEditor();
        }

        private void ApplySearch()
        {
            string search;
            DataGridView grid;
            IEnumerable<ReferenceGridRow> rows;

            if (tabControlReference.SelectedTab == tabPageDepartments)
            {
                search = textBoxSearchDepartments.Text.Trim();
                grid = dataGridViewDepartments;
                rows = _departments.Select(department => new ReferenceGridRow
                {
                    Id = department.DepartmentId,
                    Name = department.Name
                });
            }
            else if (tabControlReference.SelectedTab == tabPageGroups)
            {
                search = textBoxSearchGroups.Text.Trim();
                grid = dataGridViewGroups;
                rows = _studentGroups.Select(studentGroup => new ReferenceGridRow
                {
                    Id = studentGroup.GroupId,
                    Name = studentGroup.Name,
                    Size = studentGroup.Size
                });
            }
            else
            {
                search = textBoxSearchEquipments.Text.Trim();
                grid = dataGridViewEquipments;
                rows = _equipments.Select(equipment => new ReferenceGridRow
                {
                    Id = equipment.EquipmentId,
                    Name = equipment.Name
                });
            }

            if (search.Length > 0)
            {
                rows = rows.Where(row => row.Name.IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0);
            }

            _bindingGrid = true;
            grid.DataSource = rows.ToList();
            grid.ClearSelection();
            _bindingGrid = false;
        }

        private void tabControlReference_SelectedIndexChanged(object sender, EventArgs e)
        {
            ResetEditor();
            UpdateSizeControls();
            ApplySearch();
        }

        private void textBoxSearch_TextChanged(object sender, EventArgs e)
        {
            ApplySearch();
        }

        private void dataGridView_SelectionChanged(object sender, EventArgs e)
        {
            if (_bindingGrid)
            {
                return;
            }

            DataGridView grid = sender as DataGridView;
            if (grid == null || grid.SelectedRows.Count == 0)
            {
                return;
            }

            ReferenceGridRow row = grid.SelectedRows[0].DataBoundItem as ReferenceGridRow;
            if (row == null)
            {
                return;
            }

            _selectedId = row.Id;
            textBoxName.Text = row.Name;
            if (tabControlReference.SelectedTab == tabPageGroups)
            {
                numericUpDownSize.Value = row.Size;
            }

            buttonDelete.Enabled = true;
        }

        private void buttonNew_Click(object sender, EventArgs e)
        {
            GetCurrentGrid().ClearSelection();
            ResetEditor();
        }

        private void buttonSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBoxName.Text))
            {
                Dialogs.Error("Le nom est obligatoire.");
                textBoxName.Focus();
                return;
            }

            try
            {
                string name = textBoxName.Text.Trim();
                if (tabControlReference.SelectedTab == tabPageDepartments)
                {
                    if (_selectedId.HasValue)
                    {
                        _departmentService.Update(_selectedId.Value, name);
                    }
                    else
                    {
                        _departmentService.Add(name);
                    }
                }
                else if (tabControlReference.SelectedTab == tabPageGroups)
                {
                    int size = Decimal.ToInt32(numericUpDownSize.Value);
                    if (_selectedId.HasValue)
                    {
                        _studentGroupService.Update(_selectedId.Value, name, size);
                    }
                    else
                    {
                        _studentGroupService.Add(name, size);
                    }
                }
                else
                {
                    if (_selectedId.HasValue)
                    {
                        _equipmentService.Update(_selectedId.Value, name);
                    }
                    else
                    {
                        _equipmentService.Add(name);
                    }
                }

                RefreshData();
            }
            catch (BusinessException exception)
            {
                Dialogs.ShowBusinessError(exception);
            }
            catch (Exception exception)
            {
                Dialogs.ShowBusinessError(exception);
            }
        }

        private void buttonDelete_Click(object sender, EventArgs e)
        {
            if (!_selectedId.HasValue)
            {
                return;
            }

            if (!Dialogs.Confirm("Voulez-vous vraiment supprimer cet élément ?"))
            {
                return;
            }

            try
            {
                if (tabControlReference.SelectedTab == tabPageDepartments)
                {
                    _departmentService.Delete(_selectedId.Value);
                }
                else if (tabControlReference.SelectedTab == tabPageGroups)
                {
                    _studentGroupService.Delete(_selectedId.Value);
                }
                else
                {
                    _equipmentService.Delete(_selectedId.Value);
                }

                RefreshData();
            }
            catch (BusinessException exception)
            {
                Dialogs.ShowBusinessError(exception);
            }
            catch (Exception exception)
            {
                Dialogs.ShowBusinessError(exception);
            }
        }

        private void buttonCancel_Click(object sender, EventArgs e)
        {
            ResetEditor();
            GetCurrentGrid().ClearSelection();
        }

        private void ResetEditor()
        {
            _selectedId = null;
            textBoxName.Clear();
            numericUpDownSize.Value = 1;
            buttonDelete.Enabled = false;
            UpdateSizeControls();
        }

        private void UpdateSizeControls()
        {
            bool isGroupTab = tabControlReference.SelectedTab == tabPageGroups;
            labelSize.Visible = isGroupTab;
            numericUpDownSize.Visible = isGroupTab;
        }

        private DataGridView GetCurrentGrid()
        {
            if (tabControlReference.SelectedTab == tabPageDepartments)
            {
                return dataGridViewDepartments;
            }

            if (tabControlReference.SelectedTab == tabPageGroups)
            {
                return dataGridViewGroups;
            }

            return dataGridViewEquipments;
        }

        private sealed class ReferenceGridRow
        {
            public int Id { get; set; }

            public string Name { get; set; }

            public int Size { get; set; }
        }
    }
}
