# Phase 6 · Kiểm tra giọng người thật ngày 22/12/2026

Trong màn micro luyện tự do, chọn **Luyện âm** để chuyển qua tám mẫu. Có hai câu kiểm tra tiếng xát cuối từ, bốn mẫu phân biệt trọng âm của record và present, hai cách đọc “You are ready”. Thu một lần rồi nghe lại hoặc kiểm tra. Phản hồi dựa trên âm thanh và không cấp điểm. Khi đọc câu bình thường, từ cuối thuộc danh sách hỗ trợ và lời nhận dạng khớp thì có thêm gợi ý /s/. Bài nói có thể nhận gợi ý về hướng giọng cuối câu.

## Lần 3 · Ngữ điệu giữa câu

Sau khi nhận dạng được lời đọc, game hiển thị tối đa hai gợi ý về hướng giọng trước những chỗ ngắt, kèm thời gian tính từ đầu bản ghi. Không suy ra vị trí từ hoặc dấu phẩy. Phân tích đoạn hữu thanh liên tục, loại bước nhảy cao độ lớn và đo khoảng lặng sau khi trừ thành phần một chiều. Trọng âm dùng sáu đặc trưng từ hai phần của từ. Khi kết quả trái với ước lượng dựa trên thời điểm tách và cao độ, game không kết luận.

| Phép thử trên bản thu thật | Khớp | Nhầm | Chưa rõ hoặc bỏ sót |
|---|---:|---:|---:|
| Giữa câu, đoạn cắt theo nhãn | 25/25 | 0 | 0 |
| Giữa câu, tự tìm mốc trên 7 bản nguyên | 21/25 | 0 | 4 |
| Cuối câu | 20/20 | 0 | 0 |
| Trọng âm, nhóm cũ | 277/332 | 22 | 33 |
| Trọng âm, thêm 10 cặp từ | 91/112 | 8 | 13 |
| Tiếng xát cuối, nhóm cũ | 43/47 | 1 | 3 |
| Tiếng xát cuối, nhóm mới | 123/144 | 18 | 3 |

Hai hàng giữa câu dùng cùng mốc MIT. Khi tự tìm, ghép mỗi mốc tối đa một lần trong khoảng ±180 ms. Bỏ sót 1,222 giây trong ex3b4shoe, 3,014 giây trong ex5b3veg1, 2,685 và 4,197 giây trong ex5b4veg2. Sáu tín hiệu nằm ngoài 25 nhãn đích, gồm cả các biên có nhãn khác. Chưa xác định được hướng đúng của sáu tín hiệu này. Trong 13 gợi ý giữa câu mà Coach thực sự trả về sau giới hạn hai gợi ý mỗi bản, tám khớp mốc đích và năm nằm ngoài bộ nhãn. Số 21 là kết quả phân tích toàn bộ, không phải số gợi ý hiển thị.

Đã dùng kết quả MIT và kết quả trọng âm để điều chỉnh nên đây là kiểm tra hồi quy. Bộ 112 mẫu dùng các từ khác nhưng vẫn là sáu giọng cũ. Khi lần lượt bỏ một người ra khỏi nhóm huấn luyện và tính lại hệ số, 271/328 khớp, 26 nhầm, 31 chưa rõ. Bốn tệp khác không tách được hai phần có tiếng và vẫn được tính vào bảng trên. Nhóm âm cuối bổ sung dùng 72 từ đuôi /s/ và 72 từ đối chứng từ 1.000 WAV đầu của kho SpeechOcean762, không lặp mã tệp cũ. Phép đo này không bao phủ toàn bộ phát âm tiếng Anh.

Chạy sau khi chuẩn bị ba nhóm đầu theo hướng dẫn bên dưới. Cần thêm ocean.tar.gz tại thư mục dữ liệu với ít nhất 1.000 tệp WAV đầu. Không chép âm thanh vào game.

```powershell
python tools/speech/prepare-human.py $h --transfer
python tools/speech/prepare-human.py $h --fresh
python tools/speech/prepare-human.py $h --fresh-phones
./tools/speech/check-speakers.ps1 $h
./tools/speech/check-phase6.ps1 $h
```

## Lịch sử · Kết quả lần 1

| Tín hiệu | Mẫu | Khớp | Khác nhãn | Chưa rõ |
|---|---:|---:|---:|---:|
| Tiếng xát cuối từ | 47 | 42 | 2 | 3 |
| Âm tiết nổi bật trong từ hai âm tiết | 214 | 158 | 21 | 35 |
| Hướng cao độ cuối câu | 20 | 15 | 3 | 2 |

Mỗi hàng đếm lần thử trên tệp âm thanh, không phải số người. Cùng một số người nói xuất hiện nhiều lần. Không dùng các tỉ lệ này làm điểm phát âm hoặc quy đổi sang CEFR. Dữ liệu dùng để điều chỉnh bao gồm nhóm đầu và phần ngữ điệu nhóm thứ hai. Nhóm trọng âm cuối gồm 72 tệp với sáu cặp từ khác, vẫn cùng nhóm người nói. Kết quả nhóm này là 58 khớp, 6 nhầm, 8 chưa rõ.

## Nguồn và cách đối chiếu

- [SpeechOcean762](https://github.com/jimbozhang/speechocean762) cung cấp điểm theo âm vị. Nhóm đầu gồm 17 mẫu có /s/ cuối đạt điểm tối đa và 10 mẫu có âm đó bị bỏ hoặc thay thế theo nhãn. Nhóm sau có 10 từ kết thúc bằng /s/ và 10 từ kết thúc bằng phụ âm khác để kiểm tra báo nhầm. Danh sách mã bản thu trong tools/speech/phones.json và control.json. Phát hiện dựa trên năng lượng cao tần gần đoạn hữu thanh cuối, chưa phân biệt chắc chắn /s/ với /ʃ/ hay tiếng gió.
- [English Prosody Dataset](https://osf.io/pkrh8/) cung cấp bản thu tự nhiên của sáu diễn viên, mục audio_files/target_words/untransformed/stress. Dùng thứ tự hai câu trong Lexical stress list of sentences.pdf để xác định trọng âm mục tiêu ở âm tiết một hoặc hai. So sánh năng lượng, thời lượng và cao độ hai vùng hữu thanh. Không đánh giá trọng âm của câu nói tự do. Các giọng địa phương có thể có cách nhấn khác.
- [MIT OpenCourseWare 6.911](https://ocw.mit.edu/courses/6-911-transcribing-prosodic-structure-of-spoken-utterances-with-tobi-january-iap-2006/) cung cấp bài tập 2.1–2.5 có tệp đáp án TextGrid. Chỉ dùng nhãn kết thúc H-H% và L-L% làm tham chiếu gần đúng cho lên và xuống giọng. Nhãn biên không tương đương tuyệt đối với độ dốc cao độ ở cửa sổ cuối. Không áp đặt mọi câu hỏi đều cần lên giọng.

Các bản thu nghiên cứu ở ngoài thư mục game. Không bật micro cá nhân để tạo dữ liệu. Không đưa tệp nghiên cứu vào ZIP.

## Kiểm tra lại

Thư mục dữ liệu kiểm tra cục bộ là D:/EnglishAdventureBuildArchive/human-qa. Cần Python với SciPy, NumPy và SoundFile. Thư mục chứa scores.json và các WAV theo mã, sáu ZIP stress, thư mục mit chứa bài tập đã giải nén. Trong PowerShell 7 tại gốc dự án, chạy

```powershell
$h='D:/EnglishAdventureBuildArchive/human-qa'
python tools/speech/prepare-human.py $h
python tools/speech/prepare-human.py $h --holdout
python tools/speech/prepare-human.py $h --unseen-stress
foreach ($name in 'pcm','holdout','unseen') {
    ./tools/speech/check-human.ps1 "$h/$name" -Player Builds/Windows/BanTong
}
./tools/speech/check-review-days.ps1
```

Kết quả chi tiết nằm trong results.csv ở từng thư mục. Mã 0, 1, 2 trong cột kind tương ứng ngữ điệu, trọng âm và tiếng xát. Giá trị actual bằng 0 nghĩa là chưa rõ. Các bài kiểm tra chạy trực tiếp trên DLL, không kiểm thử thiết bị micro, quyền hệ điều hành hay thao tác chuột. Bài kiểm tra lịch ôn dùng ngày giả lập trong bộ nhớ, không thay đổi hồ sơ thật. Chưa xác nhận mức ghi nhớ sau 30 ngày thực tế.

## Bản Windows ngày 22/12/2026

Đã kiểm tra tệp Assembly-CSharp.dll trong bản Windows và đối chiếu kết quả từng tệp với lần chạy trước khi phát hành. Các CSV nằm tại Logs/phase6-human-pcm.csv, Logs/phase6-human-holdout.csv và Logs/phase6-human-unseen.csv. Bản dựng windows-total-20261222-083809-934 đã vào màn đăng nhập khi chạy ẩn. Đã kiểm tra 222 tệp và nhận cảnh báo LicensingClient từ Unity. Chưa chạy lại toàn bộ kiểm thử luồng chơi trên bản này. SHA-256 của ZIP là C25A31910F2F3C171FC058F4E90BC8AFCC80D813DEFBFC845BBC13B27FB37BA5.

## Lần cải tiến thứ hai ngày 22/12/2026

Bảng đầu tài liệu ghi bản trước. Bản Windows mới có SHA-256 E82DF555E4B9A9EB0BE4E2BAF8D2ABAB6F980075A680F218AD5E18423BAA5719. Các số dưới đây đo trực tiếp trên Assembly-CSharp.dll phát hành.

| Nhóm | Khớp | Nhầm | Chưa rõ | Tổng |
|---|---:|---:|---:|---:|
| Trọng âm trên ba nhóm cũ | 174 | 15 | 25 | 214 |
| Trọng âm trên từ mới | 100 | 8 | 10 | 118 |
| Ngữ điệu cuối câu | 16 | 0 | 4 | 20 |
| Ngữ điệu ở chỗ ngắt bên trong đoạn nói | 8 | 2 | 15 | 25 |
| Âm /s/ và mẫu đối chứng | 42 | 2 | 3 | 47 |

Bước nhận diện trọng âm dùng thời điểm tập trung năng lượng, trọng tâm theo cao độ, chênh lệch cao độ giữa hai phần và thời điểm nhấn. Hệ số hồi quy được ước lượng từ 142 bản thu đầu. Ba nhóm cũ đều đã được xem khi chọn đặc trưng. Nhóm từ mới gồm mười cặp từ khác, vẫn cùng sáu người nói. Đoạn ngắt lấy từ tầng nhãn đầu tiên của các tệp MIT, loại biên cuối đã kiểm tra trước. Không coi đây là người nói độc lập hoặc căn cứ chấm đạt.

Đối chiếu chéo bằng cách huấn luyện lại và lần lượt giữ riêng từng người nói cho 271 khớp, 27 nhầm và 30 chưa rõ trong 328 bản có đủ đặc trưng. Bốn bản còn lại thiếu tín hiệu. Người có nhiều lỗi nhất có 12 lần nhầm trong 56 bản. Đây là kiểm tra độ ổn định của cách tính, khác với kết quả DLL cố định.

Chạy bổ sung trong PowerShell 7 sau khi chuẩn bị ba nhóm cũ

```powershell
python tools/speech/prepare-human.py $h --transfer
./tools/speech/check-human.ps1 "$h/transfer" -Player Builds/Windows/BanTong
./tools/speech/check-speakers.ps1 $h
```

Khi chạy test Windows, đặt ENGLISH_SOUND_TESTS trỏ tới thư mục dữ liệu. Lượt Logs/phase-1-windows-acceptance-20261222-085831-224 kiểm tra tám mẫu trên giao diện, đưa WAV vào ngay sau bước thu. Đã thử nút kiểm tra, thu lại, mẫu tiếp và quay lại. Âm thanh thử dùng để kiểm tra luồng, không phải lúc nào cũng cùng câu hiển thị. Chưa kiểm tra mic vật lý hoặc thao tác thủ công. Ba lượt lưu, mở lại, hoàn thành đạt 36/36 và 54 trường hợp nhiệm vụ. Build Logs/windows-total-20261222-090404-583 qua kiểm tra 222 tệp, có cảnh báo LicensingClient. ZIP cũ được lưu tại D:/EnglishAdventureBuildArchive/20261222-083809-934. Kết quả chi tiết nằm trong Logs/phase6-audio-v2-*.csv.
