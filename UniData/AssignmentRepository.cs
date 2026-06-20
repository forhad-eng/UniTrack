using SQLite;
using UniTrack.Models;
using UniTrack.UniData;

public class AssignmentRepository
{
    private readonly DatabaseContext _context;

    public AssignmentRepository(DatabaseContext context)
    {
        _context = context;  // ← store context, not the connection
    }

    // Add this private helper
    private async Task<SQLiteAsyncConnection> GetDb()
        => await _context.GetDatabaseAsync();

    public async Task<List<Assignment>> GetAllAssignmentsAsync()
    {
        var db = await GetDb();
        return await db.Table<Assignment>()
            .OrderBy(a => a.DueDate)
            .ToListAsync();
    }

    public async Task<List<Assignment>> GetCompletedAssignmentsAsync()
    {
        var db = await GetDb();
        return await db.Table<Assignment>()
            .Where(a => a.IsCompleted)
            .OrderByDescending(a => a.CompletedAt)
            .ToListAsync();
    }

    public async Task<List<Assignment>> GetAssignmentsDueSoonAsync(int daysThreshold = 3)
    {
        var db = await GetDb();
        var thresholdDate = DateTime.Today.AddDays(daysThreshold);
        return await db.Table<Assignment>()
            .Where(a => !a.IsCompleted && a.DueDate <= thresholdDate)
            .OrderBy(a => a.DueDate)
            .ToListAsync();
    }

    public async Task<List<Assignment>> GetUpcomingAssignmentsAsync(int daysThreshold = 3)
    {
        var db = await GetDb();
        var thresholdDate = DateTime.Today.AddDays(daysThreshold);
        return await db.Table<Assignment>()
            .Where(a => !a.IsCompleted && a.DueDate > thresholdDate)
            .OrderBy(a => a.DueDate)
            .ToListAsync();
    }

    public async Task<Assignment?> GetAssignmentByIdAsync(int id)
    {
        var db = await GetDb();
        return await db.Table<Assignment>()
            .Where(a => a.Id == id)
            .FirstOrDefaultAsync();
    }

    public async Task<int> SaveAssignmentAsync(Assignment assignment)
    {
        var db = await GetDb();
        if (assignment.Id == 0)
        {
            assignment.CreatedAt = DateTime.Now;
            return await db.InsertAsync(assignment);
        }
        else
        {
            return await db.UpdateAsync(assignment);
        }
    }

    public async Task<int> DeleteAssignmentAsync(Assignment assignment)
    {
        var db = await GetDb();
        return await db.DeleteAsync(assignment);
    }

    public async Task<int> MarkCompleteAsync(Assignment assignment)
    {
        var db = await GetDb();
        assignment.IsCompleted = true;
        assignment.CompletedAt = DateTime.Now;
        return await db.UpdateAsync(assignment);
    }

    public async Task<int> MarkIncompleteAsync(Assignment assignment)
    {
        var db = await GetDb();
        assignment.IsCompleted = false;
        assignment.CompletedAt = null;
        return await db.UpdateAsync(assignment);
    }
}