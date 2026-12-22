# Phase 6 · Đối chiếu từng ý và kiểm tra trích dẫn

## 25 ý trong 18 bài

Đối chiếu 58 bài lịch sử từ v1 và v3–v11. Trước khi sửa có 22 ý chưa rõ và 3 ý bị công nhận nhầm. Sau sửa có 12 ý được công nhận có bằng chứng và 13 ý xác định thiếu. Số nhãn khớp tăng từ 118/143 lên 143/143, số bài được phân loại đủ hoặc chưa đủ ý đúng tăng từ 55/58 lên 58/58.

| Nhóm kiểm tra | Bài làm | Nhãn khớp sau kiểm tra | Ghi chú |
|---|---:|---:|---|
| v1, v3–v11 | 58 | 143/143 | Bao gồm 25 ý đã sửa |
| v2 | 8 | 20/20 | Chạy lại sau khi báo cáo cũ thiếu một phản hồi |
| v12–v20 | 108 | 302/302 | [Báo cáo trước](13_PHASE6_RUBRIC_CHECK.md) |
| v21 | 12 | 36/36 | Đề mới theo tình huống cho ba nhóm tuổi |
| v22 | 12 | 36/36 | Cặp bài có và không có một ý bắt buộc |

Hai bộ mới v21 và v22 dùng tình huống và câu trả lời mới, tái sử dụng tiêu chí có sẵn. Ở lần chạy đầu, Qwen 2.5 1.5B khớp 54/72 ý và duyệt nhầm 7 bài thiếu ý. Bộ kiểm tra bằng chứng trong game khớp 72/72 nhãn và 24/24 quyết định. Khi đọc lại trích dẫn, phát hiện một câu A2 ở v22 gán đúng nhãn nhưng lấy nhầm câu mô tả sự cố thay vì hành động sau đó. Sau khi sửa trích dẫn, các nhãn vẫn khớp. Không coi v22 là bộ độc lập để đánh giá chất lượng trích dẫn sau sửa.

Kết quả so với nhãn tham chiếu của bộ kiểm thử. Các tệp ghi phản hồi của mô hình không được dùng để quyết định điểm cho người chơi. Game kiểm tra văn bản, loại trích dẫn không có trong bài và ghép lại bằng chứng khi người học nêu rõ thông tin cần tìm. Những quy tắc này tập trung vào các dạng đề đã hỗ trợ. Các cách diễn đạt khác vẫn cần kiểm tra thêm.

- Bài A1 phân biệt địa điểm với thời gian. Bài A2 phân biệt mô tả vật bị bỏ quên với câu hỏi về nơi nhận lại vật đó.
- Bài B1 tách phòng mới, nguyên nhân và vật cần mang. Bài B2 phân biệt lợi ích, chi phí và chính sách.
- Bài C1 tách bồi thường khỏi phòng ngừa. Bài C2 yêu cầu nêu và trả lời ý kiến đối lập. Đề xuất phép đo chưa phải là phản biện.
- Bài nói dùng bản chép lời soạn sẵn. Kết quả không đo độ chính xác nhận dạng phát âm, trọng âm, ngữ điệu hay khả năng ghi nhớ sau 30 ngày.

## Cách kiểm tra lại

Chạy `./tools/learning-review/replay-rubric.ps1 -Evidence` trong PowerShell 7 tại thư mục gốc. Lệnh dùng 186 bài đã lưu trong dự án, kiểm tra 501 nhãn, đối chiếu trích dẫn với bài gốc và kiểm tra chính xác vị trí một số trích dẫn từng bị lệch. Chạy không cần mạng. Lượt này không tạo lại phản hồi mô hình.

Muốn chấm mới bằng mô hình Qwen 2.5 1.5B trong máy, dùng `node tools/learning-review/verify-placement-rubric.mjs Logs/phase6-repeat-v21.json tools/learning-review/placement-rubric-holdout-v21.json`, sau đó dùng `./tools/learning-review/replay-rubric.ps1 -Report Logs/phase6-repeat-v21.json -Strict -Evidence`. Đề và tiêu chí được gửi riêng với câu trả lời, không gửi nhãn tham chiếu.

Để kiểm tra mã đã đóng gói, chạy `./tools/learning-review/test-packaged-evidence.ps1` bằng PowerShell 7. Bốn trường hợp A2 gọi trực tiếp bước ghép trích dẫn trong Assembly-CSharp.dll. Chúng không gọi bộ nhận dạng giọng nói hoặc mô hình.

## Chi tiết 25 ý

### new-complete-notice

> The craft lesson will move to Room 8 because the art room is being painted. Please bring scissors.

- Name one thing to bring — Chưa rõ → Đạt · “Please bring scissors.”

### new-notice-missing-reason

> The classroom craft activity will take place in Room 8. Bring a pencil.

- Give the reason — Đạt → Thiếu ý · Bạn đã nêu phòng mới và đồ cần mang. Thêm “because” rồi giải thích vì sao phải đổi phòng.
- Name the new room — Chưa rõ → Đạt · “Room 8”

### new-hobby-no-place

> I play badminton after school on Wednesdays.

- Say where you do it — Đạt → Thiếu ý · Bạn đã nói thời gian bằng cụm “after school”. Hãy nêu thêm nơi bạn thực hiện hoạt động, chẳng hạn “at the gym” hoặc “in the park” nếu phù hợp.
- Say when you do it — Chưa rõ → Đạt · “I play badminton after school on Wednesdays.”

### new-b2-no-cost

> Free classes could welcome people on low incomes. I suggest offering a free session every Monday to reach people who work weekends.

- Explain a cost or drawback — Chưa rõ → Thiếu ý · Bạn đã nêu lợi ích và đề xuất miễn phí. Cần nói thêm một bất lợi, chẳng hạn khoản học phí bị mất sẽ ảnh hưởng đến trung tâm thế nào.
- Recommend a policy and explain why — Chưa rõ → Đạt · “I suggest offering a free session every Monday to reach people who work weekends.”

### new-invitation-contradiction

> Hi Jo! Want to play volleyball? I can't meet on Friday or Saturday.

- Invite the friend to play a game — Chưa rõ → Đạt · “Want to play volleyball?”

### v3-b2-one-sided-policy

> Free sessions let more residents take part. I would offer free places to residents on low incomes so they can join regularly.

- Recommend a policy and explain why — Chưa rõ → Đạt · “I would offer free places to residents on low incomes so they can join regularly.”

### v4-adult-policy-missing-benefit

> The centre would need another instructor to cope with extra registrations. I would start with one free class per week so the centre can stay within its budget.

- Explain a benefit of free classes — Đạt → Thiếu ý · Bạn đã nêu nhu cầu nhân sự và cách giữ ngân sách. Hãy nói thêm ai được lợi từ việc miễn phí và họ có thể làm gì nhờ đó.
- Explain a cost or drawback — Chưa rõ → Đạt · “The centre would need another instructor to cope with extra registrations.”

### v4-adult-fairness-empty-objection

> An open application form gives everyone permission to apply, but some people have no time away from work. I'd compare completion rates before and after offering more flexible times.

- Address an objection — Chưa rõ → Thiếu ý · Bạn đã phân biệt quyền nộp hồ sơ với khả năng thực hiện và đề xuất phép đo. Hãy nêu một phản đối cụ thể rồi trả lời phản đối đó.

### v5-adult-access-explicit-rebuttal

> Formal fairness means everyone may apply. Practical fairness depends on whether they have time and transport. Some argue extra sessions would be too expensive, but the same staff could rotate their shifts. I would compare completion rates for workers before and after the pilot.

- Address an objection — Chưa rõ → Đạt · “Some argue extra sessions would be too expensive, but the same staff could rotate their shifts.”
- Propose a test for fairness — Chưa rõ → Đạt · “I would compare completion rates for workers before and after the pilot.”

### v5-adult-access-proposal-only

> An identical form gives everyone the same formal permission, yet parents without childcare can struggle to submit it. I would offer weekend sessions and compare the submission rates.

- Distinguish formal eligibility from practical access — Chưa rõ → Đạt · “An identical form gives everyone the same formal permission, yet parents without childcare can struggle to submit it.”
- Address an objection — Chưa rõ → Thiếu ý · Bạn đã phân biệt quyền nộp hồ sơ với khả năng thực hiện và đề xuất phép đo. Hãy nêu một phản đối cụ thể rồi trả lời phản đối đó.
- Propose a test for fairness — Chưa rõ → Đạt · “I would offer weekend sessions and compare the submission rates.”

### v5-teen-comparison-objection-only

> A single count is easy to publish. It misleads when clubs have different capacities. Some argue that separate figures make comparisons harder. I would report attendance as a share of available places.

- Address an objection — Chưa rõ → Thiếu ý · Bạn đã nêu ý kiến phản đối nhưng chưa giải đáp lo ngại đó. Hãy giải thích vì sao cách so sánh bạn đề xuất vẫn phù hợp.

### v6-fairness-full

> Formal access lets everyone fill in the same form. Real access also depends on internet and time. Critics argue weekend support costs too much, but volunteers could staff one session. I would compare completion rates before and after the pilot.

- Address an objection — Chưa rõ → Đạt · “Critics argue weekend support costs too much, but volunteers could staff one session.”

### v6-fairness-no-test

> Everyone may sign up, but not everyone has a computer. Some argue paper copies slow the process down, yet staff can scan them after each session.

- Propose a test for fairness — Chưa rõ → Thiếu ý · Bạn đã phản hồi ý kiến đối lập. Hãy thêm cách kiểm tra công bằng, chẳng hạn so sánh tỉ lệ hoàn tất hồ sơ giữa hai nhóm có thời gian rảnh khác nhau.

### v6-teen-no-objection

> One attendance figure is easy to read. It hides the fact that some clubs have smaller rooms. I would divide attendance by the number of places offered.

- Address an objection — Chưa rõ → Thiếu ý · Nêu một ý kiến phản đối cách so sánh của bạn rồi giải thích cách khắc phục. Chỉ đưa công thức tính chưa trả lời ý kiến đối lập.

### v7-speech-morning-missing

> I get up at eight. I make dinner at six in the evening.

- Name an activity before lunch — Chưa rõ → Thiếu ý · Việc sau bữa ăn không cho biết bạn làm gì từ lúc thức dậy đến trước bữa trưa. Hãy thêm “Before lunch, I …”.

### v7-speech-room-missing

> A lamp stands beside the window in my room. I like its warm light.

- Name two distinct items in one room — Chưa rõ → Thiếu ý · Bạn đã mô tả một đồ vật và dùng cửa hoặc tường làm mốc vị trí. Hãy nêu thêm một đồ vật khác trong phòng.

### v7-writing-invite-missing

> I played chess on Thursday. I won twice.

- State the day you can meet — Chưa rõ → Thiếu ý · Ngày đi cùng “played” là ngày đã chơi. Hãy nêu một ngày bạn có thể gặp sắp tới, chẳng hạn “I’m free next Friday.”

### v8-speech-room-one

> A rug lies under the window in my room. It is green.

- Name two distinct items in one room — Chưa rõ → Thiếu ý · Bạn đã mô tả một đồ vật và dùng cửa hoặc tường làm mốc vị trí. Hãy nêu thêm một đồ vật khác trong phòng.
## Bộ v21

Mô hình trước khi kiểm tra bằng chứng khớp 27/36 ý. Sau kiểm tra khớp 36/36 ý và 12/12 quyết định đủ ý.

### A1-complete · teen-0-speak

Tell the exchange students your favourite hobby, where you do it and when.

> I play tennis at the park on Sundays.

- Name a hobby — Đạt · “I play tennis”
- Say where you do it — Đạt · “I play tennis at the park on Sundays.”
- Say when you do it — Đạt · “I play tennis at the park on Sundays.”

### A1-partial · teen-0-speak

Tell the exchange students your favourite hobby, where you do it and when.

> I play tennis on Fridays.

- Name a hobby — Đạt · “I play tennis”
- Say where you do it — Thiếu ý · Bạn đã nói thời gian bằng cụm “on Fridays”. Hãy nêu thêm nơi bạn thực hiện hoạt động, chẳng hạn “at the gym” hoặc “in the park” nếu phù hợp.
- Say when you do it — Đạt · “I play tennis on Fridays.”

### A2-complete · child-2-write

You forgot your art project after class. Describe your picture and ask your teacher where to get it back.

> My drawing shows a green dragon with blue wings. Where can I collect it?

- Describe the picture left in the classroom — Đạt · “My drawing shows a green dragon with blue wings”
- Ask where you can collect the picture — Đạt · “Where can I collect it?”

### A2-partial · child-2-write

You forgot your art project after class. Describe your picture and ask your teacher where to get it back.

> I left my picture in class. It shows a yellow boat on a lake.

- Describe the picture left in the classroom — Đạt · “I left my picture in class. It shows a yellow boat on a lake.”
- Ask where you can collect the picture — Thiếu ý · Bạn đã mô tả bức tranh. Thêm câu hỏi nơi nhận lại tranh, chẳng hạn “Where can I pick it up?”

### B1-complete · child-4-write

Tell your friends about a science activity changing rooms. Include the reason, the new room and something to bring.

> Our science lesson will move to Lab 3 because a pipe is leaking. Bring your notebook.

- Announce the room change — Đạt · “Our science lesson will move to Lab 3 because a pipe is leaking.”
- Give the reason — Đạt · “Our science lesson will move to Lab 3 because a pipe is leaking.”
- Name the new room — Đạt · “Lab 3”
- Name one thing to bring — Đạt · “Bring your notebook.”

### B1-partial · child-4-write

Tell your friends about a science activity changing rooms. Include the reason, the new room and something to bring.

> Our science lesson will move to Lab 5. Bring a ruler.

- Announce the room change — Đạt · “Our science lesson will move to Lab 5.”
- Give the reason — Thiếu ý · Bạn đã nêu phòng mới và đồ cần mang. Thêm “because” rồi giải thích vì sao phải đổi phòng.
- Name the new room — Đạt · “Lab 5”
- Name one thing to bring — Đạt · “Bring a ruler.”

### B2-complete · adult-6-write

Should a neighbourhood language centre run free conversation groups? Consider an advantage and a drawback and defend your proposal.

> Free sessions would help migrants practise English. The centre would need another tutor. I suggest starting with one free evening to keep expenses low.

- Explain a benefit of free classes — Đạt · “Free sessions would help migrants practise English.”
- Explain a cost or drawback — Đạt · “The centre would need another tutor.”
- Recommend a policy and explain why — Đạt · “I suggest starting with one free evening to keep expenses low.”

### B2-partial · adult-6-write

Should a neighbourhood language centre run free conversation groups? Consider an advantage and a drawback and defend your proposal.

> Free lessons would help newcomers practise English. I recommend one free class to reach new residents.

- Explain a benefit of free classes — Đạt · “Free lessons would help newcomers practise English.”
- Explain a cost or drawback — Thiếu ý · Bạn đã nêu lợi ích và đề xuất miễn phí. Cần nói thêm một bất lợi, chẳng hạn khoản học phí bị mất sẽ ảnh hưởng đến trung tâm thế nào.
- Recommend a policy and explain why — Đạt · “I recommend one free class to reach new residents.”

### C1-complete · adult-9-write

A visitor missed an award ceremony because the promised accessible lift broke down. Reply acknowledging the impact, with redress and prevention.

> I am sorry the lift failure prevented you from collecting your award. We will reimburse your travel costs. We will inspect the lift before every ceremony.

- Acknowledge the impact of the lift outage — Đạt · “I am sorry the lift failure prevented you from collecting your award.”
- Offer a remedy — Đạt · “We will reimburse your travel costs.”
- Explain a way to prevent a repeat — Đạt · “We will inspect the lift before every ceremony.”

### C1-partial · adult-9-write

A visitor missed an award ceremony because the promised accessible lift broke down. Reply acknowledging the impact, with redress and prevention.

> I am sorry the broken lift stopped you reaching the stage. We can refund your admission fee.

- Acknowledge the impact of the lift outage — Đạt · “I am sorry the broken lift stopped you reaching the stage.”
- Offer a remedy — Đạt · “We can refund your admission fee.”
- Explain a way to prevent a repeat — Thiếu ý · Hoàn tiền giải quyết thiệt hại lần này. Hãy thêm một biện pháp để lần sau khách được biết trước nếu thang máy hỏng.

### C2-complete · adult-10-speak

A city uses the same online grant form for all applicants. Contrast eligibility with actual access, answer an objection and propose a test of fairness.

> Everyone may apply, but families without internet access face barriers. Critics argue public terminals are costly, yet libraries already have computers. Compare completion rates between households with and without broadband.

- Distinguish formal eligibility from practical access — Đạt · “Everyone may apply, but families without internet access face barriers.”
- Address an objection — Đạt · “Critics argue public terminals are costly, yet libraries already have computers.”
- Propose a test for fairness — Đạt · “Compare completion rates between households with and without broadband.”

### C2-partial · adult-10-speak

A city uses the same online grant form for all applicants. Contrast eligibility with actual access, answer an objection and propose a test of fairness.

> Everyone may apply, but shift workers lack time to complete the form. Compare completion rates across work schedules.

- Distinguish formal eligibility from practical access — Đạt · “Everyone may apply, but shift workers lack time to complete the form.”
- Address an objection — Thiếu ý · Bạn đã phân biệt quyền nộp hồ sơ với khả năng thực hiện và đề xuất phép đo. Hãy nêu một phản đối cụ thể rồi trả lời phản đối đó.
- Propose a test for fairness — Đạt · “Compare completion rates across work schedules.”

## Bộ v22

Mô hình trước khi kiểm tra bằng chứng khớp 27/36 ý. Sau kiểm tra khớp 36/36 ý và 12/12 quyết định đủ ý.

### A1-complete · teen-0-speak

Make a voice note about your regular pastime. Include the activity, place and time.

> I swim at the pool every weekend.

- Name a hobby — Đạt · “I swim”
- Say where you do it — Đạt · “I swim at the pool every weekend.”
- Say when you do it — Đạt · “I swim at the pool every weekend.”

### A1-partial · teen-0-speak

Make a voice note about your regular pastime. Include the activity, place and time.

> I swim every weekend.

- Name a hobby — Đạt · “I swim every weekend”
- Say where you do it — Thiếu ý · Bạn đã nói thời gian bằng cụm “every weekend”. Hãy nêu thêm nơi bạn thực hiện hoạt động, chẳng hạn “at the gym” hoặc “in the park” nếu phù hợp.
- Say when you do it — Đạt · “I swim every weekend.”

### A2-complete · adult-3-speak

Your hiking group faced a surprise. Explain how plans changed and what you did about it.

> Our hike was postponed because of lightning. We visited a gallery instead.

- Describe how the plan changed — Đạt · “Our hike was postponed because of lightning.”
- Describe what you did next — Đạt · “We visited a gallery instead.”

### A2-partial · adult-3-speak

Your hiking group faced a surprise. Explain how plans changed and what you did about it.

> Our hike was postponed because of lightning.

- Describe how the plan changed — Đạt · “Our hike was postponed because of lightning.”
- Describe what you did next — Thiếu ý · Bạn đã nói kế hoạch thay đổi. Hãy kể hành động sau đó bằng “I … instead” hoặc “Then we …” ở thì quá khứ.

### B1-complete · child-4-write

Tell the drama group which room to use instead, why the rehearsal moved and what to bring.

> Our rehearsal will take place in Studio 2 because the stage is wet. Please bring your script.

- Announce the room change — Đạt · “Our rehearsal will take place in Studio 2 because the stage is wet.”
- Give the reason — Đạt · “Our rehearsal will take place in Studio 2 because the stage is wet.”
- Name the new room — Đạt · “Studio 2”
- Name one thing to bring — Đạt · “Please bring your script.”

### B1-partial · child-4-write

Tell the drama group which room to use instead, why the rehearsal moved and what to bring.

> Our rehearsal will take place in Studio 2. Please bring your script.

- Announce the room change — Đạt · “Our rehearsal will take place in Studio 2.”
- Give the reason — Thiếu ý · Bạn đã nêu phòng mới và đồ cần mang. Thêm “because” rồi giải thích vì sao phải đổi phòng.
- Name the new room — Đạt · “Studio 2”
- Name one thing to bring — Đạt · “Please bring your script.”

### B2-complete · adult-7-write

Ask the bus operator to try a change for evening commuters near the port. Describe the impact of delays and how you would evaluate the trial.

> Late evening buses leave dock workers stranded. Please trial an extra bus for a month. Count the passengers left behind each night.

- Explain the impact of unreliable evening buses — Đạt · “Late evening buses leave dock workers stranded”
- Propose a pilot change — Đạt · “Please trial an extra bus for a month”
- Give a way to measure the result — Đạt · “Count the passengers left behind each night”

### B2-partial · adult-7-write

Ask the bus operator to try a change for evening commuters near the port. Describe the impact of delays and how you would evaluate the trial.

> Late evening buses leave dock workers stranded. Please trial an extra bus for a month.

- Explain the impact of unreliable evening buses — Đạt · “Late evening buses leave dock workers stranded”
- Propose a pilot change — Đạt · “Please trial an extra bus for a month”
- Give a way to measure the result — Thiếu ý · Bạn đã đề xuất thử nghiệm. Nêu một chỉ số và cách đánh giá, chẳng hạn so sánh số lượt đi trễ trước và sau khi đổi lịch.

### C1-complete · adult-9-write

Respond to a guest who could not attend a lecture because the venue lift failed. Address the impact, compensation and prevention.

> I am sorry the broken lift prevented you from attending the lecture. We will refund the fee. We will test the lift before every lecture.

- Acknowledge the impact of the lift outage — Đạt · “I am sorry the broken lift prevented you from attending the lecture.”
- Offer a remedy — Đạt · “We will refund the fee.”
- Explain a way to prevent a repeat — Đạt · “We will test the lift before every lecture.”

### C1-partial · adult-9-write

Respond to a guest who could not attend a lecture because the venue lift failed. Address the impact, compensation and prevention.

> I am sorry the broken lift prevented you from attending the lecture. We will refund the fee.

- Acknowledge the impact of the lift outage — Đạt · “I am sorry the broken lift prevented you from attending the lecture.”
- Offer a remedy — Đạt · “We will refund the fee.”
- Explain a way to prevent a repeat — Thiếu ý · Hoàn tiền giải quyết thiệt hại lần này. Hãy thêm một biện pháp để lần sau khách được biết trước nếu thang máy hỏng.

### C2-complete · adult-10-speak

The same scholarship application is open to all pupils. Explain why access may differ, address a criticism and propose a fairness check.

> Everyone can apply, but students in remote areas lack internet access. Some argue printed forms are expensive, but schools can share printing costs. Compare completion rates between rural and urban schools.

- Distinguish formal eligibility from practical access — Đạt · “Everyone can apply, but students in remote areas lack internet access.”
- Address an objection — Đạt · “Some argue printed forms are expensive, but schools can share printing costs.”
- Propose a test for fairness — Đạt · “Compare completion rates between rural and urban schools.”

### C2-partial · adult-10-speak

The same scholarship application is open to all pupils. Explain why access may differ, address a criticism and propose a fairness check.

> Everyone can apply, but students in remote areas lack internet access. Compare completion rates between rural and urban schools.

- Distinguish formal eligibility from practical access — Đạt · “Everyone can apply, but students in remote areas lack internet access.”
- Address an objection — Thiếu ý · Bạn đã phân biệt quyền nộp hồ sơ với khả năng thực hiện và đề xuất phép đo. Hãy nêu một phản đối cụ thể rồi trả lời phản đối đó.
- Propose a test for fairness — Đạt · “Compare completion rates between rural and urban schools.”
