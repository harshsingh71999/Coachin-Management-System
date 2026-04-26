namespace CoachingManagementSystem.Models.ViewModels
{
    public class AttendanceViewModel
    {
        public int AttendanceId { get; set; }
        public int StudentId { get; set; }
        public int BatchId { get; set; }
        public string StudentName { get; set; }
        public string BatchName { get; set; }
        public DateTime AttendanceDate { get; set; }
        public bool IsPresent { get; set; }
        public string Remarks { get; set; }
    }

    public class MarkAttendanceViewModel
    {
        public int BatchId { get; set; }
        public string BatchName { get; set; }
        public DateTime AttendanceDate { get; set; }
        public List<StudentAttendanceViewModel> Students { get; set; } = new List<StudentAttendanceViewModel>();
    }

    public class StudentAttendanceViewModel
    {
        public int StudentId { get; set; }
        public string StudentName { get; set; }
        public bool IsPresent { get; set; }
        public string Remarks { get; set; }
    }
}