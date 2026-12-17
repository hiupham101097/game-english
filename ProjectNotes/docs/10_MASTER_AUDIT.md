# Rà soát bản Windows theo Master Plan

Mốc đối chiếu là bản tổng Windows ngày 16/12/2026 và mã nguồn hiện tại. Tám giai đoạn nâng cấp trong Master Plan được theo dõi tại đây. Các phase xây dựng ban đầu tiếp tục nằm trong [roadmap gốc](07_ROADMAP.md).

## Kết quả theo 20 hạng mục

Các trạng thái được dùng trong bảng gồm **Chưa rà soát**, **Chưa có**, **Có nhưng chưa chuẩn**, **Đạt yêu cầu**, **Đã kiểm thử nghiệm thu**. Với một hạng mục rộng, bằng chứng đạt ở một luồng được ghi cụ thể trong cột hiện trạng.

| Mã | Hạng mục | Ưu tiên | Trạng thái | Bằng chứng và việc cần làm |
| --- | --- | --- | --- | --- |
| 01 | Tiêu chuẩn đào tạo | P0 | Có nhưng chưa chuẩn | Game dùng nhãn A1–C2. [Quy chuẩn nâng cấp](11_ACADEMIC_STANDARD.md) đã có mục tiêu đo được và ma trận đề xuất. Cần gắn mục tiêu vào từng bài và kiểm tra độ phù hợp của đề. |
| 02 | Chương trình và lộ trình | P0 | Có nhưng chưa chuẩn | Mira có đơn vị thử Pre-A1 → A1 **Bữa sáng cùng Mira**. Thư viện có hai bài liền nhau cho mỗi cấp A1–C2, mỗi bài có bốn kỹ năng. Studio xuất lộ trình ngắn. Còn cần mở rộng ngân hàng và xây lịch ôn theo lỗi. |
| 03 | Dữ liệu tiếng Anh | P0 | Có nhưng chưa chuẩn | Mira, Thư viện, Hầm ngục, bộ đề theo tuổi và Studio có định dạng riêng. Cần mã hoạt động ổn định, mục tiêu học, đáp án hoặc rubric, phiên bản và bằng chứng duyệt trên từng mục. |
| 04 | Từ vựng và ngữ nghĩa | P0 | Có nhưng chưa chuẩn | Sổ từ Mira có nghĩa và câu song ngữ. Thư viện có 24 mục tra cứu theo bài, gồm phiên âm Anh Mỹ, từ loại, nghĩa trong tình huống, cách kết hợp và ví dụ có dịch. Còn cần mở rộng theo mục tiêu học và nối với ôn từ. |
| 05 | Ngữ pháp và cấu trúc câu | P0 | Có nhưng chưa chuẩn | GrammarCoaching nhận diện một số lỗi về thì, hòa hợp và mạo từ. Chưa có chuỗi bài theo mục tiêu, bài củng cố và kiểm tra kiến thức sau phản hồi. |
| 06 | Cú pháp và cấu tạo từ | P0 | Có nhưng chưa chuẩn | Mira có xếp từ thành câu. Chưa có bài có hệ thống về biến đổi câu, cấu tạo từ và ghép cụm từ. |
| 07 | Nghe | P0 | Có nhưng chưa chuẩn | Bài đầu vào, Thư viện và khóa Hầm ngục dùng âm thanh. Đã kiểm tra tín hiệu và luồng trả lời trên Windows. Thiếu ma trận nhiều dạng bài, kiểm soát độ khó và rà khớp audio–lời thoại cho toàn bộ ngân hàng. |
| 08 | Nói | P0 | Có nhưng chưa chuẩn | Micro, nghe lại, Whisper và nhận xét từ bản nhận dạng đã có. Cần rubric độ rõ, tương tác và mẫu chấm chuẩn. Điểm khớp từ ở bài đọc thành tiếng chỉ là bằng chứng nhận dạng từ. |
| 09 | Đọc | P0 | Có nhưng chưa chuẩn | Có đoạn đọc trong bài đầu vào, Thư viện, Rừng và Chiến trường. Cần theo dõi riêng đọc lấy chi tiết, ý chính, suy luận và tổng hợp. |
| 10 | Viết | P0 | Có nhưng chưa chuẩn | Có đề tự viết, thể loại theo cấp, bản nháp, mẫu và phản hồi AI. Cần tiêu chí riêng về đáp ứng đề, tổ chức ý, ngôn ngữ và văn phong cùng các bài chuẩn để hiệu chỉnh chấm. |
| 11 | Hình ảnh, âm thanh, ngữ cảnh | P0 | Có nhưng chưa chuẩn | Bản Windows có làng 2D, Mira, Rừng, Hầm ngục, Chiến trường và các điểm tương tác. Cần kiểm kê nguồn, quyền sử dụng và vai trò sư phạm của từng hình hoặc clip. |
| 12 | Chế độ chơi | P0 | Có nhưng chưa chuẩn | Có ghép từ, xếp câu, nghe chọn, đọc hiểu, điều hướng và thử thách phá khiên. Xem bảng G01–G25 trước khi quyết định mở thêm chế độ. |
| 13 | AI Tutor | P0 | Có nhưng chưa chuẩn | Whisper/Qwen cục bộ nhận dạng và góp ý, Studio tạo bản nháp. Có lỗi mô hình báo sai loại lỗi hoặc trích câu đã sửa làm bằng chứng. Cần kiểm tra đối chiếu nguyên văn và bộ ca chấm mù. |
| 14 | Chấm điểm | P0 | Có nhưng chưa chuẩn | Câu đóng chấm theo đáp án. Bài đầu vào dùng bốn trạng thái kỹ năng để quyết định mở cấp sau. Thiếu thang điểm phân tích, mức bất định và dữ liệu hiệu chuẩn hai đề tương đương. |
| 15 | Cá nhân hóa và độ khó | P1 | Có nhưng chưa chuẩn | Có đề riêng theo tuổi, mục tiêu trong bài theo hồ sơ và chọn cấp. Chưa điều chỉnh nhiệm vụ theo lỗi lặp lại và lịch sử nắm vững từng mục tiêu. |
| 16 | Ghi nhớ và ôn | P1 | Có nhưng chưa chuẩn | Có luyện lại và lưu tiến độ Word Match. Thiếu hàng đợi ôn theo lỗi và lịch nhắc theo thời gian. |
| 17 | Game hóa | P1 | Có nhưng chưa chuẩn | Có 20 XP nhập môn, mở khóa khu và phá khiên bằng đáp án. Cần tách chỉ số chơi khỏi bằng chứng nắm vững ngôn ngữ. |
| 18 | Thống kê năng lực | P1 | Có nhưng chưa chuẩn | Có hồ sơ và trạng thái bốn kỹ năng ở cấp vừa kiểm tra. Thiếu lịch sử theo mục tiêu, mức độ tin cậy và so sánh trước/sau học. |
| 19 | Kiến trúc dữ liệu và quản trị | P0 | Có nhưng chưa chuẩn | Studio có bản nháp, revision và xuất nội dung đọc/lộ trình cục bộ. Backend có mô-đun auth, health và migration. Kiểm tra publish hiện chủ yếu theo schema, chưa có cổng kiểm duyệt học thuật. |
| 20 | QA và kiểm soát chất lượng | P0 | Có nhưng chưa chuẩn | Báo cáo Windows có 10/10 ca ở mỗi lượt save, resume và completed. Còn nghiệm thu trực tiếp micro và loa, bộ chuẩn AI có đáp án độc lập và nghiên cứu tiến bộ trước/sau. |

## Đối chiếu 25 kiểu chơi

| Mã | Phạm vi hiện có | Khoảng trống |
| --- | --- | --- |
| G01 | Bản đồ và hình minh họa | Bài nhận diện hình theo từ hoặc âm thanh. |
| G02 | Word Match với Mira và ghép ba cặp Anh–Việt theo cấp, nhóm tuổi trong Thư viện | Mở rộng ngân hàng theo chủ đề. |
| G03 | Sổ từ có thể mở lại | Thẻ truy hồi và lịch ôn. |
| G04 | Bài tự viết, nghe chép và dịch Việt–Anh có ô gõ | Kiểm định biến thể được chấp nhận trong bài mở. |
| G05 | Một số giải thích dạng động từ | Bài word family và biến đổi từ. |
| G06 | Các cụm từ trong sổ từ | Bài ghép collocation. |
| G07 | Mira, Thư viện, bài đầu vào và Hầm ngục | Lập ma trận loại nhiệm vụ nghe. |
| G08 | Có nghe chép độc lập theo cấp và tuổi trong chặng Nghe và nói | Mở rộng số đoạn mỗi bộ và thử mức độ dễ nghe với người học. |
| G09 | Chưa có bộ minimal pairs | Chọn cặp âm, nguồn mẫu và tiêu chí nghe. |
| G10 | Nghe mẫu, thu qua micro, nghe lại bản ghi và đối chiếu lời nhận dạng | Kiểm định độ rõ phát âm với mẫu người học. |
| G11 | Nhận dạng và đối chiếu từ | Rubric độ rõ đã kiểm định trước khi cho điểm phát âm. |
| G12 | Xếp từ thành câu ở Mira | Nhiều cấu trúc và nhiều trật tự câu được chấp nhận. |
| G13 | Góp ý ngữ pháp Nói/Viết | Chuỗi bài thách thức theo mục tiêu. |
| G14 | Công cụ tạo bộ câu ngữ pháp ngoài game | Bài điền từ liên kết vào tiến độ trong game. |
| G15 | AI góp ý bài viết và chặng có câu chọn cách sửa lỗi với lời giải từng lựa chọn | Mở rộng sang tự nhập bản sửa và phân loại lỗi. |
| G16 | Chưa có bài biến đổi câu | Đề viết lại với các phương án giữ nghĩa. |
| G17 | Thư viện, bài đầu vào, Rừng và Chiến trường | Bao phủ rõ loại mục tiêu đọc. |
| G18 | Có đồ họa thế giới để dùng làm ngữ cảnh | Bài nói và viết dựa trên một hình với rubric. |
| G19 | Có đề kể chuyện tự viết | Chuỗi xây dựng, sửa và hoàn thiện câu chuyện. |
| G20 | AI góp ý câu trả lời đơn | Hội thoại nhiều lượt với mục tiêu và kiểm soát nội dung. |
| G21 | Mira, tình huống nói và bài chọn lời đáp theo vai với phản hồi cho từng lựa chọn | Luyện hội thoại nhiều lượt theo mục tiêu. |
| G22 | Có đề trình bày quan điểm | Trao đổi lập luận với AI nhiều lượt. |
| G23 | Gợi ý theo ngữ cảnh trong Thư viện và Rừng | Bài so sánh cách diễn đạt theo vai và văn phong. |
| G24 | Chặng Thư viện giữ danh sách các dạng cần ôn theo cấp và nhóm tuổi sau khi đóng game | Thêm lịch đến hạn và mức độ nắm vững từng mục tiêu. |
| G25 | Quái Rêu, Vệ Binh Đá và thử thách phá khiên | Nhiệm vụ cuối chương có tiêu chí tổng hợp nhiều kỹ năng. |

Mười lăm nhóm chức năng trong kế hoạch có thể dùng chung hệ Unity, Studio và backend hiện có. Unity đang giữ gameplay, bài tập, kiểm tra và tiến độ cục bộ. Studio giữ biên soạn và phát hành nội dung bổ sung. Các phần cần xây tiếp là chương trình, kho kiến thức, rubric, ôn tập và phân tích theo mục tiêu. Định danh và phiên bản nội dung cần ổn định trước khi lưu phân tích năng lực dài hạn.

## Cổng bàn giao theo giai đoạn

| Giai đoạn | Điều kiện qua cổng |
| --- | --- |
| 1. Audit | Đối chiếu 20 hạng mục, 25 kiểu chơi, xác định khoảng trống và dẫn bằng chứng. Bản rà soát này là mốc ban đầu. |
| 2. Tiêu chuẩn học thuật | Dùng [ma trận và quy chuẩn](11_ACADEMIC_STANDARD.md) thiết kế trọn một đơn vị Pre-A1 hoặc A1. Mỗi mục tiêu phải có hoạt động và cách đánh giá đối chiếu được. |
| 3. Data | Một đơn vị chạy qua schema có phiên bản, có adapter tương thích với bản cũ và báo cáo kiểm duyệt từng mục. |
| 4. Game Modes | Bài học, luyện tập, vận dụng, kiểm tra và ôn nối thành một vòng trong khu hiện tại. Mỗi chế độ có mục tiêu đã ghi trong dữ liệu. |
| 5. AI | Phản hồi có bằng chứng từ bài người chơi, phân loại, gợi ý, giải thích và bài luyện. Đo trên bộ chuẩn độc lập trước khi dùng điểm để tăng độ khó. |
| 6. Adaptive Learning | Lỗi và mục tiêu được lưu, có lịch ôn và nhiệm vụ tiếp nối. Có thể giải thích vì sao game đề xuất bài. |
| 7. QA Testing | Báo cáo kỹ thuật, học thuật, bộ trước/sau và các mục còn chưa đủ dữ liệu. |
| 8. Release | Bản Windows khởi động, vượt các cổng dữ liệu và QA, có quy trình phục hồi phiên bản nội dung. |

## Bằng chứng và tiêu chí còn mở

- **Giai đoạn 5 (AI).** Rubric đã nối vào bài đầu vào Nói và Viết. Trường hợp phản biện yêu cầu đoạn trích có cả ý kiến phản đối lẫn phần trả lời. Các cách diễn đạt gián tiếp mà bộ lọc chưa kiểm chứng được sẽ hiện **Chưa đủ căn cứ**. Cần tiếp tục kiểm tra bài nhiều ý bằng mẫu mới trước khi dùng kết quả để nâng cấp hoặc phát hành gói rubric.
- **Giai đoạn 6 (Học thích ứng).** Nghe và Đọc có lịch riêng từ A1 đến C2, lưu theo tuổi và cấp. Mục tiêu cuối buổi học giúp chọn kỹ năng khi có nhiều bài đến hạn và mở bài luyện trong ngày trống. Mỗi kỹ năng luân phiên một bài theo tuổi và hai bài chung theo cấp. Kiểm tra cấu trúc và tín hiệu bằng `node tools/learning-review/check-age-review.mjs`. Điền từ A1–A2 vẫn mở nhiệm vụ ở Rừng. Còn cần tăng số ngữ cảnh theo tuổi, đo mức ghi nhớ trên dữ liệu người học và kiểm chứng cách chấm trước khi tự hẹn bài Nói và Viết theo lỗi.


- **Windows.** Đã đọc lại ba báo cáo XML của lượt `phase-1-windows-acceptance-20261216-150237-158` trong `Logs/`. Ca đánh giá kiểm tra đề theo tuổi, phát clip và phản hồi. Ca mô hình giọng nói nâng cao tùy chọn chưa được chạy trong lượt 30 ca này.
- **Đơn vị Bữa sáng cùng Mira.** Ba lượt Windows liên tiếp đạt 33/33 ca. Bài kiểm thử mới đi từ chọn Pre-A1 tới bài Mira, phát bốn clip, quay lại bài đang dở, chấm biến thể đúng của câu viết, ôn bằng câu mới và chuyển sang bài A1. Báo cáo nằm trong `Logs/phase-1-windows-acceptance-20261216-160910-002/verified-replay/`.
- **Công cụ và Studio.** Chạy lại 18 ca Node của công cụ rà nội dung và playtest, cả 18 đạt. Lượt kiểm tra Studio chạy ẩn xác nhận luồng bàn phím, soạn nháp, lưu, tìm, sắp xếp và xuất bản vào fixture riêng.
- **Nội dung.** Các báo cáo cục bộ dưới '.learning-review/' bao phủ một số bộ Mira, Thư viện, sân chơi và bài đầu vào cũ. Kết quả này chưa đo được tỷ lệ bao phủ của toàn bộ nội dung bản tổng.
- **AI.** Lần chạy mẫu Qwen cục bộ đạt trọn tiêu chí 2/10, đúng nhãn ngữ pháp 6/10, đúng nhãn đáp ứng đề 7/10 và đạt tiêu chí sửa lỗi 0/3. Hai kết luận đúng ý thiếu trích dẫn nguyên văn. Năm câu sai hoặc thiếu ý có thể được mô hình chấp nhận nếu dùng kết luận và trích dẫn trực tiếp. Ví dụ, câu thiếu giờ hẹn và bài B2 thiếu nhược điểm đều bị đánh dấu đúng ý; câu “I bought a apple.” bị đánh dấu đúng ngữ pháp dù mô hình đưa ra “an apple”. Phép đo này dùng mẫu độc lập ở đầu ra mô hình trước xử lý C#; 95% vẫn là mục tiêu cần nghiệm thu đầu-cuối. [Cách chạy và tiêu chí](08_CONTENT_QA_AND_METRICS.md#đo-chất-lượng-ai-cục-bộ)
- **Chỉ số phát hành.** Đếm tỷ lệ có cấp, mục tiêu, đáp án hoặc rubric, bằng chứng duyệt theo số mục đang phát hành. Đo chấm câu đóng bằng đáp án cố định và giữ sai số riêng với phản hồi AI. Chưa tính phần trăm hoàn thành khi chưa có danh mục và mẫu số đầy đủ.
- **Ưu tiên tiếp theo.** Chuẩn hóa một đơn vị Pre-A1/A1 đi từ Mira tới Thư viện trước. Gắn mục tiêu và tiêu chí chấm ngay ở nguồn dữ liệu để có thể kiểm tra, ôn và mở rộng sang các cấp khác.
