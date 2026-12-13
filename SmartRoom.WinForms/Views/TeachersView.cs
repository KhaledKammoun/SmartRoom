using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Windows.Forms;
using SmartRoom.Domain.Entities;
using SmartRoom.Services;
using SmartRoom.WinForms.UI;

namespace SmartRoom.WinForms.Views
{
    public partial class TeachersView : UserControl
    {
        private readonly TeacherService _teacherService;
        private readonly DepartmentService _departmentService;
        private List<Teacher> _teachers;
        private List<Department> _departments;
        private int? _selectedTeacherId;
        private bool _bindingGrid;

        public TeachersView()
        {
            InitializeComponent();

            _teacherService = new TeacherService();
            _departmentService = new DepartmentService();
            _teachers = new List<Teacher>();
            _departments = new List<Department>();

            Theme.StyleGrid(dataGridViewTeachers);
            Theme.StylePrimaryButton(buttonNew);
            Theme.StylePrimaryButton(buttonSave);
            Theme.StyleDangerButton(buttonDelete);
            Theme.StylePrimaryButton(buttonCancel);

            textBoxSearch.TextChanged += textBoxSearch_TextChanged;
            dataGridViewTeachers.SelectionChanged += dataGridViewTeachers_SelectionChanged;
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
            comboBoxDepartment.DataSource = null;
            comboBoxDepartment.DisplayMember = "Name";
            comboBoxDepartment.ValueMember = "DepartmentId";
            comboBoxDepartment.DataSource = _departments;

            _teachers = _teacherService.GetAll().ToList();
            ApplySearch();
            ResetEditor();
        }

        private void ApplySearch()
        {
            string search = textBoxSearch.Text.Trim();
            IEnumerable<Teacher> filteredTeachers = _teachers;
            if (search.Length > 0)
            {
                filteredTeachers = filteredTeachers.Where(teacher =>
                    teacher.FirstName.IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0
                    || teacher.LastName.IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0
                    || teacher.Email.IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0
                    || (teacher.Phone != null
                        && teacher.Phone.IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0)
                    || (teacher.Department != null
                        && teacher.Department.Name.IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0));
            }

            _bindingGrid = true;
            dataGridViewTeachers.DataSource = filteredTeachers
                .Select(CreateGridRow)
                .ToList();
            dataGridViewTeachers.ClearSelection();
            _bindingGrid = false;
        }

        private static TeacherGridRow CreateGridRow(Teacher teacher)
        {
            return new TeacherGridRow
            {
                TeacherId = teacher.UserId,
                FirstName = teacher.FirstName,
                LastName = teacher.LastName,
                Email = teacher.Email,
                Phone = teacher.Phone,
                DepartmentName = teacher.Department == null ? string.Empty : teacher.Department.Name
            };
        }

        private void textBoxSearch_TextChanged(object sender, EventArgs e)
        {
            ApplySearch();
        }

        private void dataGridViewTeachers_SelectionChanged(object sender, EventArgs e)
        {
            if (_bindingGrid || dataGridViewTeachers.SelectedRows.Count == 0)
            {
                return;
            }

            TeacherGridRow row = dataGridViewTeachers.SelectedRows[0].DataBoundItem as TeacherGridRow;
            if (row == null)
            {
                return;
            }

            Teacher teacher = _teachers.FirstOrDefault(candidate => candidate.UserId == row.TeacherId);
            if (teacher != null)
            {
                ShowTeacher(teacher);
            }
        }

        private void ShowTeacher(Teacher teacher)
        {
            _selectedTeacherId = teacher.UserId;
            textBoxFirstName.Text = teacher.FirstName;
            textBoxLastName.Text = teacher.LastName;
            textBoxEmail.Text = teacher.Email;
            textBoxPhone.Text = teacher.Phone;
            textBoxPassword.Clear();
            comboBoxDepartment.SelectedValue = teacher.DepartmentId;
            labelPasswordHint.Visible = true;
            buttonDelete.Enabled = true;
        }

        private void buttonNew_Click(object sender, EventArgs e)
        {
            dataGridViewTeachers.ClearSelection();
            ResetEditor();
        }

        private void buttonSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBoxFirstName.Text))
            {
                Dialogs.Error("Le prénom est obligatoire.");
                textBoxFirstName.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(textBoxLastName.Text))
            {
                Dialogs.Error("Le nom est obligatoire.");
                textBoxLastName.Focus();
                return;
            }

            string email = textBoxEmail.Text.Trim();
            if (!new EmailAddressAttribute().IsValid(email))
            {
                Dialogs.Error("Saisissez une adresse e-mail valide.");
                textBoxEmail.Focus();
                return;
            }

            if (comboBoxDepartment.SelectedValue == null)
            {
                Dialogs.Error("Sélectionnez un département.");
                comboBoxDepartment.Focus();
                return;
            }

            if (!_selectedTeacherId.HasValue && string.IsNullOrWhiteSpace(textBoxPassword.Text))
            {
                Dialogs.Error("Le mot de passe est obligatoire pour un nouvel enseignant.");
                textBoxPassword.Focus();
                return;
            }

            try
            {
                int departmentId = Convert.ToInt32(comboBoxDepartment.SelectedValue);
                if (_selectedTeacherId.HasValue)
                {
                    _teacherService.Update(
                        _selectedTeacherId.Value,
                        textBoxFirstName.Text.Trim(),
                        textBoxLastName.Text.Trim(),
                        email,
                        textBoxPhone.Text.Trim(),
                        departmentId,
                        textBoxPassword.Text);
                }
                else
                {
                    _teacherService.Add(
                        textBoxFirstName.Text.Trim(),
                        textBoxLastName.Text.Trim(),
                        email,
                        textBoxPassword.Text,
                        textBoxPhone.Text.Trim(),
                        departmentId);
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
            if (!_selectedTeacherId.HasValue)
            {
                return;
            }

            if (!Dialogs.Confirm("Voulez-vous vraiment supprimer cet enseignant ?"))
            {
                return;
            }

            try
            {
                _teacherService.Delete(_selectedTeacherId.Value);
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
            dataGridViewTeachers.ClearSelection();
        }

        private void ResetEditor()
        {
            _selectedTeacherId = null;
            textBoxFirstName.Clear();
            textBoxLastName.Clear();
            textBoxEmail.Clear();
            textBoxPhone.Clear();
            textBoxPassword.Clear();
            labelPasswordHint.Visible = false;
            buttonDelete.Enabled = false;
            comboBoxDepartment.SelectedIndex = -1;
        }

        private sealed class TeacherGridRow
        {
            public int TeacherId { get; set; }

            public string FirstName { get; set; }

            public string LastName { get; set; }

            public string Email { get; set; }

            public string Phone { get; set; }

            public string DepartmentName { get; set; }
        }
    }
}
