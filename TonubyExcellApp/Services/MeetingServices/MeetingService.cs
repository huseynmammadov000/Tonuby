using Microsoft.EntityFrameworkCore;
using TonubyExcellApp.Models.DTOs.MeetingDtos;
using TonubyExcellApp.Models.Enums;
using TonubyExcellApp.Models.DTOs.Customer;
using TonubyExcellApp.Models.DTOs.WorkerDtos;
using TonubyExcellApp.Models.Entities;
using System.Data;
using TonubyExcellApp.Models.DTOs.Pagination;
using TonubyExcellApp.Providers;
using TonubyExcellApp.Services.MeetingServices;
using TonubyExcellApp.Data;

namespace TonubyExcellApp.Services.MeetingServices;

public class MeetingService(AppDbContext context, IUserProvider provider) : IMeetingService
{
	private readonly AppDbContext _context = context;
	private readonly IUserProvider _provider = provider;

	public async Task<PaginatedListDto<MeetingResponse>> All(PaginationRequest request)
	{
		var userId = _provider.GetId();
		var user = await _context.Users.FirstOrDefaultAsync(u => u.Id == userId);

		IQueryable<Meeting> query;

		if (user!.Role == Role.Director)
		{
			query = _context.Meetings
				.AsQueryable();
		}
		else
		{
			
		}

		query = _context.Meetings.Where(m => m.ManagerId == userId)
				.AsQueryable();

		var totalItems = await query.CountAsync();

		var meetings = await query
			.OrderByDescending(u => u.CreatedTime)
			.Skip((request.Page - 1) * request.PageSize)
			.Take(request.PageSize)
			.ToListAsync();

		var response = meetings.Select(w => new MeetingResponse()
		{
			Id = w.Id,
			Name = w.Name,
			CompanyName = w.CompanyName,
			Date = w.Date,
			Status = w.Status
		}).ToList();

		var paginationMeta = new PaginationMeta(request.Page, request.PageSize, totalItems);

		return new PaginatedListDto<MeetingResponse>(response, paginationMeta);
	}
	public async Task<MeetingById> GetById(string Id)
	{
		var meeting = await _context.Meetings
											.Include(m => m.Manager)
											.Include(m => m.Customer)
											.FirstOrDefaultAsync(m => m.Id == Id);

		if (meeting is null) throw new InvalidOperationException("Meeting not found");

		var meetingDto = new MeetingById
		{
			Name = meeting.Name,
			Customer = meeting.CustomerId == null
			 ? null
			 : new CustomerResponse
			 {
				 Id = meeting.CustomerId,
				 Name = meeting.Customer?.FullName ?? "Unknown"
			 },
			CompanyName=meeting.CompanyName,
			Date = meeting.Date,
			Description = meeting.Description!,
			Result = meeting.Result!,
			Status = meeting.Status,
			Worker = new WorkerDto
			{
				Id = meeting.ManagerId!,
				Name = meeting.Manager?.FullName ?? "Unknown",
				Role = meeting.Manager!.Role
			}
		};

		return meetingDto;
	}

	public async Task<List<MeetingResponse>> GetByDate(DateTime date)
	{
		var meetings = _context.Meetings
									.Where(m => m.Date.Date == date.Date)
									.AsQueryable();

		var response = await meetings.Select(m => new MeetingResponse()
		{
			Id = m.Id,
			Date = m.Date,
			CompanyName = m.CompanyName,
			Status = m.Status,
			Name = m.Name
		}).ToListAsync();

		return response;
	}

	public async Task<string> Add(MeetingAddRequest request)
	{
		var userId = _provider.GetId();

		if (request == null) throw new ArgumentNullException(nameof(request));


		var newMeeting = new Meeting()
		{
			Name = request.Name,
			CompanyName = request.CompanyName,
			Description = request.Description,
			CustomerId = request.CustomerId,
			Date = request.Date,
			ManagerId = userId,
		};

		await _context.Meetings.AddAsync(newMeeting);
		await _context.SaveChangesAsync();

		return "Meeting added successfully!";
	}

	public async Task Update(MeetingUpdate request)
	{
		var meeting = await _context.Meetings.FirstOrDefaultAsync(m => m.Id == request.Id) ?? throw new InvalidOperationException("Meeting not found");

		meeting.Name = request.Name;
		meeting.CompanyName = request.CompanyName;
		meeting.Description = request.Description;
		meeting.CustomerId = request.CustomerId;
		meeting.Date = request.Date;
		meeting.Status = request.Status;

		_context.Update(meeting);
		await _context.SaveChangesAsync();
	}

	public async Task Delete(string Id)
	{
		var meeting = await _context.Meetings.FirstOrDefaultAsync(m => m.Id == Id) ?? throw new InvalidOperationException("Meeting not found");
		_context.Remove(meeting);
		await _context.SaveChangesAsync();
	}

	public async Task SetFinished(StatusRequest request)
	{
		var meeting = await _context.Meetings.FirstOrDefaultAsync(m => m.Id == request.Id);
		if (meeting is null) throw new ArgumentNullException(nameof(meeting));

		meeting.Status = Status.Finished;
		meeting.Result = request.Result;

		_context.Update(meeting);
		await _context.SaveChangesAsync();
	}

	public async Task SetCanceled(StatusRequest request)
	{
		var meeting = await _context.Meetings.FirstOrDefaultAsync(m => m.Id == request.Id);
		if (meeting is null) throw new ArgumentNullException(nameof(meeting));

		meeting.Status = Status.Canceled;
		meeting.Result = request.Result;

		_context.Update(meeting);
		await _context.SaveChangesAsync();
	}

	public async Task<GetDate> GetDates(int month)
	{
		var dates = await _context.Meetings
			.Where(m => m.Date.Month == month)
			.Select(m => m.Date) // Select only the Date property
			.ToListAsync(); // Fetch the list

		//if (dates == null || dates.Count == 0)
		//	throw new ArgumentNullException(nameof(dates), "No meetings found for the given month.");

		return new GetDate { Dates = dates };
	}
}