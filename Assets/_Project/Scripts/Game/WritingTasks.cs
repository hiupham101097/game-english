using System.Text.RegularExpressions;

namespace EnglishAdventure.Presentation
{
    internal sealed class WritingTask
    {
        internal readonly string Genre, Prompt, Checklist, Model;
        internal readonly int Min, Max;
        internal WritingTask(string genre, string prompt, string checklist, string model, int min, int max)
        {
            Genre = genre;
            Prompt = prompt;
            Checklist = checklist;
            Model = model;
            Min = min;
            Max = max;
        }

        internal static int CountWords(string draft) => Regex.Matches(draft, @"[\p{L}\p{N}]+(?:['’\-][\p{L}\p{N}]+)*").Count;

        private static readonly WritingTask[,] Examples =
        {
            {
                new WritingTask("Nhắn tin", "Text a friend to invite them to the park. Say the day and time.", "Mời bạn · Ngày · Giờ",
                    "Hi Ana! Can you come to the park on Saturday? Let’s meet at ten.", 12, 30),
                new WritingTask("Miêu tả", "Write about a place you like. Say where it is and what you do there.", "Tên nơi · Vị trí · Hoạt động",
                    "I like the park near my school. I play football there with my friends.", 12, 30),
            },
            {
                new WritingTask("Email", "Email a teacher to explain why you missed class. Ask for the homework.", "Chào hỏi · Lý do · Hỏi bài · Ký tên",
                    "Dear Ms Brown,\nI missed class yesterday because I was ill. Could you tell me what homework we have? I will do it before our next lesson.\nBest wishes,\nAlex", 25, 60),
                new WritingTask("Kể chuyện", "Tell a friend about a trip you took. Say where you went, what happened and how you felt.", "Địa điểm · Việc xảy ra · Cảm xúc",
                    "Last Sunday I went to the beach with my cousin. We planned to swim, but it started to rain. We found a cafe and played cards. I was disappointed at first, but we still had fun.", 25, 65),
            },
            {
                new WritingTask("Thông báo", "Write a notice about a book swap moving indoors. Give the reason, new room and one instruction.", "Đổi địa điểm · Lý do · Việc cần làm",
                    "Book swap update\nThe book swap will take place in Room 12 because rain is expected during the afternoon. It still starts at two. Please bring up to three books and write your name on a label when you arrive. A volunteer will show you where to put your books.", 38, 85),
                new WritingTask("Đánh giá", "Write a review of a local library. Describe one strength and one weakness, then say who would enjoy it.", "Điểm mạnh · Điểm yếu · Người đọc phù hợp",
                    "My local library is a good place to study because it has quiet desks and helpful staff. However, the study room gets crowded after four, and there are few seats near a socket. I would recommend it to students who can arrive early and do not need to work in a group.", 38, 90),
            },
            {
                new WritingTask("Email đề xuất", "Ask the library to offer online reservations. Explain the benefit, address one concern and propose a trial.", "Đề xuất · Lợi ích · Lo ngại · Thử nghiệm",
                    "Dear Library Team,\nI suggest letting members reserve books online. It would save trips when a popular title is out. Some members may worry about losing phone access, so please keep telephone reservations during the trial. Could you test both options for one month and compare collection rates and staff workload before making a decision?\nKind regards,\nAlex", 48, 110),
                new WritingTask("Lập luận", "Should schools offer a quiet study room at lunch? Weigh a benefit and a drawback, then defend your position.", "Quan điểm · Lợi ích · Hạn chế · Kết luận",
                    "A quiet room at lunch would give students somewhere to finish work or recover from a noisy morning. The main drawback is staffing: a teacher would have to supervise the room. I would still introduce it twice a week on a trial basis. If demand stays low, the school can adjust the schedule. That approach gives students a choice without committing staff time every day.", 48, 120),
            },
            {
                new WritingTask("Báo cáo", "Attendance rose after a timetable change, but repeat visits fell. Write a brief report and recommend a way to evaluate the change.", "Kết quả · Giới hạn · Đề xuất đo lường",
                    "Attendance rose after the timetable change, while repeat visits declined. These measures capture different outcomes: more people may have tried the service, even as regular users found it harder to attend. Since we lack feedback from those who stopped coming, ending the pilot now would be premature. I recommend another month of monitoring, with repeat visits reported separately and short interviews offered to users who previously attended regularly.", 52, 130),
                new WritingTask("Phản hồi chính thức", "Respond to a member whose reservation was lost. Acknowledge the impact, propose a remedy and explain how you will prevent a repeat.", "Thừa nhận tác động · Khắc phục · Phòng ngừa",
                    "Dear Ms Tran,\nI recognise that the lost reservation cost you an unnecessary trip. We can hold the next available copy for you and contact you as soon as it arrives. We are also checking why the system sent a confirmation before the reservation was saved. In the meantime, staff will verify each manual booking against the pending list before sending confirmation.\nKind regards,\nAlex", 52, 135),
            },
            {
                new WritingTask("Bình luận", "Write a short commentary on a shared archive catalogue. Reconcile wider access with the loss of local context and propose a compromise.", "Hai phát hiện · Hàm ý · Giải pháp có điều kiện",
                    "The shared catalogue makes neglected collections easier to discover, but discovery and interpretation are different gains. A single label may help visitors find related objects while concealing distinctions that matter to the communities that produced them. Instead of abandoning the common catalogue, retain shared search terms alongside local descriptions and identify whose terminology each record uses. A successful reform should help visitors reach an object and understand why it has been described in a particular way.", 60, 145),
                new WritingTask("Đề xuất chính sách", "A board must choose between longer hours and remote access. Recommend a limited trial, state a trade-off and specify when you would reverse your recommendation.", "Lựa chọn · Đánh đổi · Thử nghiệm · Điều kiện đổi hướng",
                    "I recommend trialling remote access before extending opening hours. The pilot would show whether demand is primarily for discovery or for a physical place to work. Remote access may help members who cannot travel, but it offers little to those without reliable internet. Retain desk support during the trial and compare use by both groups. If in-person demand remains high and remote access mostly shifts existing activity online, I would redirect the next round of funding towards longer opening hours.", 60, 150),
            },
        };

        internal static WritingTask For(EnglishLevel level, int index, LibraryProduction original)
        {
            if (index != 0) return Examples[(int)level, index - 1];
            int min = new[] { 6, 15, 22, 32, 40, 45 }[(int)level];
            return new WritingTask("Theo chủ đề", original.prompt, "Đủ các ý trong đề · Đúng người đọc · Câu rõ nghĩa",
                original.model, min, 150);
        }
    }
}
