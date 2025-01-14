using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Project_sms.DataBase_Helper;
using System.Data.SqlClient;

namespace Project_sms.Controllers
{
   
    [ApiController]
    public class TeacherTimeTableController : ControllerBase
    {

        private readonly TeacherTimeTableDBH _teacherTimeTableDBH;

        public TeacherTimeTableController(TeacherTimeTableDBH teacherTimeTableDBH)
        {
            _teacherTimeTableDBH = teacherTimeTableDBH;
        }

        [HttpGet("GetTeacherTimeTable")]
        public async Task<IActionResult> GetTeacherTimeTable(int teacherId)
        {
            string query = @"
        SELECT 
            STD.Day, 
            STD.Time, 
            STD.Subject, 
            C.ClassName, 
            S.SectionName
        FROM 
            StudentTimetableDetails STD
        INNER JOIN 
            Sections S ON STD.SectionId = S.SectionId
        INNER JOIN 
            Classes C ON S.ClassId = C.ClassId
        WHERE 
            STD.TeacherId = @TeacherId
        ORDER BY 
            CASE STD.Day 
                WHEN 'Monday' THEN 1 
                WHEN 'Tuesday' THEN 2 
                WHEN 'Wednesday' THEN 3 
                WHEN 'Thursday' THEN 4 
                WHEN 'Friday' THEN 5 
                WHEN 'Saturday' THEN 6 
                ELSE 7 
            END, 
            STD.Time;";

            var timeTable = await _teacherTimeTableDBH.GetDataAsync(query, new SqlParameter("@TeacherId", teacherId));
            return Ok(timeTable);
        }



        [HttpGet("GetTeacherTimeTableDetails")]
        public async Task<IActionResult> GetTeacherTimeTableDetails(int teacherId)
        {
            string query = @"
       SELECT 
    STD.TimetableDetailsId,
    STD.Time AS TimeSlot,
    MAX(CASE WHEN STD.Day = 'Sunday' THEN STD.Subject ELSE NULL END) AS Sunday,
    MAX(CASE WHEN STD.Day = 'Monday' THEN STD.Subject ELSE NULL END) AS Monday,
    MAX(CASE WHEN STD.Day = 'Tuesday' THEN STD.Subject ELSE NULL END) AS Tuesday,
    MAX(CASE WHEN STD.Day = 'Wednesday' THEN STD.Subject ELSE NULL END) AS Wednesday,
    MAX(CASE WHEN STD.Day = 'Thursday' THEN STD.Subject ELSE NULL END) AS Thursday,
    MAX(CASE WHEN STD.Day = 'Friday' THEN STD.Subject ELSE NULL END) AS Friday,
    MAX(CASE WHEN STD.Day = 'Saturday' THEN STD.Subject ELSE NULL END) AS Saturday,
    STD.TeacherId
FROM 
    StudentTimetableDetails STD
WHERE 
    STD.TeacherId = @TeacherId
GROUP BY 
    STD.TimetableDetailsId, STD.Time, STD.TeacherId
ORDER BY 
    STD.Time;";

            var timeTable = await _teacherTimeTableDBH.GetDataAsync(query, new SqlParameter("@TeacherId", teacherId));
            return Ok(timeTable);
        }

    }
}
