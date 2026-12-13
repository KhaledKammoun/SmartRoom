using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using SmartRoom.Data.Infrastructure;
using SmartRoom.Domain.Entities;
using SmartRoom.Domain.Enums;
using SmartRoom.Services.Models;

namespace SmartRoom.Services
{
    public class ReservationService : Service<Reservation>
    {
        private static readonly TimeSpan OpeningTime = TimeSpan.FromHours(8);
        private static readonly TimeSpan ClosingTime = TimeSpan.FromHours(18);
        private static readonly TimeSpan SlotStep = TimeSpan.FromMinutes(15);
        private const int WeeklyOpeningMinutes = 6 * 600;
        public const int MaximumRecurringWeeks = 12;

        public ReservationService()
        {
        }

        public ReservationService(IUnitOfWork unitOfWork)
            : base(unitOfWork)
        {
        }

        public List<ValidationIssue> Validate(ReservationRequest request, int? excludeReservationId)
        {
            List<ValidationIssue> issues = new List<ValidationIssue>();
            if (request == null)
            {
                issues.Add(new ValidationIssue("R6", "La demande de réservation est obligatoire."));
                return issues;
            }

            Room room = UnitOfWork.GetRepository<Room>()
                .Query()
                .FirstOrDefault(candidate => candidate.RoomId == request.RoomId);

            if (room == null)
            {
                issues.Add(new ValidationIssue("R1", "La salle demandée est introuvable."));
            }
            else if (!room.IsActive)
            {
                issues.Add(new ValidationIssue("R1", "La salle demandée n'est pas active."));
            }

            ValidateCapacity(request, room, issues);
            // Les chevauchements utilisent des intervalles semi-ouverts : une fin égale au début suivant est permise.
            ValidateRoomConflict(request, excludeReservationId, issues);
            ValidateTeacherConflict(request, excludeReservationId, issues);
            ValidateGroupConflict(request, excludeReservationId, issues);
            ValidateTimeRules(request, issues);

            return issues;
        }

        public Reservation Create(ReservationRequest request)
        {
            return ExecuteInSerializableTransaction(() =>
            {
                ReservationRequest effectiveRequest = CopyRequestWithTeacher(
                    request,
                    Session.IsTeacher ? (int?)Session.CurrentUser.UserId : null);

                EnsureValid(effectiveRequest, null);

                Reservation reservation = BuildReservation(effectiveRequest);
                Repository.Add(reservation);
                UnitOfWork.Commit();
                return reservation;
            });
        }

        public List<Reservation> CreateRecurring(ReservationRequest request, int weeks)
        {
            if (weeks < 1 || weeks > MaximumRecurringWeeks)
            {
                throw new BusinessException(string.Format(
                    "Le nombre de semaines doit être compris entre 1 et {0}.",
                    MaximumRecurringWeeks));
            }

            return ExecuteInSerializableTransaction(() =>
            {
                ReservationRequest effectiveRequest = CopyRequestWithTeacher(
                    request,
                    Session.IsTeacher ? (int?)Session.CurrentUser.UserId : null);
                DateTime latestAllowedStart = DateTime.MaxValue.Date.AddDays(-(weeks - 1) * 7);
                if (effectiveRequest.Date.Date > latestAllowedStart)
                {
                    throw new BusinessException(
                        "La série récurrente dépasse la dernière date de réservation possible.");
                }

                List<ReservationRequest> occurrences = new List<ReservationRequest>();
                List<RecurringOccurrenceIssue> occurrenceIssues =
                    new List<RecurringOccurrenceIssue>();

                for (int occurrenceIndex = 0; occurrenceIndex < weeks; occurrenceIndex++)
                {
                    DateTime occurrenceDate = effectiveRequest.Date.Date.AddDays(occurrenceIndex * 7);
                    ReservationRequest occurrence = CopyRequestForDate(
                        effectiveRequest,
                        occurrenceDate);
                    occurrences.Add(occurrence);

                    List<ValidationIssue> issues = Validate(occurrence, null);
                    foreach (ValidationIssue issue in issues)
                    {
                        occurrenceIssues.Add(new RecurringOccurrenceIssue(
                            occurrenceDate,
                            issue.RuleCode,
                            issue.Message));
                    }
                }

                if (occurrenceIssues.Count > 0)
                {
                    throw new RecurringReservationException(occurrenceIssues);
                }

                List<Reservation> reservations = occurrences
                    .Select(BuildReservation)
                    .ToList();
                foreach (Reservation reservation in reservations)
                {
                    Repository.Add(reservation);
                }

                UnitOfWork.Commit();
                return reservations;
            });
        }

        public void Update(int id, ReservationRequest request)
        {
            ExecuteInSerializableTransaction<object>(() =>
            {
                Reservation reservation = Repository.GetById(id);
                if (reservation == null)
                {
                    throw new BusinessException("La réservation demandée est introuvable.");
                }

                EnsureTeacherOwnsReservation(reservation);

                ReservationRequest effectiveRequest = CopyRequestWithTeacher(
                    request,
                    Session.IsTeacher ? (int?)Session.CurrentUser.UserId : null);

                EnsureValid(effectiveRequest, id);

                reservation.Date = effectiveRequest.Date.Date;
                reservation.StartTime = effectiveRequest.StartTime;
                reservation.EndTime = effectiveRequest.EndTime;
                reservation.RoomId = effectiveRequest.RoomId;
                reservation.TeacherId = effectiveRequest.TeacherId;
                reservation.GroupId = effectiveRequest.GroupId;
                reservation.NumberOfStudents = effectiveRequest.NumberOfStudents;
                reservation.Purpose = effectiveRequest.Purpose;

                Repository.Update(reservation);
                UnitOfWork.Commit();
                return null;
            });
        }

        public void Cancel(int id)
        {
            Reservation reservation = Repository.GetById(id);
            if (reservation == null)
            {
                throw new BusinessException("La réservation demandée est introuvable.");
            }

            EnsureTeacherOwnsReservation(reservation);
            reservation.Status = ReservationStatus.Cancelled;
            Repository.Update(reservation);
            Commit();
        }

        public List<RoomSuggestion> SuggestAlternatives(ReservationRequest request, int max = 5)
        {
            if (request == null || max <= 0)
            {
                return new List<RoomSuggestion>();
            }

            List<int> requestedEquipmentIds = request.EquipmentIds == null
                ? new List<int>()
                : request.EquipmentIds.Distinct().ToList();

            int minimumCapacity = request.NumberOfStudents;
            if (request.GroupId.HasValue)
            {
                StudentGroup group = UnitOfWork.GetRepository<StudentGroup>().GetById(request.GroupId.Value);
                if (group != null)
                {
                    minimumCapacity = Math.Max(minimumCapacity, group.Size);
                }
            }

            // Une seule requête récupère les salles occupées sur ce créneau.
            List<int> busyRoomIds = UnitOfWork.GetRepository<Reservation>()
                .Query()
                .Where(reservation =>
                    reservation.Status == ReservationStatus.Confirmed
                    && reservation.Date == request.Date.Date
                    && reservation.StartTime < request.EndTime
                    && reservation.EndTime > request.StartTime)
                .Select(reservation => reservation.RoomId)
                .Distinct()
                .ToList();

            // La salle demandée est incluse pour comparer les bâtiments, même si elle est inactive.
            List<Room> rooms = UnitOfWork.GetRepository<Room>()
                .Query()
                .Where(room => room.IsActive || room.RoomId == request.RoomId)
                .Include(room => room.Equipments)
                .ToList();

            Room requestedRoom = rooms.FirstOrDefault(room => room.RoomId == request.RoomId);
            HashSet<int> equipmentIdSet = new HashSet<int>(requestedEquipmentIds);

            List<SuggestionCandidate> candidates = rooms
                .Where(room =>
                    room.IsActive
                    && room.RoomId != request.RoomId
                    && room.Capacity >= minimumCapacity
                    && !busyRoomIds.Contains(room.RoomId))
                .Select(room => BuildSuggestionCandidate(
                    room,
                    requestedRoom,
                    request.NumberOfStudents,
                    equipmentIdSet))
                .OrderByDescending(candidate => candidate.HasAllRequestedEquipment)
                .ThenByDescending(candidate => candidate.IsSameBuilding)
                .ThenBy(candidate => candidate.WastedSeats)
                .ThenBy(candidate => candidate.Room.Name)
                .Take(max)
                .ToList();

            return candidates.Select(CreateRoomSuggestion).ToList();
        }

        public TimeSpan? FindNextFreeSlot(int roomId, DateTime date, TimeSpan duration)
        {
            // Sans heure fournie, la recherche commence à l'ouverture, ou à l'heure actuelle pour aujourd'hui.
            TimeSpan requestedStart = date.Date == DateTime.Today
                ? DateTime.Now.TimeOfDay
                : OpeningTime;
            Teacher currentTeacher = Session.CurrentUser as Teacher;
            int? teacherId = currentTeacher == null ? (int?)null : currentTeacher.UserId;

            return FindNextFreeSlot(roomId, date, duration, requestedStart, teacherId, null);
        }

        public TimeSpan? FindNextFreeSlot(
            int roomId,
            DateTime date,
            TimeSpan duration,
            TimeSpan requestedStart,
            int? teacherId,
            int? groupId = null)
        {
            if (duration <= TimeSpan.Zero
                || duration > ClosingTime - OpeningTime
                || requestedStart >= ClosingTime
                || date.Date < DateTime.Today)
            {
                return null;
            }

            Room room = UnitOfWork.GetRepository<Room>()
                .Query()
                .FirstOrDefault(candidate => candidate.RoomId == roomId);
            if (room == null || !room.IsActive)
            {
                return null;
            }

            if (date.Date == DateTime.Today)
            {
                TimeSpan now = DateTime.Now.TimeOfDay;
                if (requestedStart <= now)
                {
                    requestedStart = now.Add(TimeSpan.FromTicks(1));
                }
            }

            TimeSpan candidateStart = RoundUpToSlot(requestedStart < OpeningTime ? OpeningTime : requestedStart);
            TimeSpan latestStart = ClosingTime - duration;
            if (candidateStart > latestStart)
            {
                return null;
            }

            // On ne charge que les créneaux concernés, en une requête pour éviter une requête par quart d'heure.
            List<BusySlot> busySlots = UnitOfWork.GetRepository<Reservation>()
                .Query()
                .Where(reservation =>
                    reservation.Status == ReservationStatus.Confirmed
                    && reservation.Date == date.Date
                    && (reservation.RoomId == roomId
                        || (teacherId.HasValue && reservation.TeacherId == teacherId.Value)
                        || (groupId.HasValue && reservation.GroupId == groupId.Value)))
                .Select(reservation => new BusySlot
                {
                    RoomId = reservation.RoomId,
                    TeacherId = reservation.TeacherId,
                    GroupId = reservation.GroupId,
                    StartTime = reservation.StartTime,
                    EndTime = reservation.EndTime
                })
                .ToList();

            for (TimeSpan start = candidateStart; start <= latestStart; start = start.Add(SlotStep))
            {
                TimeSpan end = start.Add(duration);
                bool slotIsFree = !busySlots.Any(slot =>
                    slot.StartTime < end
                    && slot.EndTime > start
                    && (slot.RoomId == roomId
                        || (teacherId.HasValue && slot.TeacherId == teacherId.Value)
                        || (groupId.HasValue && slot.GroupId == groupId.Value)));

                if (slotIsFree)
                {
                    return start;
                }
            }

            return null;
        }

        public List<Room> SearchAvailableRooms(
            DateTime date,
            TimeSpan start,
            TimeSpan end,
            int numberOfStudents,
            IEnumerable<int> equipmentIds)
        {
            List<int> requestedEquipmentIds = equipmentIds == null
                ? new List<int>()
                : equipmentIds.Distinct().ToList();

            // Cette requête unique exclut les salles ayant une réservation confirmée chevauchante.
            List<int> busyRoomIds = UnitOfWork.GetRepository<Reservation>()
                .Query()
                .Where(reservation =>
                    reservation.Status == ReservationStatus.Confirmed
                    && reservation.Date == date.Date
                    && reservation.StartTime < end
                    && reservation.EndTime > start)
                .Select(reservation => reservation.RoomId)
                .Distinct()
                .ToList();

            // Le chargement anticipé évite une requête par salle lors du contrôle des équipements.
            List<Room> activeRooms = UnitOfWork.GetRepository<Room>()
                .Query()
                .Where(room => room.IsActive)
                .Include(room => room.Equipments)
                .ToList();

            HashSet<int> requestedEquipmentSet = new HashSet<int>(requestedEquipmentIds);
            return activeRooms
                .Where(room =>
                    !busyRoomIds.Contains(room.RoomId)
                    && room.Capacity >= numberOfStudents
                    && requestedEquipmentSet.All(requestedId =>
                        room.Equipments.Any(equipment => equipment.EquipmentId == requestedId)))
                .OrderBy(room => room.Capacity - numberOfStudents)
                .ThenBy(room => room.Name)
                .ToList();
        }

        public List<PlanningItem> GetWeek(DateTime anyDayOfWeek, int? roomId, int? teacherId)
        {
            DateTime monday = GetMonday(anyDayOfWeek);
            DateTime followingSunday = monday.AddDays(6);

            // Un enseignant voit son propre planning, sauf lorsqu'il demande le planning d'une salle.
            if (Session.IsTeacher && !roomId.HasValue)
            {
                teacherId = Session.CurrentUser.UserId;
            }

            IQueryable<Reservation> query = Repository.Query()
                .Where(reservation =>
                    reservation.Status == ReservationStatus.Confirmed
                    && reservation.Date >= monday
                    && reservation.Date < followingSunday);

            if (roomId.HasValue)
            {
                query = query.Where(reservation => reservation.RoomId == roomId.Value);
            }

            if (teacherId.HasValue)
            {
                query = query.Where(reservation => reservation.TeacherId == teacherId.Value);
            }

            return query
                .OrderBy(reservation => reservation.Date)
                .ThenBy(reservation => reservation.StartTime)
                .Select(reservation => new PlanningItem
                {
                    ReservationId = reservation.ReservationId,
                    Date = reservation.Date,
                    StartTime = reservation.StartTime,
                    EndTime = reservation.EndTime,
                    RoomId = reservation.RoomId,
                    RoomName = reservation.Room.Name,
                    TeacherId = reservation.TeacherId,
                    TeacherName = reservation.Teacher.FirstName + " " + reservation.Teacher.LastName,
                    GroupId = reservation.GroupId,
                    GroupName = reservation.Group == null ? null : reservation.Group.Name,
                    NumberOfStudents = reservation.NumberOfStudents,
                    Purpose = reservation.Purpose
                })
                .ToList();
        }

        public DashboardStats GetDashboardStats(DateTime weekStart)
        {
            DateTime monday = GetMonday(weekStart);
            DateTime followingSunday = monday.AddDays(6);
            DateTime today = DateTime.Today;
            List<Room> activeRooms = UnitOfWork.GetRepository<Room>()
                .Query()
                .Where(room => room.IsActive)
                .ToList();

            // Les réservations hebdomadaires sont projetées pour ne charger que les données statistiques.
            var weeklyReservations = Repository.Query()
                .Where(reservation => reservation.Date >= monday && reservation.Date < followingSunday)
                .Select(reservation => new
                {
                    reservation.RoomId,
                    reservation.Purpose,
                    reservation.Status,
                    reservation.StartTime,
                    reservation.EndTime
                })
                .ToList();

            int confirmedReservationsToday = Repository.Query()
                .Count(reservation =>
                    reservation.Date == today
                    && reservation.Status == ReservationStatus.Confirmed);

            int totalWeeklyReservations = weeklyReservations.Count;
            int cancelledReservations = weeklyReservations.Count(
                reservation => reservation.Status == ReservationStatus.Cancelled);

            // Le taux d'annulation est calculé sur toutes les réservations de la semaine choisie.
            DashboardStats stats = new DashboardStats
            {
                ActiveRoomCount = activeRooms.Count,
                ReservationsToday = confirmedReservationsToday,
                CancellationRatePercent = totalWeeklyReservations == 0
                    ? 0
                    : cancelledReservations * 100.0 / totalWeeklyReservations
            };

            Dictionary<int, int> bookedMinutesByRoom = new Dictionary<int, int>();
            foreach (var reservation in weeklyReservations)
            {
                if (reservation.Status != ReservationStatus.Confirmed)
                {
                    continue;
                }

                int minutes = (int)(reservation.EndTime - reservation.StartTime).TotalMinutes;
                if (minutes <= 0)
                {
                    continue;
                }

                int currentMinutes;
                bookedMinutesByRoom.TryGetValue(reservation.RoomId, out currentMinutes);
                bookedMinutesByRoom[reservation.RoomId] = currentMinutes + minutes;
            }

            foreach (Room room in activeRooms)
            {
                int bookedMinutes;
                bookedMinutesByRoom.TryGetValue(room.RoomId, out bookedMinutes);

                // Chaque salle est rapportée aux 3 600 minutes d'ouverture de la semaine.
                stats.WeeklyOccupancyByRoom.Add(new RoomOccupancyStat
                {
                    RoomId = room.RoomId,
                    RoomName = room.Name,
                    BookedMinutes = bookedMinutes,
                    OccupancyRatePercent = bookedMinutes * 100.0 / WeeklyOpeningMinutes
                });
            }

            stats.WeeklyOccupancyByRoom = stats.WeeklyOccupancyByRoom
                .OrderByDescending(room => room.BookedMinutes)
                .ThenBy(room => room.RoomName)
                .ToList();
            stats.TopRooms = stats.WeeklyOccupancyByRoom.Take(5).ToList();

            foreach (ReservationPurpose purpose in Enum.GetValues(typeof(ReservationPurpose)))
            {
                stats.ReservationCountsByPurpose[purpose] = weeklyReservations.Count(
                    reservation =>
                        reservation.Status == ReservationStatus.Confirmed
                        && reservation.Purpose == purpose);
            }

            return stats;
        }

        private void EnsureValid(ReservationRequest request, int? excludeReservationId)
        {
            List<ValidationIssue> issues = Validate(request, excludeReservationId);
            if (issues.Count == 0)
            {
                return;
            }

            bool hasConflict = issues.Any(issue =>
                issue.RuleCode == "R3" || issue.RuleCode == "R4" || issue.RuleCode == "R5");

            if (hasConflict)
            {
                throw new ReservationConflictException(issues, SuggestAlternatives(request));
            }

            throw new BusinessException(string.Join(
                Environment.NewLine,
                issues.Select(issue => issue.Message)));
        }

        private void ValidateCapacity(ReservationRequest request, Room room, ICollection<ValidationIssue> issues)
        {
            List<string> messages = new List<string>();
            if (request.NumberOfStudents < 1 || request.NumberOfStudents > 500)
            {
                messages.Add("Le nombre d'étudiants doit être compris entre 1 et 500.");
            }

            if (room != null && room.Capacity < request.NumberOfStudents)
            {
                messages.Add("La capacité de la salle est insuffisante pour le nombre d'étudiants.");
            }

            if (request.GroupId.HasValue)
            {
                StudentGroup group = UnitOfWork.GetRepository<StudentGroup>().GetById(request.GroupId.Value);
                if (group == null)
                {
                    messages.Add("Le groupe sélectionné est introuvable.");
                }
                else if (room != null && group.Size > room.Capacity)
                {
                    messages.Add("La capacité de la salle est insuffisante pour l'effectif du groupe.");
                }
            }

            if (messages.Count > 0)
            {
                issues.Add(new ValidationIssue("R2", string.Join(Environment.NewLine, messages)));
            }
        }

        private void ValidateRoomConflict(
            ReservationRequest request,
            int? excludeReservationId,
            ICollection<ValidationIssue> issues)
        {
            ConflictInfo conflict = UnitOfWork.GetRepository<Reservation>()
                .Query()
                .Where(reservation =>
                    reservation.RoomId == request.RoomId
                    && reservation.Date == request.Date.Date
                    && reservation.Status == ReservationStatus.Confirmed
                    && reservation.StartTime < request.EndTime
                    && reservation.EndTime > request.StartTime
                    && (!excludeReservationId.HasValue
                        || reservation.ReservationId != excludeReservationId.Value))
                .OrderBy(reservation => reservation.StartTime)
                .Select(CreateConflictProjection())
                .FirstOrDefault();

            if (conflict != null)
            {
                issues.Add(new ValidationIssue(
                    "R3",
                    string.Format(
                        "La salle est déjà réservée par {0} (réservation n°{1}, de {2:hh\\:mm} à {3:hh\\:mm}).",
                        GetTeacherName(conflict),
                        conflict.ReservationId,
                        conflict.StartTime,
                        conflict.EndTime)));
            }
        }

        private void ValidateTeacherConflict(
            ReservationRequest request,
            int? excludeReservationId,
            ICollection<ValidationIssue> issues)
        {
            ConflictInfo conflict = UnitOfWork.GetRepository<Reservation>()
                .Query()
                .Where(reservation =>
                    reservation.TeacherId == request.TeacherId
                    && reservation.Date == request.Date.Date
                    && reservation.Status == ReservationStatus.Confirmed
                    && reservation.StartTime < request.EndTime
                    && reservation.EndTime > request.StartTime
                    && (!excludeReservationId.HasValue
                        || reservation.ReservationId != excludeReservationId.Value))
                .OrderBy(reservation => reservation.StartTime)
                .Select(CreateConflictProjection())
                .FirstOrDefault();

            if (conflict != null)
            {
                issues.Add(new ValidationIssue(
                    "R4",
                    string.Format(
                        "L'enseignant {0} a déjà une réservation (n°{1}, de {2:hh\\:mm} à {3:hh\\:mm}).",
                        GetTeacherName(conflict),
                        conflict.ReservationId,
                        conflict.StartTime,
                        conflict.EndTime)));
            }
        }

        private void ValidateGroupConflict(
            ReservationRequest request,
            int? excludeReservationId,
            ICollection<ValidationIssue> issues)
        {
            if (!request.GroupId.HasValue)
            {
                return;
            }

            ConflictInfo conflict = UnitOfWork.GetRepository<Reservation>()
                .Query()
                .Where(reservation =>
                    reservation.GroupId == request.GroupId
                    && reservation.Date == request.Date.Date
                    && reservation.Status == ReservationStatus.Confirmed
                    && reservation.StartTime < request.EndTime
                    && reservation.EndTime > request.StartTime
                    && (!excludeReservationId.HasValue
                        || reservation.ReservationId != excludeReservationId.Value))
                .OrderBy(reservation => reservation.StartTime)
                .Select(CreateConflictProjection())
                .FirstOrDefault();

            if (conflict != null)
            {
                string groupName = string.IsNullOrWhiteSpace(conflict.GroupName)
                    ? "le groupe sélectionné"
                    : conflict.GroupName;
                issues.Add(new ValidationIssue(
                    "R5",
                    string.Format(
                        "{0} a déjà une réservation avec {1} (n°{2}, de {3:hh\\:mm} à {4:hh\\:mm}).",
                        groupName,
                        GetTeacherName(conflict),
                        conflict.ReservationId,
                        conflict.StartTime,
                        conflict.EndTime)));
            }
        }

        private static void ValidateTimeRules(ReservationRequest request, ICollection<ValidationIssue> issues)
        {
            List<string> messages = new List<string>();
            if (request.EndTime <= request.StartTime)
            {
                messages.Add("L'heure de fin doit être postérieure à l'heure de début.");
            }

            if (request.StartTime < OpeningTime || request.StartTime >= ClosingTime
                || request.EndTime <= OpeningTime || request.EndTime > ClosingTime)
            {
                messages.Add("La réservation doit se dérouler entre 08:00 et 18:00.");
            }

            DateTime today = DateTime.Today;
            if (request.Date.Date < today)
            {
                messages.Add("La date de réservation ne peut pas être passée.");
            }
            else if (request.Date.Date == today && request.StartTime <= DateTime.Now.TimeOfDay)
            {
                messages.Add("Pour aujourd'hui, l'heure de début doit être ultérieure à l'heure actuelle.");
            }

            if (messages.Count > 0)
            {
                issues.Add(new ValidationIssue("R6", string.Join(Environment.NewLine, messages)));
            }
        }

        private static System.Linq.Expressions.Expression<Func<Reservation, ConflictInfo>> CreateConflictProjection()
        {
            return reservation => new ConflictInfo
            {
                ReservationId = reservation.ReservationId,
                TeacherName = reservation.Teacher.FirstName + " " + reservation.Teacher.LastName,
                GroupName = reservation.Group == null ? null : reservation.Group.Name,
                StartTime = reservation.StartTime,
                EndTime = reservation.EndTime
            };
        }

        private static string GetTeacherName(ConflictInfo conflict)
        {
            return string.IsNullOrWhiteSpace(conflict.TeacherName)
                ? "un enseignant"
                : conflict.TeacherName;
        }

        private static Reservation BuildReservation(ReservationRequest request)
        {
            return new Reservation
            {
                Date = request.Date.Date,
                StartTime = request.StartTime,
                EndTime = request.EndTime,
                NumberOfStudents = request.NumberOfStudents,
                Purpose = request.Purpose,
                Status = ReservationStatus.Confirmed,
                CreatedAt = DateTime.Now,
                TeacherId = request.TeacherId,
                RoomId = request.RoomId,
                GroupId = request.GroupId
            };
        }

        private static ReservationRequest CopyRequestForDate(
            ReservationRequest request,
            DateTime date)
        {
            return new ReservationRequest
            {
                Date = date.Date,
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

        private static ReservationRequest CopyRequestWithTeacher(
            ReservationRequest request,
            int? forcedTeacherId)
        {
            if (request == null)
            {
                throw new BusinessException("La demande de réservation est obligatoire.");
            }

            return new ReservationRequest
            {
                Date = request.Date,
                StartTime = request.StartTime,
                EndTime = request.EndTime,
                RoomId = request.RoomId,
                TeacherId = forcedTeacherId.HasValue ? forcedTeacherId.Value : request.TeacherId,
                GroupId = request.GroupId,
                NumberOfStudents = request.NumberOfStudents,
                Purpose = request.Purpose,
                EquipmentIds = request.EquipmentIds == null
                    ? new List<int>()
                    : request.EquipmentIds.Distinct().ToList()
            };
        }

        private void EnsureTeacherOwnsReservation(Reservation reservation)
        {
            if (Session.IsTeacher && reservation.TeacherId != Session.CurrentUser.UserId)
            {
                throw new BusinessException("Vous ne pouvez pas modifier cette réservation.");
            }
        }

        private TResult ExecuteInSerializableTransaction<TResult>(Func<TResult> operation)
        {
            DbContextTransaction transaction = null;
            try
            {
                transaction = UnitOfWork.BeginTransaction(IsolationLevel.Serializable);
                TResult result = operation();
                transaction.Commit();
                return result;
            }
            catch (Exception operationException)
            {
                List<Exception> rollbackExceptions = new List<Exception>();
                if (transaction != null)
                {
                    try
                    {
                        transaction.Rollback();
                    }
                    catch (Exception rollbackException)
                    {
                        rollbackExceptions.Add(rollbackException);
                    }
                }

                try
                {
                    UnitOfWork.RollbackChanges();
                }
                catch (Exception rollbackException)
                {
                    rollbackExceptions.Add(rollbackException);
                }

                if (rollbackExceptions.Count > 0)
                {
                    rollbackExceptions.Insert(0, operationException);
                    throw new AggregateException(
                        "La réservation a échoué et son annulation n'a pas pu être terminée.",
                        rollbackExceptions);
                }

                throw;
            }
            finally
            {
                if (transaction != null)
                {
                    transaction.Dispose();
                }
            }
        }

        private static SuggestionCandidate BuildSuggestionCandidate(
            Room room,
            Room requestedRoom,
            int numberOfStudents,
            ISet<int> requestedEquipmentIds)
        {
            HashSet<int> availableEquipmentIds = new HashSet<int>(
                room.Equipments.Select(equipment => equipment.EquipmentId));
            bool hasAllEquipment = requestedEquipmentIds.All(
                equipmentId => availableEquipmentIds.Contains(equipmentId));
            bool sameBuilding = requestedRoom != null
                && !string.IsNullOrWhiteSpace(requestedRoom.Building)
                && string.Equals(
                    room.Building,
                    requestedRoom.Building,
                    StringComparison.OrdinalIgnoreCase);
            int wastedSeats = Math.Max(0, room.Capacity - numberOfStudents);

            // Le score privilégie l'équipement, puis le bâtiment, puis une capacité peu surdimensionnée.
            return new SuggestionCandidate
            {
                Room = room,
                HasAllRequestedEquipment = hasAllEquipment,
                RequestedEquipmentCount = requestedEquipmentIds.Count,
                IsSameBuilding = sameBuilding,
                WastedSeats = wastedSeats,
                Score = (hasAllEquipment ? 40 : 0)
                    + (sameBuilding ? 30 : 0)
                    + Math.Max(0, 30 - Math.Min(30, wastedSeats))
            };
        }

        private static RoomSuggestion CreateRoomSuggestion(SuggestionCandidate candidate)
        {
            RoomSuggestion suggestion = new RoomSuggestion
            {
                Room = candidate.Room,
                Score = candidate.Score
            };

            if (candidate.HasAllRequestedEquipment && candidate.RequestedEquipmentCount > 0)
            {
                suggestion.Reasons.Add("Équipements complets");
            }

            if (candidate.IsSameBuilding)
            {
                suggestion.Reasons.Add("Même bâtiment");
            }

            if (candidate.WastedSeats <= 5)
            {
                suggestion.Reasons.Add(string.Format(
                    "Capacité idéale : {0} {1} libre{2}",
                    candidate.WastedSeats,
                    candidate.WastedSeats == 1 ? "place" : "places",
                    candidate.WastedSeats == 1 ? string.Empty : "s"));
            }
            else
            {
                suggestion.Reasons.Add(string.Format(
                    "Capacité suffisante : {0} places libres",
                    candidate.WastedSeats));
            }

            return suggestion;
        }

        private static TimeSpan RoundUpToSlot(TimeSpan value)
        {
            long stepTicks = SlotStep.Ticks;
            long remainder = value.Ticks % stepTicks;
            long roundedTicks = remainder == 0
                ? value.Ticks
                : value.Ticks + stepTicks - remainder;

            return TimeSpan.FromTicks(roundedTicks);
        }

        private static DateTime GetMonday(DateTime date)
        {
            int daysSinceMonday = ((int)date.DayOfWeek + 6) % 7;
            return date.Date.AddDays(-daysSinceMonday);
        }

        private sealed class ConflictInfo
        {
            public ConflictInfo()
            {
            }

            public int ReservationId { get; set; }

            public string TeacherName { get; set; }

            public string GroupName { get; set; }

            public TimeSpan StartTime { get; set; }

            public TimeSpan EndTime { get; set; }
        }

        private sealed class BusySlot
        {
            public int RoomId { get; set; }

            public int TeacherId { get; set; }

            public int? GroupId { get; set; }

            public TimeSpan StartTime { get; set; }

            public TimeSpan EndTime { get; set; }
        }

        private sealed class SuggestionCandidate
        {
            public Room Room { get; set; }

            public bool HasAllRequestedEquipment { get; set; }

            public int RequestedEquipmentCount { get; set; }

            public bool IsSameBuilding { get; set; }

            public int WastedSeats { get; set; }

            public int Score { get; set; }
        }
    }
}
