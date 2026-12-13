using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using SmartRoom.Services;
using SmartRoom.Services.Models;
using SmartRoom.WinForms.UI;

namespace SmartRoom.WinForms.Views
{
    public partial class SuggestionsDialog : Form
    {
        private readonly ReservationRequest _request;
        private readonly TimeSpan _duration;
        private readonly TimeSpan? _nextFreeStart;
        private readonly List<RoomSuggestion> _suggestions;

        public SuggestionsDialog(
            IEnumerable<ValidationIssue> issues,
            IEnumerable<RoomSuggestion> suggestions,
            ReservationRequest request)
        {
            if (request == null)
            {
                throw new ArgumentNullException("request");
            }

            InitializeComponent();
            _request = CopyRequest(request);
            _duration = request.EndTime - request.StartTime;
            _suggestions = suggestions == null
                ? new List<RoomSuggestion>()
                : suggestions.Where(suggestion => suggestion != null && suggestion.Room != null).ToList();

            Theme.StyleGrid(dataGridViewSuggestions);
            Theme.StylePrimaryButton(buttonChooseRoom);
            Theme.StylePrimaryButton(buttonTakeSlot);
            Theme.StyleDangerButton(buttonClose);

            textBoxIssues.Text = issues == null
                ? "Aucune règle de validation détaillée n'est disponible."
                : string.Join(
                    Environment.NewLine,
                    issues.Select(issue => string.Format("[{0}] {1}", issue.RuleCode, issue.Message)));

            dataGridViewSuggestions.DataSource = _suggestions
                .Select(CreateSuggestionRow)
                .ToList();
            dataGridViewSuggestions.ClearSelection();

            _nextFreeStart = new ReservationService().FindNextFreeSlot(
                request.RoomId,
                request.Date,
                _duration,
                request.StartTime,
                request.TeacherId,
                request.GroupId);

            if (_nextFreeStart.HasValue)
            {
                textBoxNextSlot.Text = string.Format(
                    "Prochain créneau libre dans la même salle : {0:hh\\:mm} – {1:hh\\:mm}",
                    _nextFreeStart.Value,
                    _nextFreeStart.Value.Add(_duration));
            }
            else
            {
                textBoxNextSlot.Text = "Aucun créneau libre dans cette salle pour cette durée.";
            }

            buttonTakeSlot.Enabled = _nextFreeStart.HasValue;
            buttonChooseRoom.Enabled = false;
            dataGridViewSuggestions.SelectionChanged += dataGridViewSuggestions_SelectionChanged;
            buttonChooseRoom.Click += buttonChooseRoom_Click;
            buttonTakeSlot.Click += buttonTakeSlot_Click;
            buttonClose.Click += buttonClose_Click;
        }

        public ReservationRequest SelectedRequest { get; private set; }

        private static SuggestionGridRow CreateSuggestionRow(RoomSuggestion suggestion)
        {
            return new SuggestionGridRow
            {
                RoomId = suggestion.Room.RoomId,
                Name = suggestion.Room.Name,
                Building = suggestion.Room.Building,
                Capacity = suggestion.Room.Capacity,
                Score = suggestion.Score,
                Reasons = string.Join(", ", suggestion.Reasons ?? new List<string>())
            };
        }

        private void dataGridViewSuggestions_SelectionChanged(object sender, EventArgs e)
        {
            buttonChooseRoom.Enabled = dataGridViewSuggestions.SelectedRows.Count > 0;
        }

        private void buttonChooseRoom_Click(object sender, EventArgs e)
        {
            if (dataGridViewSuggestions.SelectedRows.Count == 0)
            {
                return;
            }

            SuggestionGridRow row =
                dataGridViewSuggestions.SelectedRows[0].DataBoundItem as SuggestionGridRow;
            RoomSuggestion suggestion = row == null
                ? null
                : _suggestions.FirstOrDefault(item => item.Room.RoomId == row.RoomId);
            if (suggestion == null)
            {
                return;
            }

            SelectedRequest = CopyRequest(_request);
            SelectedRequest.RoomId = suggestion.Room.RoomId;
            DialogResult = DialogResult.OK;
            Close();
        }

        private void buttonTakeSlot_Click(object sender, EventArgs e)
        {
            if (!_nextFreeStart.HasValue)
            {
                return;
            }

            SelectedRequest = CopyRequest(_request);
            SelectedRequest.StartTime = _nextFreeStart.Value;
            SelectedRequest.EndTime = _nextFreeStart.Value.Add(_duration);
            DialogResult = DialogResult.OK;
            Close();
        }

        private void buttonClose_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private static ReservationRequest CopyRequest(ReservationRequest request)
        {
            return new ReservationRequest
            {
                Date = request.Date,
                StartTime = request.StartTime,
                EndTime = request.EndTime,
                RoomId = request.RoomId,
                TeacherId = request.TeacherId,
                GroupId = request.GroupId,
                NumberOfStudents = request.NumberOfStudents,
                Purpose = request.Purpose,
                EquipmentIds = request.EquipmentIds == null
                    ? new List<int>()
                    : request.EquipmentIds.ToList()
            };
        }

        private sealed class SuggestionGridRow
        {
            public int RoomId { get; set; }

            public string Name { get; set; }

            public string Building { get; set; }

            public int Capacity { get; set; }

            public int Score { get; set; }

            public string Reasons { get; set; }
        }
    }
}
