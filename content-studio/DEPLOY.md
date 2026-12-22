# Đưa English Adventure Studio lên Cloudflare

Dùng Node.js 24. Giữ nguyên cấu trúc thư mục sau khi giải nén. Chạy các lệnh trong PowerShell tại thư mục content-studio.

```powershell
npm.cmd ci
npm.cmd run setup
npm.cmd test
npm.cmd run preview:deploy
npm.cmd run login
npm.cmd run deploy
```

Lệnh setup tạo hai khóa ngẫu nhiên trong .dev.vars và không ghi đè khóa cũ. Bản ZIP không chứa khóa. Lưu bản sao riêng an toàn của .dev.vars để triển khai lại cùng dịch vụ. Không đăng tệp này lên Git hoặc gửi cho người chơi. Nếu dùng máy hiện tại đã cài đặt, chỉ cần login và deploy.

CLI sẽ dùng tài khoản mà bạn đăng nhập. Kiểm tra tài khoản và tên dịch vụ trước khi xác nhận. Worker có tên english-adventure-studio, liên kết DB dùng D1 english-adventure-content. Nếu tài khoản đã có dự án khác trùng tên, sửa tên trong cloudflare.config.ts trước khi triển khai. Lệnh deploy có thể cấp tài nguyên và phát sinh phí theo gói Cloudflare. URL thực tế sẽ hiện sau khi deploy.

Mở URL HTTPS vừa nhận. Tên đăng nhập là admin. Mật khẩu là giá trị STUDIO_PASSWORD trong .dev.vars. Mục Nhiệm vụ nằm tại /guardians.html. Nếu thiếu khóa, dịch vụ từ chối truy cập. Khi muốn đổi khóa, thay giá trị bằng chuỗi ngẫu nhiên riêng dài ít nhất 32 ký tự ASCII rồi deploy lại.

## Dữ liệu và AI

Cloudflare D1 lưu bản nháp và bản đã xuất bản riêng. Lần đầu có 18 nhiệm vụ gốc và danh sách câu hỏi, lộ trình bổ sung trống. Bản nháp cũ trên PC không tự tải lên. Chức năng soạn bài AI là tùy chọn. Thêm GEMINI_API_KEY hoặc OPENAI_API_KEY vào .dev.vars trước khi deploy nếu muốn dùng. Dùng khóa mới nếu khóa cũ từng được gửi qua chat. Khi tạo đề xuất, chủ đề và thông tin bài luyện được gửi tới nhà cung cấp AI. Không đưa thông tin cá nhân vào đề.

Nếu Gemini từ chối yêu cầu hoặc không có khóa, Studio thử Workers AI. Chủ đề và thông tin bài học có thể được gửi tới cả hai dịch vụ và tính vào hạn mức tương ứng. Kiểm tra bản nháp trước khi xuất bản.

## Đồng bộ về Windows

Tạo tài khoản từ web hoặc ngay trong game Windows. Dùng cùng tên và mật khẩu ít nhất 6 ký tự ở cả hai nơi. Không cần tải tệp khóa. Phiên đăng nhập game chỉ nằm trong bộ nhớ, hết hạn sau 12 giờ. Mở Đổi hồ sơ để xem trạng thái hoặc đăng xuất.

Sau khi đăng nhập, game tải ba hồ sơ của tài khoản và kiểm tra nội dung đã xuất bản. Mỗi lần lưu, game lưu tạm trên máy rồi gửi tiến độ lên D1. Dữ liệu gồm hồ sơ đánh giá, kết quả, nhiệm vụ và cả các bài viết nháp được game lưu. Game không đồng bộ tệp ghi âm. Khi gián đoạn mạng, game thử lại sau 15 giây hoặc ở lần đăng nhập tiếp theo. Nếu cùng một phiên bản bị sửa trên hai máy, hãy đăng nhập lại và chọn bản muốn giữ. Bản còn lại sẽ bị thay thế.

Chơi trên máy giữ nguyên ba hồ sơ cũ và không gửi tiến độ. Không có bước tự nhập các hồ sơ dùng chung vào tài khoản cá nhân. Nếu tự triển khai sang tên miền khác, đổi Host trong CloudPlayer.cs và xây dựng lại game.

## Soạn bài nghe, nói và viết

Đăng nhập quản trị trên Cloudflare, mở **Nghe, nói, viết**. Chọn kỹ năng, tạo bài hoặc chọn bài có sẵn. Chọn A1–C2, nhóm tuổi và mục tiêu trước khi lưu.

- Bài nghe dùng tệp 0,5–45 giây, tối đa 16 MB. Trình duyệt giải mã về PCM 16 kHz, mono, 16 bit. Nghe thử, nhập lời thoại, ba phương án, đáp án và lý do. Tệp được lưu riêng trong D1. Chỉ bài đã xuất bản mới được game tải.
- Với nói và viết, nhập 2–5 tiêu chí độc lập bằng tiếng Anh, mỗi dòng một ý có thể kiểm chứng từ bài làm. Bổ sung bài mẫu. Bài viết có số từ tối thiểu và giới hạn gợi ý. Game kiểm tra tối đa 180 từ.
- Bấm **Lưu nháp** rồi **Xuất bản**. Xuất bản áp dụng cho cả câu đọc, lộ trình và các bài luyện thêm trong cùng bản nháp. Game nhận bản mới sau khi đăng nhập. Vào **Thư viện → Luyện thêm** với hồ sơ phù hợp. Nếu một bản ghi không tải được, game giữ bộ bài đã lưu trước đó.
- Đây là ngân hàng bổ sung, không thay đổi đề đánh giá đầu vào đóng gói cùng game. Xóa bài khỏi bản xuất bản sẽ chặn tải mới. Dữ liệu tệp cũ vẫn còn trong D1 và bộ nhớ đệm máy từng tải.

## Tiến độ học

Trang tài khoản đọc kết quả Thư viện từ bản lưu của người chơi. Bộ lọc hồ sơ, nhóm tuổi và cấp độ tách riêng các lần luyện. Kết quả ngày 1, 7 và 30 lấy lần tự làm đầu tiên đúng ngày theo lịch máy, tính từ lần tự làm đúng đầu tiên của từng kỹ năng. Không tính lượt dùng trợ giúp. Dấu — cũng áp dụng cho bản cũ và ngày bỏ lỡ. Lịch ôn bù vẫn hoạt động độc lập.

## Chạy thử

npm.cmd run dev khởi động trình mô phỏng trên 127.0.0.1:8791. Không đưa cổng phát triển này ra Internet. npm.cmd start giữ cách soạn bài cục bộ cũ trên 127.0.0.1:4173, lưu trực tiếp vào máy. Tránh xuất bản cục bộ và đồng bộ từ Cloudflare cùng lúc vì cả hai ghi cùng tệp game.

Tài liệu [Cloudflare CLI](https://developers.cloudflare.com/cf/projects/cloudflare-config/) và [D1](https://developers.cloudflare.com/d1/worker-api/d1-database/).
