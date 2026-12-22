# English Adventure World

Đặc tả sản phẩm và roadmap nằm ở [bộ mô tả](ProjectNotes/README.md).

## Phase 1 — Nền tảng kỹ thuật

Unity và NestJS nằm chung một repo Git để có thể cập nhật cùng tài liệu và hợp đồng API. Client dùng Unity 6.5 phiên bản `6000.5.8f1`, URP và uGUI. Nghiệm thu trên Windows x64 trước, sau đó tích hợp Android và iOS khi bản desktop ổn định.

| Hạng mục | Tiêu chí nghiệm thu |
| --- | --- |
| Unity | Bản Windows mở bài đánh giá trước menu, vào làng bằng nút bắt đầu, di chuyển, gặp Mira và chuyển sang màn Learning. |
| PostgreSQL và API | Chạy migration được nhiều lần, health trả 200 sau migration và 503 khi schema chưa sẵn sàng. |
| Khung xác thực | Đăng ký, đăng nhập và đọc hồ sơ của chính tài khoản bằng JWT; request sai bị từ chối. |
| CI | Workflow GitHub Actions chạy build TypeScript và kiểm thử API với PostgreSQL. |

### Bài luyện bổ sung

Quản trị viên dùng [trang soạn nghe, nói, viết](https://english-adventure-studio.hieupham101097.workers.dev/activities.html). Sau khi xuất bản, người chơi đăng nhập lại rồi chọn **Thư viện → Luyện thêm**. Xem [hướng dẫn và giới hạn](content-studio/DEPLOY.md).

### Tiến độ theo tài khoản

Đăng nhập trên web để xem kết quả Thư viện theo hồ sơ, nhóm tuổi và cấp độ. Xem [quy tắc tính ngày ôn](content-studio/DEPLOY.md#tiến-độ-học). Dữ liệu cũ giữ nguyên số lượt luyện. Không suy ra kết quả ngày 1, 7, 30 từ các lượt trước khi có tính năng này.

### Chạy bản Windows

Mở `Builds/Windows/BanTong/EnglishAdventureWorld.exe`. Khi chép sang máy khác, giải nén toàn bộ `Builds/EnglishAdventureWorld-BanTong-Windows-x64.zip` rồi mở file game trong thư mục giải nén. [Tệp cần có trong bản Windows Unity](https://docs.unity.com/en-us/engine/6000.5/manual/platform-specific/windows/standalone-binaries)

### Chạy Unity

1. Trong Unity Hub, cài Editor `6000.5.8f1` và kích hoạt license.
2. Dùng **Add → Add project from disk** và chọn thư mục gốc của repo. Mở `Assets/_Project/Scenes/Bootstrap.unity` rồi nhấn Play. Starter Village là cảnh 2D nhìn từ trên xuống, có đường từ cổng vào quảng trường. Mira trong làng và trong hội thoại dùng cùng một hình.
3. Lần đầu, chọn độ tuổi, mục tiêu và cấp muốn thử. Mọi lựa chọn đều mở bài đánh giá Nghe, Nói, Đọc và Viết. **Làm bài đánh giá** bắt đầu từ A1. Phải trả lời Nghe và Đọc trước khi lưu, trừ khi không tải được tệp nghe. Thiếu micro hoặc chưa nộp bài viết sẽ được ghi là chưa đánh giá. Nếu chưa đủ bằng chứng ở A1, game cho phép bắt đầu tạm ở mức cơ bản. Nếu chưa đạt cấp cao hơn, game giữ cấp đã đạt trong cùng lượt hoặc đề nghị thử đề thấp hơn. Chỉ khi đạt cả bốn kỹ năng mới có thể thử cấp tiếp theo. Chọn **Tới menu chính** để lưu. Hồ sơ cũ vẫn mở được qua menu và có thể chọn **Đánh giá lại**.
   - **Đổi hồ sơ** ở màn hình chọn tuổi hoặc menu chính cho phép chọn một trong ba người chơi. Người chơi 1 giữ dữ liệu từ phiên bản cũ. Mỗi người có kết quả đánh giá, lượt đề, tiến độ học, bản nháp, trận đấu và huy hiệu riêng. Game nhớ lựa chọn trên tài khoản Windows hiện tại. Ai dùng chung tài khoản Windows cũng có thể chuyển hồ sơ.
4. Dùng **WASD**, phím mũi tên hoặc các nút trên màn hình. Đi tới Mira ở quảng trường, bấm **Gặp Mira** hoặc **E**. Từ màn Learning, chọn **Về làng**. Dùng **Về menu** để quay về menu hoặc **Esc** để quay lại.

Thư viện ở bên trái quảng trường có sáu cấp **A1, A2, B1, B2, C1, C2**. Mục **Bài của bạn** mở cấp đã chọn hoặc được gợi ý. Bài nói và viết theo hồ sơ dùng tình huống phù hợp với độ tuổi và mục tiêu. Bài nghe và đọc dùng bộ câu cùng cấp. Bản nháp và tiến độ nói, viết lưu riêng theo chủ đề. Bài đầu vào có 54 đề. Mỗi nhóm tuổi dưới 13, 13–17 và từ 18 tuổi có ba đề ở mỗi cấp A1–C2. Game ghi nhớ lượt đề riêng theo tuổi và cấp. Mỗi lần bắt đầu lại ở cấp đó sẽ chuyển sang đề tiếp theo, sau đề thứ ba sẽ quay lại đề đầu. Quay lại giữa các kỹ năng trong cùng đề vẫn giữ nguyên nội dung. Nếu bỏ qua độ tuổi, game dùng đề tình huống chung. Phần Nói dùng micro, phần Viết yêu cầu tự viết, và cả hai dùng bộ đánh giá AI cục bộ. Chọn **Xem nhận xét** ở cuối bài để đối chiếu đáp án Nghe và Đọc, xem lỗi Nói và Viết, cấu trúc, nghĩa ví dụ và cách dùng thì. Phần bỏ qua hoặc chưa chấm được hiện **Chưa đánh giá**. Kết quả gợi ý cấp bắt đầu trong game. [Khung CEFR của Hội đồng châu Âu](https://rm.coe.int/common-european-framework-reference-for-languages-learning-teaching/16809ea0d4)

Trong **Thư viện → Tiến bộ**, mỗi cấp có lịch cho Nghe, Nói, Đọc và Viết. Chọn kỹ năng để luyện. Game ưu tiên bài đến hạn, sau đó đến kỹ năng chưa tự làm và kỹ năng có tỷ lệ tự làm đúng thấp. Lịch tính từ lần tự làm đúng đầu tiên, với các mốc 1, 7 và 30 ngày. Khi tự làm sai, game hẹn ôn lại ngày hôm sau. Lượt dùng trợ giúp được đếm riêng. Kết quả AI chưa đủ căn cứ không tính là sai. Bảng chỉ ghi hoạt động Thư viện từ phiên bản này, không suy điểm từ huy hiệu.

Mỗi cấp trong Thư viện có hai bài liền nhau, mỗi bài gồm bốn kỹ năng. Chọn **Bài tiếp theo** để luyện một tình huống mới cùng cấp. Bản nháp và tiến độ của hai bài lưu riêng. **Tra cứu** trong từng bài mở mục tiêu, cách làm bốn kỹ năng, từ vựng trọng tâm với phiên âm Anh Mỹ, từ loại, nghĩa, cách kết hợp từ và ví dụ có dịch, cùng cấu trúc ngữ pháp có ví dụ. Quay lại từ tra cứu giữ lời thoại đang xem hoặc bản nháp đang viết. Audio của sáu bài tiếp theo dùng giọng Piper LJSpeech Medium. [Nguồn giọng đọc](https://huggingface.co/rhasspy/piper-voices/blob/v1.0.0/en/en_US/ljspeech/medium/MODEL_CARD)

Chọn **Ôn nhanh** trong bài học để làm các câu chọn đáp án, xếp câu, điền từ, tự dịch Anh–Việt và viết lại câu từ trí nhớ. Bộ câu dựa trên cấp đang mở và nhóm tuổi trong hồ sơ. Tranh minh họa thay đổi theo câu hỏi trong vườn học, trên đường mòn và trong làng. Ví dụ, ở B1 người lớn, câu về máy in dùng tranh văn phòng, còn câu nhận đơn hàng dùng tranh quầy giao hàng. Có thể mở gợi ý khi cần. Sau mỗi câu, game hiện phần đã trả lời, câu mẫu, bản dịch và chú thích. **Ôn câu cần xem lại** gom các câu còn khác mẫu trong lượt hiện tại. Bản dịch hoặc câu viết khác mẫu được đưa ra để tự đối chiếu với những ý và cấu trúc cần giữ.

Trong **Tự dịch**, **Viết lại câu** và **Dịch Việt–Anh**, mỗi câu có ít nhất ba cách trả lời được chấp nhận. Nếu khớp một lỗi đã biết, game chỉ rõ phần cần sửa và lý do. Câu chưa nhận ra được đưa ra để đối chiếu. Mở **Ôn hôm nay** ở cùng cấp để luyện lại lỗi đã biết từ ngày hôm sau. Mỗi chiều dịch và bài viết có lịch riêng theo nhóm tuổi và cấp. Nếu tự làm đúng, lần sau cách 3 ngày, rồi 7 ngày. Khi dùng gợi ý hoặc lặp lại lỗi đã biết, bài quay lại sau 1 ngày. Câu chưa xác định không thay đổi lịch. Game lưu lịch ôn, không lưu nội dung câu trả lời trong lịch.

**Luyện theo chặng** có ba chặng ngắn và một chặng tổng hợp. **Từ vựng và đọc** ghép từ với nghĩa và tìm ý trong đoạn đọc. **Nghe và nói** nghe chọn ý, nghe chép chính tả và nói lại câu mẫu qua micro. **Hội thoại và viết** chọn lời đáp, sửa câu và dịch Việt–Anh. **Luyện tổng hợp** xen kẽ cả tám dạng. Nút **Ôn câu đã lưu** mở các dạng còn cần luyện theo cấp và nhóm tuổi, kể cả lượt nói bỏ qua. Sau khi mở lại game, vào lại Thư viện và cấp đang học để tiếp tục ôn. Phần nói lại dùng bộ nhận dạng lời có sẵn trong bản Windows để đối chiếu từ và thứ tự từ; kết quả này chỉ mô tả lời được nhận dạng.

Trên Windows, dùng phím mũi tên để chuyển giữa các đáp án trong Thư viện. Vạch ở cạnh trái cho biết nút đang được chọn. Khi phần giải thích dài hơn khung, dùng con lăn chuột hoặc kéo thanh cuộn bên phải để đọc tiếp.

Trong **Luyện theo chặng → Buổi học 4 kỹ năng**, xem cụm từ trọng tâm, câu mẫu có bản dịch và cách phân biệt với cụm dễ nhầm. Buổi học nối bài Nghe và Đọc với hai nhiệm vụ mở cùng chủ đề. Phần Nói mở micro và hiển thị lời nhận dạng để tự đối chiếu với ý cần có. Phần Viết hiện bài đã nhập, câu mẫu và bản dịch để tự so sánh. Cuối buổi, chọn kỹ năng muốn học tiếp. Game lưu lựa chọn theo cấp và nhóm tuổi, rồi hiện nút mở thẳng kỹ năng đó ở lần sau.

Trong **Thư viện → A1–C2 → Ôn hôm nay**, game hẹn ôn khi bạn chọn sai ở phần Nghe hoặc Đọc của bài học hoặc ở lần trả lời đầu trong chặng. Hai kỹ năng có lịch riêng trên máy theo nhóm tuổi và cấp. Nếu cả hai đến hạn, game ưu tiên mục tiêu bạn chọn rồi đến bài quá hạn lâu hơn. Khi chưa có bài Nghe, Đọc, Dịch hoặc Viết đến hạn, bạn có thể mở mục tiêu đã lưu hoặc bắt đầu buổi học bốn kỹ năng.

Mỗi kỹ năng Nghe và Đọc có một bài riêng theo nhóm tuổi và hai bài chung theo cấp để luân phiên. Khi bạn không cung cấp tuổi, game dùng tình huống của nhóm thiếu niên và lưu lịch riêng. Lịch cũ vẫn giữ bài đã hẹn. Chọn sai thì ôn lại hôm sau. Tự trả lời đúng khi ôn thì lần sau cách 3 ngày, sau đó 7 ngày. Nếu chưa bật âm thanh hoặc đã mở lời thoại, trả lời đúng bài Nghe vẫn được hẹn lại hôm sau. Game ghi nhận thao tác bật âm thanh, chưa xác định bạn nghe hết đoạn. Lịch này không thay đổi cấp tiếng Anh.

Trong A1–A2, trả lời sai câu **Điền từ** ở **Ôn nhanh** sẽ hẹn một câu khác cùng mục tiêu vào hôm sau. Vào **Thư viện → A1 hoặc A2 → Ôn hôm nay** để xem hạn. Khi làm đúng, game giãn lượt ôn tiếp theo ra 3 ngày rồi 7 ngày. Lần đầu làm đúng ở lượt ôn mở **Chỉ dẫn của Mira** trong Rừng nếu cấp đang chơi khớp cấp đã ôn. Trả lời đúng rồi chọn **Đi theo chỉ dẫn** để nhân vật tự đi đến mốc tương ứng. Lịch và dấu hoàn thành lưu trên máy theo nhóm tuổi và cấp.

Với câu Nghe và Đọc có sẵn trong Thư viện, trả lời đúng sẽ mở lời giải cho cả ba lựa chọn. Sau khi trả lời sai, có thể thử lại từ gợi ý hoặc chọn **Xem giải thích** để xem nghĩa, lý do và tình huống phù hợp với từng lựa chọn.

Trong bài Đọc, chọn **Đọc thành tiếng**. Trong bài Nói, chọn **Nói qua micro**. Bấm **Bắt đầu thu → Dừng thu** và có thể nghe lại trước khi bấm **Kiểm tra**. Bài đọc đối chiếu từng từ với đoạn mẫu. Bài nói nhận hai nhận xét riêng về ngữ pháp và việc đáp ứng đề. Nút **Lời nhận dạng** cho thấy phần game đã nghe được.

Trong **Viết**, bài đầu mỗi cấp có đề theo chủ đề và hai dạng văn bản phù hợp với cấp. Bài tiếp theo có một đề mới gắn với tình huống của bài. Xem các ý cần có, rồi viết câu trả lời. **Kiểm tra bài** dùng mô hình trên máy để xem ngữ pháp và mức độ đáp ứng đề. **Xem bài mẫu** cho phép tự đối chiếu. Bản nháp lưu theo đề, cấp và hồ sơ luyện tập.

Trong Thư viện, **Đã xem mẫu** chỉ ghi nhận bạn đã mở mẫu. **Chưa chấm** nghĩa là có câu trả lời nhưng chưa đủ căn cứ đánh giá. **Cần sửa** nghĩa là bộ chấm tìm thấy lỗi. **Đã đạt** được giữ khi đã có một lần đạt yêu cầu của kỹ năng trong bài đó. Dấu ✓ trên cấp cần đủ bốn kỹ năng ở cả hai bài. Các lượt Nói, Viết từ bản trước hiển thị **Lịch sử cũ** vì dữ liệu cũ không phân biệt xem mẫu và làm bài. Bản nháp vẫn được giữ. Trong buổi học bốn kỹ năng, phần tự đối chiếu Nói và Viết hiển thị **Có bài, chưa chấm**.

Windows dùng Whisper và Qwen chạy cục bộ, gồm các mô hình đi kèm bản tổng. Game giữ âm thanh trong bộ nhớ khi thu và xóa các tệp tạm sau lượt nhận dạng. Phản hồi ngữ pháp và ý nghĩa dựa trên bản nhận dạng tự động. Phần đọc thành tiếng đối chiếu từ và thứ tự, còn độ chính xác phát âm từng âm cần một phương pháp đánh giá riêng. [Whisper](https://github.com/ggml-org/whisper.cpp) · [Qwen2.5-1.5B-Instruct](https://huggingface.co/Qwen/Qwen2.5-1.5B-Instruct-GGUF)

Đi xuống cuối đường quảng trường và chọn **Ra vườn học**. Góc bên trái vào bài nói, góc bên phải vào bài viết. Đi lên đầu đường để trở về quảng trường. Bấm **E** hoặc nút tương ứng khi đến gần.

Đi tiếp xuống phía nam của Vườn học để **Vào rừng**. Bấm **Biển chỉ đường**, **Vòm đá**, **Cầu gỗ** hoặc **Quái Rêu** trên bản đồ để nhân vật đi theo lối mòn tới đó và tương tác. Bạn cũng có thể tự di chuyển rồi nhấn **E** khi đứng gần. Đọc chỉ dẫn tiếng Anh, dùng **Bản dịch** khi cần và thử lối phù hợp. Lối đúng lưu dấu đường. Trả lời thử thách của Quái Rêu để mở cổng và đi tiếp tới **Hầm ngục**.

Trên PC, dùng **WASD** hoặc các phím mũi tên để di chuyển. Cụm nút điều hướng trên màn hình dành cho thiết bị di động.

Trong **Hầm ngục**, nghe **Đá vọng âm** rồi đi tới cửa được chỉ dẫn trong ba cửa **Crystal Door**, **Flame Door** và **Pillar Door**. Cửa đúng nâng song sắt để bạn bước qua. Tới Vệ Binh Đá, nghe mật lệnh rồi chạm hai biểu tượng theo thứ tự để mở cổng trên. Mỗi cấp A1–C2 có hai đoạn nghe riêng, có nút nghe lại và lời thoại tùy chọn. Mười hai clip tiếng Anh Mỹ đi kèm game được tạo bằng Piper LJSpeech Medium. [Model card của giọng đọc](https://huggingface.co/rhasspy/piper-voices/blob/v1.0.0/en/en_US/ljspeech/medium/MODEL_CARD)

Chọn **Nhiệm vụ** ở góc trên bên phải của Rừng, Hầm ngục hoặc Chiến trường để xem mục tiêu. Sau khi vượt ải, mở lại nút này để đối thoại với quái canh giữ khu vực. Chọn đúng hai lời đáp tiếng Anh để nhận huy hiệu. Chọn **Để sau** để giữ lượt đã vượt qua. Mở lại nhiệm vụ đã hoàn thành để xem lời thoại và cách dùng từ.

Chọn **Luyện nói** trong bộ huy hiệu để đọc lại từng lời đáp hoặc **Tự trả lời** theo tình huống mới. Game ưu tiên câu từng chọn sai và chưa đọc khớp mẫu. Khi bạn chọn **Kiểm tra**, bộ nhận dạng trên máy đối chiếu câu đọc với văn bản hoặc gửi lời nhận dạng tới mô hình cục bộ để nhận xét ngữ pháp và ý của câu tự nói. Bạn có thể nghe bản ghi và xem lời nhận dạng. Chỉ kết quả đạt mới đánh dấu bài luyện. Đọc khớp từ chưa đo được độ chính xác từng âm. Trạng thái luyện nói được lưu theo người chơi, khu và cấp, độc lập với huy hiệu và kết quả đầu vào.

Mỗi cấp A1–C2 có ba huy hiệu riêng gồm Lá Rừng, Đá Vọng Âm và Khiên Cổ. Mỗi huy hiệu cho phép hồi một máu mỗi trận. Khi còn một hoặc hai máu, chọn **Hồi 1 máu** dưới thanh máu. Số trên nút là lượt hồi còn lại. Rút lui giữ số lượt đã dùng. Khi đấu lại sau thất bại hoặc bắt đầu trận mới, bạn được dùng lại các huy hiệu. Huy hiệu lưu theo cấp trên máy và không thay đổi kết quả đánh giá tiếng Anh.

Ở **Chiến trường**, đến gần Giáp Cổ và chọn **Thách đấu**. Đọc chỉ dẫn tiếng Anh rồi chọn đáp án để tấn công. Mỗi câu đúng phá một lớp khiên. Nếu sai, Giáp Cổ phản công và bạn mất một máu. Chọn **Đỡ đòn** trước khi trả lời để chặn phản công ở lượt đó. Bạn chỉ có một lần đỡ mỗi trận, kể cả khi trả lời đúng. Khi hết ba máu, chọn **Đấu lại**. Lớp khiên đã phá trong thử thách chính vẫn được lưu theo cấp.

Sau khi chiến thắng, chọn **Đấu luyện** ngay trên Chiến trường để luyện Nghe rồi Đọc ở cấp hiện tại. Bật đoạn nghe để mở các lựa chọn. Mỗi trận thắng chuyển sang bộ đề tiếp theo trong vòng ba bộ, gồm một bộ theo tuổi và hai bộ dùng chung. Câu sai được đưa vào lịch ôn của kỹ năng tương ứng. Rút lui giữ nguyên máu, số lớp khiên đã phá và lượt đỡ. Nếu đã bấm đỡ nhưng chưa trả lời, đòn đỡ vẫn có hiệu lực khi quay lại. Lượt Nghe chưa trả lời cần phát lại đoạn nghe. Nếu đã qua Nghe, bạn tiếp tục từ Đọc. Khi hết máu, chọn **Đấu lại** để hồi máu và nhận lại một lượt đỡ. Đấu luyện bắt đầu lại từ Nghe và chỉ đổi bộ đề khi thắng.

Trạng thái trận chính lưu theo cấp cùng với tiến độ Chiến trường. Trạng thái đấu luyện lưu theo nhóm tuổi và cấp. Bản cũ chưa lưu máu và lượt đỡ sẽ tiếp tục từ lớp khiên đã lưu với ba máu và một lần đỡ.

**Ôn nhanh** và **Buổi học 4 kỹ năng** dùng chín tranh chủ đề trong `Visuals/LessonScenes.png`. Mỗi hàng ứng với một nhóm tuổi, mỗi cột ứng với một cặp cấp A, B hoặc C.

### Web soạn nội dung bổ sung

[Xem cách triển khai Cloudflare Workers, D1 và đồng bộ về Windows](content-studio/DEPLOY.md). Phiên bản web trên Cloudflare tách bản nháp khỏi nội dung đã xuất bản. Đăng nhập trực tiếp trong game Windows bằng tài khoản web để tải nội dung đã xuất bản và đồng bộ tiến độ ba hồ sơ. Chơi trên máy giữ riêng dữ liệu cũ.

Chạy từ thư mục gốc bằng Node.js 24 rồi mở [trang soạn bài](http://127.0.0.1:4173).

```powershell
node --env-file-if-exists=.env content-studio/server.mjs
```

- **Câu hỏi** nhận đoạn đọc, câu hỏi, ba lựa chọn, đáp án, gợi ý và lời giải. Trong game, vào **Thư viện → Câu hỏi bổ sung** bằng hồ sơ phù hợp.
- **Lộ trình** nhận tối đa tám bước nghe, nói, đọc hoặc viết, mỗi bước mở bài luyện tương ứng. Trong game, lộ trình phù hợp hiện sau khi chọn điểm bắt đầu và trong **Thư viện → Bài của bạn**. Game ưu tiên lộ trình khớp cả tuổi lẫn mục tiêu, sau đó đến lộ trình khớp tuổi, khớp mục tiêu và lộ trình chung.
- Hai loại nội dung đều chọn được cấp **A1–C2**, nhóm tuổi và mục tiêu. Bấm **Lưu bản nháp** rồi **Xuất bản vào game**. Sau khi xuất bản, vào lại Thư viện hoặc xem lại kết quả đánh giá trên bản tổng.
- Mục **Soạn nháp với AI** gửi chủ đề, cấp, nhóm tuổi và mục tiêu biên soạn để tạo đề xuất. Dùng biến môi trường `GEMINI_API_KEY` hoặc `OPENAI_API_KEY` như phần AI bên dưới. Khi có cả hai khóa, Gemini được ưu tiên. Đề xuất AI ở trong biểu mẫu cho tới khi bạn lưu.

Trong **Nhiệm vụ**, chọn một khu và cấp để sửa tên quái, tên huy hiệu, hai lượt thoại, đáp án, giải thích, đề nói và ví dụ. **Lưu nháp** giữ thay đổi ở web. **Xuất bản vào game** ghi `StudioGuardians.json` vào cùng thư mục với `StudioLearning.json`. Mở lại game để đọc bản mới. Nếu tệp nhiệm vụ không hợp lệ, game dùng bộ 18 nhiệm vụ đi kèm. Huy hiệu vẫn gắn với khu và cấp, giữ hiệu lực hồi một máu mỗi trận.

Web chỉ lắng nghe trên `127.0.0.1`. Bản nháp nằm trong `content-studio/data/`. Bản xuất bản nằm ở `%USERPROFILE%\AppData\LocalLow\English Adventure\English Adventure World\StudioLearning.json`. Unity trên cùng máy đọc tệp này khi mở Thư viện hoặc màn hình gợi ý sau đánh giá. Khi không có tệp hợp lệ, game dùng nội dung đi kèm. [Thư mục persistentDataPath của Unity trên Windows](https://docs.unity.com/en-us/engine/6000.0/script-reference/unityengine/application/persistentdatapath)

Kiểm thử web dùng Microsoft Edge chạy ẩn với dữ liệu tách riêng. Lệnh dưới in đường dẫn tệp xuất bản dùng cho bộ kiểm thử Windows. Có thể đặt biến `ENGLISH_STUDIO_QA_CONTENT` bằng đường dẫn đó trước khi chạy `tools/test-windows-foundation.ps1`.

```powershell
npm.cmd install --prefix Logs/content-studio-tools --no-audit --no-fund playwright-core
node content-studio/verify.mjs
```

### Bài luyện của Mira

Chọn **Pre-A1** lúc thiết lập hồ sơ và làm bài đầu vào cơ bản để gặp Mira và bắt đầu với **Bữa sáng cùng Mira**. Nếu người chơi đã trả lời nhưng sai cả Nghe và Đọc ở vòng A1, kết quả sẽ gợi ý cùng bài nhập môn. Hồ sơ từ A1 trở lên có thể mở bài qua nút **Bữa sáng cùng Mira** khi gặp NPC. Bài dùng từ *eat*, đi từ nghe và nhận diện tới chia *eat/eats*, tập hỏi qua micro hoặc tự luyện, báo lại thông tin, làm hai câu kiểm tra và ôn bằng câu mới. Game lưu bước đã hoàn thành và điểm kiểm tra theo phiên bản của đơn vị. Chọn **Học tiếp A1** để mở bài Mira đã có.

Đơn vị này dùng dữ liệu [MiraBreakfast.json](Assets/_Project/Resources/MiraBreakfast.json) và bốn clip tiếng Anh tổng hợp bằng giọng tiếng Anh Mỹ cài sẵn trên Windows. Mỗi hoạt động có mã, giai đoạn, cấp, mục tiêu, cách chấm và giải thích nếu áp dụng. Phần kiểm tra viết dùng câu có yêu cầu từ cụ thể và chấp nhận các trật tự đúng đã ghi trong dữ liệu. Luyện nói qua micro đối chiếu từ trong câu. Hai câu kiểm tra đo mục tiêu của đơn vị.

Mira có bài A1 mẫu gồm nghe rồi chọn giờ, trả lời lời mời giới thiệu tên, đọc thông báo thư viện và xếp từ thành câu. Trắc nghiệm và xếp từ hiện gợi ý khi sai và giải thích khi đúng. Phần nói có kiểm tra qua micro và lựa chọn tự luyện. Phần đọc có bài đọc thành tiếng. Lượt đầu lưu tiến độ trên thiết bị. Hai mẫu giọng Anh Mỹ được tạo cục bộ bằng Piper, giọng LJSpeech Medium. [Nguồn giọng và thông tin giấy phép dữ liệu](https://huggingface.co/rhasspy/piper-voices/blob/v1.0.0/en/en_US/ljspeech/medium/MODEL_CARD)

Trong lời chào của Mira, chọn **Từ vựng** để xem 10 từ và cụm từ A1 về sinh hoạt hằng ngày. Mỗi mục có nghĩa tiếng Việt, câu ví dụ tiếng Anh và bản dịch. Có thể xem lại sau khi hoàn thành hoặc quay về để luyện tiếp từ chỗ đang dở.

Sau bốn phần, người chơi ghép ba từ tiếng Anh với nghĩa tiếng Việt trong **Word Match**. Chọn sai sẽ nhận gợi ý để tự thử lại. Ghép đúng sẽ hiện nghĩa và ví dụ song ngữ. Game lưu số lần chọn và từ đã ghép trên thiết bị trong lượt đầu. Khi quay lại Mira, **Luyện tiếp** mở lại từ đang dở. Kết quả cuối buổi hiện số từ ghép đúng ngay lần đầu. Sau khi hoàn thành Word Match, Mira hiển thị lại kết quả lượt đầu cạnh nút **Luyện lại**. Buổi luyện lại có kết quả riêng ở cuối buổi.

Hoàn thành buổi luyện đầu tiên với Mira được **20 XP**, kể cả khi đã dùng gợi ý hoặc trả lời lại. Game tính phần thưởng từ tiến độ đã lưu trên thiết bị, nên hồ sơ đã hoàn thành từ bản trước cũng hiện 20 XP. Mở lại game hay luyện thêm vẫn giữ mức thưởng này.

Chỉ dẫn trong làng cập nhật theo tiến độ đã lưu. Khi đang học dở, chỉ dẫn nhắc gặp Mira để luyện tiếp. Khi đã làm xong bốn phần và Word Match, chỉ dẫn báo đã hoàn thành buổi học.

Có thể bỏ qua câu hỏi nhóm tuổi. Hồ sơ lưu trên thiết bị. AI rà nội dung trắc nghiệm cho bản thử nội bộ.

Nội dung bài Mira nằm trong `Assets/_Project/Resources/MiraDailyLife.json`. Bản Windows nạp bộ dữ liệu đóng gói qua `IMiraLessonRepository` và dùng được khi mất mạng. Nguồn ngoại tuyến đối chiếu ID từ vựng và các đáp án trước khi mở bài. Bản lưu Word Match v1 dùng thứ tự thẻ `library`, `book`, `school`. Nếu đổi số lượng hoặc thứ tự các thẻ của bài này, cần phiên bản dữ liệu và cách chuyển đổi tiến độ tương ứng. [Unity 6.5 Resources.Load](https://docs.unity.com/en-us/engine/6000.5/script-reference/unityengine/resources/load)

Hình trong bản 2D nằm tại `Assets/_Project/Resources/Visuals/`. `VillageMap2D.png` là quảng trường và nền menu. `VillageGarden2D.png` là vườn. `Mira2D.png` dùng cho Mira trong làng và hội thoại. `Explorer2D.png` chứa hai tư thế đứng, còn `ExplorerWalk.png` chứa các khung bước nhìn từ trước và sau. [Thiết lập điểm neo sprite trong Unity 6.5](https://docs.unity.com/en-us/engine/6000.5/script-reference/unityengine/sprite/create)

### Kiểm thử Unity

Từ thư mục workspace, chạy:

```powershell
unity test . --editor-version 6000.5.8f1 --mode PlayMode
```

Trong Editor, mở **Test Runner → PlayMode** và chạy `FoundationFlowTests`. Bài kiểm thử kiểm tra luồng đánh giá trước khi vào làng, hồ sơ để vào lại, chuyển hướng khi hồ sơ lỗi, điều khiển bằng nút trên màn hình, tương tác với Mira và lưu tiến độ Word Match.

Để kiểm tra việc mở lại tiến độ trên Windows, dùng `unity editors` để tìm đường dẫn `Unity.exe` của Editor `6000.5.8f1` rồi thay đường dẫn mẫu trong lệnh sau. Lệnh build một player kiểm thử có hồ sơ riêng, chạy ẩn ba lần để kiểm tra lưu giữa buổi, tiếp tục đến khi hoàn thành và xem lại kết quả cùng XP sau khi mở game. Báo cáo nằm trong `Logs/phase-1-windows-acceptance-*`.

```powershell
./tools/test-windows-foundation.ps1 -EditorPath 'C:/Program Files/Unity/Hub/Editor/6000.5.8f1/Editor/Unity.exe'
```

Bài kiểm tra nhiệm vụ dùng ba lần mở bản QA riêng. Mỗi lần kiểm tra 3 hồ sơ × 6 cấp × 3 khu với trạng thái đã vượt ải. Các tệp `guardians-save.csv`, `guardians-resume.csv`, `guardians-completed.csv` ghi tiến độ trước và sau từng lượt. Chạy `./tools/check-guardian-runs.ps1 -Folder <thư-mục-báo-cáo>` để kiểm tra lại. Khi đặt `ENGLISH_SPEECH_QA_ROOT` và `ENGLISH_SPEECH_QA_FIXTURES`, lượt save dùng thêm WAV. Nếu có `guardian-reply.wav`, cần cả `speaking-off-topic.wav` để kiểm tra cặp câu đúng và lạc đề của Chiến trường A1.

Dùng `python tools/speech/make-acceptance-audio.py <đường-dẫn-en_US-ljspeech-medium.onnx>` trong môi trường có `piper_tts` để tạo WAV thử nghiệm. Trỏ `ENGLISH_SPEECH_QA_FIXTURES` tới thư mục đầu ra và `ENGLISH_SPEECH_QA_ROOT` tới thư mục LocalSpeech của bản Windows. Khi có `solo-a1.wav`, lượt lưu thử thêm bảy bản ghi và ba bài viết đã gán kết quả mong đợi. Đây là kiểm tra hồi quy bằng giọng tổng hợp. Đánh giá chất lượng phát âm thực tế cần dữ liệu giọng người học.

Để tạo bản tổng Windows x64 từ thư mục gốc, dùng Node.js 24 để tải bộ xử lý giọng nói và chạy PowerShell để đóng gói. Chương trình lưu các bản Windows trước đó bên dưới `Logs/windows-release-history/` sau khi kiểm tra bản mới.

```powershell
node tools/speech/setup-windows.mjs
powershell.exe -NoProfile -File tools/build-windows-total.ps1 -EditorPath 'C:/Program Files/Unity/Hub/Editor/6000.5.8f1/Editor/Unity.exe'
```

Khi tới đợt tích hợp Android, có thể tạo lại APK Development với Android Build Support, SDK, NDK và JDK.

```powershell
unity build . --target Android --execute-method EnglishAdventure.Editor.InternalAndroidBuild.Build --output-path Builds/Android/EnglishAdventureWorld-phase1.apk --log-file Logs/phase-1-android.log
```

### Phân tích playtest bằng AI

1. Trong Unity Editor, mở `Bootstrap.unity` và chọn **Tools → English Adventure → Record Next Playtest**. Nhấn Play, thử đi từ menu tới Mira rồi dừng Play Mode. Console hiện đường dẫn JSON trong `.playtest/`.
2. Từ thư mục gốc, thay `session.json` bằng tên file thật. Lệnh đầu tính thời gian giữa các mốc ngay trên máy. Lệnh sau gửi các mốc đã lọc tới OpenAI và trả đề xuất cải thiện bằng tiếng Việt kèm ID sự kiện và cách kiểm chứng.

```powershell
node tools/playtest/review.mjs .playtest/session.json
node --env-file-if-exists=.env tools/playtest/review.mjs .playtest/session.json --ai
```

Để bật AI, cấu hình `OPENAI_API_KEY` trong môi trường terminal hoặc trong `.env` cục bộ. `OPENAI_PLAYTEST_MODEL` cho phép đổi model. Trình ghi chỉ chạy trong Editor khi đã bật cho phiên kế tiếp. Bản ghi gồm tên mốc và thời gian, còn file JSON được loại khỏi Git. Nếu API lỗi, công cụ vẫn in số liệu cục bộ và trả exit code khác 0.

So sánh các phiên trước và sau khi sửa. Các mốc thiếu là đề bài để kiểm tra lại. Xác nhận thao tác cảm ứng, khả năng đọc và cảm nhận chơi bằng một phiên trên thiết bị. Chạy `node --test tools/playtest/review.test.mjs` để kiểm thử công cụ bằng dữ liệu mẫu và phản hồi API mô phỏng.

### AI soạn, rà và tự duyệt câu hỏi A1 ở Phase 0

Trong môi trường terminal hoặc tệp `.env` cục bộ, đặt `GEMINI_API_KEY` để dùng Gemini. Model mặc định là `gemini-3.5-flash-lite` và có thể đổi qua `GEMINI_LEARNING_MODEL`. Khi chỉ có `OPENAI_API_KEY`, công cụ dùng OpenAI và đọc model từ `OPENAI_LEARNING_MODEL` nếu có. Chạy các lệnh sau từ thư mục gốc.

```powershell
New-Item -ItemType Directory -Force .learning-review
node --env-file-if-exists=.env tools/learning-review/run.mjs draft reading 'Starter Village và thư viện' --count 3 --out .learning-review/draft.json
node --env-file-if-exists=.env tools/learning-review/run.mjs approve .learning-review/draft.json --out .learning-review/review.json
node tools/learning-review/run.mjs score tools/learning-review/sample-bank.json tools/learning-review/sample-answers.json
```

Lệnh `draft` tạo câu hỏi, lựa chọn, đáp án và giải thích cho bài trắc nghiệm từ vựng, ngữ pháp, đọc hoặc nghe. Câu nghe có transcript để chuẩn bị audio. Lệnh `audit` cho AI giải một lượt và ghi nhận các lỗi để tham khảo.

Lệnh `approve` dùng cùng một model để giải hai lượt. AI nhận câu hỏi, lựa chọn và transcript nếu có. Lượt hai đổi vị trí của mọi phương án. Với câu đọc và nghe, AI còn rà riêng đề và transcript để phát hiện cách hiểu khác có thể bị các lựa chọn che khuất. Bộ câu hỏi có `status: "reviewed"` khi hai lượt đều khớp đáp án gốc và mọi câu qua rà soát ngữ cảnh. Câu mơ hồ, thiếu đáp án, lệch đáp án hoặc có lỗi nội dung khiến cả bộ giữ `status: "draft"`, lưu ID câu lỗi và trả mã thoát 1. Lỗi gọi API cũng trả mã thoát 1 và dừng trước khi ghi kết quả. Dùng tên tệp mới cho mỗi lần chạy.

Lệnh `score` đối chiếu đáp án cục bộ theo ID câu và chỉ số bắt đầu từ 0. Dùng `null` nếu bỏ qua. Bộ câu hỏi nháp chỉ cho điểm thử. Phạm vi tự duyệt là trắc nghiệm dùng cho bản thử nội bộ. Phần nghe duyệt theo transcript cần kiểm tra WAV riêng. Phase 0 chỉ gửi nội dung biên soạn và câu trả lời mẫu qua công cụ phát triển.

### Chạy API và PostgreSQL

Chạy từ thư mục gốc trên PowerShell. Cần Node.js 24 và Docker Compose. Nếu đã có PostgreSQL 17 riêng, dùng cơ sở dữ liệu trống phù hợp và đổi `DATABASE_URL` trong `backend/.env`.

```powershell
docker compose up -d --wait postgres
Set-Location backend
Copy-Item .env.example .env
npm.cmd ci
npm.cmd run build
```

Tạo khóa cục bộ bằng `node -e "console.log(require('node:crypto').randomBytes(32).toString('hex'))"` rồi điền kết quả vào `JWT_SECRET` trong `backend/.env`. Sau đó chạy:

```powershell
npm.cmd run migrate
npm.cmd start
```

Mở `http://127.0.0.1:3000/api/v1/docs` để thử đăng ký, đăng nhập và gọi `GET /api/v1/users/me` bằng Bearer token. `GET /api/v1/health` kiểm tra kết nối và bảng người dùng. Auth Phase 1 phát access token 15 phút; refresh, logout và giới hạn tần suất sẽ cần bổ sung trước khi mở API cho người dùng thật.

Chạy `npm.cmd test` trong `backend/` để kiểm tra API với PostgreSQL. Tài khoản kết nối cần quyền tạo schema kiểm thử. Bộ test tự tạo và dọn schema riêng.

### Cloudflare Tunnel cho staging

Tunnel dùng để kiểm tra NestJS từ xa qua HTTPS. Mẫu cấu hình chỉ định tuyến `/api/v1/health` tới `127.0.0.1:3000`; các URL khác trả 404. Giữ backend và `cloudflared` trên cùng máy, giữ cổng API và PostgreSQL ở loopback. [Tài liệu cấu hình ingress](https://developers.cloudflare.com/tunnel/features/locally-managed-tunnels/configuration-file/)

1. Khi cần bật staging, cài `cloudflared`, đăng nhập vào Cloudflare, rồi tạo Named Tunnel cục bộ bằng `cloudflared tunnel create english-adventure-staging`. Dùng một hostname thuộc domain do tài khoản Cloudflare của bạn quản lý. [Hướng dẫn tạo tunnel](https://developers.cloudflare.com/tunnel/features/locally-managed-tunnels/create-local-tunnel/)
2. Từ thư mục gốc, copy `backend/cloudflare/tunnel.example.yml` thành `backend/cloudflare/tunnel.local.yml`. Thay UUID, đường dẫn file chứng thực trong thư mục `.cloudflared` và hostname. Giữ file chứng thực ngoài repo.
3. Kiểm tra origin và quy tắc định tuyến trước khi thêm DNS. Thay `api-staging.example.com` bằng hostname đã chọn.

```powershell
curl.exe -fsS http://127.0.0.1:3000/api/v1/health
cloudflared tunnel --config backend/cloudflare/tunnel.local.yml ingress validate
cloudflared tunnel --config backend/cloudflare/tunnel.local.yml ingress rule https://api-staging.example.com/api/v1/health
cloudflared tunnel --config backend/cloudflare/tunnel.local.yml ingress rule https://api-staging.example.com/api/v1/users/me
```

4. Khi muốn công bố endpoint health, dùng `cloudflared tunnel route dns english-adventure-staging api-staging.example.com` rồi chạy `cloudflared tunnel --config backend/cloudflare/tunnel.local.yml run english-adventure-staging`. Xác nhận health trả 200 qua HTTPS và `/api/v1/users/me` trả 404. Dừng connector và bỏ bản ghi DNS staging khi ngừng sử dụng.
