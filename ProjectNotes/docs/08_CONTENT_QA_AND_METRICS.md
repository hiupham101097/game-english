# Content QA, Testing and Product Metrics

## Content quality checklist
- Đúng cấp độ CEFR dự kiến.
- Có mục tiêu học rõ ràng.
- Nghĩa và ví dụ tự nhiên.
- Ngữ pháp được rà soát.
- IPA và accent có nguồn đáng tin cậy.
- Audio khớp với transcript.
- Không có câu hỏi mơ hồ.
- Có giải thích cho đáp án.
- Có quyền sử dụng hợp lệ cho audio/image/font.

## Testing
### Unit tests
- Scoring rules.
- Answer validation.
- XP/reward calculation.
- Quest progression.
- Review scheduling.
- DTO validation.

### Integration tests
- Login and refresh.
- Fetch lesson.
- Submit attempt.
- Save progress.
- Claim quest reward.
- Idempotency and authorization.

### Unity tests
- Player interaction.
- Scene navigation.
- Mini-game answer handling.
- Pause/resume.
- Audio playback.
- UI states.

## Product metrics
- Onboarding completion.
- Lesson completion rate.
- D1/D7/D30 retention.
- Average learning minutes.
- Review completion rate.
- Delayed vocabulary recall.
- Grammar accuracy by objective.
- Listening comprehension accuracy.
- Speaking/pronunciation metrics only when validated.
- Crash-free sessions.

Không coi số giờ chơi hoặc XP là bằng chứng duy nhất cho tiến bộ tiếng Anh.

## Đo chất lượng AI cục bộ

Sau khi cài mô hình Windows theo README, chạy từ thư mục gốc:

```powershell
node tools/learning-review/verify-local-tutor.mjs
```

Bộ mẫu [local-tutor-baseline.json](../../tools/learning-review/local-tutor-baseline.json) chứa câu trả lời và đáp án tham chiếu soạn trước. Mô hình chỉ nhận cấp, đề và câu trả lời. Trình chạy lấy prompt, giới hạn và định dạng đầu ra từ mã Unity hiện tại, rồi ghi kết quả từng mẫu ở `Logs/local-tutor-baseline.json`.

Chỉ số tách ngữ pháp, đáp ứng đề, đính kèm trích dẫn nguyên văn và độ khớp của phần sửa. Một mẫu đạt toàn bộ khi cả hai nhận định khớp, phần sửa đạt tiêu chí nếu có lỗi và bằng chứng thực sự nằm trong câu gốc khi mô hình kết luận đúng ý. Trường hợp phản hồi thiếu dữ liệu hoặc chạy lỗi vẫn nằm trong mẫu số.

Đây là phép đo hồi quy của mô hình ngôn ngữ trước bước lọc và hiệu chỉnh C# của game. Các mẫu Nói được đưa vào dưới dạng bản chép lời có sẵn. Kết quả cần được đối chiếu thêm với kiểm thử qua micro, phép đo đầu-cuối sau xử lý C# và bộ chấm rộng hơn để đánh giá mốc 95%.

Mốc đầu tiên dùng Qwen2.5-1.5B-Instruct Q4. Hai trong mười mẫu đạt đầy đủ, sáu mẫu khớp nhãn ngữ pháp, bảy mẫu khớp nhãn đáp ứng đề. Cả mười lượt trả về JSON hợp lệ. Phân tích ưu tiên kiểm chứng từng ý bắt buộc trong đề và kiểm tra riêng việc mô hình ghi nhãn lỗi khi đã tự sửa từ. Xem chi tiết từng câu ở báo cáo JSON sau khi chạy lệnh trên.

### Thử nghiệm prompt và định dạng có ràng buộc

Hai biến thể dùng cùng 10 mẫu và cùng mô hình. Biến thể thứ nhất thêm ví dụ phân biệt lỗi ngữ pháp, thiếu ý và câu chưa đủ rõ. Biến thể thứ hai dùng cùng prompt và buộc đầu ra gắn nhãn lỗi với đoạn trích và phương án sửa, đồng thời yêu cầu bằng chứng khi kết luận đủ ý.

| Phương án | Đạt toàn bộ | Đúng nhãn ngữ pháp | Đúng nhãn đáp ứng đề | Sửa lỗi đạt tiêu chí | Chấm đạt sai |
| --- | --- | --- | --- | --- | --- |
| Mốc hiện tại | 2/10 | 6/10 | 7/10 | 0/3 | 5 |
| Thêm ví dụ | 4/10 | 7/10 | 7/10 | 0/3 | 6 |
| Thêm ví dụ và ràng buộc | 2/10 | 3/10 | 6/10 | 2/3 | 0 |

Bản thêm ví dụ nhận xét đúng bài B2 đủ ý và nhận ra bản chép lời B1 bị đứt đoạn, nhưng vẫn báo đạt với bài B2 thiếu nhược điểm. Bản có ràng buộc sửa được lỗi hòa hợp chủ ngữ và mạo từ, đồng thời báo lỗi ở câu nói đúng “Could we meet outside the cinema at half past six?”. Hai biến thể được giữ ở mức thử nghiệm. Mốc này ưu tiên bước tiếp theo là lập rubric theo từng ý bắt buộc, lưu bằng chứng cho từng ý, rồi đo kết quả với mẫu mới trước khi dùng để nâng cấp trong game.

Có thể chạy thử một nguồn C# ứng viên riêng với hai đối số đường dẫn, theo thứ tự là báo cáo và nguồn code. Các thử nghiệm trên lưu dưới `Logs/local-tutor-candidate.json` và `Logs/local-tutor-constrained.json`.

```powershell
node tools/learning-review/verify-local-tutor.mjs Logs/tutor-trial.json Logs/LocalSpeechReview-candidate.cs
```

### Rubric theo từng ý của bài đánh giá đầu vào

[PlacementRubrics.json](../../Assets/_Project/Resources/PlacementRubrics.json) có 72 rubric Nói và Viết cho A1–C2, hai bộ đề ở mỗi cấp và ba nhóm tuổi. Kết quả ghi trạng thái Đạt, Thiếu ý, Sai ý hoặc Chưa đủ căn cứ cho từng yêu cầu. Ý đạt hoặc sai kèm đoạn trích từ bài gốc. Câu thiếu nêu lại yêu cầu cần bổ sung. Ngữ pháp vẫn được kiểm tra riêng.

Luồng xếp lớp dùng trạng thái tổng hợp từ các ý. Mô hình phải trả đúng số mục theo thứ tự. C# kiểm tra trích dẫn nguyên văn theo ranh giới từ và bỏ xét các mục thiếu, trùng mã hoặc có trích dẫn không hợp lệ. Câu hỏi lấy thông tin và ngày có thể gặp có thêm kiểm tra dấu hiệu hỏi và phủ định. Các kiểm tra này chưa bao quát quan hệ ngữ nghĩa của mọi cặp tiêu chí và trích dẫn.

```powershell
node tools/learning-review/verify-placement-rubric.mjs
node tools/learning-review/verify-placement-rubric.mjs Logs/placement-rubric-holdout-v2.json tools/learning-review/placement-rubric-holdout-v2.json
```

Hai bộ mẫu này dùng câu trả lời mới, với đáp án ở cấp từng ý. Báo cáo Node dùng trích dẫn mà mô hình trả ra và kiểm tra tính nguyên văn. Các kiểm tra tiếng Anh bổ sung ở lớp C# cần chạy riêng, cùng với nghiệm thu Unity. Báo cáo ghi số ý chấm đúng, số bài khớp toàn bộ và số bài thiếu hoặc sai ý bị chấm đạt.

Ở bộ đề thứ ba, chạy lại đầu ra mô hình qua bộ lọc C# cho kết quả 15/16 ý khớp và 0 bài thiếu hoặc sai ý được chấm đạt. Ý còn lại là nhược điểm của chính sách học miễn phí. AI trích một đề xuất tài trợ, nên bộ lọc xếp ý đó vào **Chưa đủ căn cứ**. Con số này gồm các ca đã dùng để cải thiện bộ lọc. Báo cáo độc lập chỉ dùng các câu chưa được dùng để chỉnh tiêu chí.

Bộ thứ tư chưa dùng để chỉnh rubric cho kết quả **10/13 ý**, **3/5 bài khớp đầy đủ**, **1 bài thiếu ý vẫn được chấm đạt** sau khi chạy qua bộ lọc C#. Trong ca đó, mô hình dùng một đoạn về cách đo độ công bằng để chứng minh người chơi đã trả lời phản biện. Đoạn trích có trong bài, nhưng thiếu quan hệ ngữ nghĩa với tiêu chí đang chấm. Giữ bản phát hành hiện tại. Hai báo cáo của lượt này là `Logs/placement-rubric-holdout-v4.json` (đầu ra mô hình) và `Logs/placement-rubric-v4-guard.json` (sau bộ lọc).

Bộ lọc phản biện đã chặn ca chấm đạt sai của bộ thứ tư khi chạy lại đầu ra cũ. Bộ thứ năm với ba câu trả lời mới đạt **5/10 ý**, **0/3 bài khớp đầy đủ** và **0 bài thiếu ý bị chấm đạt**. Trong bài có phản biện đúng, AI gán đoạn phản biện sang ý đề xuất phép đo và gán đoạn đề xuất phép đo sang ý phản biện. Bộ lọc giữ ý phản biện ở **Chưa đủ căn cứ**. Báo cáo nằm ở `Logs/placement-rubric-v5-guard.json`. Ca kiểm tra C# riêng xác nhận mẫu phản biện đúng được giữ nguyên khi AI gán đúng đoạn trích.

Ca hoán đổi giữa phản biện và phép đo độ công bằng được xử lý riêng. Trình chấm chuyển đoạn trích có đủ phản đối và lời đáp về ý phản biện, sau đó tìm câu mô tả phương pháp đo trong bài gốc hoặc yêu cầu AI kiểm tra riêng. Ba ca kiểm tra hẹp xác nhận xử lý đầu ra từng bị hoán đổi, xử lý một câu trả lời mới với hoán đổi mô phỏng và loại trích dẫn được thêm vào mà không có trong bài. Các ca này không thay cho một lượt đo độc lập trên toàn bộ rubric. Kết quả nằm ở `Logs/fairness-swap-verified.json`.

Ở bộ mẫu độc lập thứ sáu, đầu ra mô hình kết hợp với bộ lọc đạt 9/13 ý và 1/4 bài khớp đầy đủ. Không có bài thiếu ý được chấm đạt. Mô hình vẫn bỏ qua một phản biện có thật và ở một bài khác dùng đoạn mô tả quyền tiếp cận làm căn cứ cho phép đo. Chưa dùng kết quả này cho bản phát hành. Báo cáo từng ý nằm ở `Logs/placement-rubric-v6-guard.json`.
Lượt thử chấm riêng ý phản biện thu hồi được ý bị bỏ qua trong bộ sáu. Trên hai ví dụ mới về quyền riêng tư, mô hình bỏ sót cách bảo vệ hợp lệ và chấp nhận một câu đáp lạc chủ đề. Nhánh chấm thử được giữ ngoài luồng tính điểm. Khi chưa xác minh được, game hướng dẫn người chơi nêu rõ ý kiến phản đối và giải thích cách đáp lại lo ngại đó. Đầu ra thử nghiệm nằm trong `Logs/objection-recheck-live.json` và `Logs/objection-recheck-holdout.json`.
### Kiểm tra riêng quan hệ giữa phản đối và lời đáp

Chạy bộ mẫu bằng `node tools/learning-review/verify-objection-entailment.mjs`. Mười mẫu cung cấp sẵn hai đoạn nguyên văn để đo riêng khả năng phân biệt đáp đúng, đáp một phần và đáp lạc ý. Trình chạy nhận đường dẫn báo cáo và đường dẫn GGUF theo thứ tự. Thêm `--options` để dùng chữ cái với thứ tự đáp án xoay vòng.

Qwen2.5 1.5B cho kết quả tốt nhất ở một cách hỏi là 6/10 nhãn đúng, nhưng chấm đạt sai 3 câu. Yêu cầu hai cách hỏi đồng thuận trong chế độ chữ cái đạt 4/10, vẫn chấm đạt sai 2 câu và bỏ sót 2 câu đáp đúng. Với đầu ra là nhãn trực tiếp, hai lượt không đồng thuận ở cả mười mẫu. Đây là điểm của bước xác minh khi bằng chứng đã được chọn sẵn. Báo cáo nằm trong `Logs/objection-entailment.json` và `Logs/objection-entailment-options.json`.

Qwen3 4B đã được tải và kiểm tra SHA-256 theo bản cố định. Tệp GGUF nằm ngoài thư mục phát hành. [Bản lượng tử dùng để đối chiếu](https://huggingface.co/unsloth/Qwen3-4B-Instruct-2507-GGUF/blob/20d7c3d07e6fbfa56d9a7718dbca2b04ef004a4e/Qwen3-4B-Instruct-2507-Q4_K_M.gguf)

Bộ mẫu độc lập thứ hai đổi sang tình huống ghi hình, tiếp cận địa điểm, duyệt bản dịch và phương tiện đi lại. Với Qwen2.5 1.5B, hai cách hỏi đồng thuận đúng **2/8 mẫu**, chấm đạt sai **2 mẫu** và bỏ sót **3 lời đáp trực tiếp**. Các lệnh chạy đối chiếu dùng chung đề và cách chấm. Hai đối số đầu chỉ định báo cáo và tệp GGUF, còn `--fixture` nhận tệp đề tùy chọn.

```powershell
node tools/learning-review/verify-objection-entailment.mjs Logs/objection-entailment-transfer.json --options --fixture tools/learning-review/objection-entailment-transfer.json
```

### So sánh hai mô hình cục bộ

Kết quả dùng hai cách hỏi với thứ tự đáp án xoay vòng. Nếu hai cách hỏi bất đồng, bước thử nghiệm trả về chưa đủ căn cứ.

| Bộ mẫu | Mô hình | Đúng nhãn | Chấm đạt sai | Bỏ sót lời đáp trực tiếp |
| --- | --- | --- | --- | --- |
| 10 cặp | Qwen2.5 1.5B | 4/10 | 2 | 2 |
| 10 cặp | Qwen3 4B | 2/10 | 2 | 3 |
| 8 cặp tình huống mới | Qwen2.5 1.5B | 2/8 | 2 | 3 |
| 8 cặp tình huống mới | Qwen3 4B | 4/8 | 1 | 2 |

Qwen3 4B vẫn chấm đạt câu đề xuất thêm một lượt duyệt khi ý phản đối là việc duyệt làm chậm thông báo khẩn. Hai mô hình không đạt yêu cầu của bước xác minh. Thử nghiệm chỉ đánh giá các cặp đoạn có sẵn. Các báo cáo Qwen3 nằm trong `Logs/objection-entailment-qwen3.json` và `Logs/objection-entailment-transfer-qwen3.json`.

### Thử DeBERTa với nhận định cụ thể

DeBERTa nhận đúng 12/18 nhãn với câu hỏi tổng quát, nhưng cho đạt sai 6 ca. Phép thử thứ hai đưa riêng lời đáp và một nhận định mô tả kết quả cần chứng minh. Nhận định được soạn cho mỗi ý phản đối và dùng chung cho lời đáp đúng lẫn sai. Tính xác suất trên cả ba nhãn suy ra, trung lập và mâu thuẫn. Từ 0,80 trở lên mới xác minh đạt. Kết quả nhị phân đúng 13/18, với 1 ca chấm đạt sai và 4 ca bỏ sót lời đáp trực tiếp. Lỗi duyệt thông báo khẩn vẫn xuất hiện, với xác suất suy ra khoảng 0,872. Đây là phép thử phát triển trên hai bộ đã dùng, với nhận định soạn sẵn, chưa đo khả năng tạo nhận định tự động hay đánh giá cả bài.

Script `tools/learning-review/verify-objection-nli.mjs` dùng Transformers.js cài riêng. Đối số lần lượt là đường dẫn `transformers.node.mjs`, thư mục cache, báo cáo JSON và tệp nhận định tùy chọn `tools/learning-review/objection-nli-outcomes.json`. Báo cáo lưu ở `Logs/objection-nli.json` và `Logs/objection-nli-outcomes.json`. [DeBERTa ONNX](https://huggingface.co/Xenova/DeBERTa-v3-base-mnli-fever-anli)
### Kiểm tra bằng chứng ở tiêu chí phép đo công bằng

Với đề yêu cầu đề xuất một phép đo công bằng, bộ lọc kiểm tra cả câu chứa đoạn trích để phát hiện phủ định. Một mô tả về rào cản tiếp cận chỉ nhận **Chưa đủ căn cứ** ở mục phép đo. Hai mẫu có căn cứ đã kiểm tra là so sánh tỷ lệ giữa các nhóm hoặc thời điểm, và khảo sát một nhóm về một câu hỏi quan sát được. Cách diễn đạt khác có thể cần kiểm tra thêm.

Chạy lại đầu ra bộ đề thứ sáu giúp chặn ca dùng mô tả thiếu máy tính để chấm đạt mục phép đo. Điểm tổng vẫn ở 9/13 ý, 1/4 bài khớp đầy đủ và 0 bài thiếu ý được chấm đạt. Bộ kiểm tra hẹp đạt 4/4, gồm mô tả lạc ý, đề xuất bị phủ định, so sánh hợp lệ và khảo sát hợp lệ. Báo cáo nằm ở `Logs/placement-rubric-v6-fairness.json` và `Logs/fairness-context-check.json`.
Lượt hồi quy tiếp theo kiểm tra cả cách diễn đạt của câu đề xuất. Bộ lọc giữ đề xuất so sánh hoặc khảo sát có nội dung đo được, còn lời kể lại khuyến nghị cũ, câu hỏi dò ý và phương án bị gạt đi trả về **Chưa đủ căn cứ**. Sáu ca kiểm tra hẹp đạt 6/6. Chạy lại đầu ra bộ sáu cho kết quả 9/13 ý và 0 bài thiếu ý được chấm đạt. Xem `Logs/fairness-proposal-intent.json` và `Logs/placement-rubric-v6-proposal-intent.json`. Đây là kiểm tra cho tiêu chí phép đo công bằng, với phạm vi nhận dạng giới hạn ở một số cấu trúc đề xuất.

Trong luồng đầu vào, các mục phản hồi ý kiến phản đối, đề xuất cách đo công bằng, giải thích chi phí hoặc hạn chế và nêu thời điểm trả đồ có gợi ý riêng khi thiếu ý hoặc chưa đủ căn cứ. Người chơi có thể chọn **Sửa bài viết** ngay trong nhận xét phần Viết chưa đạt hoặc chưa chấm được. Bản nháp được giữ để sửa và nộp lại. Gợi ý chỉ hỗ trợ sửa bài.

### Thư viện hai bài theo cấp A1–C2

Mỗi cấp có một bài đầu và một bài vận dụng. Mỗi bài có mục tiêu, bốn hướng dẫn làm bài, hai mục từ hoặc cụm từ và ví dụ ngữ pháp. Audio của sáu bài vận dụng được kiểm tra bằng Whisper cục bộ. Cả sáu bản nhận dạng khớp lời thoại sau khi chuẩn hóa dấu câu và dạng số. Báo cáo nằm ở `Logs/library-practice-audio-review.json`. Việc đối chiếu này xác nhận lời thoại. Khả năng hiểu trên người học và độ khó tương đương giữa các bài cần được đo riêng. [Mô tả năng lực theo cấp của Hội đồng châu Âu](https://www.coe.int/en/web/common-european-framework-reference-languages/level-descriptions)

Windows chạy ẩn đạt 33/33 lượt kiểm thử qua ba tiến trình. Ca Thư viện mở cả 12 bài, đi qua bốn kỹ năng, phát sáu clip mới, kiểm tra mục từ đã phân trang và đối chiếu lời thoại, bản nháp, tiến độ sau khi quay lại. Báo cáo và ảnh 960 × 540 nằm trong `Logs/phase-1-windows-acceptance-20261217-105227-859/`.

### Ôn nhanh theo độ tuổi

Thư viện có 18 bộ ôn theo ba nhóm tuổi và sáu cấp. Mỗi bộ có năm dạng gồm chọn câu, xếp câu, điền từ, tự dịch và viết lại câu. Cả 24 câu Nghe và Đọc dựng sẵn có chú thích tiếng Việt cho từng lựa chọn. Câu mở ngoài mẫu được đưa vào đối chiếu với nghĩa, cấu trúc và ví dụ mẫu. Hàng câu ôn nằm trong lượt hiện tại.

Lượt Windows `Logs/phase-1-windows-acceptance-20261217-111032-767/` đạt 33/33 lượt. Bài thử mở minh họa của ba nhóm tuổi, xem lý do chọn sai, dùng gợi ý mà vẫn giữ văn bản, sửa thứ tự bằng nút lùi, nộp bản dịch khác mẫu và quay lại ôn câu cần xem. Ảnh `library-child-drill-review-compact.png` là màn phản hồi thực tế tại 960 × 540.

### Luyện theo chặng

Ngân hàng có 18 bộ, mỗi bộ gồm tám dạng luyện được chia vào ba chặng ngắn và một chặng tổng hợp. Mỗi câu chọn có lời giải cho từng lựa chọn. Chặng Nghe và nói có clip nghe hiểu và clip luyện chính tả. Game dùng lại clip chính tả khi hướng dẫn nói lại. 36 clip Piper đều có tín hiệu và bản nhận dạng khớp lời thoại sau khi chuẩn hóa dấu câu, chữ hoa và dạng số. Kết quả trong `Logs/library-course-final-audio-qa.json` đo khớp lời thoại bằng Whisper cục bộ.

Dạng chưa khớp đáp án hoặc lượt nói được bỏ qua đi vào **Ôn lỗi đã lưu**. Một lượt luyện sau khớp mẫu sẽ gỡ dạng đó khỏi danh sách. Game giữ kết quả trên thiết bị theo nhóm tuổi và cấp. Bản dịch Việt–Anh khác mẫu được đưa ra đối chiếu. Bài nói lại dùng dữ liệu nhận dạng từ và cần kiểm tra riêng bằng micro vật lý khi nghiệm thu thiết bị.

Lượt Windows `Logs/phase-1-windows-acceptance-20261217-114100-550/` đạt 33/33 lượt. Ca Thư viện đi qua cả tám dạng, gồm ghép nhầm rồi sửa, phát clip, chép sai, chọn lời hội thoại, sửa câu, mở màn micro rồi bỏ qua và nhập một bản dịch khác được chấp nhận. Kiểm thử mở lại chặng để đối chiếu tiến độ và mở đúng ba dạng cần ôn còn lưu. Ảnh `library-course-compact.png` chụp ở 960 × 540.

### Kiểm định rubric Nói và Viết trên bộ đề mới

Tám bài v7 có nhãn xác định trước khi chạy Qwen. Bộ xử lý ban đầu đúng 14/18 ý và chấm đạt sai hai bài. Sau khi thêm kiểm tra ngữ cảnh cho hoạt động trước bữa trưa, số vật được nêu và lời mời, chạy lại cùng đầu ra vẫn đúng 14/18 ý nhưng chấm đạt sai 0/8 bài. Các căn cứ không đủ sức chứng minh trả về **Chưa đủ căn cứ**. Báo cáo `Logs/placement-rubric-v7-guard.json` và `Logs/placement-rubric-v7-replay.json` giữ đối chiếu trước và sau.

Sáu bài v8 được soạn sau khi sửa và chạy mới bằng Qwen cục bộ. Kết quả sau xử lý đúng 8/12 ý, 3/6 bài khớp toàn bộ nhãn và 0/6 bài bị chấm đạt sai. Vẫn còn trường hợp mô hình lấy ngày của một việc đã qua làm ngày hẹn. Bộ đề này đo rubric trên văn bản và lời nói đã chép sẵn. Cần kiểm định riêng nhận dạng micro và ngữ pháp trước khi chốt chất lượng AI. Báo cáo nằm ở `Logs/placement-rubric-v8-guard.json`.

### Ôn hôm nay A1–A2

Sáu mục tiêu được nối từ lỗi Điền từ trong Ôn nhanh, với 12 câu thay phiên và sáu câu vận dụng ở Rừng. Kiểm tra dữ liệu đối chiếu ba lựa chọn mỗi câu, đáp án với câu mẫu và mốc rừng với đường dẫn. Lịch dùng ngày cục bộ, hẹn sau 1 ngày khi phát hiện lỗi và sau 3 hoặc 7 ngày khi trả lời ôn đúng. Kiểm thử ngày đến hạn bằng dữ liệu giả lập. Cần dữ liệu người học qua nhiều ngày để đo khả năng ghi nhớ thực tế.

Windows đạt 33/33 lượt qua các giai đoạn lưu, mở lại và hoàn thành. Ca Thư viện xác nhận chọn được câu ôn đến hạn, lưu biến thể tiếp theo và hẹn ba ngày. Ca phiêu lưu đi tới biển, đọc chỉ dẫn, tới cầu gỗ, lưu hoàn thành rồi tiếp tục luồng Rừng–Hầm ngục–Chiến trường. Báo cáo nằm trong `Logs/phase-1-windows-acceptance-20261217-115327-530/`.

### Buổi học bốn kỹ năng

18 buổi dùng bài nghe hiểu và đoạn đọc đã có cùng bối cảnh. Mỗi buổi thêm một cụm từ có ví dụ song ngữ và đối chiếu cách dùng, một nhiệm vụ Nói mở và một nhiệm vụ Viết mở. Phần Nói dùng nhận dạng để trả lại lời đã nghe. Cả hai phần mở đều cho tự đối chiếu ý cần có với câu mẫu. Sau tổng kết, người học chọn kỹ năng muốn luyện tiếp. Nút luyện lại đúng kỹ năng đọc lựa chọn đã lưu theo nhóm tuổi và cấp. Trạng thái trong tổng kết mô tả hoạt động đã làm hoặc đã bỏ qua trong lượt, chưa đo mức thông thạo.

Windows đạt 33/33 lượt với báo cáo trong `Logs/phase-1-windows-acceptance-20261217-122049-012/`. Ca Thư viện kiểm tra bố cục mở đầu ở A1 và C2, phát bài nghe, trả lời bài đọc, mở rồi bỏ qua micro, đối chiếu bài viết, chọn mục tiêu và mở lại đúng phần luyện. Ảnh `library-guided-compact.png` chụp ở 960 × 540. Ca Windows này chưa thu âm trực tiếp.
