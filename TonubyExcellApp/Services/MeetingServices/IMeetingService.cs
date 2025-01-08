using TonubyExcellApp.Models.DTOs.Pagination;
using TonubyExcellApp.Models.DTOs.MeetingDtos;

namespace TonubyExcellApp.Services.MeetingServices
{
	public interface IMeetingService
	{
		Task<PaginatedListDto<MeetingResponse>> All(PaginationRequest request);
		Task<List<MeetingResponse>> GetByDate(DateTime date);
		Task<MeetingById> GetById(string Id);
		Task<string> Add(MeetingAddRequest meetingAddRequest);
		Task Update(MeetingUpdate request);
		Task Delete(string Id);
		Task SetFinished(StatusRequest request);
		Task SetCanceled(StatusRequest request);

		Task<GetDate> GetDates(int month);
	}
}
