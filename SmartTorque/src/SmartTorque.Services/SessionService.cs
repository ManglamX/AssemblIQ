using Microsoft.EntityFrameworkCore;

using SmartTorque.Core.Entities;
using SmartTorque.Core.Enums;
using SmartTorque.Core.Interfaces;
using SmartTorque.Data;

namespace SmartTorque.Services;

public record ExecutionStepDto(
    int StepId,
    int SequenceNo,
    string Label,
    InstrumentType Instrument,
    decimal Target,
    decimal ToleranceMinus,
    decimal TolerancePlus,
    ToleranceMode ToleranceMode,
    decimal LowerLimit,
    decimal UpperLimit,
    int MaxRetries,
    decimal? MarkerX,
    decimal? MarkerY,
    decimal? MarkerX2,
    decimal? MarkerY2,
    int? MarkerSize,
    bool IsCompleted,
    bool IsCurrent,
    int AttemptCount,
    List<Core.Entities.SessionResult> Attempts
);

public record ExecutionComponentDto(
    int ProductComponentId,
    string ComponentName,
    int AssemblyOrder,
    int Quantity,
    int TemplateId,
    string TemplateCode,
    string TemplateName,
    string? ImagePath,
    TemplateMode TemplateMode,
    int StepCount,
    bool IsCompletedForCurrentUnit,
    bool IsCurrent
);

public record ExecutionUnitDto(
    int UnitIndex,
    string TokenNo,
    UnitAssemblyStatus Status,
    bool IsCurrent,
    int ReworkCount = 0,
    string? LatestReworkReason = null,
    string? ProductSerial = null
);

public record ExecutionStateDto(
    int JobId,
    string JobNo,
    PriorityLevel Priority,
    JobStatus Status,
    int Quantity,
    int QuantityCompleted,
    DateOnly? DueDate,
    int ProductId,
    string ProductCode,
    string ProductName,
    string? ProductDescription,
    long SessionId,
    int UnitNo,
    int ComponentInstanceNo,
    SessionStatus SessionStatus,
    Core.Enums.SessionResult SessionFinalResult,
    int CurrentStepSequence,
    ExecutionComponentDto CurrentComponent,
    List<ExecutionComponentDto> Components,
    List<ExecutionStepDto> Steps,
    ExecutionStepDto? CurrentStep,
    string? TorqueDeviceName,
    string? VernierDeviceName,
    string? TorqueDeviceTransmitterId,
    string? VernierDeviceTransmitterId,
    string? UnitTokenNo = null,
    List<ExecutionUnitDto>? Units = null,
    AllocationScopeType ScopeType = AllocationScopeType.FullProduct,
    string? ScopeSummary = null,
    string? SalesOrder = null,
    string? PONo = null,
    string? ProductSerial = null,
    double AccumulatedActiveSeconds = 0.0,
    bool IsOnHold = false,
    string? HoldReason = null
);

public record ProcessReadingCommand(
    long? SessionId,
    int? DeviceId,
    string? TransmitterId,
    long? DeviceSeq,
    decimal Value,
    InstrumentType InstrumentType,
    bool IsManualEntry = false,
    string? ManualApprovedBy = null,
    string? ReasonCode = null,
    DateTime? CapturedAt = null,
    bool ForceFail = false,
    string? OperatorWorkerId = null
);

public record ReadingEvaluationResult(
    bool Success,
    string? ErrorMessage,
    long ResultId,
    long SessionId,
    int StepId,
    int StepSequence,
    string StepLabel,
    decimal ActualValue,
    decimal TargetValue,
    decimal LowerLimit,
    decimal UpperLimit,
    StepResult Result,
    int AttemptNo,
    int MaxRetries,
    bool IsExceededRetries,
    bool IsStepPassed,
    bool IsSessionCompleted,
    bool IsUnitCompleted,
    bool IsJobCompleted,
    int? NextStepSequence,
    int QuantityCompleted,
    int TotalQuantity,
    int? NextProductComponentId = null
);

public record SessionSummaryStepDto(
    int StepId,
    int SequenceNo,
    string Label,
    InstrumentType Instrument,
    decimal Target,
    decimal LowerLimit,
    decimal UpperLimit,
    decimal ActualValue,
    StepResult Result,
    int AttemptNo,
    DateTime CapturedAt,
    bool IsManualEntry,
    string? ReasonCode,
    string? TransmitterId = null,
    string? DeviceName = null
);

public record SessionSummaryDto(
    long SessionId,
    int JobId,
    string JobNo,
    int ProductId,
    string ProductCode,
    string ProductName,
    int ProductComponentId,
    string ComponentName,
    string TemplateCode,
    string TemplateName,
    int TemplateVersion,
    int UnitNo,
    int ComponentInstanceNo,
    SessionStatus Status,
    Core.Enums.SessionResult FinalResult,
    DateTime StartTime,
    DateTime? EndTime,
    TimeSpan Duration,
    string WorkerId,
    string WorkerName,
    string? TorqueDevice,
    string? VernierDevice,
    int JobQuantity,
    int JobQuantityCompleted,
    bool IsJobCompleted,
    int? NextComponentId,
    string? NextComponentName,
    List<SessionSummaryStepDto> Steps
);

public record WorkerHistoryItemDto(
    long SessionId,
    int JobId,
    string JobNo,
    string ProductCode,
    string ComponentName,
    int UnitNo,
    Core.Enums.SessionResult FinalResult,
    SessionStatus Status,
    DateTime StartTime,
    DateTime? EndTime,
    TimeSpan Duration,
    int PassedSteps,
    int TotalSteps,
    string? AssemblyCode = null,
    string? AssemblyName = null
);

public record WorkerProfileStatsDto(
    string WorkerId,
    string FullName,
    string Email,
    string? EmployeeNo,
    DateTime? JoinedAt,
    int TotalSessions,
    int PassedSessions,
    int FailedSessions,
    decimal PassRate,
    int TotalUnitsCompleted,
    int TodaySessions,
    int TodayPassed
);

public record WorkerCpkData(
    double Cp,
    double Cpk,
    double Mean,
    double Sigma,
    double AvgBias,
    int SampleCount,
    bool IsStatisticallyValid,
    string CpkLabel,
    string CpkColour
);

public record CpkTrendPoint(string WeekLabel, double Cpk, int SampleCount);

public record CpkByProductItem(string ProductName, double Cpk, int SampleCount);

public record CpkByStepItem(string StepLabel, string ProductName, double Cpk, int SampleCount, bool IsLow);

public record TorqueHistogramBucket(double MidPoint, int Count);

public record WorkerProfileChartsDto(
    WorkerCpkData OverallCpk,
    List<CpkTrendPoint> CpkTrend12Weeks,
    List<CpkByProductItem> CpkByProduct,
    List<CpkByStepItem> CpkByStep,
    List<TorqueHistogramBucket> TorqueHistogram,
    double HistogramLsl,
    double HistogramUsl,
    double HistogramTarget,
    List<string> DailyFpyLabels,
    List<double> DailyFpyValues,
    List<string> WeeklyLabels,
    List<int> WeeklyPassed,
    List<int> WeeklyFailed,
    int ConsecutivePassStreak,
    double PlantAvgPassRate
);

public interface ISessionService
{
    Task<Session?> GetActiveSessionForJobAsync(int jobId, string workerId, int? unitNo = null, int? productComponentId = null, CancellationToken ct = default);
    Task<Session> StartOrResumeSessionAsync(int jobId, string workerId, int? productComponentId = null, int? torqueDeviceId = null, int? vernierDeviceId = null, int? unitNo = null, CancellationToken ct = default);
    Task<bool> PairDevicesAsync(long sessionId, int? torqueDeviceId, int? vernierDeviceId, CancellationToken ct = default);
    Task<ExecutionStateDto> GetExecutionStateAsync(int jobId, string workerId, int? unitNo = null, int? productComponentId = null, CancellationToken ct = default);
    Task<ReadingEvaluationResult> ProcessReadingAsync(ProcessReadingCommand command, CancellationToken ct = default);
    Task<Session> SwitchComponentAsync(int jobId, int productComponentId, string workerId, int? unitNo = null, CancellationToken ct = default);
    Task<Session> SwitchUnitAsync(int jobId, int unitNo, string workerId, int? productComponentId = null, CancellationToken ct = default);
    Task<IReadOnlyList<JobUnit>> GetJobUnitsAsync(int jobId, CancellationToken ct = default);
    Task HoldSessionAsync(long sessionId, string? remarks, CancellationToken ct = default);
    Task ResumeSessionAsync(long sessionId, CancellationToken ct = default);
    Task<int> ReleaseEndOfDayHeldJobsAsync(CancellationToken ct = default);
    Task<bool> ReleaseJobToOpenPoolAsync(int jobId, long? sessionId = null, CancellationToken ct = default);
    Task<SessionSummaryDto?> GetSessionSummaryAsync(long sessionId, CancellationToken ct = default);
    Task<IReadOnlyList<WorkerHistoryItemDto>> GetWorkerHistoryAsync(string workerId, string? filter = null, CancellationToken ct = default);
    Task<WorkerProfileStatsDto> GetWorkerProfileStatsAsync(string workerId, CancellationToken ct = default);
    Task<WorkerProfileChartsDto> GetWorkerProfileChartsAsync(string workerId, CancellationToken ct = default);
}

public class SessionService : ISessionService
{
    private readonly AppDbContext _db;
    private readonly IMeasurementEvaluator _evaluator;

    public SessionService(AppDbContext db, IMeasurementEvaluator evaluator)
    {
        _db = db;
        _evaluator = evaluator;
    }

    public async Task<Session?> GetActiveSessionForJobAsync(int jobId, string workerId, int? unitNo = null, int? productComponentId = null, CancellationToken ct = default)
    {
        var query = _db.Sessions
            .Include(s => s.ProductComponent)
                .ThenInclude(c => c.Template)
                    .ThenInclude(t => t.Steps)
            .Include(s => s.TorqueDevice)
            .Include(s => s.VernierDevice)
            .Where(s => s.JobId == jobId &&
                        s.WorkerId == workerId &&
                        s.Status != SessionStatus.Completed);

        if (unitNo.HasValue)
        {
            query = query.Where(s => s.UnitNo == unitNo.Value);
        }

        if (productComponentId.HasValue)
        {
            query = query.Where(s => s.ProductComponentId == productComponentId.Value);
        }

        // Prefer session with currently open activity window for this worker
        var openSessionId = await _db.SessionActivityWindows
            .Where(w => w.WorkerId == workerId && w.WindowEnd == null && w.Session.JobId == jobId)
            .OrderByDescending(w => w.WindowStart)
            .Select(w => (long?)w.SessionId)
            .FirstOrDefaultAsync(ct);

        if (openSessionId.HasValue && !unitNo.HasValue && !productComponentId.HasValue)
        {
            var activeByWindow = await query.FirstOrDefaultAsync(s => s.SessionId == openSessionId.Value, ct);
            if (activeByWindow != null) return activeByWindow;
        }

        return await query
            .OrderByDescending(s => s.SessionId)
            .FirstOrDefaultAsync(ct);
    }

    private async Task EnsureJobUnitsExistAsync(Job job, CancellationToken ct)
    {
        var existingIndices = await _db.JobUnits
            .Where(u => u.JobId == job.JobId)
            .Select(u => u.UnitIndex)
            .ToListAsync(ct);

        if (existingIndices.Count < job.Quantity)
        {
            for (int i = 1; i <= job.Quantity; i++)
            {
                if (!existingIndices.Contains(i))
                {
                    _db.JobUnits.Add(new JobUnit
                    {
                        JobId = job.JobId,
                        UnitIndex = i,
                        TokenNo = TokenGenerator.GenerateProductUnitToken(),
                        Status = i <= job.QuantityCompleted ? UnitAssemblyStatus.Completed : UnitAssemblyStatus.Pending,
                        CreatedAt = DateTime.UtcNow
                    });
                }
            }
            await _db.SaveChangesAsync(ct);
        }
    }

    public async Task<IReadOnlyList<JobUnit>> GetJobUnitsAsync(int jobId, CancellationToken ct = default)
    {
        var job = await _db.Jobs.FirstOrDefaultAsync(j => j.JobId == jobId, ct);
        if (job == null) return Array.Empty<JobUnit>();

        await EnsureJobUnitsExistAsync(job, ct);

        return await _db.JobUnits
            .Where(u => u.JobId == jobId)
            .OrderBy(u => u.UnitIndex)
            .ToListAsync(ct);
    }

    public async Task<Session> StartOrResumeSessionAsync(int jobId, string workerId, int? productComponentId = null, int? torqueDeviceId = null, int? vernierDeviceId = null, int? unitNo = null, CancellationToken ct = default)
    {
        var job = await _db.Jobs
            .Include(j => j.Product)
                .ThenInclude(p => p.Components.OrderBy(c => c.AssemblyOrder))
                    .ThenInclude(c => c.Template)
                        .ThenInclude(t => t.Steps)
            .FirstOrDefaultAsync(j => j.JobId == jobId, ct)
            ?? throw new KeyNotFoundException($"Job {jobId} not found.");

        if (job.Status == JobStatus.Completed || job.Status == JobStatus.Cancelled)
        {
            throw new InvalidOperationException($"Cannot start job in '{job.Status}' status.");
        }

        await EnsureJobUnitsExistAsync(job, ct);

        // Assign job to worker if unassigned
        if (string.IsNullOrWhiteSpace(job.AssignedWorkerId))
        {
            job.AssignedWorkerId = workerId;
        }

        if (job.Status != JobStatus.InProgress && job.Status != JobStatus.OnHold)
        {
            job.Status = JobStatus.InProgress;
            job.UpdatedAt = DateTime.UtcNow;
        }

        // 1. Close open activity windows for this worker or newly bound devices
        var openWindows = await _db.SessionActivityWindows
            .Where(w => w.WindowEnd == null && (w.WorkerId == workerId || (torqueDeviceId.HasValue && w.DeviceId == torqueDeviceId.Value)))
            .ToListAsync(ct);
        foreach (var w in openWindows)
        {
            w.WindowEnd = DateTime.UtcNow;
        }

        // 2. If a specific device is selected, unbind it from other sessions without abandoning them
        if (torqueDeviceId.HasValue && torqueDeviceId.Value > 0)
        {
            var otherTorqueSessions = await _db.Sessions
                .Where(s => s.TorqueDeviceId == torqueDeviceId.Value)
                .ToListAsync(ct);
            foreach (var stale in otherTorqueSessions)
            {
                stale.TorqueDeviceId = null;
            }
        }
        if (vernierDeviceId.HasValue && vernierDeviceId.Value > 0)
        {
            var otherVernierSessions = await _db.Sessions
                .Where(s => s.VernierDeviceId == vernierDeviceId.Value)
                .ToListAsync(ct);
            foreach (var stale in otherVernierSessions)
            {
                stale.VernierDeviceId = null;
            }
        }

        var execWorker = await _db.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Id == workerId, ct);
        var workerScopedStepIds = await GetWorkerScopedStepIdsAsync(job, execWorker, job.Product.Components, ct);
        bool IsStepInScope(TemplateStep s) =>
            job.IsStepAllowed(s.TemplateStepId) &&
            (workerScopedStepIds == null || workerScopedStepIds.Count == 0 || workerScopedStepIds.Contains(s.TemplateStepId));

        // Determine target unit
        int targetUnitNo;
        if (unitNo.HasValue && unitNo.Value >= 1 && unitNo.Value <= job.Quantity)
        {
            targetUnitNo = unitNo.Value;
        }
        else
        {
            var nonCompletedUnits = await _db.JobUnits
                .Where(u => u.JobId == jobId && u.Status != UnitAssemblyStatus.Completed)
                .OrderBy(u => u.UnitIndex)
                .ToListAsync(ct);

            JobUnit? pendingUnit = null;
            if (workerScopedStepIds != null && workerScopedStepIds.Count > 0 && nonCompletedUnits.Count > 0)
            {
                var passedByUnit = await _db.SessionResults
                    .Where(r => r.Session.JobId == jobId && r.Result == StepResult.Pass && workerScopedStepIds.Contains(r.StepId))
                    .Select(r => new { r.Session.UnitNo, r.StepId })
                    .ToListAsync(ct);
                var passedLookup = passedByUnit
                    .GroupBy(r => r.UnitNo)
                    .ToDictionary(g => g.Key, g => g.Select(r => r.StepId).ToHashSet());

                pendingUnit = nonCompletedUnits.FirstOrDefault(u =>
                    u.Status == UnitAssemblyStatus.Rework ||
                    !passedLookup.TryGetValue(u.UnitIndex, out var pSet) ||
                    !workerScopedStepIds.All(sId => pSet.Contains(sId)));
            }
            pendingUnit ??= nonCompletedUnits.FirstOrDefault();

            targetUnitNo = pendingUnit?.UnitIndex ?? Math.Min(job.QuantityCompleted + 1, job.Quantity);
        }

        // Look for existing active session for this worker and job on this target unit
        var activeSession = await _db.Sessions
            .Include(s => s.ProductComponent)
                .ThenInclude(c => c.Template)
                    .ThenInclude(t => t.Steps)
            .FirstOrDefaultAsync(s => s.JobId == jobId &&
                                      s.WorkerId == workerId &&
                                      s.UnitNo == targetUnitNo &&
                                      s.Status != SessionStatus.Completed, ct);

        if (activeSession != null)
        {
            if (activeSession.Status == SessionStatus.OnHold)
            {
                if (torqueDeviceId.HasValue && torqueDeviceId.Value > 0)
                    activeSession.TorqueDeviceId = torqueDeviceId.Value;
                if (vernierDeviceId.HasValue && vernierDeviceId.Value > 0)
                    activeSession.VernierDeviceId = vernierDeviceId.Value;

                job.Status = JobStatus.OnHold;
                await _db.SaveChangesAsync(ct);
                return activeSession;
            }

            job.Status = JobStatus.InProgress;

            // If switching component within the same unit, stay in the SAME session!
            if (productComponentId.HasValue && activeSession.ProductComponentId != productComponentId.Value)
            {
                activeSession.ProductComponentId = productComponentId.Value;
                var comp = job.Product.Components.FirstOrDefault(c => c.ProductComponentId == productComponentId.Value);
                if (comp != null)
                {
                    activeSession.ProductComponent = comp;
                    var priorPassed = await _db.SessionResults
                        .Where(r => r.Session.JobId == jobId && r.Session.UnitNo == targetUnitNo && r.Result == StepResult.Pass)
                        .Select(r => r.StepId)
                        .Distinct()
                        .ToListAsync(ct);

                    var compSteps = comp.Template.Steps
                        .Where(IsStepInScope)
                        .OrderBy(s => s.SequenceNo)
                        .ToList();

                    var firstInc = compSteps.FirstOrDefault(s => !priorPassed.Contains(s.TemplateStepId)) ?? compSteps.FirstOrDefault();
                    activeSession.CurrentStepSequence = firstInc?.SequenceNo ?? 1;
                }
            }
            else if (!productComponentId.HasValue)
            {
                var priorPassedRes = await _db.SessionResults
                    .Where(r => r.Session.JobId == jobId && r.Session.UnitNo == targetUnitNo && r.Result == StepResult.Pass)
                    .Select(r => r.StepId)
                    .Distinct()
                    .ToListAsync(ct);

                var curCompSteps = activeSession.ProductComponent.Template.Steps
                    .Where(IsStepInScope)
                    .ToList();

                if (curCompSteps.Count == 0 || curCompSteps.All(s => priorPassedRes.Contains(s.TemplateStepId)))
                {
                    var nextComp = job.Product.Components
                        .Where(c => job.IsTemplateAllowed(c.TemplateId))
                        .OrderBy(c => c.AssemblyOrder)
                        .FirstOrDefault(c => c.Template.Steps.Any(s => IsStepInScope(s) && !priorPassedRes.Contains(s.TemplateStepId)))
                        ?? job.Product.Components
                            .Where(c => job.IsTemplateAllowed(c.TemplateId))
                            .OrderBy(c => c.AssemblyOrder)
                            .FirstOrDefault(c => c.Template.Steps.Any(IsStepInScope));

                    if (nextComp != null && nextComp.ProductComponentId != activeSession.ProductComponentId)
                    {
                        activeSession.ProductComponentId = nextComp.ProductComponentId;
                        activeSession.ProductComponent = nextComp;
                        var nextSteps = nextComp.Template.Steps
                            .Where(IsStepInScope)
                            .OrderBy(s => s.SequenceNo)
                            .ToList();
                        var firstInc = nextSteps.FirstOrDefault(s => !priorPassedRes.Contains(s.TemplateStepId)) ?? nextSteps.FirstOrDefault();
                        activeSession.CurrentStepSequence = firstInc?.SequenceNo ?? 1;
                    }
                }
            }

            if (torqueDeviceId.HasValue && torqueDeviceId.Value > 0)
                activeSession.TorqueDeviceId = torqueDeviceId.Value;
            if (vernierDeviceId.HasValue && vernierDeviceId.Value > 0)
                activeSession.VernierDeviceId = vernierDeviceId.Value;

            _db.SessionActivityWindows.Add(new SessionActivityWindow
            {
                SessionId = activeSession.SessionId,
                DeviceId = activeSession.TorqueDeviceId,
                WorkerId = workerId,
                WindowStart = DateTime.UtcNow
            });

            await _db.SaveChangesAsync(ct);
            return activeSession;
        }

        // Check if target unit is already completed
        var jobUnit = await _db.JobUnits.FirstOrDefaultAsync(u => u.JobId == jobId && u.UnitIndex == targetUnitNo, ct);
        if (jobUnit != null && jobUnit.Status == UnitAssemblyStatus.Completed && jobUnit.Status != UnitAssemblyStatus.Rework)
        {
            var unitCompletedSession = await _db.Sessions
                .Include(s => s.ProductComponent)
                    .ThenInclude(c => c.Template)
                        .ThenInclude(t => t.Steps)
                .Include(s => s.TorqueDevice)
                .Include(s => s.VernierDevice)
                .Where(s => s.JobId == jobId && s.UnitNo == targetUnitNo && s.Status == SessionStatus.Completed)
                .OrderByDescending(s => s.SessionId)
                .FirstOrDefaultAsync(ct);

            if (unitCompletedSession != null)
            {
                return unitCompletedSession;
            }
        }

        // Mark JobUnit in progress if pending
        if (jobUnit != null && jobUnit.Status == UnitAssemblyStatus.Pending)
        {
            jobUnit.Status = UnitAssemblyStatus.InProgress;
        }

        // Determine target component - scoped to job allowed templates
        var allowedComponents = job.Product.Components
            .Where(c => job.IsTemplateAllowed(c.TemplateId))
            .OrderBy(c => c.AssemblyOrder)
            .ToList();
        if (allowedComponents.Count == 0)
        {
            allowedComponents = job.Product.Components.OrderBy(c => c.AssemblyOrder).ToList();
        }

        ProductComponent? component = null;
        if (productComponentId.HasValue)
        {
            component = allowedComponents.FirstOrDefault(c => c.ProductComponentId == productComponentId.Value);
        }

        if (component == null)
        {
            var passingStepIds = await _db.SessionResults
                .Where(r => r.Session.JobId == jobId &&
                            r.Session.UnitNo == targetUnitNo &&
                            r.Result == StepResult.Pass)
                .Select(r => r.StepId)
                .Distinct()
                .ToListAsync(ct);

            // Find first allowed component that has unfinished steps within this job's & worker's station scope
            component = allowedComponents
                .FirstOrDefault(c => c.Template.Steps.Any(s => IsStepInScope(s) && !passingStepIds.Contains(s.TemplateStepId)))
                ?? allowedComponents.FirstOrDefault(c => c.Template.Steps.Any(IsStepInScope))
                ?? allowedComponents.First();
        }

        // Find devices: either explicitly chosen, worker's previously paired tool, or defaults
        Device? torqueDevice = null;
        if (torqueDeviceId.HasValue && torqueDeviceId.Value > 0)
        {
            torqueDevice = await _db.Devices.FirstOrDefaultAsync(d => d.DeviceId == torqueDeviceId.Value, ct);
        }
        if (torqueDevice == null)
        {
            var workerLastTorqueId = await _db.Sessions
                .Where(s => s.WorkerId == workerId && s.TorqueDeviceId != null && s.TorqueDevice!.IsActive)
                .OrderByDescending(s => s.SessionId)
                .Select(s => s.TorqueDeviceId)
                .FirstOrDefaultAsync(ct);

            if (workerLastTorqueId.HasValue)
            {
                torqueDevice = await _db.Devices.FirstOrDefaultAsync(d => d.DeviceId == workerLastTorqueId.Value && d.IsActive, ct);
            }
        }
        torqueDevice ??= await _db.Devices
            .Where(d => d.InstrumentType == InstrumentType.Torque && d.IsActive)
            .OrderBy(d => d.DeviceId)
            .FirstOrDefaultAsync(ct);

        Device? vernierDevice = null;
        if (vernierDeviceId.HasValue && vernierDeviceId.Value > 0)
        {
            vernierDevice = await _db.Devices.FirstOrDefaultAsync(d => d.DeviceId == vernierDeviceId.Value, ct);
        }
        if (vernierDevice == null)
        {
            var workerLastVernierId = await _db.Sessions
                .Where(s => s.WorkerId == workerId && s.VernierDeviceId != null && s.VernierDevice!.IsActive)
                .OrderByDescending(s => s.SessionId)
                .Select(s => s.VernierDeviceId)
                .FirstOrDefaultAsync(ct);

            if (workerLastVernierId.HasValue)
            {
                vernierDevice = await _db.Devices.FirstOrDefaultAsync(d => d.DeviceId == workerLastVernierId.Value && d.IsActive, ct);
            }
        }
        vernierDevice ??= await _db.Devices
            .Where(d => d.InstrumentType == InstrumentType.Vernier && d.IsActive)
            .OrderBy(d => d.DeviceId)
            .FirstOrDefaultAsync(ct);

        // Check if an InProgress session already exists for this worker & unit
        var existingInProgress = await _db.Sessions
            .Include(s => s.ProductComponent)
                .ThenInclude(c => c.Template)
                    .ThenInclude(t => t.Steps)
            .FirstOrDefaultAsync(s => s.JobId == jobId &&
                                      s.WorkerId == workerId &&
                                      s.UnitNo == targetUnitNo &&
                                      s.ComponentInstanceNo == 1 &&
                                      s.Status != SessionStatus.Completed, ct);

        // Check if a completed session already exists for this worker & unit
        var existingCompleted = await _db.Sessions
            .Include(s => s.ProductComponent)
                .ThenInclude(c => c.Template)
                    .ThenInclude(t => t.Steps)
            .Where(s => s.JobId == jobId &&
                        s.WorkerId == workerId &&
                        s.UnitNo == targetUnitNo &&
                        s.ComponentInstanceNo == 1 &&
                        s.Status == SessionStatus.Completed)
            .OrderByDescending(s => s.SessionId)
            .FirstOrDefaultAsync(ct);

        if (existingInProgress != null)
        {
            if (existingInProgress.ProductComponentId != component.ProductComponentId)
            {
                existingInProgress.ProductComponentId = component.ProductComponentId;
                existingInProgress.ProductComponent = component;

                var priorPassed = await _db.SessionResults
                    .Where(r => r.Session.JobId == jobId && r.Session.UnitNo == targetUnitNo && r.Result == StepResult.Pass)
                    .Select(r => r.StepId)
                    .Distinct()
                    .ToListAsync(ct);

                var compSteps = component.Template.Steps
                    .Where(IsStepInScope)
                    .OrderBy(s => s.SequenceNo)
                    .ToList();

                var firstInc = compSteps.FirstOrDefault(s => !priorPassed.Contains(s.TemplateStepId)) ?? compSteps.FirstOrDefault();
                existingInProgress.CurrentStepSequence = firstInc?.SequenceNo ?? 1;
            }

            existingInProgress.WorkerId = workerId;
            if (torqueDevice != null) existingInProgress.TorqueDeviceId = torqueDevice.DeviceId;
            if (vernierDevice != null) existingInProgress.VernierDeviceId = vernierDevice.DeviceId;

            _db.SessionActivityWindows.Add(new SessionActivityWindow
            {
                SessionId = existingInProgress.SessionId,
                DeviceId = torqueDevice?.DeviceId,
                WorkerId = workerId,
                WindowStart = DateTime.UtcNow
            });

            await _db.SaveChangesAsync(ct);
            return existingInProgress;
        }

        if (existingCompleted != null)
        {
            var priorPassedStepIds = await _db.SessionResults
                .Where(r => r.Session.JobId == jobId &&
                            r.Session.UnitNo == targetUnitNo &&
                            r.Result == StepResult.Pass)
                .Select(r => r.StepId)
                .Distinct()
                .ToListAsync(ct);

            var scopedComps = job.Product.Components
                .Where(c => job.IsTemplateAllowed(c.TemplateId))
                .ToList();

            var allScopedSteps = scopedComps
                .SelectMany(c => c.Template.Steps)
                .Where(IsStepInScope)
                .Select(s => s.TemplateStepId)
                .Distinct()
                .ToList();

            bool isEntireScopePassed = allScopedSteps.Count > 0 && allScopedSteps.All(sId => priorPassedStepIds.Contains(sId));
            if (isEntireScopePassed)
            {
                return existingCompleted;
            }

            // Unit still has unfinished steps in this job's scope! Resume the unit's session
            existingCompleted.Status = SessionStatus.InProgress;
            existingCompleted.EndTime = null;
            existingCompleted.FinalResult = Core.Enums.SessionResult.Incomplete;
            existingCompleted.WorkerId = workerId;
            existingCompleted.ProductComponentId = component.ProductComponentId;
            existingCompleted.ProductComponent = component;
            if (torqueDevice != null) existingCompleted.TorqueDeviceId = torqueDevice.DeviceId;
            if (vernierDevice != null) existingCompleted.VernierDeviceId = vernierDevice.DeviceId;

            var compSteps = component.Template.Steps
                .Where(IsStepInScope)
                .OrderBy(s => s.SequenceNo)
                .ToList();

            var firstInc = compSteps.FirstOrDefault(s => !priorPassedStepIds.Contains(s.TemplateStepId)) ?? compSteps.FirstOrDefault();
            existingCompleted.CurrentStepSequence = firstInc?.SequenceNo ?? 1;

            _db.SessionActivityWindows.Add(new SessionActivityWindow
            {
                SessionId = existingCompleted.SessionId,
                DeviceId = torqueDevice?.DeviceId,
                WorkerId = workerId,
                WindowStart = DateTime.UtcNow
            });

            await _db.SaveChangesAsync(ct);
            return existingCompleted;
        }

        var allowedStepsForScope = component.Template.Steps
            .Where(IsStepInScope)
            .OrderBy(s => s.SequenceNo)
            .ToList();

        // In a new session (e.g. rework or custom workload), work begins at the first step in this session's scope
        var initialSeq = allowedStepsForScope.FirstOrDefault()?.SequenceNo ?? 1;

        var newSession = new Session
        {
            JobId = jobId,
            ProductComponentId = component.ProductComponentId,
            UnitNo = targetUnitNo,
            ComponentInstanceNo = 1,
            WorkerId = workerId,
            TorqueDeviceId = torqueDevice?.DeviceId,
            VernierDeviceId = vernierDevice?.DeviceId,
            StartTime = DateTime.UtcNow,
            Status = SessionStatus.InProgress,
            FinalResult = Core.Enums.SessionResult.Incomplete,
            CurrentStepSequence = initialSeq
        };

        _db.Sessions.Add(newSession);
        await _db.SaveChangesAsync(ct);

        _db.SessionActivityWindows.Add(new SessionActivityWindow
        {
            SessionId = newSession.SessionId,
            DeviceId = torqueDevice?.DeviceId,
            WorkerId = workerId,
            WindowStart = DateTime.UtcNow
        });
        await _db.SaveChangesAsync(ct);

        return newSession;
    }

    public async Task<bool> PairDevicesAsync(long sessionId, int? torqueDeviceId, int? vernierDeviceId, CancellationToken ct = default)
    {
        var session = await _db.Sessions.FirstOrDefaultAsync(s => s.SessionId == sessionId, ct);
        if (session == null) return false;

        // When a torque device is selected, ensure EXCLUSIVE ownership by this session:
        // unbind from all other sessions and abandon any lingering in-progress sessions.
        if (torqueDeviceId.HasValue)
        {
            if (torqueDeviceId.Value > 0)
            {
                var targetTorqueId = torqueDeviceId.Value;
                var otherSessions = await _db.Sessions
                    .Where(s => s.SessionId != sessionId && s.TorqueDeviceId == targetTorqueId)
                    .ToListAsync(ct);

                foreach (var oldSess in otherSessions)
                {
                    oldSess.TorqueDeviceId = null;
                }

                session.TorqueDeviceId = targetTorqueId;
                session.Status = SessionStatus.InProgress;
                session.StartTime = DateTime.UtcNow;
            }
            else
            {
                session.TorqueDeviceId = null;
            }
        }

        // When a vernier device is selected, ensure exclusive ownership
        if (vernierDeviceId.HasValue)
        {
            if (vernierDeviceId.Value > 0)
            {
                var targetVernierId = vernierDeviceId.Value;
                var otherSessions = await _db.Sessions
                    .Where(s => s.SessionId != sessionId && s.VernierDeviceId == targetVernierId)
                    .ToListAsync(ct);

                foreach (var oldSess in otherSessions)
                {
                    oldSess.VernierDeviceId = null;
                    if (oldSess.Status == SessionStatus.InProgress)
                    {
                        oldSess.Status = SessionStatus.Abandoned;
                        oldSess.EndTime = DateTime.UtcNow;
                    }
                }

                session.VernierDeviceId = targetVernierId;
                session.Status = SessionStatus.InProgress;
                session.StartTime = DateTime.UtcNow;
            }
            else
            {
                session.VernierDeviceId = null;
            }
        }

        await _db.SaveChangesAsync(ct);
        return true;
    }

    public async Task<Session> SwitchComponentAsync(int jobId, int productComponentId, string workerId, int? unitNo = null, CancellationToken ct = default)
    {
        var openWindows = await _db.SessionActivityWindows
            .Where(w => w.WorkerId == workerId && w.WindowEnd == null && w.Session.JobId == jobId)
            .ToListAsync(ct);
        foreach (var w in openWindows) w.WindowEnd = DateTime.UtcNow;

        if (!unitNo.HasValue)
        {
            var curSess = await _db.Sessions
                .Where(s => s.JobId == jobId && s.WorkerId == workerId && s.Status != SessionStatus.Completed)
                .OrderByDescending(s => s.SessionId)
                .FirstOrDefaultAsync(ct);
            unitNo = curSess?.UnitNo ?? 1;
        }

        await _db.SaveChangesAsync(ct);

        return await StartOrResumeSessionAsync(jobId, workerId, productComponentId: productComponentId, unitNo: unitNo, ct: ct);
    }

    public async Task<Session> SwitchUnitAsync(int jobId, int unitNo, string workerId, int? productComponentId = null, CancellationToken ct = default)
    {
        var openWindows = await _db.SessionActivityWindows
            .Where(w => w.WorkerId == workerId && w.WindowEnd == null && w.Session.JobId == jobId)
            .ToListAsync(ct);
        foreach (var w in openWindows) w.WindowEnd = DateTime.UtcNow;

        if (!productComponentId.HasValue)
        {
            var curSess = await _db.Sessions
                .Where(s => s.JobId == jobId && s.WorkerId == workerId && s.Status != SessionStatus.Completed)
                .OrderByDescending(s => s.SessionId)
                .FirstOrDefaultAsync(ct);
            productComponentId = curSess?.ProductComponentId;
        }

        await _db.SaveChangesAsync(ct);

        return await StartOrResumeSessionAsync(jobId, workerId, productComponentId: productComponentId, unitNo: unitNo, ct: ct);
    }

    public async Task HoldSessionAsync(long sessionId, string? remarks, CancellationToken ct = default)
    {
        var session = await _db.Sessions.Include(s => s.Job).FirstOrDefaultAsync(s => s.SessionId == sessionId, ct);
        if (session != null)
        {
            var now = DateTime.UtcNow;
            var openWindows = await _db.SessionActivityWindows
                .Where(w => w.SessionId == sessionId && w.WindowEnd == null)
                .ToListAsync(ct);

            double windowSeconds = 0;
            foreach (var w in openWindows)
            {
                w.WindowEnd = now;
                windowSeconds += (now - w.WindowStart).TotalSeconds;
            }

            if (windowSeconds > 0)
            {
                session.AccumulatedActiveSeconds += windowSeconds;
            }
            else if (session.HoldStartTime == null && session.StartTime != default && session.AccumulatedActiveSeconds == 0)
            {
                session.AccumulatedActiveSeconds = Math.Max(0, (now - session.StartTime).TotalSeconds);
            }

            session.Status = SessionStatus.OnHold;
            session.HoldStartTime = now;
            session.HoldReason = remarks;
            session.Remarks = remarks;
            if (session.Job != null)
            {
                session.Job.Status = JobStatus.OnHold;
                session.Job.UpdatedAt = now;
            }
            await _db.SaveChangesAsync(ct);
        }
    }

    public async Task ResumeSessionAsync(long sessionId, CancellationToken ct = default)
    {
        var session = await _db.Sessions.Include(s => s.Job).FirstOrDefaultAsync(s => s.SessionId == sessionId, ct);
        if (session != null)
        {
            var now = DateTime.UtcNow;
            session.Status = SessionStatus.InProgress;
            session.HoldStartTime = null;
            if (session.Job != null)
            {
                session.Job.Status = JobStatus.InProgress;
                session.Job.UpdatedAt = now;
            }

            var openWindows = await _db.SessionActivityWindows
                .Where(w => (w.SessionId == sessionId || w.WorkerId == session.WorkerId) && w.WindowEnd == null)
                .ToListAsync(ct);
            foreach (var w in openWindows)
            {
                w.WindowEnd = now;
            }

            _db.SessionActivityWindows.Add(new SessionActivityWindow
            {
                SessionId = session.SessionId,
                DeviceId = session.TorqueDeviceId ?? session.VernierDeviceId,
                WorkerId = session.WorkerId,
                WindowStart = now
            });

            await _db.SaveChangesAsync(ct);
        }
    }

    public async Task<int> ReleaseEndOfDayHeldJobsAsync(CancellationToken ct = default)
    {
        var nowUtc = DateTime.UtcNow;
        DateTime localNow;
        try
        {
            var tz = TimeZoneInfo.FindSystemTimeZoneById("India Standard Time");
            localNow = TimeZoneInfo.ConvertTimeFromUtc(nowUtc, tz);
        }
        catch
        {
            localNow = nowUtc;
        }

        var todayDate = DateOnly.FromDateTime(localNow);

        var heldSessions = await _db.Sessions
            .Include(s => s.Job)
            .Where(s => s.Status == SessionStatus.OnHold &&
                        s.Job.AssignedWorkerId != null &&
                        s.Job.Status != JobStatus.Completed &&
                        s.Job.Status != JobStatus.Cancelled)
            .ToListAsync(ct);

        int releasedCount = 0;
        foreach (var session in heldSessions)
        {
            var holdStart = session.HoldStartTime ?? session.Job?.UpdatedAt ?? session.StartTime;
            DateTime localHoldStart;
            try
            {
                var tz = TimeZoneInfo.FindSystemTimeZoneById("India Standard Time");
                localHoldStart = TimeZoneInfo.ConvertTimeFromUtc(holdStart, tz);
            }
            catch
            {
                localHoldStart = holdStart;
            }

            var holdStartDate = DateOnly.FromDateTime(localHoldStart);
            bool isHeldTillEndOfDay = holdStartDate < todayDate || (nowUtc - holdStart).TotalHours >= 8.0;

            if (isHeldTillEndOfDay)
            {
                if (session.Job != null)
                {
                    session.Job.AssignedWorkerId = null;
                    session.Job.Status = JobStatus.Pending;
                    session.Job.UpdatedAt = nowUtc;
                }

                session.TorqueDeviceId = null;
                session.VernierDeviceId = null;
                session.Remarks = "Auto-released to open work at end of day.";

                var openWindows = await _db.SessionActivityWindows
                    .Where(w => w.SessionId == session.SessionId && w.WindowEnd == null)
                    .ToListAsync(ct);
                foreach (var w in openWindows)
                {
                    w.WindowEnd = session.HoldStartTime ?? nowUtc;
                }

                releasedCount++;
            }
        }

        var orphanHeldJobs = await _db.Jobs
            .Where(j => j.Status == JobStatus.OnHold &&
                        j.AssignedWorkerId != null &&
                        j.Status != JobStatus.Completed &&
                        j.Status != JobStatus.Cancelled)
            .ToListAsync(ct);

        foreach (var job in orphanHeldJobs)
        {
            if (heldSessions.Any(s => s.JobId == job.JobId)) continue;

            var jobUpdateDate = DateOnly.FromDateTime(job.UpdatedAt ?? job.CreatedAt);
            if (jobUpdateDate < todayDate || (nowUtc - (job.UpdatedAt ?? job.CreatedAt)).TotalHours >= 8.0)
            {
                job.AssignedWorkerId = null;
                job.Status = JobStatus.Pending;
                job.UpdatedAt = nowUtc;
                releasedCount++;
            }
        }

        if (releasedCount > 0)
        {
            await _db.SaveChangesAsync(ct);
        }

        return releasedCount;
    }

    public async Task<bool> ReleaseJobToOpenPoolAsync(int jobId, long? sessionId = null, CancellationToken ct = default)
    {
        var job = await _db.Jobs.FirstOrDefaultAsync(j => j.JobId == jobId, ct);
        if (job == null) return false;

        var now = DateTime.UtcNow;
        job.AssignedWorkerId = null;
        job.Status = JobStatus.Pending;
        job.UpdatedAt = now;

        var sessions = await _db.Sessions
            .Where(s => s.JobId == jobId && (sessionId == null || s.SessionId == sessionId.Value))
            .ToListAsync(ct);

        foreach (var s in sessions)
        {
            if (s.Status == SessionStatus.InProgress)
            {
                s.Status = SessionStatus.OnHold;
                s.HoldStartTime = now;
            }
            s.TorqueDeviceId = null;
            s.VernierDeviceId = null;
            s.Remarks = "Released to open work by operator.";

            var openWindows = await _db.SessionActivityWindows
                .Where(w => w.SessionId == s.SessionId && w.WindowEnd == null)
                .ToListAsync(ct);
            foreach (var w in openWindows)
            {
                w.WindowEnd = now;
                s.AccumulatedActiveSeconds += Math.Max(0, (now - w.WindowStart).TotalSeconds);
            }
        }

        await _db.SaveChangesAsync(ct);
        return true;
    }

    public async Task<ExecutionStateDto> GetExecutionStateAsync(int jobId, string workerId, int? unitNo = null, int? productComponentId = null, CancellationToken ct = default)
    {
        var job = await _db.Jobs
            .Include(j => j.Product)
                .ThenInclude(p => p.Components.OrderBy(c => c.AssemblyOrder))
                    .ThenInclude(c => c.Template)
                        .ThenInclude(t => t.Steps.OrderBy(s => s.SequenceNo))
            .FirstOrDefaultAsync(j => j.JobId == jobId, ct)
            ?? throw new KeyNotFoundException($"Job {jobId} not found.");

        await EnsureJobUnitsExistAsync(job, ct);

        var execWorker = await _db.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Id == workerId, ct);
        var workerScopedStepIds = await GetWorkerScopedStepIdsAsync(job, execWorker, job.Product.Components, ct);
        bool IsStepInScope(TemplateStep s) =>
            job.IsStepAllowed(s.TemplateStepId) &&
            (workerScopedStepIds == null || workerScopedStepIds.Count == 0 || workerScopedStepIds.Contains(s.TemplateStepId));

        // 1. Try to find active in-progress session
        var session = await GetActiveSessionForJobAsync(jobId, workerId, unitNo, productComponentId, ct);

        // 2. If no active session, determine target unit and check if already completed
        if (session == null)
        {
            int checkUnitNo = unitNo ?? 0;
            if (checkUnitNo <= 0)
            {
                var nonCompletedUnits = await _db.JobUnits
                    .Where(u => u.JobId == jobId && (u.Status == UnitAssemblyStatus.InProgress || u.Status == UnitAssemblyStatus.Pending || u.Status == UnitAssemblyStatus.Rework))
                    .OrderBy(u => u.UnitIndex)
                    .ToListAsync(ct);

                JobUnit? nextUnit = null;
                if (workerScopedStepIds != null && workerScopedStepIds.Count > 0 && nonCompletedUnits.Count > 0)
                {
                    var passedByUnit = await _db.SessionResults
                        .Where(r => r.Session.JobId == jobId && r.Result == StepResult.Pass && workerScopedStepIds.Contains(r.StepId))
                        .Select(r => new { r.Session.UnitNo, r.StepId })
                        .ToListAsync(ct);
                    var passedLookup = passedByUnit
                        .GroupBy(r => r.UnitNo)
                        .ToDictionary(g => g.Key, g => g.Select(r => r.StepId).ToHashSet());

                    nextUnit = nonCompletedUnits.FirstOrDefault(u =>
                        u.Status == UnitAssemblyStatus.Rework ||
                        !passedLookup.TryGetValue(u.UnitIndex, out var pSet) ||
                        !workerScopedStepIds.All(sId => pSet.Contains(sId)));
                }
                nextUnit ??= nonCompletedUnits.FirstOrDefault();

                if (nextUnit != null)
                {
                    checkUnitNo = nextUnit.UnitIndex;
                }
                else
                {
                    // All units of this job are completed!
                    var lastUnit = await _db.JobUnits
                        .Where(u => u.JobId == jobId)
                        .OrderByDescending(u => u.UnitIndex)
                        .FirstOrDefaultAsync(ct);

                    checkUnitNo = lastUnit?.UnitIndex ?? 1;
                }
            }

            var unitObj = await _db.JobUnits.FirstOrDefaultAsync(u => u.JobId == jobId && u.UnitIndex == checkUnitNo, ct);
            if (unitObj != null && unitObj.Status == UnitAssemblyStatus.Rework)
            {
                // Unit is flagged for REWORK: do NOT pick up completed sessions!
                session = await StartOrResumeSessionAsync(jobId, workerId, productComponentId, unitNo: checkUnitNo, ct: ct);
                if (session.Status == SessionStatus.Completed)
                {
                    session.Status = SessionStatus.InProgress;
                    session.FinalResult = SmartTorque.Core.Enums.SessionResult.Incomplete;
                    session.CurrentStepSequence = 1;
                    session.ReworkCount = unitObj.ReworkCount;
                    session.EndTime = null;
                    await _db.SaveChangesAsync(ct);
                }
            }
            else if (unitObj != null && unitObj.Status == UnitAssemblyStatus.Completed)
            {
                // Unit is ALREADY COMPLETED and NOT in rework! Return completed session so caller can view/redirect to Summary
                session = await _db.Sessions
                    .Include(s => s.ProductComponent)
                        .ThenInclude(c => c.Template)
                            .ThenInclude(t => t.Steps)
                    .Include(s => s.TorqueDevice)
                    .Include(s => s.VernierDevice)
                    .Where(s => s.JobId == jobId &&
                                s.UnitNo == checkUnitNo &&
                                (productComponentId == null || s.ProductComponentId == productComponentId.Value) &&
                                s.Status == SessionStatus.Completed)
                    .OrderByDescending(s => s.SessionId)
                    .FirstOrDefaultAsync(ct);
            }
            else
            {
                var priorPassedStepIds = await _db.SessionResults
                    .Where(r => r.Session.JobId == jobId &&
                                r.Session.UnitNo == checkUnitNo &&
                                r.Result == StepResult.Pass)
                    .Select(r => r.StepId)
                    .Distinct()
                    .ToListAsync(ct);

                var productSteps = job.Product.Components
                    .Where(c => job.IsTemplateAllowed(c.TemplateId))
                    .SelectMany(c => c.Template.Steps)
                    .Where(IsStepInScope)
                    .Select(s => s.TemplateStepId)
                    .ToList();

                bool isScopeFullyPassed = productSteps.Count > 0 && productSteps.All(sId => priorPassedStepIds.Contains(sId));
                if (isScopeFullyPassed)
                {
                    session = await _db.Sessions
                        .Include(s => s.ProductComponent)
                            .ThenInclude(c => c.Template)
                                .ThenInclude(t => t.Steps)
                        .Include(s => s.TorqueDevice)
                        .Include(s => s.VernierDevice)
                        .Where(s => s.JobId == jobId &&
                                    s.UnitNo == checkUnitNo &&
                                    (productComponentId == null || s.ProductComponentId == productComponentId.Value) &&
                                    s.Status == SessionStatus.Completed)
                        .OrderByDescending(s => s.SessionId)
                        .FirstOrDefaultAsync(ct);
                }
            }
        }

        // 3. Otherwise resume or start session on target unit
        session ??= await StartOrResumeSessionAsync(jobId, workerId, productComponentId, unitNo: unitNo, ct: ct);

        // If current session is for a component whose allowed steps (for this worker/station) have 0 in-scope steps or have all already passed on this unit, advance to the matching component
        var isReworkSession = session.ReworkCount > 0 || await _db.JobUnits.AnyAsync(u => u.JobId == jobId && u.UnitIndex == session.UnitNo && u.Status == UnitAssemblyStatus.Rework, ct);
        if (session.Status != SessionStatus.Completed && !productComponentId.HasValue)
        {
            var priorPassed = await _db.SessionResults
                .Where(r => r.Session.JobId == jobId && r.Session.UnitNo == session.UnitNo && r.Result == StepResult.Pass)
                .Select(r => r.StepId)
                .Distinct()
                .ToListAsync(ct);

            var currentCompSteps = session.ProductComponent.Template.Steps
                .Where(IsStepInScope)
                .ToList();

            bool isCurrentCompOutOfScope = currentCompSteps.Count == 0;
            bool isCurrentCompDone = !isReworkSession && currentCompSteps.Count > 0 && currentCompSteps.All(s => priorPassed.Contains(s.TemplateStepId));
            if (isCurrentCompOutOfScope || isCurrentCompDone)
            {
                var nextComp = job.Product.Components
                    .Where(c => job.IsTemplateAllowed(c.TemplateId))
                    .OrderBy(c => c.AssemblyOrder)
                    .FirstOrDefault(c => c.Template.Steps.Any(s => IsStepInScope(s) && !priorPassed.Contains(s.TemplateStepId)))
                    ?? (isCurrentCompOutOfScope
                        ? job.Product.Components
                            .Where(c => job.IsTemplateAllowed(c.TemplateId))
                            .OrderBy(c => c.AssemblyOrder)
                            .FirstOrDefault(c => c.Template.Steps.Any(IsStepInScope))
                        : null);

                if (nextComp != null && nextComp.ProductComponentId != session.ProductComponentId)
                {
                    // Stay in the same session! Advance ProductComponentId to next panel
                    session.ProductComponentId = nextComp.ProductComponentId;
                    session.ProductComponent = nextComp;
                    var nextSteps = nextComp.Template.Steps
                        .Where(IsStepInScope)
                        .OrderBy(s => s.SequenceNo)
                        .ToList();
                    var firstIncomplete = nextSteps.FirstOrDefault(s => !priorPassed.Contains(s.TemplateStepId)) ?? nextSteps.FirstOrDefault();
                    session.CurrentStepSequence = firstIncomplete?.SequenceNo ?? 1;
                    await _db.SaveChangesAsync(ct);
                }
            }
        }

        // Fetch completed component IDs for this unit:
        // A component is completed on this unit if all its effective scoped steps have passed
        var passedStepIdsOnThisUnit = await _db.SessionResults
            .Where(r => r.Session.JobId == jobId &&
                        r.Session.UnitNo == session.UnitNo &&
                        r.Result == StepResult.Pass)
            .Select(r => r.StepId)
            .Distinct()
            .ToListAsync(ct);

        var completedComponentIds = job.Product.Components
            .Where(c => job.IsTemplateAllowed(c.TemplateId))
            .Where(c =>
            {
                var allowed = c.Template.Steps.Where(IsStepInScope).ToList();
                return allowed.Count > 0 && allowed.All(s => passedStepIdsOnThisUnit.Contains(s.TemplateStepId));
            })
            .Select(c => c.ProductComponentId)
            .Distinct()
            .ToList();

        var currentComponent = job.Product.Components
            .First(c => c.ProductComponentId == session.ProductComponentId);

        var templateSteps = currentComponent.Template.Steps
            .Where(IsStepInScope)
            .OrderBy(s => s.SequenceNo).ToList();

        if (templateSteps.Count > 0 && !templateSteps.Any(s => s.SequenceNo == session.CurrentStepSequence))
        {
            session.CurrentStepSequence = templateSteps[0].SequenceNo;
        }

        // Load all session results for this session
        var sessionResults = await _db.SessionResults
            .Where(r => r.SessionId == session.SessionId)
            .OrderBy(r => r.ReceivedAt)
            .ToListAsync(ct);

        var unitForStepCheck = await _db.JobUnits.AsNoTracking()
            .FirstOrDefaultAsync(u => u.JobId == jobId && u.UnitIndex == session.UnitNo, ct);
        bool isUnitInRework = unitForStepCheck?.Status == UnitAssemblyStatus.Rework;

        var passedStepIdsForUnit = await _db.SessionResults
            .Where(r => r.Session.JobId == jobId &&
                        r.Session.UnitNo == session.UnitNo &&
                        r.Result == StepResult.Pass)
            .Select(r => r.StepId)
            .Distinct()
            .ToListAsync(ct);

        if (!isUnitInRework && templateSteps.Count > 0)
        {
            var curStepObj = templateSteps.FirstOrDefault(s => s.SequenceNo == session.CurrentStepSequence);
            if (curStepObj != null && passedStepIdsForUnit.Contains(curStepObj.TemplateStepId))
            {
                var nextUnpassed = templateSteps.FirstOrDefault(s => !passedStepIdsForUnit.Contains(s.TemplateStepId));
                if (nextUnpassed != null)
                {
                    session.CurrentStepSequence = nextUnpassed.SequenceNo;
                    await _db.SaveChangesAsync(ct);
                }
            }
        }

        var stepDtos = new List<ExecutionStepDto>();
        foreach (var s in templateSteps)
        {
            var attempts = sessionResults.Where(r => r.StepId == s.TemplateStepId).ToList();
            var hasPassed = attempts.Any(r => r.Result == StepResult.Pass) ||
                            (!isUnitInRework && passedStepIdsForUnit.Contains(s.TemplateStepId));
            var isCurrent = s.SequenceNo == session.CurrentStepSequence;
            var (lower, upper) = _evaluator.ComputeBand(s.Target, s.ToleranceMinus, s.TolerancePlus, s.ToleranceMode);

            stepDtos.Add(new ExecutionStepDto(
                StepId: s.TemplateStepId,
                SequenceNo: s.SequenceNo,
                Label: s.Label,
                Instrument: s.Instrument,
                Target: s.Target,
                ToleranceMinus: s.ToleranceMinus,
                TolerancePlus: s.TolerancePlus,
                ToleranceMode: s.ToleranceMode,
                LowerLimit: lower,
                UpperLimit: upper,
                MaxRetries: s.MaxRetries,
                MarkerX: s.MarkerX,
                MarkerY: s.MarkerY,
                MarkerX2: s.MarkerX2,
                MarkerY2: s.MarkerY2,
                MarkerSize: s.MarkerSize,
                IsCompleted: hasPassed,
                IsCurrent: isCurrent,
                AttemptCount: attempts.Count,
                Attempts: attempts
            ));
        }

        var currentStepDto = stepDtos.FirstOrDefault(s => s.IsCurrent)
            ?? stepDtos.FirstOrDefault(s => !s.IsCompleted)
            ?? stepDtos.LastOrDefault();

        // In Mixed templates, auto-focus the first uncompleted step matching the session's active tool
        bool isMixedTemplateSteps = stepDtos.Any(s => s.Instrument == InstrumentType.Torque)
            && stepDtos.Any(s => s.Instrument == InstrumentType.Vernier);
        if (isMixedTemplateSteps)
        {
            InstrumentType? preferredInst = (session.TorqueDeviceId.HasValue && !session.VernierDeviceId.HasValue)
                ? InstrumentType.Torque
                : ((!session.TorqueDeviceId.HasValue && session.VernierDeviceId.HasValue) ? InstrumentType.Vernier : null);

            if (preferredInst.HasValue && (currentStepDto == null || currentStepDto.IsCompleted || currentStepDto.Instrument != preferredInst.Value))
            {
                var matchedStep = stepDtos.FirstOrDefault(s => s.Instrument == preferredInst.Value && !s.IsCompleted);
                if (matchedStep != null)
                {
                    stepDtos = stepDtos
                        .Select(s => s with { IsCurrent = (s.StepId == matchedStep.StepId) })
                        .ToList();
                    currentStepDto = stepDtos.First(s => s.StepId == matchedStep.StepId);
                }
            }
        }

        if (currentStepDto != null && session.CurrentStepSequence != currentStepDto.SequenceNo)
        {
            session.CurrentStepSequence = currentStepDto.SequenceNo;
            await _db.SaveChangesAsync(ct);
        }

        var scopedComponents = job.Product.Components
            .Where(c => (job.IsTemplateAllowed(c.TemplateId) && c.Template.Steps.Any(IsStepInScope)) ||
                        c.ProductComponentId == currentComponent.ProductComponentId)
            .OrderBy(c => c.AssemblyOrder)
            .ToList();
        if (scopedComponents.Count == 0)
        {
            scopedComponents = job.Product.Components
                .Where(c => job.IsTemplateAllowed(c.TemplateId))
                .OrderBy(c => c.AssemblyOrder)
                .ToList();
        }
        if (scopedComponents.Count == 0) scopedComponents = job.Product.Components.OrderBy(c => c.AssemblyOrder).ToList();

        var componentDtos = scopedComponents.Select(c => new ExecutionComponentDto(
            ProductComponentId: c.ProductComponentId,
            ComponentName: c.ComponentName,
            AssemblyOrder: c.AssemblyOrder,
            Quantity: c.Quantity,
            TemplateId: c.TemplateId,
            TemplateCode: c.Template.TemplateCode,
            TemplateName: c.Template.Name,
            ImagePath: c.Template.ImagePath,
            TemplateMode: c.Template.Mode,
            StepCount: c.Template.Steps.Count(IsStepInScope),
            IsCompletedForCurrentUnit: completedComponentIds.Contains(c.ProductComponentId),
            IsCurrent: c.ProductComponentId == currentComponent.ProductComponentId
        )).ToList();

        var torqueDev = session.TorqueDeviceId.HasValue
            ? await _db.Devices.FirstOrDefaultAsync(d => d.DeviceId == session.TorqueDeviceId.Value, ct)
            : null;

        var vernierDev = session.VernierDeviceId.HasValue
            ? await _db.Devices.FirstOrDefaultAsync(d => d.DeviceId == session.VernierDeviceId.Value, ct)
            : null;

        var jobUnits = await GetJobUnitsAsync(job.JobId, ct);
        var currentUnit = jobUnits.FirstOrDefault(u => u.UnitIndex == session.UnitNo);

        var passingStepResults = await _db.SessionResults
            .Where(r => r.Session.JobId == job.JobId && r.Result == StepResult.Pass)
            .Select(r => new { r.Session.UnitNo, r.StepId })
            .ToListAsync(ct);

        var passingStepIdsByUnit = passingStepResults
            .GroupBy(r => r.UnitNo)
            .ToDictionary(g => g.Key, g => g.Select(r => r.StepId).Distinct().ToList());

        var allJobScopedStepIds = job.Product.Components
            .Where(c => job.IsTemplateAllowed(c.TemplateId) && c.Template != null && c.Template.Steps != null)
            .SelectMany(c => c.Template.Steps)
            .Where(IsStepInScope)
            .Select(s => s.TemplateStepId)
            .Distinct()
            .ToList();

        var unitDtos = jobUnits.Select(u =>
        {
            var passedOnThisUnit = passingStepIdsByUnit.TryGetValue(u.UnitIndex, out var pIds) ? pIds : new List<int>();
            bool isScopeFinished = allJobScopedStepIds.Count > 0 && allJobScopedStepIds.All(sId => passedOnThisUnit.Contains(sId));
            var effectiveStatus = isScopeFinished ? UnitAssemblyStatus.Completed : u.Status;

            return new ExecutionUnitDto(
                u.UnitIndex,
                u.TokenNo,
                effectiveStatus,
                u.UnitIndex == session.UnitNo,
                u.ReworkCount,
                u.LatestReworkReason,
                u.ProductSerial
            );
        }).ToList();

        double activeSeconds = session.AccumulatedActiveSeconds;
        if (session.Status == SessionStatus.InProgress)
        {
            var openWindow = await _db.SessionActivityWindows
                .Where(w => w.SessionId == session.SessionId && w.WindowEnd == null)
                .OrderByDescending(w => w.WindowStart)
                .FirstOrDefaultAsync(ct);

            if (openWindow != null)
            {
                activeSeconds += Math.Max(0, (DateTime.UtcNow - openWindow.WindowStart).TotalSeconds);
            }
            else if (session.StartTime != default && activeSeconds == 0)
            {
                activeSeconds = Math.Max(0, (DateTime.UtcNow - session.StartTime).TotalSeconds);
            }
        }

        return new ExecutionStateDto(
            JobId: job.JobId,
            JobNo: job.JobNo,
            Priority: job.Priority,
            Status: job.Status,
            Quantity: job.Quantity,
            QuantityCompleted: job.QuantityCompleted,
            DueDate: job.DueDate,
            ProductId: job.ProductId,
            ProductCode: job.Product.ProductCode,
            ProductName: job.Product.ProductName,
            ProductDescription: job.Product.Description,
            SessionId: session.SessionId,
            UnitNo: session.UnitNo,
            ComponentInstanceNo: session.ComponentInstanceNo,
            SessionStatus: session.Status,
            SessionFinalResult: session.FinalResult,
            CurrentStepSequence: session.CurrentStepSequence,
            CurrentComponent: componentDtos.First(c => c.ProductComponentId == currentComponent.ProductComponentId),
            Components: componentDtos,
            Steps: stepDtos,
            CurrentStep: currentStepDto,
            TorqueDeviceName: torqueDev?.Name,
            VernierDeviceName: vernierDev?.Name,
            TorqueDeviceTransmitterId: torqueDev?.TransmitterId,
            VernierDeviceTransmitterId: vernierDev?.TransmitterId,
            UnitTokenNo: currentUnit?.TokenNo ?? $"UNIT-{session.UnitNo}",
            Units: unitDtos,
            ScopeType: job.ScopeType,
            ScopeSummary: job.ScopeSummary,
            SalesOrder: job.SalesOrder,
            PONo: job.PONo,
            ProductSerial: currentUnit?.ProductSerial ?? job.ProductSerial,
            AccumulatedActiveSeconds: Math.Round(activeSeconds, 1),
            IsOnHold: session.Status == SessionStatus.OnHold,
            HoldReason: session.HoldReason ?? session.Remarks
        );
    }

    private static string FormatOperatorDisplay(ApplicationUser? worker)
    {
        var name = worker?.FullName ?? "Assembly Operator";
        var emp = !string.IsNullOrEmpty(worker?.EmployeeNo) ? $" ({worker.EmployeeNo})" : "";
        return $"{name}{emp}";
    }

    private static string FormatWorkerLineAndStation(Job? job, ApplicationUser? worker)
    {
        bool isDeptMode = (worker?.CurrentAssemblyLineId == null && worker?.WorkStationId == null)
            || (job?.ScopeSummary?.Contains("Department Mode", StringComparison.OrdinalIgnoreCase) == true)
            || (job?.AssemblyLine == null && worker?.CurrentAssemblyLine == null && worker?.WorkStation == null);
        if (isDeptMode) return "Dept Mode";
        if (worker?.WorkStation != null)
        {
            var ws = worker.WorkStation;
            var wsLine = ws.AssemblyLine?.AssemblyName ?? worker.CurrentAssemblyLine?.AssemblyName ?? job?.AssemblyLine?.AssemblyName ?? "Assembly Line";
            var wsName = !string.IsNullOrWhiteSpace(ws.StationName) ? ws.StationName : ws.StationCode;
            return $"{wsLine} / {wsName}";
        }
        if (worker?.CurrentAssemblyLine != null || job?.AssemblyLine != null)
        {
            return worker?.CurrentAssemblyLine?.AssemblyName ?? job?.AssemblyLine?.AssemblyName ?? "Assembly Line";
        }
        return "Dept Mode";
    }

    private async Task<HashSet<int>?> GetWorkerScopedStepIdsAsync(
        Job job,
        ApplicationUser? worker,
        IEnumerable<ProductComponent> components,
        CancellationToken ct)
    {
        if (worker?.CurrentAssemblyLineId == null) return null;

        var lineId = worker.CurrentAssemblyLineId.Value;
        ProductAssemblyMapping? mapping = null;
        if (worker.WorkStationId.HasValue)
        {
            mapping = await _db.ProductAssemblyMappings
                .AsNoTracking()
                .FirstOrDefaultAsync(m => m.ProductId == job.ProductId && m.AssemblyLineId == lineId && m.WorkStationId == worker.WorkStationId.Value, ct);
        }
        mapping ??= await _db.ProductAssemblyMappings
            .AsNoTracking()
            .FirstOrDefaultAsync(m => m.ProductId == job.ProductId && m.AssemblyLineId == lineId && m.WorkStationId == null, ct);

        if (mapping == null) return null;

        var mapTemplates = string.IsNullOrWhiteSpace(mapping.AllowedTemplateIds)
            ? new HashSet<int>()
            : mapping.AllowedTemplateIds.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).Select(int.Parse).ToHashSet();
        var mapSteps = string.IsNullOrWhiteSpace(mapping.AllowedStepIds)
            ? new HashSet<int>()
            : mapping.AllowedStepIds.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).Select(int.Parse).ToHashSet();

        return components
            .Where(c => job.IsTemplateAllowed(c.TemplateId) && (mapTemplates.Count == 0 || mapTemplates.Contains(c.TemplateId)))
            .SelectMany(c => c.Template?.Steps ?? Enumerable.Empty<TemplateStep>())
            .Where(s => job.IsStepAllowed(s.TemplateStepId) && (mapSteps.Count == 0 || mapSteps.Contains(s.TemplateStepId)))
            .Select(s => s.TemplateStepId)
            .ToHashSet();
    }

    public async Task<ReadingEvaluationResult> ProcessReadingAsync(ProcessReadingCommand command, CancellationToken ct = default)
    {
        Session? session = null;

        if (command.SessionId.HasValue)
        {
            session = await _db.Sessions
                .Include(s => s.Job)
                    .ThenInclude(j => j.AssemblyLine)
                .Include(s => s.Job)
                    .ThenInclude(j => j.Product)
                        .ThenInclude(p => p.Components)
                            .ThenInclude(c => c.Template)
                                .ThenInclude(t => t.Steps)
                .Include(s => s.ProductComponent)
                    .ThenInclude(c => c.Template)
                        .ThenInclude(t => t.Steps.OrderBy(st => st.SequenceNo))
                .FirstOrDefaultAsync(s => s.SessionId == command.SessionId.Value, ct);
        }
        else if (command.DeviceId.HasValue)
        {
            // Find active in-progress session referencing this device
            session = await _db.Sessions
                .Include(s => s.Job)
                    .ThenInclude(j => j.AssemblyLine)
                .Include(s => s.Job)
                    .ThenInclude(j => j.Product)
                        .ThenInclude(p => p.Components)
                            .ThenInclude(c => c.Template)
                                .ThenInclude(t => t.Steps)
                .Include(s => s.ProductComponent)
                    .ThenInclude(c => c.Template)
                        .ThenInclude(t => t.Steps.OrderBy(st => st.SequenceNo))
                .OrderByDescending(s => s.StartTime)
                .ThenByDescending(s => s.SessionId)
                .FirstOrDefaultAsync(s => s.Status == SessionStatus.InProgress &&
                                         (s.TorqueDeviceId == command.DeviceId.Value || s.VernierDeviceId == command.DeviceId.Value), ct);
        }

        if (session == null)
        {
            // Fallback: active session on an active in-progress job
            session = await _db.Sessions
                .Include(s => s.Job)
                    .ThenInclude(j => j.AssemblyLine)
                .Include(s => s.Job)
                    .ThenInclude(j => j.Product)
                        .ThenInclude(p => p.Components)
                            .ThenInclude(c => c.Template)
                                .ThenInclude(t => t.Steps)
                .Include(s => s.ProductComponent)
                    .ThenInclude(c => c.Template)
                        .ThenInclude(t => t.Steps.OrderBy(st => st.SequenceNo))
                .OrderByDescending(s => s.StartTime)
                .ThenByDescending(s => s.SessionId)
                .FirstOrDefaultAsync(s => s.Status == SessionStatus.InProgress &&
                                          s.Job.Status == JobStatus.InProgress, ct);
        }

        if (session == null)
        {
            return new ReadingEvaluationResult(
                Success: false,
                ErrorMessage: "No active in-progress session found for this reading.",
                ResultId: 0,
                SessionId: 0,
                StepId: 0,
                StepSequence: 0,
                StepLabel: string.Empty,
                ActualValue: command.Value,
                TargetValue: 0,
                LowerLimit: 0,
                UpperLimit: 0,
                Result: StepResult.Fail,
                AttemptNo: 0,
                MaxRetries: 0,
                IsExceededRetries: false,
                IsStepPassed: false,
                IsSessionCompleted: false,
                IsUnitCompleted: false,
                IsJobCompleted: false,
                NextStepSequence: null,
                QuantityCompleted: 0,
                TotalQuantity: 0
            );
        }

        if (session.Status == SessionStatus.OnHold)
        {
            return new ReadingEvaluationResult(
                Success: false,
                ErrorMessage: "Job is currently ON HOLD. Please click 'Resume Job' before taking measurements.",
                ResultId: 0,
                SessionId: session.SessionId,
                StepId: 0,
                StepSequence: 0,
                StepLabel: string.Empty,
                ActualValue: command.Value,
                TargetValue: 0,
                LowerLimit: 0,
                UpperLimit: 0,
                Result: StepResult.Fail,
                AttemptNo: 0,
                MaxRetries: 0,
                IsExceededRetries: false,
                IsStepPassed: false,
                IsSessionCompleted: false,
                IsUnitCompleted: false,
                IsJobCompleted: false,
                NextStepSequence: null,
                QuantityCompleted: session.Job?.QuantityCompleted ?? 0,
                TotalQuantity: session.Job?.Quantity ?? 0
            );
        }

        // Deduplication disabled: every measurement is evaluated and recorded

        var effectiveOperatorId = !string.IsNullOrWhiteSpace(command.OperatorWorkerId)
            ? command.OperatorWorkerId
            : session.WorkerId;
        var procWorker = await _db.Users
            .AsNoTracking()
            .Include(u => u.CurrentAssemblyLine)
            .Include(u => u.WorkStation!)
                .ThenInclude(ws => ws!.AssemblyLine)
            .FirstOrDefaultAsync(u => u.Id == effectiveOperatorId, ct);
        var procScopedStepIds = await GetWorkerScopedStepIdsAsync(
            session.Job,
            procWorker,
            session.Job.Product?.Components ?? Enumerable.Empty<ProductComponent>(),
            ct);

        var steps = session.ProductComponent.Template.Steps
            .Where(s => session.Job.IsStepAllowed(s.TemplateStepId) &&
                        (procScopedStepIds == null || procScopedStepIds.Count == 0 || procScopedStepIds.Contains(s.TemplateStepId)))
            .OrderBy(s => s.SequenceNo).ToList();
        var currentStep = steps.FirstOrDefault(s => s.SequenceNo == session.CurrentStepSequence)
            ?? steps.FirstOrDefault();

        bool isMixedSteps = steps.Any(s => s.Instrument == InstrumentType.Torque)
            && steps.Any(s => s.Instrument == InstrumentType.Vernier);

        HashSet<int> sessionCompletedStepIds = new HashSet<int>();
        if (isMixedSteps)
        {
            var completedIds = await _db.SessionResults
                .Where(r => r.SessionId == session.SessionId && r.Result == StepResult.Pass)
                .Select(r => r.StepId)
                .Distinct()
                .ToListAsync(ct);
            sessionCompletedStepIds = completedIds.ToHashSet();

            if (currentStep != null && currentStep.Instrument != command.InstrumentType)
            {
                var matchingStep = steps.FirstOrDefault(s =>
                    s.Instrument == command.InstrumentType &&
                    !sessionCompletedStepIds.Contains(s.TemplateStepId));

                if (matchingStep != null)
                {
                    currentStep = matchingStep;
                    session.CurrentStepSequence = matchingStep.SequenceNo;
                }
                else
                {
                    var switchMsg = command.InstrumentType == InstrumentType.Torque
                        ? "All Torque steps are completed! Please pair or select a Vernier Caliper to complete the remaining Vernier step(s)."
                        : "All Vernier steps are completed! Please pair or select a Torque Wrench to complete the remaining Torque step(s).";

                    var (curLower, curUpper) = _evaluator.ComputeBand(currentStep.Target, currentStep.ToleranceMinus, currentStep.TolerancePlus, currentStep.ToleranceMode);
                    return new ReadingEvaluationResult(
                        Success: false,
                        ErrorMessage: switchMsg,
                        ResultId: 0,
                        SessionId: session.SessionId,
                        StepId: currentStep.TemplateStepId,
                        StepSequence: currentStep.SequenceNo,
                        StepLabel: currentStep.Label,
                        ActualValue: command.Value,
                        TargetValue: currentStep.Target,
                        LowerLimit: curLower,
                        UpperLimit: curUpper,
                        Result: StepResult.Fail,
                        AttemptNo: 0,
                        MaxRetries: currentStep.MaxRetries,
                        IsExceededRetries: false,
                        IsStepPassed: false,
                        IsSessionCompleted: false,
                        IsUnitCompleted: false,
                        IsJobCompleted: false,
                        NextStepSequence: session.CurrentStepSequence,
                        QuantityCompleted: session.Job.QuantityCompleted,
                        TotalQuantity: session.Job.Quantity
                    );
                }
            }
        }

        if (currentStep == null)
        {
            return new ReadingEvaluationResult(
                Success: false,
                ErrorMessage: "Template contains no measurement steps.",
                ResultId: 0,
                SessionId: session.SessionId,
                StepId: 0,
                StepSequence: 0,
                StepLabel: string.Empty,
                ActualValue: command.Value,
                TargetValue: 0,
                LowerLimit: 0,
                UpperLimit: 0,
                Result: StepResult.Fail,
                AttemptNo: 0,
                MaxRetries: 0,
                IsExceededRetries: false,
                IsStepPassed: false,
                IsSessionCompleted: false,
                IsUnitCompleted: false,
                IsJobCompleted: false,
                NextStepSequence: null,
                QuantityCompleted: session.Job.QuantityCompleted,
                TotalQuantity: session.Job.Quantity
            );
        }

        var (lower, upper) = _evaluator.ComputeBand(currentStep.Target, currentStep.ToleranceMinus, currentStep.TolerancePlus, currentStep.ToleranceMode);

        if (session.Status == SessionStatus.Completed)
        {
            return new ReadingEvaluationResult(
                Success: true,
                ErrorMessage: null,
                ResultId: 0,
                SessionId: session.SessionId,
                StepId: currentStep.TemplateStepId,
                StepSequence: currentStep.SequenceNo,
                StepLabel: currentStep.Label,
                ActualValue: command.Value,
                TargetValue: currentStep.Target,
                LowerLimit: lower,
                UpperLimit: upper,
                Result: StepResult.Pass,
                AttemptNo: 1,
                MaxRetries: currentStep.MaxRetries,
                IsExceededRetries: false,
                IsStepPassed: true,
                IsSessionCompleted: true,
                IsUnitCompleted: true,
                IsJobCompleted: session.Job.Status == JobStatus.Completed,
                NextStepSequence: null,
                QuantityCompleted: session.Job.QuantityCompleted,
                TotalQuantity: session.Job.Quantity
            );
        }

        if (command.DeviceSeq.HasValue && command.DeviceSeq.Value > 0)
        {
            var retryCutoff = DateTime.UtcNow.AddSeconds(-2);
            var existingDuplicate = await _db.SessionResults
                .Include(r => r.Step)
                .FirstOrDefaultAsync(r => r.SessionId == session.SessionId &&
                                         r.StepId == currentStep.TemplateStepId &&
                                         r.DeviceSeq == command.DeviceSeq.Value &&
                                         r.ActualValue == command.Value &&
                                         r.ReceivedAt >= retryCutoff, ct);
            if (existingDuplicate != null)
            {
                var isStepPassed = existingDuplicate.Result == StepResult.Pass;
                var isSessionComp = session.Status == SessionStatus.Completed;
                var isUnitComp = session.Status == SessionStatus.Completed;
                var isJobComp = session.Job.Status == JobStatus.Completed;

                return new ReadingEvaluationResult(
                    Success: true,
                    ErrorMessage: null,
                    ResultId: existingDuplicate.ResultId,
                    SessionId: session.SessionId,
                    StepId: existingDuplicate.StepId,
                    StepSequence: existingDuplicate.Step?.SequenceNo ?? session.CurrentStepSequence,
                    StepLabel: existingDuplicate.Step?.Label ?? string.Empty,
                    ActualValue: existingDuplicate.ActualValue,
                    TargetValue: existingDuplicate.TargetValue,
                    LowerLimit: existingDuplicate.LowerLimit,
                    UpperLimit: existingDuplicate.UpperLimit,
                    Result: existingDuplicate.Result,
                    AttemptNo: existingDuplicate.AttemptNo,
                    MaxRetries: existingDuplicate.Step?.MaxRetries ?? 0,
                    IsExceededRetries: false,
                    IsStepPassed: isStepPassed,
                    IsSessionCompleted: isSessionComp,
                    IsUnitCompleted: isUnitComp,
                    IsJobCompleted: isJobComp,
                    NextStepSequence: session.CurrentStepSequence,
                    QuantityCompleted: session.Job.QuantityCompleted,
                    TotalQuantity: session.Job.Quantity
                );
            }
        }

        bool isDevOrUniversal = (command.TransmitterId != null && command.TransmitterId.StartsWith("SIM-UNIVERSAL", StringComparison.OrdinalIgnoreCase));
        if (!isDevOrUniversal)
        {
            string? mismatchError = null;
            if (command.InstrumentType != currentStep.Instrument)
            {
                mismatchError = $"Tool mismatch: {command.InstrumentType} reading rejected — '{currentStep.Label}' requires a {currentStep.Instrument}.";
            }
            else if (command.DeviceId.HasValue && command.DeviceId.Value > 0)
            {
                var explicitDevice = await _db.Devices.AsNoTracking().FirstOrDefaultAsync(d => d.DeviceId == command.DeviceId.Value, ct);
                if (explicitDevice != null && explicitDevice.InstrumentType != currentStep.Instrument)
                {
                    mismatchError = $"Tool mismatch: '{explicitDevice.Name}' ({explicitDevice.InstrumentType}) cannot be used for '{currentStep.Label}' which requires a {currentStep.Instrument}.";
                }
            }

            if (mismatchError == null && !string.IsNullOrWhiteSpace(command.TransmitterId))
            {
                var rawTx = command.TransmitterId.Trim();
                var txDevice = await _db.Devices.AsNoTracking().FirstOrDefaultAsync(d =>
                    d.TransmitterId == rawTx || d.Name == rawTx || (d.BleUuid != null && d.BleUuid == rawTx), ct);
                if (txDevice != null && txDevice.InstrumentType != currentStep.Instrument)
                {
                    mismatchError = $"Tool mismatch: '{txDevice.Name}' ({txDevice.InstrumentType}) cannot be used for '{currentStep.Label}' which requires a {currentStep.Instrument}.";
                }
            }

            if (mismatchError != null)
            {
                var attemptsCount = await _db.SessionResults
                    .CountAsync(r => r.SessionId == session.SessionId && r.StepId == currentStep.TemplateStepId, ct);

                return new ReadingEvaluationResult(
                    Success: false,
                    ErrorMessage: mismatchError,
                    ResultId: 0,
                    SessionId: session.SessionId,
                    StepId: currentStep.TemplateStepId,
                    StepSequence: currentStep.SequenceNo,
                    StepLabel: currentStep.Label,
                    ActualValue: command.Value,
                    TargetValue: currentStep.Target,
                    LowerLimit: lower,
                    UpperLimit: upper,
                    Result: StepResult.Fail,
                    AttemptNo: attemptsCount,
                    MaxRetries: currentStep.MaxRetries,
                    IsExceededRetries: false,
                    IsStepPassed: false,
                    IsSessionCompleted: false,
                    IsUnitCompleted: false,
                    IsJobCompleted: false,
                    NextStepSequence: session.CurrentStepSequence,
                    QuantityCompleted: session.Job.QuantityCompleted,
                    TotalQuantity: session.Job.Quantity
                );
            }
        }

        bool isPass;
        StepResult stepResult;

        if (command.ForceFail)
        {
            isPass = false;
            stepResult = StepResult.Fail;
        }
        else
        {
            isPass = _evaluator.IsInBand(command.Value, currentStep.Target, currentStep.ToleranceMinus, currentStep.TolerancePlus, currentStep.ToleranceMode);
            stepResult = isPass ? StepResult.Pass : StepResult.Fail;
        }

        var existingAttemptsCount = await _db.SessionResults
            .CountAsync(r => r.SessionId == session.SessionId && r.StepId == currentStep.TemplateStepId, ct);
        var attemptNo = existingAttemptsCount + 1;

        var effectiveCapturedAt = (command.CapturedAt.HasValue &&
                                   command.CapturedAt.Value.Year >= 2020 &&
                                   command.CapturedAt.Value <= DateTime.UtcNow.AddMinutes(5))
            ? (command.CapturedAt.Value.Kind == DateTimeKind.Utc ? command.CapturedAt.Value : command.CapturedAt.Value.ToUniversalTime())
            : DateTime.UtcNow;

        int? effectiveDeviceId = command.DeviceId;
        if (effectiveDeviceId.HasValue && effectiveDeviceId.Value > 0)
        {
            var explicitDev = await _db.Devices.AsNoTracking().FirstOrDefaultAsync(d => d.DeviceId == effectiveDeviceId.Value, ct);
            if (explicitDev == null || explicitDev.InstrumentType != command.InstrumentType)
            {
                effectiveDeviceId = null;
            }
        }
        else
        {
            effectiveDeviceId = null;
        }

        // Auto-resolve or register Bluetooth / external tool if DeviceId is null or transmitter provided
        if (!string.IsNullOrWhiteSpace(command.TransmitterId))
        {
            var rawTransmitter = command.TransmitterId.Trim();
            var dev = await _db.Devices.FirstOrDefaultAsync(d =>
                d.InstrumentType == command.InstrumentType && (
                    d.TransmitterId == rawTransmitter ||
                    d.Name == rawTransmitter ||
                    (d.BleUuid != null && d.BleUuid == rawTransmitter)), ct);

            if (dev == null && rawTransmitter.Length >= 4)
            {
                // Try substring matching (e.g., "704620P" within "CEM3-G-BT_704620P_BLE" or vice versa)
                dev = await _db.Devices.FirstOrDefaultAsync(d =>
                    d.InstrumentType == command.InstrumentType && (
                        d.TransmitterId.Contains(rawTransmitter) ||
                        rawTransmitter.Contains(d.TransmitterId) ||
                        d.Name.Contains(rawTransmitter) ||
                        rawTransmitter.Contains(d.Name)), ct);
            }

            if (dev == null)
            {
                var existingSameTx = await _db.Devices.FirstOrDefaultAsync(d => d.TransmitterId == rawTransmitter, ct);
                if (existingSameTx != null)
                {
                    dev = existingSameTx;
                }
                else
                {
                    // Auto-register this Bluetooth or hardware tool so it becomes a first-class Device in reports
                    dev = new Core.Entities.Device
                    {
                        TransmitterId = rawTransmitter,
                        Name = rawTransmitter,
                        InstrumentType = command.InstrumentType,
                        DepartmentId = session.Job.Product?.DepartmentId ?? session.Job.AssemblyLine?.DepartmentId,
                        Location = "Station 1",
                        FirmwareVersion = "BLE-GATT-1.0",
                        ApiKeyHash = string.Empty,
                        LastSeenAt = DateTime.UtcNow,
                        CalibrationDue = DateOnly.FromDateTime(DateTime.UtcNow.AddYears(1)),
                        IsActive = true,
                        CreatedAt = DateTime.UtcNow,
                        IsBluetoothDevice = true,
                        LastSeenSeq = command.DeviceSeq ?? 0
                    };
                    _db.Devices.Add(dev);
                    await _db.SaveChangesAsync(ct);
                }
            }

            effectiveDeviceId = dev.DeviceId;
        }

        if (!effectiveDeviceId.HasValue)
        {
            if (command.InstrumentType == InstrumentType.Torque && session.TorqueDeviceId.HasValue)
                effectiveDeviceId = session.TorqueDeviceId.Value;
            else if (command.InstrumentType == InstrumentType.Vernier && session.VernierDeviceId.HasValue)
                effectiveDeviceId = session.VernierDeviceId.Value;
        }

        long? effectiveDeviceSeq = command.DeviceSeq;
        if (effectiveDeviceId.HasValue && effectiveDeviceSeq.HasValue)
        {
            bool seqExists = await _db.SessionResults.AnyAsync(
                r => r.DeviceId == effectiveDeviceId.Value && r.DeviceSeq == effectiveDeviceSeq.Value, ct);
            if (seqExists)
            {
                var maxSeq = await _db.SessionResults
                    .Where(r => r.DeviceId == effectiveDeviceId.Value && r.DeviceSeq != null)
                    .MaxAsync(r => (long?)r.DeviceSeq, ct) ?? 0;
                effectiveDeviceSeq = maxSeq + 1;
            }
        }

        var recordedOperator = FormatOperatorDisplay(procWorker);
        var recordedLineStation = FormatWorkerLineAndStation(session.Job, procWorker);

        var resultRecord = new Core.Entities.SessionResult
        {
            SessionId = session.SessionId,
            StepId = currentStep.TemplateStepId,
            InstrumentType = command.InstrumentType,
            DeviceId = effectiveDeviceId,
            AttemptNo = attemptNo,
            TargetValue = currentStep.Target,
            TolerancePlus = currentStep.TolerancePlus,
            ToleranceMinus = currentStep.ToleranceMinus,
            ToleranceMode = currentStep.ToleranceMode,
            LowerLimit = lower,
            UpperLimit = upper,
            ActualValue = command.Value,
            Result = stepResult,
            IsManualEntry = command.IsManualEntry,
            ManualApprovedBy = command.ManualApprovedBy,
            ReasonCode = command.ForceFail ? (command.ReasonCode ?? "OPERATOR_FORCE_FAIL") : command.ReasonCode,
            DeviceSeq = effectiveDeviceSeq,
            CapturedAt = effectiveCapturedAt,
            ReceivedAt = DateTime.UtcNow,
            RecordedByWorkerId = procWorker?.Id ?? effectiveOperatorId,
            RecordedOperator = recordedOperator,
            RecordedLineAndStation = recordedLineStation
        };

        _db.SessionResults.Add(resultRecord);

        if (effectiveDeviceId.HasValue)
        {
            if (command.InstrumentType == InstrumentType.Torque)
            {
                if (!session.TorqueDeviceId.HasValue || (!string.IsNullOrWhiteSpace(command.TransmitterId) && session.TorqueDeviceId != effectiveDeviceId))
                {
                    session.TorqueDeviceId = effectiveDeviceId;
                }
            }
            else if (command.InstrumentType == InstrumentType.Vernier)
            {
                if (!session.VernierDeviceId.HasValue || (!string.IsNullOrWhiteSpace(command.TransmitterId) && session.VernierDeviceId != effectiveDeviceId))
                {
                    session.VernierDeviceId = effectiveDeviceId;
                }
            }
        }

        bool isSessionCompleted = false;
        bool isUnitCompleted = false;
        bool isJobCompleted = false;
        int? nextStepSequence = session.CurrentStepSequence;
        int? nextProductComponentId = null;
        bool isExceededRetries = false; // Unlimited retries supported

        if (isPass || command.ForceFail)
        {
            SmartTorque.Core.Entities.TemplateStep? nextStep;
            if (isMixedSteps)
            {
                sessionCompletedStepIds.Add(currentStep.TemplateStepId);
                nextStep = steps.FirstOrDefault(s => s.Instrument == currentStep.Instrument && s.SequenceNo > currentStep.SequenceNo && !sessionCompletedStepIds.Contains(s.TemplateStepId))
                    ?? steps.FirstOrDefault(s => s.Instrument == currentStep.Instrument && !sessionCompletedStepIds.Contains(s.TemplateStepId))
                    ?? steps.FirstOrDefault(s => !sessionCompletedStepIds.Contains(s.TemplateStepId));
            }
            else
            {
                nextStep = steps.FirstOrDefault(s => s.SequenceNo > currentStep.SequenceNo);
            }
            if (nextStep != null)
            {
                session.CurrentStepSequence = nextStep.SequenceNo;
                nextStepSequence = nextStep.SequenceNo;
            }
            else
            {
                // Current panel/component steps finished!
                // Check if other components in this job scope have unfinished steps on this unit
                var product = session.Job.Product ?? await _db.Products
                    .Include(p => p.Components)
                        .ThenInclude(c => c.Template)
                            .ThenInclude(t => t.Steps)
                    .FirstOrDefaultAsync(p => p.ProductId == session.Job.ProductId, ct);

                var scopedComps = product?.Components
                    .Where(c => session.Job.IsTemplateAllowed(c.TemplateId))
                    .OrderBy(c => c.AssemblyOrder)
                    .ToList() ?? new List<SmartTorque.Core.Entities.ProductComponent>();

                var passedStepIdsOnUnit = await _db.SessionResults
                    .Where(r => r.Session.JobId == session.JobId &&
                                r.Session.UnitNo == session.UnitNo &&
                                r.Result == StepResult.Pass)
                    .Select(r => r.StepId)
                    .Distinct()
                    .ToListAsync(ct);

                if (isPass && !passedStepIdsOnUnit.Contains(currentStep.TemplateStepId))
                {
                    passedStepIdsOnUnit.Add(currentStep.TemplateStepId);
                }

                var sessionWorker = await _db.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Id == session.WorkerId, ct);
                var workerScopedStepIds = await GetWorkerScopedStepIdsAsync(session.Job, sessionWorker, scopedComps, ct);

                // Check if another component in the worker's/job's scope has unfinished allowed steps
                var nextIncompleteComp = scopedComps.FirstOrDefault(c =>
                    c.ProductComponentId != session.ProductComponentId &&
                    c.Template?.Steps != null &&
                    c.Template.Steps.Any(s =>
                        session.Job.IsStepAllowed(s.TemplateStepId) &&
                        (workerScopedStepIds == null || workerScopedStepIds.Contains(s.TemplateStepId)) &&
                        !passedStepIdsOnUnit.Contains(s.TemplateStepId)));

                if (nextIncompleteComp != null)
                {
                    // DO NOT COMPLETE THE SESSION! Advance the SAME session to the next component!
                    session.ProductComponentId = nextIncompleteComp.ProductComponentId;
                    session.ProductComponent = nextIncompleteComp;

                    var nextCompSteps = (nextIncompleteComp.Template?.Steps ?? Enumerable.Empty<TemplateStep>())
                        .Where(s => session.Job.IsStepAllowed(s.TemplateStepId) &&
                                    (workerScopedStepIds == null || workerScopedStepIds.Contains(s.TemplateStepId)))
                        .OrderBy(s => s.SequenceNo)
                        .ToList();

                    var firstIncStep = nextCompSteps.FirstOrDefault(s => !passedStepIdsOnUnit.Contains(s.TemplateStepId)) ?? nextCompSteps.FirstOrDefault();
                    session.CurrentStepSequence = firstIncStep?.SequenceNo ?? 1;
                    nextStepSequence = session.CurrentStepSequence;
                    nextProductComponentId = nextIncompleteComp.ProductComponentId;
                    isSessionCompleted = false;
                }
                else
                {
                    // All steps of all scoped components are complete! The unit build for this session is DONE!
                    session.Status = SessionStatus.Completed;
                    session.EndTime = DateTime.UtcNow;
                    var openWindows = await _db.SessionActivityWindows
                        .Where(w => w.SessionId == session.SessionId && w.WindowEnd == null)
                        .ToListAsync(ct);
                    foreach (var w in openWindows)
                    {
                        w.WindowEnd = session.EndTime;
                        session.AccumulatedActiveSeconds += Math.Max(0, (session.EndTime.Value - w.WindowStart).TotalSeconds);
                    }
                    isSessionCompleted = true;

                    var allScopedStepIds = scopedComps
                        .SelectMany(c => c.Template?.Steps ?? Enumerable.Empty<TemplateStep>())
                        .Where(s => session.Job.IsStepAllowed(s.TemplateStepId) &&
                                    (workerScopedStepIds == null || workerScopedStepIds.Contains(s.TemplateStepId)))
                        .Select(s => s.TemplateStepId)
                        .Distinct()
                        .ToList();

                    bool hasUnpassedStep = allScopedStepIds.Any(sId => !passedStepIdsOnUnit.Contains(sId));
                    session.FinalResult = hasUnpassedStep ? Core.Enums.SessionResult.Fail : Core.Enums.SessionResult.Pass;

                    var jobUnit = await _db.JobUnits.FirstOrDefaultAsync(u => u.JobId == session.JobId && u.UnitIndex == session.UnitNo, ct);
                    if (hasUnpassedStep)
                    {
                        if (jobUnit != null) jobUnit.Status = UnitAssemblyStatus.Failed;
                        session.Job.Status = JobStatus.Rework;
                        session.Job.UpdatedAt = DateTime.UtcNow;
                    }
                    else
                    {
                        // Check if the entire product unit across all product components and steps is complete
                        var allProductStepIds = product?.Components
                            .SelectMany(c => c.Template.Steps)
                            .Select(s => s.TemplateStepId)
                            .Distinct()
                            .ToList() ?? new List<int>();

                        bool isEntireUnitComplete = allProductStepIds.Count > 0 && allProductStepIds.All(sId => passedStepIdsOnUnit.Contains(sId));

                        if (isEntireUnitComplete)
                        {
                            isUnitCompleted = true;
                            if (jobUnit != null)
                            {
                                jobUnit.Status = UnitAssemblyStatus.Completed;
                                jobUnit.CompletedAt = DateTime.UtcNow;
                                jobUnit.CompletedByWorkerId = session.WorkerId;

                                // Complete any active JobUnitRework record for this unit
                                var activeRework = await _db.JobUnitReworks
                                    .Where(r => r.JobUnitId == jobUnit.JobUnitId && r.Status == UnitAssemblyStatus.Rework)
                                    .OrderByDescending(r => r.ReworkIteration)
                                    .FirstOrDefaultAsync(ct);

                                if (activeRework != null)
                                {
                                    activeRework.Status = UnitAssemblyStatus.Completed;
                                    activeRework.CompletedAt = DateTime.UtcNow;
                                    activeRework.CompletedByUserId = session.WorkerId;
                                    activeRework.CompletedByUserName = session.Worker?.FullName ?? "Assembly Operator";
                                    activeRework.FinalResult = SmartTorque.Core.Enums.SessionResult.Pass;
                                    activeRework.ResolutionNotes = "Rework verification passed with all component steps confirmed.";
                                }

                                await _db.SaveChangesAsync(ct);
                            }

                            // Single source of truth: calculate QuantityCompleted directly from fully completed JobUnits
                            var completedUnitsCount = await _db.JobUnits
                                .CountAsync(u => u.JobId == session.JobId && u.Status == UnitAssemblyStatus.Completed, ct);
                            session.Job.QuantityCompleted = completedUnitsCount;

                            if (session.Job.QuantityCompleted >= session.Job.Quantity)
                            {
                                session.Job.Status = JobStatus.Completed;
                                session.Job.UpdatedAt = DateTime.UtcNow;
                                isJobCompleted = true;
                            }
                            else
                            {
                                session.Job.Status = JobStatus.InProgress;
                                session.Job.UpdatedAt = DateTime.UtcNow;
                            }
                        }
                        else
                        {
                            isUnitCompleted = false;
                            if (jobUnit != null && jobUnit.Status != UnitAssemblyStatus.Rework)
                            {
                                jobUnit.Status = UnitAssemblyStatus.InProgress;
                            }
                        }
                    }
                }
            }
        }

        await _db.SaveChangesAsync(ct);

        return new ReadingEvaluationResult(
            Success: true,
            ErrorMessage: null,
            ResultId: resultRecord.ResultId,
            SessionId: session.SessionId,
            StepId: currentStep.TemplateStepId,
            StepSequence: currentStep.SequenceNo,
            StepLabel: currentStep.Label,
            ActualValue: command.Value,
            TargetValue: currentStep.Target,
            LowerLimit: lower,
            UpperLimit: upper,
            Result: stepResult,
            AttemptNo: attemptNo,
            MaxRetries: currentStep.MaxRetries,
            IsExceededRetries: isExceededRetries,
            IsStepPassed: isPass,
            IsSessionCompleted: isSessionCompleted,
            IsUnitCompleted: isUnitCompleted,
            IsJobCompleted: isJobCompleted,
            NextStepSequence: nextStepSequence,
            QuantityCompleted: session.Job.QuantityCompleted,
            TotalQuantity: session.Job.Quantity,
            NextProductComponentId: nextProductComponentId
        );
    }

    public async Task<SessionSummaryDto?> GetSessionSummaryAsync(long sessionId, CancellationToken ct = default)
    {
        var session = await _db.Sessions
            .AsNoTracking()
            .Include(s => s.Job)
                .ThenInclude(j => j.Product)
                    .ThenInclude(p => p.Components)
                        .ThenInclude(c => c.Template)
                            .ThenInclude(t => t.Steps)
            .Include(s => s.ProductComponent)
                .ThenInclude(c => c.Template)
                    .ThenInclude(t => t.Steps)
            .Include(s => s.TorqueDevice)
            .Include(s => s.VernierDevice)
            .Include(s => s.Results)
                .ThenInclude(r => r.Step)
            .Include(s => s.Results)
                .ThenInclude(r => r.Device)
            .FirstOrDefaultAsync(s => s.SessionId == sessionId, ct);

        if (session == null) return null;

        var torqueDev = session.TorqueDevice 
            ?? session.Results.FirstOrDefault(r => r.Device != null && r.Device.InstrumentType == InstrumentType.Torque)?.Device;
        var vernierDev = session.VernierDevice 
            ?? session.Results.FirstOrDefault(r => r.Device != null && r.Device.InstrumentType == InstrumentType.Vernier)?.Device;

        var worker = await _db.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Id == session.WorkerId, ct);

        var product = session.Job.Product ?? await _db.Products
            .Include(p => p.Components)
                .ThenInclude(c => c.Template)
                    .ThenInclude(t => t.Steps)
            .FirstOrDefaultAsync(p => p.ProductId == session.Job.ProductId, ct);

        var allComponents = product?.Components?.ToList() ?? new List<ProductComponent>();
        var workerScopedStepIds = await GetWorkerScopedStepIdsAsync(session.Job, worker, allComponents, ct);

        var sessionComponent = allComponents
            .Where(c => c.ProductComponentId == session.ProductComponentId && session.Job.IsTemplateAllowed(c.TemplateId))
            .OrderBy(c => c.AssemblyOrder)
            .ToList();

        var templateSteps = sessionComponent
            .Where(c => c.Template != null && c.Template.Steps != null)
            .SelectMany(c => c.Template!.Steps)
            .Where(st => session.Job.IsStepAllowed(st.TemplateStepId) &&
                         (workerScopedStepIds == null || workerScopedStepIds.Count == 0 || workerScopedStepIds.Contains(st.TemplateStepId)))
            .OrderBy(st => st.SequenceNo)
            .ToList();

        if (templateSteps.Count == 0 && session.ProductComponent?.Template?.Steps != null)
        {
            templateSteps = session.ProductComponent.Template.Steps
                .Where(st => session.Job.IsStepAllowed(st.TemplateStepId))
                .OrderBy(st => st.SequenceNo).ToList();
        }

        var stepSummaries = new List<SessionSummaryStepDto>();

        foreach (var step in templateSteps)
        {
            var attempts = session.Results.Where(r => r.StepId == step.TemplateStepId).OrderByDescending(r => r.AttemptNo).ToList();
            var passingAttempt = attempts.FirstOrDefault(r => r.Result == StepResult.Pass);
            var result = passingAttempt ?? attempts.FirstOrDefault();

            if (result != null)
            {
                stepSummaries.Add(new SessionSummaryStepDto(
                    StepId: step.TemplateStepId,
                    SequenceNo: step.SequenceNo,
                    Label: step.Label,
                    Instrument: step.Instrument,
                    Target: step.Target,
                    LowerLimit: result.LowerLimit,
                    UpperLimit: result.UpperLimit,
                    ActualValue: result.ActualValue,
                    Result: result.Result,
                    AttemptNo: result.AttemptNo,
                    CapturedAt: result.CapturedAt.Year >= 2020 ? result.CapturedAt : (result.ReceivedAt.Year >= 2020 ? result.ReceivedAt : session.StartTime),
                    IsManualEntry: result.IsManualEntry,
                    ReasonCode: result.ReasonCode,
                    TransmitterId: result.Device?.TransmitterId ?? (step.Instrument == InstrumentType.Torque ? torqueDev?.TransmitterId : vernierDev?.TransmitterId),
                    DeviceName: result.Device?.Name ?? (step.Instrument == InstrumentType.Torque ? torqueDev?.Name : vernierDev?.Name)
                ));
            }
            else
            {
                var priorPassingResult = await _db.SessionResults
                    .Include(r => r.Device)
                    .Where(r => r.Session.JobId == session.JobId &&
                                r.Session.UnitNo == session.UnitNo &&
                                r.StepId == step.TemplateStepId &&
                                r.Result == StepResult.Pass)
                    .OrderByDescending(r => r.CapturedAt)
                    .FirstOrDefaultAsync(ct);

                if (priorPassingResult != null)
                {
                    stepSummaries.Add(new SessionSummaryStepDto(
                        StepId: step.TemplateStepId,
                        SequenceNo: step.SequenceNo,
                        Label: step.Label,
                        Instrument: step.Instrument,
                        Target: step.Target,
                        LowerLimit: priorPassingResult.LowerLimit,
                        UpperLimit: priorPassingResult.UpperLimit,
                        ActualValue: priorPassingResult.ActualValue,
                        Result: StepResult.Pass,
                        AttemptNo: priorPassingResult.AttemptNo,
                        CapturedAt: priorPassingResult.CapturedAt.Year >= 2020 ? priorPassingResult.CapturedAt : (priorPassingResult.ReceivedAt.Year >= 2020 ? priorPassingResult.ReceivedAt : session.StartTime),
                        IsManualEntry: priorPassingResult.IsManualEntry,
                        ReasonCode: "Retained from prior session",
                        TransmitterId: priorPassingResult.Device?.TransmitterId ?? (step.Instrument == InstrumentType.Torque ? torqueDev?.TransmitterId : vernierDev?.TransmitterId),
                        DeviceName: priorPassingResult.Device?.Name ?? (step.Instrument == InstrumentType.Torque ? torqueDev?.Name : vernierDev?.Name)
                    ));
                }
                else
                {
                    var (lower, upper) = _evaluator.ComputeBand(step.Target, step.ToleranceMinus, step.TolerancePlus, step.ToleranceMode);
                    stepSummaries.Add(new SessionSummaryStepDto(
                        StepId: step.TemplateStepId,
                        SequenceNo: step.SequenceNo,
                        Label: step.Label,
                        Instrument: step.Instrument,
                        Target: step.Target,
                        LowerLimit: lower,
                        UpperLimit: upper,
                        ActualValue: 0,
                        Result: StepResult.Fail,
                        AttemptNo: 0,
                        CapturedAt: session.StartTime,
                        IsManualEntry: false,
                        ReasonCode: "Not attempted",
                        TransmitterId: step.Instrument == InstrumentType.Torque ? torqueDev?.TransmitterId : vernierDev?.TransmitterId,
                        DeviceName: step.Instrument == InstrumentType.Torque ? torqueDev?.Name : vernierDev?.Name
                    ));
                }
            }
        }

        var components = product?.Components.OrderBy(c => c.AssemblyOrder).ToList() ?? new List<ProductComponent>();
        var currentCompIndex = components.FindIndex(c => c.ProductComponentId == session.ProductComponentId);
        int? nextCompId = null;
        string? nextCompName = null;
        if (currentCompIndex >= 0 && currentCompIndex + 1 < components.Count)
        {
            var nextComp = components[currentCompIndex + 1];
            nextCompId = nextComp.ProductComponentId;
            nextCompName = nextComp.ComponentName;
        }

        var endTime = session.EndTime ?? DateTime.UtcNow;
        var duration = endTime - session.StartTime;

        return new SessionSummaryDto(
            SessionId: session.SessionId,
            JobId: session.JobId,
            JobNo: session.Job.JobNo,
            ProductId: session.Job.ProductId,
            ProductCode: product?.ProductCode ?? session.Job.Product?.ProductCode ?? "",
            ProductName: product?.ProductName ?? session.Job.Product?.ProductName ?? "",
            ProductComponentId: session.ProductComponentId,
            ComponentName: session.ProductComponent?.ComponentName ?? "Product Assembly",
            TemplateCode: session.ProductComponent?.Template?.TemplateCode ?? "",
            TemplateName: session.ProductComponent?.Template?.Name ?? "Assembly Steps",
            TemplateVersion: session.ProductComponent?.Template?.Version ?? 1,
            UnitNo: session.UnitNo,
            ComponentInstanceNo: session.ComponentInstanceNo,
            Status: session.Status,
            FinalResult: (session.FinalResult == Core.Enums.SessionResult.Pass || (stepSummaries.Count > 0 && stepSummaries.All(s => s.Result == StepResult.Pass))) ? Core.Enums.SessionResult.Pass : session.FinalResult,
            StartTime: session.StartTime,
            EndTime: session.EndTime,
            Duration: duration,
            WorkerId: session.WorkerId,
            WorkerName: session.Worker?.FullName ?? session.Worker?.UserName ?? session.WorkerId,
            TorqueDevice: torqueDev != null ? (!string.IsNullOrWhiteSpace(torqueDev.Name) ? $"{torqueDev.Name} ({torqueDev.TransmitterId})" : torqueDev.TransmitterId) : null,
            VernierDevice: vernierDev != null ? (!string.IsNullOrWhiteSpace(vernierDev.Name) ? $"{vernierDev.Name} ({vernierDev.TransmitterId})" : vernierDev.TransmitterId) : null,
            JobQuantity: session.Job.Quantity,
            JobQuantityCompleted: session.Job.QuantityCompleted,
            IsJobCompleted: session.Job.Status == JobStatus.Completed,
            NextComponentId: nextCompId,
            NextComponentName: nextCompName,
            Steps: stepSummaries
        );
    }

    public async Task<IReadOnlyList<WorkerHistoryItemDto>> GetWorkerHistoryAsync(string workerId, string? filter = null, CancellationToken ct = default)
    {
        var query = _db.Sessions
            .AsNoTracking()
            .Include(s => s.Job)
                .ThenInclude(j => j.Product)
            .Include(s => s.Job)
                .ThenInclude(j => j.AssemblyLine)
            .Include(s => s.ProductComponent)
                .ThenInclude(c => c.Template)
                    .ThenInclude(t => t.Steps)
            .Include(s => s.Results)
            .Where(s => s.WorkerId == workerId && s.Status == SessionStatus.Completed)
            .OrderByDescending(s => s.StartTime)
            .AsQueryable();

        if (string.Equals(filter, "passed", StringComparison.OrdinalIgnoreCase))
        {
            query = query.Where(s => s.FinalResult == Core.Enums.SessionResult.Pass);
        }
        else if (string.Equals(filter, "failed", StringComparison.OrdinalIgnoreCase))
        {
            query = query.Where(s => s.FinalResult == Core.Enums.SessionResult.Fail);
        }

        var sessions = await query.Take(100).ToListAsync(ct);
        var workerUser = await _db.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Id == workerId, ct);
        var histProductIds = sessions.Select(s => s.Job?.ProductId ?? 0).Where(id => id > 0).Distinct().ToList();
        var histComponentsByProd = await _db.ProductComponents
            .AsNoTracking()
            .Include(c => c.Template)
                .ThenInclude(t => t.Steps)
            .Where(c => histProductIds.Contains(c.ProductId))
            .ToListAsync(ct);

        var histJobIds = sessions.Select(s => s.JobId).Distinct().ToList();
        var unitPassResults = await _db.SessionResults
            .AsNoTracking()
            .Where(r => histJobIds.Contains(r.Session.JobId) && r.Result == StepResult.Pass)
            .Select(r => new { r.Session.JobId, r.Session.UnitNo, r.StepId })
            .Distinct()
            .ToListAsync(ct);

        var unitPassedLookup = unitPassResults
            .GroupBy(x => (x.JobId, x.UnitNo))
            .ToDictionary(g => g.Key, g => g.Select(x => x.StepId).ToHashSet());

        var results = new List<WorkerHistoryItemDto>(sessions.Count);
        foreach (var s in sessions)
        {
            var prodComps = histComponentsByProd.Where(c => c.ProductId == s.Job?.ProductId).ToList();
            var scopedIds = s.Job != null
                ? await GetWorkerScopedStepIdsAsync(s.Job, workerUser, prodComps, ct)
                : null;

            var compStepIds = (s.ProductComponent?.Template?.Steps ?? Enumerable.Empty<TemplateStep>())
                .Where(st => (s.Job == null || s.Job.IsStepAllowed(st.TemplateStepId)) &&
                             (scopedIds == null || scopedIds.Count == 0 || scopedIds.Contains(st.TemplateStepId)))
                .Select(st => st.TemplateStepId)
                .ToHashSet();

            var totalSteps = compStepIds.Count;
            unitPassedLookup.TryGetValue((s.JobId, s.UnitNo), out var priorUnitPasses);

            var sessionPassedSet = s.Results
                .Where(r => r.Result == StepResult.Pass && (compStepIds.Count == 0 || compStepIds.Contains(r.StepId)))
                .Select(r => r.StepId)
                .ToHashSet();

            if (priorUnitPasses != null)
            {
                foreach (var sid in compStepIds)
                {
                    if (priorUnitPasses.Contains(sid))
                        sessionPassedSet.Add(sid);
                }
            }

            var passedSteps = sessionPassedSet.Count;
            bool hasUnpassedFail = s.Results.Any(r =>
                r.Result == StepResult.Fail &&
                (compStepIds.Count == 0 || compStepIds.Contains(r.StepId)) &&
                !sessionPassedSet.Contains(r.StepId));
            var effectiveFinalResult = (totalSteps > 0 && passedSteps >= totalSteps && !hasUnpassedFail)
                ? Core.Enums.SessionResult.Pass
                : (hasUnpassedFail || passedSteps < totalSteps ? Core.Enums.SessionResult.Fail : s.FinalResult);

            var endTime = s.EndTime ?? DateTime.UtcNow;
            var duration = endTime - s.StartTime;

            results.Add(new WorkerHistoryItemDto(
                SessionId: s.SessionId,
                JobId: s.JobId,
                JobNo: s.Job?.JobNo ?? $"JOB-{s.JobId}",
                ProductCode: s.Job?.Product?.ProductCode ?? string.Empty,
                ComponentName: s.ProductComponent?.ComponentName ?? "Component",
                UnitNo: s.UnitNo,
                FinalResult: effectiveFinalResult,
                Status: s.Status,
                StartTime: s.StartTime,
                EndTime: s.EndTime,
                Duration: duration,
                PassedSteps: passedSteps,
                TotalSteps: totalSteps,
                AssemblyCode: s.Job?.AssemblyLine?.AssemblyCode,
                AssemblyName: s.Job?.AssemblyLine?.AssemblyName
            ));
        }
        return results;
    }

    public async Task<WorkerProfileStatsDto> GetWorkerProfileStatsAsync(string workerId, CancellationToken ct = default)
    {
        var user = await _db.Users.FirstOrDefaultAsync(u => u.Id == workerId, ct);
        var sessions = await _db.Sessions
            .AsNoTracking()
            .Where(s => s.WorkerId == workerId && s.Status == SessionStatus.Completed)
            .ToListAsync(ct);

        var total = sessions.Count;
        var passed = sessions.Count(s => s.FinalResult == Core.Enums.SessionResult.Pass);
        var failed = sessions.Count(s => s.FinalResult == Core.Enums.SessionResult.Fail);
        var passRate = total > 0 ? Math.Round((decimal)passed / total * 100m, 1) : 0m;

        var today = DateTime.UtcNow.Date;
        var todaySessions = sessions.Count(s => s.StartTime.Date == today);
        var todayPassed = sessions.Count(s => s.StartTime.Date == today && s.FinalResult == Core.Enums.SessionResult.Pass);

        var unitsCompleted = await _db.Jobs
            .Where(j => j.AssignedWorkerId == workerId)
            .SumAsync(j => (int?)j.QuantityCompleted, ct) ?? 0;

        return new WorkerProfileStatsDto(
            WorkerId: workerId,
            FullName: user?.FullName ?? user?.UserName ?? "Worker",
            Email: user?.Email ?? string.Empty,
            EmployeeNo: user?.EmployeeNo,
            JoinedAt: user?.CreatedAt,
            TotalSessions: total,
            PassedSessions: passed,
            FailedSessions: failed,
            PassRate: passRate,
            TotalUnitsCompleted: unitsCompleted,
            TodaySessions: todaySessions,
            TodayPassed: todayPassed
        );
    }

    private static double StdDev(IList<double> values)
    {
        if (values.Count < 2) return 0;
        double mean = values.Average();
        double sumSq = values.Sum(v => (v - mean) * (v - mean));
        return Math.Sqrt(sumSq / (values.Count - 1)); // sample std dev
    }

    private static (double Cp, double Cpk) CalcCpCpk(IList<double> vals, double lsl, double usl)
    {
        if (vals.Count < 2) return (0, 0);
        double mean = vals.Average();
        double sigma = StdDev(vals);
        if (sigma < 1e-9) return (99, 99); // perfect, no variation
        double cp  = (usl - lsl) / (6 * sigma);
        double cpk = Math.Min((usl - mean) / (3 * sigma), (mean - lsl) / (3 * sigma));
        return (Math.Round(cp, 2), Math.Round(cpk, 2));
    }

    private static (string Label, string Colour) CpkMeta(double cpk) => cpk switch
    {
        >= 2.00 => ("World-class (6σ)", "success"),
        >= 1.67 => ("Excellent (5σ)",   "success"),
        >= 1.33 => ("Capable (4σ)",     "primary"),
        >= 1.00 => ("Marginal (3σ)",    "warning"),
        _       => ("Not Capable",      "danger")
    };

    public async Task<WorkerProfileChartsDto> GetWorkerProfileChartsAsync(string workerId, CancellationToken ct = default)
    {
        // --- Load all completed session results for this worker ---
        var sessionIds = await _db.Sessions
            .AsNoTracking()
            .Where(s => s.WorkerId == workerId && s.Status == SessionStatus.Completed)
            .Select(s => s.SessionId)
            .ToListAsync(ct);

        if (sessionIds.Count == 0)
        {
            return new WorkerProfileChartsDto(
                OverallCpk: new WorkerCpkData(0, 0, 0, 0, 0, 0, false, "No Data", "secondary"),
                CpkTrend12Weeks: new(), CpkByProduct: new(), CpkByStep: new(),
                TorqueHistogram: new(), HistogramLsl: 0, HistogramUsl: 0, HistogramTarget: 0,
                DailyFpyLabels: new(), DailyFpyValues: new(),
                WeeklyLabels: new(), WeeklyPassed: new(), WeeklyFailed: new(),
                ConsecutivePassStreak: 0, PlantAvgPassRate: 0);
        }

        var results = await _db.SessionResults
            .AsNoTracking()
            .Include(r => r.Session)
                .ThenInclude(s => s.Job)
                    .ThenInclude(j => j.Product)
            .Include(r => r.Step)
            .Where(r => sessionIds.Contains(r.SessionId)
                     && r.InstrumentType == InstrumentType.Torque
                     && r.UpperLimit > r.LowerLimit)
            .ToListAsync(ct);

        // --- Overall Cp / Cpk ---
        var allVals = results.Select(r => (double)r.ActualValue).ToList();
        double globalLsl = results.Count > 0 ? (double)results.Min(r => r.LowerLimit) : 0;
        double globalUsl = results.Count > 0 ? (double)results.Max(r => r.UpperLimit) : 0;
        double globalTarget = allVals.Count > 0 ? allVals.Average() : 0;

        // For overall, group by step LSL/USL to properly compare like-for-like
        var stepGroups = results.GroupBy(r => new { r.LowerLimit, r.UpperLimit });
        var cpkPerGroup = stepGroups
            .Where(g => g.Count() >= 5)
            .Select(g =>
            {
                var vals = g.Select(r => (double)r.ActualValue).ToList();
                var (cp, cpk) = CalcCpCpk(vals, (double)g.Key.LowerLimit, (double)g.Key.UpperLimit);
                return (cp, cpk, vals.Count);
            }).ToList();

        double overallCp  = cpkPerGroup.Count > 0 ? cpkPerGroup.Average(x => x.cp)  : 0;
        double overallCpk = cpkPerGroup.Count > 0 ? cpkPerGroup.Average(x => x.cpk) : 0;
        double overallMean  = allVals.Count > 0 ? allVals.Average() : 0;
        double overallSigma = StdDev(allVals);
        double overallBias  = results.Count > 0
            ? (double)(results.Average(r => r.ActualValue - r.TargetValue))
            : 0;
        var (cpkLabel, cpkColour) = CpkMeta(overallCpk);

        var overallCpkData = new WorkerCpkData(
            Cp: Math.Round(overallCp, 2),
            Cpk: Math.Round(overallCpk, 2),
            Mean: Math.Round(overallMean, 3),
            Sigma: Math.Round(overallSigma, 4),
            AvgBias: Math.Round(overallBias, 3),
            SampleCount: allVals.Count,
            IsStatisticallyValid: allVals.Count >= 25,
            CpkLabel: cpkLabel,
            CpkColour: cpkColour
        );

        // --- Cpk Trend (last 12 weeks) ---
        var now = DateTime.UtcNow;
        var cpkTrend = new List<CpkTrendPoint>();
        for (int w = 11; w >= 0; w--)
        {
            var weekStart = now.AddDays(-(w + 1) * 7).Date;
            var weekEnd   = weekStart.AddDays(7);
            var weekVals  = results
                .Where(r => r.CapturedAt >= weekStart && r.CapturedAt < weekEnd)
                .ToList();
            var label = weekStart.ToString("MMM d");
            if (weekVals.Count < 5) { cpkTrend.Add(new(label, 0, weekVals.Count)); continue; }

            var wGroups = weekVals.GroupBy(r => new { r.LowerLimit, r.UpperLimit });
            var wCpks = wGroups.Where(g => g.Count() >= 3)
                .Select(g => CalcCpCpk(g.Select(r => (double)r.ActualValue).ToList(),
                                       (double)g.Key.LowerLimit, (double)g.Key.UpperLimit).Cpk)
                .ToList();
            double wCpk = wCpks.Count > 0 ? Math.Round(wCpks.Average(), 2) : 0;
            cpkTrend.Add(new(label, wCpk, weekVals.Count));
        }

        // --- Cpk By Product ---
        var cpkByProduct = results
            .GroupBy(r => r.Session?.Job?.Product?.ProductName ?? "Unknown")
            .Where(g => g.Count() >= 5)
            .Select(g =>
            {
                var pGroups = g.GroupBy(r => new { r.LowerLimit, r.UpperLimit });
                var pCpks = pGroups.Where(pg => pg.Count() >= 3)
                    .Select(pg => CalcCpCpk(pg.Select(r => (double)r.ActualValue).ToList(),
                                            (double)pg.Key.LowerLimit, (double)pg.Key.UpperLimit).Cpk)
                    .ToList();
                double pCpk = pCpks.Count > 0 ? Math.Round(pCpks.Average(), 2) : 0;
                return new CpkByProductItem(g.Key, pCpk, g.Count());
            })
            .OrderBy(x => x.Cpk)
            .ToList();

        // --- Cpk By Step ---
        var cpkByStep = results
            .Where(r => r.Step != null)
            .GroupBy(r => new { r.StepId, r.LowerLimit, r.UpperLimit })
            .Where(g => g.Count() >= 5)
            .Select(g =>
            {
                var sVals = g.Select(r => (double)r.ActualValue).ToList();
                var (sCp, sCpk) = CalcCpCpk(sVals, (double)g.Key.LowerLimit, (double)g.Key.UpperLimit);
                var stepLabel = g.First().Step?.Label ?? $"Step {g.Key.StepId}";
                var productName = g.First().Session?.Job?.Product?.ProductName ?? "";
                return new CpkByStepItem(stepLabel, productName, Math.Round(sCpk, 2), g.Count(), sCpk < 1.0);
            })
            .OrderBy(x => x.Cpk)
            .Take(15)
            .ToList();

        // --- Histogram for Bell Curve ---
        // Use the most common LSL/USL pair for a meaningful histogram
        var dominantGroup = results
            .GroupBy(r => new { r.LowerLimit, r.UpperLimit })
            .OrderByDescending(g => g.Count())
            .FirstOrDefault();

        List<TorqueHistogramBucket> histogram = new();
        double histLsl = 0, histUsl = 0, histTarget = 0;
        if (dominantGroup != null && dominantGroup.Count() >= 5)
        {
            histLsl    = (double)dominantGroup.Key.LowerLimit;
            histUsl    = (double)dominantGroup.Key.UpperLimit;
            histTarget = (double)dominantGroup.Average(r => r.TargetValue);
            var hVals  = dominantGroup.Select(r => (double)r.ActualValue).ToList();
            int buckets = Math.Min(20, Math.Max(8, hVals.Count / 3));
            double min  = hVals.Min();
            double max  = hVals.Max();
            // Expand range to show spec limits
            min = Math.Min(min, histLsl - (histUsl - histLsl) * 0.1);
            max = Math.Max(max, histUsl + (histUsl - histLsl) * 0.1);
            double bw   = (max - min) / buckets;
            for (int i = 0; i < buckets; i++)
            {
                double lo  = min + i * bw;
                double hi  = lo + bw;
                double mid = Math.Round(lo + bw / 2, 2);
                int cnt    = hVals.Count(v => v >= lo && (i == buckets - 1 ? v <= hi : v < hi));
                histogram.Add(new(mid, cnt));
            }
        }

        // --- Daily FPY last 30 days ---
        var sessions = await _db.Sessions
            .AsNoTracking()
            .Where(s => s.WorkerId == workerId && s.Status == SessionStatus.Completed
                     && s.StartTime >= now.AddDays(-30))
            .ToListAsync(ct);

        var fpyLabels = new List<string>();
        var fpyValues = new List<double>();
        for (int d = 29; d >= 0; d--)
        {
            var day = now.AddDays(-d).Date;
            var daySessions = sessions.Where(s => s.StartTime.Date == day).ToList();
            fpyLabels.Add(day.ToString("MMM d"));
            fpyValues.Add(daySessions.Count == 0 ? -1
                : Math.Round(daySessions.Count(s => s.FinalResult == Core.Enums.SessionResult.Pass) * 100.0 / daySessions.Count, 1));
        }

        // --- Weekly stacked bar (last 8 weeks) ---
        var allSessions = await _db.Sessions
            .AsNoTracking()
            .Where(s => s.WorkerId == workerId && s.Status == SessionStatus.Completed
                     && s.StartTime >= now.AddDays(-56))
            .ToListAsync(ct);

        var weeklyLabels  = new List<string>();
        var weeklyPassed  = new List<int>();
        var weeklyFailed  = new List<int>();
        for (int w = 7; w >= 0; w--)
        {
            var ws = now.AddDays(-(w + 1) * 7).Date;
            var we = ws.AddDays(7);
            var wSessions = allSessions.Where(s => s.StartTime >= ws && s.StartTime < we).ToList();
            weeklyLabels.Add(ws.ToString("MMM d"));
            weeklyPassed.Add(wSessions.Count(s => s.FinalResult == Core.Enums.SessionResult.Pass));
            weeklyFailed.Add(wSessions.Count(s => s.FinalResult != Core.Enums.SessionResult.Pass));
        }

        // --- Consecutive pass streak ---
        var allOrderedSessions = await _db.Sessions
            .AsNoTracking()
            .Where(s => s.WorkerId == workerId && s.Status == SessionStatus.Completed)
            .OrderByDescending(s => s.StartTime)
            .ToListAsync(ct);
        int streak = 0;
        foreach (var s in allOrderedSessions)
        {
            if (s.FinalResult == Core.Enums.SessionResult.Pass) streak++;
            else break;
        }

        // --- Plant avg pass rate ---
        var plantTotal  = await _db.Sessions.CountAsync(s => s.Status == SessionStatus.Completed, ct);
        var plantPassed = await _db.Sessions.CountAsync(s => s.Status == SessionStatus.Completed
                                                           && s.FinalResult == Core.Enums.SessionResult.Pass, ct);
        double plantAvg = plantTotal > 0 ? Math.Round(plantPassed * 100.0 / plantTotal, 1) : 0;

        return new WorkerProfileChartsDto(
            OverallCpk: overallCpkData,
            CpkTrend12Weeks: cpkTrend,
            CpkByProduct: cpkByProduct,
            CpkByStep: cpkByStep,
            TorqueHistogram: histogram,
            HistogramLsl: histLsl,
            HistogramUsl: histUsl,
            HistogramTarget: histTarget,
            DailyFpyLabels: fpyLabels,
            DailyFpyValues: fpyValues,
            WeeklyLabels: weeklyLabels,
            WeeklyPassed: weeklyPassed,
            WeeklyFailed: weeklyFailed,
            ConsecutivePassStreak: streak,
            PlantAvgPassRate: plantAvg
        );
    }
}