using Infrastructure.Entities;
using Infrastructure.GenericRepository;
using Microsoft.EntityFrameworkCore.ChangeTracking.Internal;
using System;

namespace Infrastructure.Repositories;

public interface IAttendanceLogRepository : IReadRepository<AttendanceLog>, ICreateRepository<AttendanceLog>, IUpdateRepository<AttendanceLog>, IDeleteRepository
{
    Task<AttendanceLog> GetTodayLogAsync(int employeeId, DateTime date);
}
