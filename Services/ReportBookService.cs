using FCILibararyManagementSystemReactApp.Server.Constants;
using FCILibararyManagementSystemReactApp.Server.DbContext;
using FCILibararyManagementSystemReactApp.Server.Dtos.Auth;
using FCILibararyManagementSystemReactApp.Server.Dtos.BorrowBook;
using FCILibararyManagementSystemReactApp.Server.Dtos.ReportBook;
using FCILibararyManagementSystemReactApp.Server.interfaces;
using FCILibararyManagementSystemReactApp.Server.Interfaces;
using FCILibararyManagementSystemReactApp.Server.Models;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;

namespace FCILibararyManagementSystemReactApp.Server.Services
{
    public class ReportBookService : IReportBookService
    {
        private readonly ApplicationDbContext _context;

        private readonly IAuthService _authService;

        public ReportBookService(ApplicationDbContext context, IAuthService authService)
        {
            _context = context;
            _authService = authService;
        }


        public async Task<string> CreateReportBookAsync(CreateReportBookDto createReportBookDto)
        {


            UserInfoResultDto? userInfoResultDto = await _authService.MeAsync(createReportBookDto.StudentToken);
            if (userInfoResultDto is not null)
            {
                if (userInfoResultDto.roles.Any(role => role.Equals(StaticUserRole.STUDENT)))
                {

                    ReportForBook report = new ReportForBook()
                    {
                        report = createReportBookDto.Comment,
                        ApplicationUserId = userInfoResultDto.UserId,
                        BookId = createReportBookDto.BookId
                    };

                    await _context.ReportsForBooks.AddAsync(report);
                    await _context.SaveChangesAsync();

                    return "Report has been successfully Added.";

                }
                return "Unbookized User";
            }
            return "User Not Found";

        }

        public async Task<IEnumerable<GetReportBookForStudentDto>?> GetAllReportBooksForStudentAsync(string studentToken, string bookId)
        {

            UserInfoResultDto? userInfoResultDto = await _authService.MeAsync(studentToken);
            if (userInfoResultDto is not null)
            {
                if (userInfoResultDto.roles.Any(role => role.Equals(StaticUserRole.STUDENT)))
                {

                    List<string> SpecificIds = await _context.ReportsForBooks.Select(report => report.ApplicationUserId).Distinct().ToListAsync();
                    List<ReportForBook> list = new List<ReportForBook>();

                    foreach (string SpecificId in SpecificIds)
                    {
                        List<ReportForBook> records = await _context.ReportsForBooks.Where(report => report.isDeleted == false && report.isActive == true && report.BookId == bookId && report.ApplicationUserId == SpecificId).ToListAsync();
                        int count = records.Count();
                        Random r = new Random();
                        int randomIndex = r.Next(0, count);
                        ReportForBook? result = records.Skip(randomIndex).FirstOrDefault();
                        if (result is null)
                        {
                            continue;
                        }
                        list.Add(result);
                    }




                    //List<ReportForBook> secondList = new List<ReportForBook>();
                    //secondList.Add(list[0]);
                    //string UserId = list[0].ApplicationUserId;
                    //foreach (ReportForBook report in list)
                    //{
                    //    if(UserId != report.ApplicationUserId)
                    //    {
                    //        UserId = report.ApplicationUserId;
                    //        secondList.Add(report);
                    //    }
                    //}

                    List<GetReportBookForStudentDto> final = new List<GetReportBookForStudentDto>();
                    foreach(ReportForBook report in list)
                    {
                        ApplicationUser? user = await _context.Users.FirstOrDefaultAsync(u => u.Id == report.ApplicationUserId);
                        if(user is null)
                        {
                            continue;
                        }
                        GetReportBookForStudentDto reportDto = new GetReportBookForStudentDto()
                        {
                            id = report.Id,
                            CreatedAt = report.CreatedAt.ToShortDateString(),
                            UserId = user.Id,
                            UserFullName = user.FullName,
                            UserComment = report.report
                        };
                        final.Add(reportDto);
                    }

                    return final;

                }
                return null;
            }
            return null;
        }

        public async Task<UpdateReportBookForStudentDto?> GetReportBookByIdAsync(string id, string token)
        {

            ReportForBook? report = await _context.ReportsForBooks.FirstOrDefaultAsync(report => report.Id == id);

            if (report is null)
                return null;

            UpdateReportBookForStudentDto repo = new UpdateReportBookForStudentDto()
            {
                BookId = report.BookId,
                Comment = report.report,
                StudentToken = token
            };

            return repo;
        }

        public async Task<string> EditReportBookAsync(UpdateReportBookForStudentDto updatedReport, string id)
        {

            UserInfoResultDto? userInfoResultDto = await _authService.MeAsync(updatedReport.StudentToken);
            if (userInfoResultDto is not null)
            {
                if (userInfoResultDto.roles.Any(role => role.Equals(StaticUserRole.STUDENT)))
                {

                    int rowsAffected = await _context.ReportsForBooks.Where(report => report.isDeleted == false && report.Id == id)
                                               .ExecuteUpdateAsync(item => item.SetProperty(report => report.report, updatedReport.Comment)
                                               );

                    if (rowsAffected == 0)
                    {
                        return "Report not found.";
                    }

                    return "Report has been successfully updated.";

                }
                return "Unbookized User";
            }
            return "User Not Found";
        }

        public async Task<string> DeleteReportBookForStudentAsync(string studentToken, string id)
        {
            UserInfoResultDto? userInfoResultDto = await _authService.MeAsync(studentToken);
            if (userInfoResultDto is not null)
            {
                if (userInfoResultDto.roles.Any(role => role.Equals(StaticUserRole.STUDENT)))
                {

                    int rowsAffected = await _context.ReportsForBooks.Where(report => report.isDeleted == false && report.Id == id)
                        .ExecuteUpdateAsync(x => x.SetProperty(report => report.isDeleted, true));

                    if (rowsAffected == 0)
                    {
                        return "Report not found.";
                    }

                    return "Report has been successfully deleted.";
                }
                return "Unbookized User";
            }
            return "User Not Found";
        }


    }
}
