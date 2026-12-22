# Chấm từng ý từ A1 đến C2

## Đợt kiểm tra v12–v20 ngày 21/12/2026

Đã đối chiếu lại 26 ý chưa rõ trong 48 bài v12–v15. Có 22 ý thiếu và 4 ý đã đạt. Trong 4 ý đạt, người học đã mời chơi cờ, đề xuất chính sách có lý do, diễn giải số lượt lỡ hẹn tăng hoặc đề xuất cách báo cáo kết quả ít gây hiểu nhầm hơn. Các trích dẫn bên dưới được kiểm tra nguyên văn, kể cả khi chúng minh họa vì sao một ý còn thiếu.

| Bộ | Lần kiểm tra trước | Sau sửa | Mục đích |
|---|---:|---:|---|
| v12 | 31/36 | 36/36 | Viết |
| v13 | 30/36 | 36/36 | Viết |
| v14 | 23/30 | 30/30 | Bản chép lời |
| v15 | 28/36 | 36/36 | Viết |
| v16 | — | 32/32 | Đề khác trong ngân hàng, dùng điều chỉnh |
| v17 | 29/30 | 30/30 | Đề mới, phát hiện nhầm bồi thường với phòng ngừa |
| v18 | 31/32 | 32/32 | Đề mới, phát hiện nhầm thời lượng thử nghiệm với cách đo hiệu quả |
| v19 | 33/34 | 34/34 | Đề mới, sửa thứ tự trích dẫn và tách biện pháp phòng ngừa |
| v20 | — | 36/36 | Bộ mới sau khi khóa mã, 12/12 quyết định khớp ở lần đầu |

Tổng v12–v20 khớp 302/302 nhãn trên 108 bài sau sửa. Đây là kết quả kiểm thử có cả dữ liệu dùng để điều chỉnh. Riêng v20 dùng đề và câu trả lời mới, thay đổi vị trí ý thiếu. Mô hình ban đầu khớp 30/36 ý và duyệt nhầm 4 bài thiếu ý ở bộ này. Sau kiểm tra bằng chứng không còn lượt duyệt nhầm trên v20. Không dùng v20 để sửa mã.

Qwen 2.5 1.5B chạy cục bộ. v12–v15 dùng lại đầu ra đã lưu. Các bộ tiếp theo chạy suy luận mới với đề và câu trả lời đã soạn, mỗi cấp có một bài đủ ý và một bài thiếu ý. Bộ đề thay đổi tình huống nhưng dùng lại các tiêu chí chấm. Kết quả sau sửa bao gồm bước kiểm tra bằng chứng bằng C# trong game. Mỗi ý phải khớp nhãn tham chiếu. Việc trích đúng nguyên văn chưa tự chứng minh máy hiểu đúng mọi cách diễn đạt.

### Giới hạn

- Đợt kiểm tra trước ghi nhận 25 ý chưa khớp. Xem [kết quả rà lại 25 ý và đề mới](14_PHASE6_EVIDENCE.md) cho kết quả hiện tại.
- Bài nói dùng văn bản soạn sẵn. Chưa đủ căn cứ kết luận về phát âm, ngữ điệu hoặc khả năng ghi nhớ sau 30 ngày.
- Dùng PowerShell 7 chạy `./tools/learning-review/replay-rubric.ps1 -Report Logs/phase6-rubric-v18.json -Strict -Evidence` để đối chiếu từng ý. Mỗi báo cáo phải có đủ đầu ra. Bật `-Markdown` kèm đường dẫn để ghi chi tiết.


## Bộ v12

Mô hình trước khi kiểm tra bằng chứng khớp 30/36 ý. Sau kiểm tra khớp 36/36 ý và 12/12 quyết định đủ ý.

### A1-complete · adult-0-write

Text a friend. Invite them to play a game and say which day you can meet.

> Would you like to play chess with me this Wednesday?

- Invite the friend to play a game — Đạt · “Would you like to play chess with me this Wednesday?”
- State the day you can meet — Đạt · “Wednesday”

### A1-partial · adult-0-write

Text a friend. Invite them to play a game and say which day you can meet.

> Let's play chess together. I'm busy on Friday.

- Invite the friend to play a game — Đạt · “Let's play chess together”
- State the day you can meet — Sai ý · “I'm busy on Friday”

### A2-complete · adult-2-write

Email a club leader to say you cannot come this week. Explain why and ask when the next meeting is.

> I cannot attend this week because my son is ill. When will the club meet again?

- Say you cannot attend this week — Đạt · “I cannot attend this week”
- Explain why you cannot attend — Đạt · “because my son is ill”
- Ask when the next meeting is — Đạt · “When will the club meet again?”

### A2-partial · adult-2-write

Email a club leader to say you cannot come this week. Explain why and ask when the next meeting is.

> I cannot attend this week because my son is ill. Thank you for understanding.

- Say you cannot attend this week — Đạt · “I cannot attend this week”
- Explain why you cannot attend — Đạt · “because my son is ill”
- Ask when the next meeting is — Thiếu ý · Bạn đã báo vắng. Cần hỏi thời điểm buổi tiếp theo, chẳng hạn “When is the next meeting?”

### B1-complete · adult-4-write

Write a notice saying a community sports event will move indoors. Give a reason, the new location and one instruction for visitors.

> The community sports day is moving indoors because of heavy rain. We will meet in Cedar Hall. Please bring clean shoes.

- Announce that the sports event is moving indoors — Đạt · “The community sports day is moving indoors”
- Give the reason for the move — Đạt · “because of heavy rain”
- Name the new location — Đạt · “We will meet in Cedar Hall”
- Give one instruction to visitors — Đạt · “Please bring clean shoes.”

### B1-partial · adult-4-write

Write a notice saying a community sports event will move indoors. Give a reason, the new location and one instruction for visitors.

> The community sports day is moving indoors because of rain. Please bring clean shoes.

- Announce that the sports event is moving indoors — Đạt · “The community sports day is moving indoors”
- Give the reason for the move — Đạt · “because of rain”
- Name the new location — Thiếu ý · “Indoors” chỉ có nghĩa là trong nhà. Hãy ghi rõ tên nơi diễn ra sự kiện sau “at” hoặc “in”.
- Give one instruction to visitors — Đạt · “Please bring clean shoes.”

### B2-complete · adult-6-write

Should a community centre make some classes free? Weigh a benefit and a cost, then defend a policy.

> Free classes let low-income families take part, but the centre would lose fee income. I would waive fees for beginners only so that existing courses still fund the programme.

- Explain a benefit of free classes — Đạt · “Free classes let low-income families take part”
- Explain a cost or drawback — Đạt · “the centre would lose fee income”
- Recommend a policy and explain why — Đạt · “I would waive fees for beginners only so that existing courses still fund the programme”

### B2-partial · adult-6-write

Should a community centre make some classes free? Weigh a benefit and a cost, then defend a policy.

> Free classes let families on low incomes join. I recommend free beginner classes to make participation easier.

- Explain a benefit of free classes — Đạt · “Free classes let families on low incomes join”
- Explain a cost or drawback — Thiếu ý · Bạn đã nêu lợi ích của lớp miễn phí. Cần phân tích thêm một bất lợi, chẳng hạn nguồn thu giảm sẽ ảnh hưởng đến việc thuê giáo viên ra sao.
- Recommend a policy and explain why — Đạt · “I recommend free beginner classes to make participation easier”

### C1-complete · adult-8-write

A new appointment system reduced the average wait but increased missed appointments. Write a report that interprets both findings and recommends what to investigate next.

> Shorter waits suggest that the clinic uses its capacity more efficiently. More missed appointments may indicate that the new booking process excludes some patients. I would investigate whether reminders reach older patients.

- Interpret the shorter average wait — Đạt · “Shorter waits suggest that the clinic uses its capacity more efficiently”
- Interpret the increase in missed appointments — Đạt · “More missed appointments may indicate that the new booking process excludes some patients”
- Recommend what to investigate next — Đạt · “I would investigate whether reminders reach older patients”

### C1-partial · adult-8-write

A new appointment system reduced the average wait but increased missed appointments. Write a report that interprets both findings and recommends what to investigate next.

> Shorter waits suggest better use of capacity. Rising no-shows could indicate that patients struggle with the new booking process.

- Interpret the shorter average wait — Đạt · “Shorter waits suggest better use of capacity”
- Interpret the increase in missed appointments — Đạt · “Rising no-shows could indicate that patients struggle with the new booking process”
- Recommend what to investigate next — Thiếu ý · Bạn đã diễn giải số liệu. Hãy đề xuất kiểm tra dữ liệu nào tiếp theo để xác minh nguyên nhân lỡ hẹn.

### C2-complete · adult-10-write

Comment on a proposal to give schools a single performance score. Distinguish comparability from completeness, address a counterargument and propose a way to report results with less distortion.

> A single score makes schools easy to compare but cannot capture every aspect of teaching. Advocates say parents need simplicity, yet a clear summary can preserve nuance. Publish separate measures of attainment and progress alongside confidence intervals.

- Distinguish comparability from completeness — Đạt · “A single score makes schools easy to compare but cannot capture every aspect of teaching”
- Address a counterargument — Đạt · “Advocates say parents need simplicity, yet a clear summary can preserve nuance”
- Propose less distorted reporting — Đạt · “Publish separate measures of attainment and progress alongside confidence intervals”

### C2-partial · adult-10-write

Comment on a proposal to give schools a single performance score. Distinguish comparability from completeness, address a counterargument and propose a way to report results with less distortion.

> A single score improves comparability but overlooks important differences in school context. Advocates value simplicity, yet a neat ranking can conceal unequal starting points.

- Distinguish comparability from completeness — Đạt · “A single score improves comparability”
- Address a counterargument — Đạt · “Advocates value simplicity, yet a neat ranking can conceal unequal starting points.”
- Propose less distorted reporting — Thiếu ý · Bạn đã nêu hạn chế của điểm tổng. Hãy đề xuất cách công bố kết quả, chẳng hạn tách mức đạt hiện tại khỏi mức tiến bộ.

## Bộ v13

Mô hình trước khi kiểm tra bằng chứng khớp 26/36 ý. Sau kiểm tra khớp 36/36 ý và 12/12 quyết định đủ ý.

### A1-complete · adult-0-write

Text a friend. Invite them to play a game and say which day you can meet.

> Shall we play badminton together on Friday?

- Invite the friend to play a game — Đạt · “Shall we play badminton together on Friday?”
- State the day you can meet — Đạt · “Friday”

### A1-partial · adult-0-write

Text a friend. Invite them to play a game and say which day you can meet.

> We played cards last Wednesday. It was a great match.

- Invite the friend to play a game — Thiếu ý · “We played cards last Wednesday.”
- State the day you can meet — Thiếu ý · “We played cards last Wednesday”

### A2-complete · adult-2-write

Email a club leader to say you cannot come this week. Explain why and ask when the next meeting is.

> I can't come this week because I'm looking after my sister. Could you tell me when the next meeting is?

- Say you cannot attend this week — Đạt · “I can't come this week”
- Explain why you cannot attend — Đạt · “because I'm looking after my sister”
- Ask when the next meeting is — Đạt · “Could you tell me when the next meeting is?”

### A2-partial · adult-2-write

Email a club leader to say you cannot come this week. Explain why and ask when the next meeting is.

> I won't be able to come this week. When is the next meeting?

- Say you cannot attend this week — Đạt · “I won't be able to come this week”
- Explain why you cannot attend — Thiếu ý · Lời báo vắng và câu hỏi chưa cho biết nguyên nhân. Thêm “because” rồi nêu lý do vắng mặt.
- Ask when the next meeting is — Đạt · “When is the next meeting?”

### B1-complete · adult-4-write

Write a notice saying a community sports event will move indoors. Give a reason, the new location and one instruction for visitors.

> Our basketball tournament will move indoors because of the storm. It will take place in the school gym. Bring a water bottle.

- Announce that the sports event is moving indoors — Đạt · “Our basketball tournament will move indoors because of the storm”
- Give the reason for the move — Đạt · “Our basketball tournament will move indoors because of the storm.”
- Name the new location — Đạt · “It will take place in the school gym.”
- Give one instruction to visitors — Đạt · “Bring a water bottle.”

### B1-partial · adult-4-write

Write a notice saying a community sports event will move indoors. Give a reason, the new location and one instruction for visitors.

> The tournament is moving indoors to the school gym. Please wear trainers.

- Announce that the sports event is moving indoors — Đạt · “The tournament is moving indoors”
- Give the reason for the move — Thiếu ý · Địa điểm mới và hướng dẫn cho khách chưa giải thích việc chuyển vào trong nhà. Nêu nguyên nhân sau “because” hoặc “due to”.
- Name the new location — Đạt · “The tournament is moving indoors to the school gym”
- Give one instruction to visitors — Đạt · “Please wear trainers.”

### B2-complete · adult-6-write

Should a community centre make some classes free? Weigh a benefit and a cost, then defend a policy.

> Free courses would widen access for parents on tight budgets, but staff costs could overwhelm the centre. I suggest offering one free course per term to limit expenditure.

- Explain a benefit of free classes — Đạt · “Free courses would widen access for parents on tight budgets”
- Explain a cost or drawback — Đạt · “staff costs could overwhelm the centre”
- Recommend a policy and explain why — Đạt · “I suggest offering one free course per term to limit expenditure”

### B2-partial · adult-6-write

Should a community centre make some classes free? Weigh a benefit and a cost, then defend a policy.

> Free tuition opens doors to families who cannot pay, but lost revenue would make it harder to hire tutors.

- Explain a benefit of free classes — Đạt · “Free tuition opens doors to families who cannot pay”
- Explain a cost or drawback — Đạt · “lost revenue would make it harder to hire tutors”
- Recommend a policy and explain why — Thiếu ý · Bạn đã cân nhắc hai mặt. Kết luận bằng chính sách bạn chọn và nêu vì sao lợi ích hoặc chi phí đó quyết định lựa chọn của bạn.

### C1-complete · adult-8-write

A new appointment system reduced the average wait but increased missed appointments. Write a report that interprets both findings and recommends what to investigate next.

> Reduced waiting times suggest more efficient scheduling. Increased absences may reflect confusion about booking. We should compare missed visits by age group to identify barriers.

- Interpret the shorter average wait — Đạt · “Reduced waiting times suggest more efficient scheduling”
- Interpret the increase in missed appointments — Đạt · “Increased absences may reflect confusion about booking”
- Recommend what to investigate next — Đạt · “We should compare missed visits by age group to identify barriers”

### C1-partial · adult-8-write

A new appointment system reduced the average wait but increased missed appointments. Write a report that interprets both findings and recommends what to investigate next.

> The drop in waiting times probably reflects more efficient scheduling. I suggest checking whether appointment reminders arrive on time.

- Interpret the shorter average wait — Đạt · “The drop in waiting times probably reflects more efficient scheduling”
- Interpret the increase in missed appointments — Thiếu ý · Bạn đã nhận xét thời gian chờ. Hãy giải thích riêng vì sao số lượt lỡ hẹn tăng và phân biệt giả thuyết với kết luận.
- Recommend what to investigate next — Đạt · “I suggest checking whether appointment reminders arrive on time.”

### C2-complete · adult-10-write

Comment on a proposal to give schools a single performance score. Distinguish comparability from completeness, address a counterargument and propose a way to report results with less distortion.

> A single rating aids comparison without capturing the full range of pupil outcomes. Supporters say a single number saves time, but it can mislead families. A dashboard showing separate indicators and uncertainty would better reflect performance.

- Distinguish comparability from completeness — Đạt · “A single rating aids comparison without capturing the full range of pupil outcomes”
- Address a counterargument — Đạt · “Supporters say a single number saves time, but it can mislead families”
- Propose less distorted reporting — Đạt · “A dashboard showing separate indicators and uncertainty would better reflect performance”

### C2-partial · adult-10-write

Comment on a proposal to give schools a single performance score. Distinguish comparability from completeness, address a counterargument and propose a way to report results with less distortion.

> A league table makes comparison easy but cannot capture everything a school does. Report progress and attainment separately, with estimates of uncertainty.

- Distinguish comparability from completeness — Đạt · “A league table makes comparison easy but cannot capture everything a school does”
- Address a counterargument — Thiếu ý · So sánh hai mặt rồi đề xuất giải pháp chưa phải là phản biện. Nêu một lập luận đối lập cụ thể và trả lời lập luận ấy.
- Propose less distorted reporting — Đạt · “Report progress and attainment separately, with estimates of uncertainty.”

## Bộ v14

Mô hình trước khi kiểm tra bằng chứng khớp 22/30 ý. Sau kiểm tra khớp 30/30 ý và 12/12 quyết định đủ ý.

### A1-complete · adult-0-speak

Tell us about your morning. Say when you get up and one thing you do before lunch.

> I get up at seven. Before lunch I walk my dog.

- State when you get up — Đạt · “I get up at seven”
- Name an activity before lunch — Đạt · “Before lunch I walk my dog”

### A1-partial · adult-0-speak

Tell us about your morning. Say when you get up and one thing you do before lunch.

> I get up at eight. I watch TV after dinner.

- State when you get up — Đạt · “I get up at eight”
- Name an activity before lunch — Thiếu ý · Việc sau bữa ăn không cho biết bạn làm gì từ lúc thức dậy đến trước bữa trưa. Hãy thêm “Before lunch, I …”.

### A2-complete · adult-2-speak

A friend is visiting your town for the afternoon. Suggest two things to do and explain which one to do first.

> Visit the castle and take a boat ride. Start at the castle because it closes at two.

- Suggest two activities for the visitor — Đạt · “Visit the castle and take a boat ride”
- Choose which activity to do first — Đạt · “Start at the castle because it closes at two”
- Explain why that activity should come first — Đạt · “Start at the castle because it closes at two.”

### A2-partial · adult-2-speak

A friend is visiting your town for the afternoon. Suggest two things to do and explain which one to do first.

> We could visit the castle and take a boat ride.

- Suggest two activities for the visitor — Đạt · “We could visit the castle and take a boat ride.”
- Choose which activity to do first — Thiếu ý · “And” chỉ nối hai hoạt động. Dùng “First” để nói rõ hoạt động nào làm trước.
- Explain why that activity should come first — Thiếu ý · Hãy giải thích vì sao cần làm việc đó trước, chẳng hạn vì giờ đóng cửa. Dùng “because” để nối lý do.

### B1-complete · adult-4-speak

Your group can spend one afternoon planting trees or collecting litter. Recommend one option and explain how you would organise it.

> I recommend collecting litter. I would divide volunteers into pairs and give each pair gloves and a bag.

- Recommend either planting trees or collecting litter — Đạt · “collecting litter”
- Explain how to organise the activity — Đạt · “divide volunteers into pairs and give each pair gloves and a bag”

### B1-partial · adult-4-speak

Your group can spend one afternoon planting trees or collecting litter. Recommend one option and explain how you would organise it.

> I think we should plant trees.

- Recommend either planting trees or collecting litter — Đạt · “I think we should plant trees”
- Explain how to organise the activity — Thiếu ý · Bạn đã chọn hoạt động. Hãy thêm cách thực hiện, chẳng hạn chia nhóm, chuẩn bị dụng cụ hoặc hẹn điểm tập trung.

### B2-complete · adult-6-speak

Your community can repair a rough cycle path or add more bicycle parking. Compare the effects of both options and justify a priority.

> Fixing the path would reduce accidents, while more parking would discourage theft. I would repair the path first because safety matters more.

- Explain the effect of repairing the path — Đạt · “Fixing the path would reduce accidents”
- Explain the effect of adding bicycle parking — Đạt · “more parking would discourage theft.”
- Choose a priority and justify it — Đạt · “I would repair the path first because safety matters more.”

### B2-partial · adult-6-speak

Your community can repair a rough cycle path or add more bicycle parking. Compare the effects of both options and justify a priority.

> Repairs would reduce accidents. I would fix the path first because safety is urgent.

- Explain the effect of repairing the path — Đạt · “Repairs would reduce accidents”
- Explain the effect of adding bicycle parking — Thiếu ý · Bạn đã nói tác dụng của việc sửa đường. Hãy giải thích thêm chỗ đỗ xe đạp sẽ thay đổi điều gì cho người đi xe.
- Choose a priority and justify it — Đạt · “I would fix the path first because safety is urgent”

### C1-complete · adult-8-speak

A trial was popular with people who signed up, but many other people never heard about it. Explain the limitation and propose a fairer follow-up.

> People who never heard about the trial could not sign up, so the results may overrepresent enthusiasts. I would invite a random sample of residents and compare their experiences.

- Explain how limited awareness could bias the trial result — Đạt · “People who never heard about the trial could not sign up, so the results may overrepresent enthusiasts.”
- Propose a fairer follow-up — Đạt · “I would invite a random sample of residents and compare their experiences.”

### C1-partial · adult-8-speak

A trial was popular with people who signed up, but many other people never heard about it. Explain the limitation and propose a fairer follow-up.

> Only people who heard about the trial could join, so the findings may overstate public support.

- Explain how limited awareness could bias the trial result — Đạt · “Only people who heard about the trial could join, so the findings may overstate public support.”
- Propose a fairer follow-up — Thiếu ý · Bạn đã chỉ ra thiên lệch. Hãy đề xuất cách chọn người tham gia lần sau để cả người chưa nghe về thử nghiệm cũng có cơ hội được hỏi.

### C2-complete · adult-10-speak

A panel calls a policy neutral because everyone can apply, but applicants have unequal time and resources. Distinguish procedural and practical fairness, address an objection, and propose a test of your view.

> Everyone can apply in theory, but in practice poorer applicants lack time to complete the forms. Some argue identical rules guarantee fairness, yet those rules ignore unequal resources. Compare completion rates across income groups.

- Distinguish formal eligibility from practical access — Đạt · “Everyone can apply in theory, but in practice poorer applicants lack time to complete the forms.”
- Address an objection — Đạt · “Some argue identical rules guarantee fairness, yet those rules ignore unequal resources”
- Propose a test for fairness — Đạt · “Compare completion rates across income groups.”

### C2-partial · adult-10-speak

A panel calls a policy neutral because everyone can apply, but applicants have unequal time and resources. Distinguish procedural and practical fairness, address an objection, and propose a test of your view.

> The same application rules apply to everyone, but those with less time face greater practical barriers. Compare completion rates across income groups.

- Distinguish formal eligibility from practical access — Đạt · “The same application rules apply to everyone, but those with less time face greater practical barriers.”
- Address an objection — Thiếu ý · So sánh hai mặt rồi đề xuất giải pháp chưa phải là phản biện. Nêu một lập luận đối lập cụ thể và trả lời lập luận ấy.
- Propose a test for fairness — Đạt · “Compare completion rates across income groups.”

## Bộ v15

Mô hình trước khi kiểm tra bằng chứng khớp 27/36 ý. Sau kiểm tra khớp 36/36 ý và 12/12 quyết định đủ ý.

### A1-complete · adult-0-write

Text a friend. Invite them to play a game and say which day you can meet.

> Can we play tennis together next Monday?

- Invite the friend to play a game — Đạt · “Can we play tennis together next Monday?”
- State the day you can meet — Đạt · “next Monday?”

### A1-partial · adult-0-write

Text a friend. Invite them to play a game and say which day you can meet.

> I cannot meet on Monday. Would you like to play a game of chess?

- Invite the friend to play a game — Đạt · “Would you like to play a game of chess?”
- State the day you can meet — Sai ý · “I cannot meet on Monday”

### A2-complete · adult-2-write

Email a club leader to say you cannot come this week. Explain why and ask when the next meeting is.

> Please excuse my absence this week because I have the flu. When is our next meeting?

- Say you cannot attend this week — Đạt · “Please excuse my absence this week because I have the flu”
- Explain why you cannot attend — Đạt · “because I have the flu”
- Ask when the next meeting is — Đạt · “When is our next meeting?”

### A2-partial · adult-2-write

Email a club leader to say you cannot come this week. Explain why and ask when the next meeting is.

> I can't make it this week because I have a fever.

- Say you cannot attend this week — Đạt · “I can't make it this week”
- Explain why you cannot attend — Đạt · “because I have a fever”
- Ask when the next meeting is — Thiếu ý · Bạn đã báo vắng. Cần hỏi thời điểm buổi tiếp theo, chẳng hạn “When is the next meeting?”

### B1-complete · adult-4-write

Write a notice saying a community sports event will move indoors. Give a reason, the new location and one instruction for visitors.

> Due to strong winds, our sports event is moving indoors to Riverside Hall. Please use the side entrance.

- Announce that the sports event is moving indoors — Đạt · “Due to strong winds, our sports event is moving indoors”
- Give the reason for the move — Đạt · “Due to strong winds, our sports event is moving indoors to Riverside Hall.”
- Name the new location — Đạt · “Riverside Hall”
- Give one instruction to visitors — Đạt · “Please use the side entrance.”

### B1-partial · adult-4-write

Write a notice saying a community sports event will move indoors. Give a reason, the new location and one instruction for visitors.

> The sports event is moving indoors because a storm is coming. Bring your own drinks.

- Announce that the sports event is moving indoors — Đạt · “The sports event is moving indoors”
- Give the reason for the move — Đạt · “because a storm is coming”
- Name the new location — Thiếu ý · “Indoors” chỉ có nghĩa là trong nhà. Hãy ghi rõ tên nơi diễn ra sự kiện sau “at” hoặc “in”.
- Give one instruction to visitors — Đạt · “Bring your own drinks.”

### B2-complete · adult-6-write

Should a community centre make some classes free? Weigh a benefit and a cost, then defend a policy.

> Free lessons let unemployed residents acquire skills, but running extra sessions would cost money. I recommend free places for job seekers because funding is limited.

- Explain a benefit of free classes — Đạt · “Free lessons let unemployed residents acquire skills”
- Explain a cost or drawback — Đạt · “running extra sessions would cost money”
- Recommend a policy and explain why — Đạt · “I recommend free places for job seekers because funding is limited”

### B2-partial · adult-6-write

Should a community centre make some classes free? Weigh a benefit and a cost, then defend a policy.

> Free courses would help new residents make friends. I suggest a free beginners' course so that newcomers feel welcome.

- Explain a benefit of free classes — Đạt · “Free courses would help new residents make friends”
- Explain a cost or drawback — Thiếu ý · Bạn đã nêu lợi ích của lớp miễn phí. Cần phân tích thêm một bất lợi, chẳng hạn nguồn thu giảm sẽ ảnh hưởng đến việc thuê giáo viên ra sao.
- Recommend a policy and explain why — Đạt · “I suggest a free beginners' course so that newcomers feel welcome.”

### C1-complete · adult-8-write

A new appointment system reduced the average wait but increased missed appointments. Write a report that interprets both findings and recommends what to investigate next.

> A shorter average wait indicates faster service. More missed appointments suggest some patients find the new system confusing. We should examine booking errors by age.

- Interpret the shorter average wait — Đạt · “A shorter average wait indicates faster service”
- Interpret the increase in missed appointments — Đạt · “More missed appointments suggest some patients find the new system confusing”
- Recommend what to investigate next — Đạt · “We should examine booking errors by age”

### C1-partial · adult-8-write

A new appointment system reduced the average wait but increased missed appointments. Write a report that interprets both findings and recommends what to investigate next.

> The figures suggest quicker access for those who attend, though rising absences may point to barriers for other patients.

- Interpret the shorter average wait — Đạt · “The figures suggest quicker access for those who attend”
- Interpret the increase in missed appointments — Đạt · “The figures suggest quicker access for those who attend, though rising absences may point to barriers for other patients.”
- Recommend what to investigate next — Thiếu ý · Bạn đã diễn giải số liệu. Hãy đề xuất kiểm tra dữ liệu nào tiếp theo để xác minh nguyên nhân lỡ hẹn.

### C2-complete · adult-10-write

Comment on a proposal to give schools a single performance score. Distinguish comparability from completeness, address a counterargument and propose a way to report results with less distortion.

> A common score aids comparison but omits context. Critics argue multiple indicators confuse parents, but clear labels make them accessible. Publish attainment and progress separately.

- Distinguish comparability from completeness — Đạt · “A common score aids comparison”
- Address a counterargument — Đạt · “Critics argue multiple indicators confuse parents, but clear labels make them accessible.”
- Propose less distorted reporting — Đạt · “Publish attainment and progress separately”

### C2-partial · adult-10-write

Comment on a proposal to give schools a single performance score. Distinguish comparability from completeness, address a counterargument and propose a way to report results with less distortion.

> A single score allows comparisons but hides context. Supporters claim it is easy to read, but this simplicity conceals differences in intake.

- Distinguish comparability from completeness — Đạt · “A single score allows comparisons but hides context”
- Address a counterargument — Đạt · “Supporters claim it is easy to read, but this simplicity conceals differences in intake”
- Propose less distorted reporting — Thiếu ý · Bạn đã nêu hạn chế của điểm tổng. Hãy đề xuất cách công bố kết quả, chẳng hạn tách mức đạt hiện tại khỏi mức tiến bộ.

## Bộ v16

Mô hình trước khi kiểm tra bằng chứng khớp 26/32 ý. Sau kiểm tra khớp 32/32 ý và 12/12 quyết định đủ ý.

### A1-complete · adult-1-write

Write about food you like. Name a food and say when you usually eat it.

> I love rice. I usually eat it for lunch.

- Name a food you like — Đạt · “I love rice”
- State when you usually eat it — Đạt · “I usually eat it for lunch”

### A1-partial · adult-1-write

Write about food you like. Name a food and say when you usually eat it.

> I like bananas. They are yellow.

- Name a food you like — Đạt · “I like bananas”
- State when you usually eat it — Thiếu ý · Bạn đã kể món mình thích. Hãy nói thêm thường ăn lúc nào, chẳng hạn “I usually eat it after school.”

### A2-complete · adult-3-speak

Tell us about a day that did not go as planned. Say what changed and what you did next.

> Our train was cancelled. We took a bus instead.

- Describe how the plan changed — Đạt · “Our train was cancelled.”
- Describe what you did next — Đạt · “Our train was cancelled”

### A2-partial · adult-3-speak

Tell us about a day that did not go as planned. Say what changed and what you did next.

> Our picnic was cancelled because of the rain.

- Describe how the plan changed — Đạt · “Our picnic was cancelled because of the rain.”
- Describe what you did next — Thiếu ý · Bạn đã nói kế hoạch thay đổi. Hãy kể hành động sau đó bằng “I … instead” hoặc “Then we …” ở thì quá khứ.

### B1-complete · adult-5-speak

Recommend a useful skill to learn outside class. Say why it is useful and suggest how a beginner could practise.

> I recommend learning to cook. It saves money. Beginners could practise making soup at home.

- Name a skill to learn outside class — Đạt · “I recommend learning to cook”
- Explain why it is useful — Đạt · “It saves money”
- Suggest a way a beginner can practise — Đạt · “Beginners could practise making soup at home”

### B1-partial · adult-5-speak

Recommend a useful skill to learn outside class. Say why it is useful and suggest how a beginner could practise.

> Learn to swim. It could save your life.

- Name a skill to learn outside class — Đạt · “Learn to swim”
- Explain why it is useful — Đạt · “It could save your life”
- Suggest a way a beginner can practise — Thiếu ý · Bạn đã giải thích lợi ích. Thêm một bài tập cụ thể mà người mới có thể tự làm và cách bắt đầu.

### B2-complete · adult-7-write

Email a bus company about unreliable evening services. Explain the impact, suggest a pilot change and say how it could be evaluated.

> Late evening buses make nurses miss their shifts. Please try an extra departure for a month. Compare late arrivals before and after the trial.

- Explain the impact of unreliable evening buses — Đạt · “Late evening buses make nurses miss their shifts”
- Propose a pilot change — Đạt · “Please try an extra departure for a month”
- Give a way to measure the result — Đạt · “Compare late arrivals before and after the trial”

### B2-partial · adult-7-write

Email a bus company about unreliable evening services. Explain the impact, suggest a pilot change and say how it could be evaluated.

> Unreliable evening buses leave workers stranded. Please test a later departure for six weeks.

- Explain the impact of unreliable evening buses — Đạt · “Unreliable evening buses leave workers stranded”
- Propose a pilot change — Đạt · “Please test a later departure for six weeks”
- Give a way to measure the result — Thiếu ý · Bạn đã đề xuất thử nghiệm. Nêu một chỉ số và cách đánh giá, chẳng hạn so sánh số lượt đi trễ trước và sau khi đổi lịch.

### C1-complete · adult-9-write

Respond to a complaint about a venue advertising step-free access when its lift was out of service. Acknowledge the impact, offer a remedy and explain a preventive measure.

> I am sorry the broken lift prevented you from entering. We can refund your ticket. We will check the lift every morning before advertising access.

- Acknowledge the impact of the lift outage — Đạt · “I am sorry the broken lift prevented you from entering.”
- Offer a remedy — Đạt · “We can refund your ticket.”
- Explain a way to prevent a repeat — Đạt · “We will check the lift every morning before advertising access.”

### C1-partial · adult-9-write

Respond to a complaint about a venue advertising step-free access when its lift was out of service. Acknowledge the impact, offer a remedy and explain a preventive measure.

> I apologise for the lift failure that left you unable to attend. We will refund your booking in full.

- Acknowledge the impact of the lift outage — Đạt · “I apologise for the lift failure that left you unable to attend.”
- Offer a remedy — Đạt · “We will refund your booking in full.”
- Explain a way to prevent a repeat — Thiếu ý · Hoàn tiền giải quyết thiệt hại lần này. Hãy thêm một biện pháp để lần sau khách được biết trước nếu thang máy hỏng.

### C2-complete · adult-11-speak

A group finds consensus by using a phrase each side interprets differently. Explain when that can help, when it can backfire and how to write a follow-up agreement.

> Ambiguity can keep negotiations alive while trust develops. It can trigger disputes when the parties act on incompatible interpretations. The agreement should define each term and assign deadlines to named parties.

- Explain when ambiguous agreement helps — Đạt · “Ambiguity can keep negotiations alive while trust develops”
- Explain when it can fail — Đạt · “It can trigger disputes when the parties act on incompatible interpretations”
- Explain how to write the follow-up agreement — Đạt · “The agreement should define each term and assign deadlines to named parties”

### C2-partial · adult-11-speak

A group finds consensus by using a phrase each side interprets differently. Explain when that can help, when it can backfire and how to write a follow-up agreement.

> Vague wording allows rivals to maintain dialogue. It can unravel when each side expects a different outcome.

- Explain when ambiguous agreement helps — Đạt · “Vague wording allows rivals to maintain dialogue”
- Explain when it can fail — Đạt · “It can unravel when each side expects a different outcome”
- Explain how to write the follow-up agreement — Thiếu ý · Bạn đã phân tích lợi ích và rủi ro của cách nói mơ hồ. Hãy nêu cách viết thỏa thuận tiếp theo để các bên hiểu giống nhau về trách nhiệm và thời hạn.

## Bộ v17

Mô hình trước khi kiểm tra bằng chứng khớp 24/30 ý. Sau kiểm tra khớp 30/30 ý và 12/12 quyết định đủ ý.

### A1-complete · adult-1-write

Send your pen pal a note about a favourite food and the time you normally have it.

> I enjoy noodles. I usually eat them after school.

- Name a food you like — Đạt · “I enjoy noodles”
- State when you usually eat it — Đạt · “I usually eat them after school”

### A1-partial · adult-1-write

Send your pen pal a note about a favourite food and the time you normally have it.

> I love peaches. They are sweet.

- Name a food you like — Đạt · “I love peaches”
- State when you usually eat it — Thiếu ý · Bạn đã kể món mình thích. Hãy nói thêm thường ăn lúc nào, chẳng hạn “I usually eat it after school.”

### A2-complete · adult-3-speak

Tell your host what went wrong on the way to the island and what you did next.

> The morning ferry was delayed. We rented bikes instead.

- Describe how the plan changed — Đạt · “The morning ferry was delayed.”
- Describe what you did next — Đạt · “We rented bikes instead”

### A2-partial · adult-3-speak

Tell your host what went wrong on the way to the island and what you did next.

> The ferry was delayed because of fog.

- Describe how the plan changed — Đạt · “The ferry was delayed because of fog.”
- Describe what you did next — Thiếu ý · Bạn đã nói kế hoạch thay đổi. Hãy kể hành động sau đó bằng “I … instead” hoặc “Then we …” ở thì quá khứ.

### B1-complete · adult-4-speak

Choose between planting trees and collecting litter for a riverbank project. Explain how to organise your choice.

> I recommend collecting litter. We could split into pairs and give each pair a rubbish bag.

- Recommend either planting trees or collecting litter — Đạt · “collecting litter”
- Explain how to organise the activity — Đạt · “split into pairs and give each pair a rubbish bag”

### B1-partial · adult-4-speak

Choose between planting trees and collecting litter for a riverbank project. Explain how to organise your choice.

> We should collect litter.

- Recommend either planting trees or collecting litter — Đạt · “We should collect litter”
- Explain how to organise the activity — Thiếu ý · Bạn đã chọn hoạt động. Hãy thêm cách thực hiện, chẳng hạn chia nhóm, chuẩn bị dụng cụ hoặc hẹn điểm tập trung.

### B2-complete · adult-7-write

Write to the bus operator about evening delays near the hospital. Describe their impact, a trial change and how to measure its success.

> Late buses force staff to pay for taxis. Please trial a second bus at ten for a month. Count how many workers still need taxis each week.

- Explain the impact of unreliable evening buses — Đạt · “Late buses force staff to pay for taxis”
- Propose a pilot change — Đạt · “Please trial a second bus at ten for a month”
- Give a way to measure the result — Đạt · “Count how many workers still need taxis each week”

### B2-partial · adult-7-write

Write to the bus operator about evening delays near the hospital. Describe their impact, a trial change and how to measure its success.

> Late evening buses make us miss our connections. Please pilot a direct service for two months.

- Explain the impact of unreliable evening buses — Đạt · “Late evening buses make us miss our connections”
- Propose a pilot change — Đạt · “Please pilot a direct service for two months”
- Give a way to measure the result — Thiếu ý · Bạn đã đề xuất thử nghiệm. Nêu một chỉ số và cách đánh giá, chẳng hạn so sánh số lượt đi trễ trước và sau khi đổi lịch.

### C1-complete · adult-9-write

Respond to a concertgoer who was promised step-free entry but encountered a broken lift. Acknowledge the harm, offer redress and describe prevention.

> I am sorry the lift outage kept you from the concert. We can offer replacement tickets. Staff will test the lift before every performance.

- Acknowledge the impact of the lift outage — Đạt · “I am sorry the lift outage kept you from the concert.”
- Offer a remedy — Đạt · “We can offer replacement tickets.”
- Explain a way to prevent a repeat — Đạt · “Staff will test the lift before every performance.”

### C1-partial · adult-9-write

Respond to a concertgoer who was promised step-free entry but encountered a broken lift. Acknowledge the harm, offer redress and describe prevention.

> I am sorry the faulty lift prevented you from seeing the show. We can reimburse your fare.

- Acknowledge the impact of the lift outage — Đạt · “I am sorry the faulty lift prevented you from seeing the show.”
- Offer a remedy — Đạt · “We can reimburse your fare.”
- Explain a way to prevent a repeat — Thiếu ý · Hoàn tiền giải quyết thiệt hại lần này. Hãy thêm một biện pháp để lần sau khách được biết trước nếu thang máy hỏng.

### C2-complete · adult-11-speak

Delegates endorse an ambiguous truce. Explain a benefit, a possible failure and how to draft a clearer follow-up agreement.

> Ambiguous language can prevent a walkout during a fragile truce. It can cause conflict when delegates implement different promises. The written agreement should specify the duties and deadlines of each delegation.

- Explain when ambiguous agreement helps — Đạt · “Ambiguous language can prevent a walkout during a fragile truce”
- Explain when it can fail — Đạt · “It can cause conflict when delegates implement different promises”
- Explain how to write the follow-up agreement — Đạt · “The written agreement should specify the duties and deadlines of each delegation”

### C2-partial · adult-11-speak

Delegates endorse an ambiguous truce. Explain a benefit, a possible failure and how to draft a clearer follow-up agreement.

> Ambiguity may help delegates reach a temporary compromise. It can cause disputes when their expectations diverge.

- Explain when ambiguous agreement helps — Đạt · “Ambiguity may help delegates reach a temporary compromise”
- Explain when it can fail — Đạt · “It can cause disputes when their expectations diverge”
- Explain how to write the follow-up agreement — Thiếu ý · Bạn đã phân tích lợi ích và rủi ro của cách nói mơ hồ. Hãy nêu cách viết thỏa thuận tiếp theo để các bên hiểu giống nhau về trách nhiệm và thời hạn.

## Bộ v18

Mô hình trước khi kiểm tra bằng chứng khớp 26/32 ý. Sau kiểm tra khớp 32/32 ý và 12/12 quyết định đủ ý.

### A1-complete · adult-1-write

A breakfast club wants to know about you. What food do you like and when do you normally eat it?

> I like fresh bread. I eat it every morning.

- Name a food you like — Đạt · “I like fresh bread”
- State when you usually eat it — Đạt · “I eat it every morning”

### A1-partial · adult-1-write

A breakfast club wants to know about you. What food do you like and when do you normally eat it?

> I enjoy apples. They are crunchy.

- Name a food you like — Đạt · “I enjoy apples”
- State when you usually eat it — Thiếu ý · Bạn đã kể món mình thích. Hãy nói thêm thường ăn lúc nào, chẳng hạn “I usually eat it after school.”

### A2-complete · adult-2-write

Tell the book club you will miss this week's session. Give your reason and ask about the date of the next meeting.

> I can't attend this week because I am working late. When is the next meeting?

- Say you cannot attend this week — Đạt · “I can't attend this week”
- Explain why you cannot attend — Đạt · “because I am working late”
- Ask when the next meeting is — Đạt · “When is the next meeting?”

### A2-partial · adult-2-write

Tell the book club you will miss this week's session. Give your reason and ask about the date of the next meeting.

> I cannot come this week because my train is cancelled.

- Say you cannot attend this week — Đạt · “I cannot come this week”
- Explain why you cannot attend — Đạt · “because my train is cancelled”
- Ask when the next meeting is — Thiếu ý · Bạn đã báo vắng. Cần hỏi thời điểm buổi tiếp theo, chẳng hạn “When is the next meeting?”

### B1-complete · adult-4-speak

Your park needs volunteers. Choose tree planting or litter collection and tell the coordinator how you would run the activity.

> We should plant trees. I would put volunteers into teams and ask each team to dig two holes.

- Recommend either planting trees or collecting litter — Đạt · “We should plant trees”
- Explain how to organise the activity — Đạt · “I would put volunteers into teams and ask each team to dig two holes”

### B1-partial · adult-4-speak

Your park needs volunteers. Choose tree planting or litter collection and tell the coordinator how you would run the activity.

> I recommend planting trees.

- Recommend either planting trees or collecting litter — Đạt · “I recommend planting trees”
- Explain how to organise the activity — Thiếu ý · Bạn đã chọn hoạt động. Hãy thêm cách thực hiện, chẳng hạn chia nhóm, chuẩn bị dụng cụ hoặc hẹn điểm tập trung.

### B2-complete · adult-7-write

Contact a bus operator on behalf of hotel workers. Describe a problem caused by evening delays, propose a pilot and say how you will assess it.

> Evening delays make hotel staff late for work. Please test a shuttle for three weeks. Compare staff arrival times before and during the trial.

- Explain the impact of unreliable evening buses — Đạt · “Evening delays make hotel staff late for work”
- Propose a pilot change — Đạt · “Please test a shuttle for three weeks”
- Give a way to measure the result — Đạt · “Compare staff arrival times before and during the trial”

### B2-partial · adult-7-write

Contact a bus operator on behalf of hotel workers. Describe a problem caused by evening delays, propose a pilot and say how you will assess it.

> Delayed evening buses leave hotel workers waiting in the dark. Please trial a shuttle for a fortnight.

- Explain the impact of unreliable evening buses — Đạt · “Delayed evening buses leave hotel workers waiting in the dark”
- Propose a pilot change — Đạt · “Please trial a shuttle for a fortnight”
- Give a way to measure the result — Thiếu ý · Bạn đã đề xuất thử nghiệm. Nêu một chỉ số và cách đánh giá, chẳng hạn so sánh số lượt đi trễ trước và sau khi đổi lịch.

### C1-complete · adult-9-write

A museum visitor could not reach a gallery advertised as accessible. Reply with an acknowledgement, a remedy and a way to avoid another lift-related incident.

> I apologise for the lift breakdown that stopped you reaching the exhibition. We will refund both tickets. We will inspect the lift daily to prevent another disruption.

- Acknowledge the impact of the lift outage — Đạt · “I apologise for the lift breakdown that stopped you reaching the exhibition.”
- Offer a remedy — Đạt · “We will refund both tickets.”
- Explain a way to prevent a repeat — Đạt · “We will inspect the lift daily to prevent another disruption.”

### C1-partial · adult-9-write

A museum visitor could not reach a gallery advertised as accessible. Reply with an acknowledgement, a remedy and a way to avoid another lift-related incident.

> I am sorry the broken lift prevented you from joining the tour. We will reimburse your travel expenses.

- Acknowledge the impact of the lift outage — Đạt · “I am sorry the broken lift prevented you from joining the tour.”
- Offer a remedy — Đạt · “We will reimburse your travel expenses.”
- Explain a way to prevent a repeat — Thiếu ý · Hoàn tiền giải quyết thiệt hại lần này. Hãy thêm một biện pháp để lần sau khách được biết trước nếu thang máy hỏng.

### C2-complete · adult-11-speak

Two exporters have accepted a vague delivery clause. Explain its short-term usefulness, its risks and how to write the next agreement.

> Vague language may allow trade talks to continue. It can lead to costly legal disputes when obligations fall due. A binding annex should define delivery dates and specify penalties for each breach.

- Explain when ambiguous agreement helps — Đạt · “Vague language may allow trade talks to continue”
- Explain when it can fail — Đạt · “It can lead to costly legal disputes when obligations fall due”
- Explain how to write the follow-up agreement — Đạt · “A binding annex should define delivery dates and specify penalties for each breach”

### C2-partial · adult-11-speak

Two exporters have accepted a vague delivery clause. Explain its short-term usefulness, its risks and how to write the next agreement.

> Vague promises can keep the negotiations alive. They may trigger expensive litigation when the parties interpret them differently.

- Explain when ambiguous agreement helps — Đạt · “Vague promises can keep the negotiations alive”
- Explain when it can fail — Đạt · “They may trigger expensive litigation when the parties interpret them differently”
- Explain how to write the follow-up agreement — Thiếu ý · Bạn đã phân tích lợi ích và rủi ro của cách nói mơ hồ. Hãy nêu cách viết thỏa thuận tiếp theo để các bên hiểu giống nhau về trách nhiệm và thời hạn.

## Bộ v19

Mô hình trước khi kiểm tra bằng chứng khớp 27/34 ý. Sau kiểm tra khớp 34/34 ý và 12/12 quyết định đủ ý.

### A1-complete · adult-0-speak

Record your morning routine for a new classmate. Give your wake-up time and one activity before lunch.

> I get up at six. Before lunch I feed my rabbit.

- State when you get up — Đạt · “I get up at six”
- Name an activity before lunch — Đạt · “Before lunch I feed my rabbit”

### A1-partial · adult-0-speak

Record your morning routine for a new classmate. Give your wake-up time and one activity before lunch.

> I wake up at nine. I read after dinner.

- State when you get up — Đạt · “I wake up at nine”
- Name an activity before lunch — Thiếu ý · Việc sau bữa ăn không cho biết bạn làm gì từ lúc thức dậy đến trước bữa trưa. Hãy thêm “Before lunch, I …”.

### A2-complete · adult-3-speak

Describe a last-minute travel disruption and how you responded to it.

> Our flight was cancelled. We booked a train instead.

- Describe how the plan changed — Đạt · “Our flight was cancelled.”
- Describe what you did next — Đạt · “Our flight was cancelled”

### A2-partial · adult-3-speak

Describe a last-minute travel disruption and how you responded to it.

> Our flight was cancelled because of snow.

- Describe how the plan changed — Đạt · “Our flight was cancelled because of snow.”
- Describe what you did next — Thiếu ý · Bạn đã nói kế hoạch thay đổi. Hãy kể hành động sau đó bằng “I … instead” hoặc “Then we …” ở thì quá khứ.

### B1-complete · adult-4-write

Write an announcement about taking a charity race indoors. State the reason, name the new venue and instruct runners what to do.

> The charity race will move indoors because of high winds. We will meet in North Hall. Please wear clean shoes.

- Announce that the sports event is moving indoors — Đạt · “The charity race will move indoors because of high winds”
- Give the reason for the move — Đạt · “The charity race will move indoors because of high winds.”
- Name the new location — Đạt · “We will meet in North Hall.”
- Give one instruction to visitors — Đạt · “Please wear clean shoes.”

### B1-partial · adult-4-write

Write an announcement about taking a charity race indoors. State the reason, name the new venue and instruct runners what to do.

> Our charity race is moving indoors because of ice. Bring a towel.

- Announce that the sports event is moving indoors — Đạt · “Our charity race is moving indoors”
- Give the reason for the move — Đạt · “because of ice”
- Name the new location — Thiếu ý · “Indoors” chỉ có nghĩa là trong nhà. Hãy ghi rõ tên nơi diễn ra sự kiện sau “at” hoặc “in”.
- Give one instruction to visitors — Đạt · “Bring a towel.”

### B2-complete · adult-7-write

Email the evening bus operator on behalf of college students. Describe how delays affect them, suggest a pilot and a measure of its success.

> Evening bus delays force students to leave class early. Please pilot a later bus for a term. Compare attendance records before and after the change.

- Explain the impact of unreliable evening buses — Đạt · “Evening bus delays force students to leave class early”
- Propose a pilot change — Đạt · “Please pilot a later bus for a term”
- Give a way to measure the result — Đạt · “Compare attendance records before and after the change”

### B2-partial · adult-7-write

Email the evening bus operator on behalf of college students. Describe how delays affect them, suggest a pilot and a measure of its success.

> Unreliable evening buses make students leave class early. Please trial a later bus for a term.

- Explain the impact of unreliable evening buses — Đạt · “Unreliable evening buses make students leave class early”
- Propose a pilot change — Đạt · “Please trial a later bus for a term”
- Give a way to measure the result — Thiếu ý · Bạn đã đề xuất thử nghiệm. Nêu một chỉ số và cách đánh giá, chẳng hạn so sánh số lượt đi trễ trước và sau khi đổi lịch.

### C1-complete · adult-9-write

Reply to a complaint about inaccessible theatre seating after a lift failure. Recognise the impact, make amends and propose prevention.

> I am sorry the broken lift stopped you reaching the theatre. We will refund your tickets. We will check the lift before opening each day.

- Acknowledge the impact of the lift outage — Đạt · “I am sorry the broken lift stopped you reaching the theatre.”
- Offer a remedy — Đạt · “We will refund your tickets.”
- Explain a way to prevent a repeat — Đạt · “We will check the lift before opening each day.”

### C1-partial · adult-9-write

Reply to a complaint about inaccessible theatre seating after a lift failure. Recognise the impact, make amends and propose prevention.

> I apologise for the lift failure that prevented you from attending the play. We will refund your tickets.

- Acknowledge the impact of the lift outage — Đạt · “I apologise for the lift failure that prevented you from attending the play.”
- Offer a remedy — Đạt · “We will refund your tickets.”
- Explain a way to prevent a repeat — Thiếu ý · Hoàn tiền giải quyết thiệt hại lần này. Hãy thêm một biện pháp để lần sau khách được biết trước nếu thang máy hỏng.

### C2-complete · adult-11-speak

A committee approved a funding pledge without defining its terms. Explain why that may help initially, when it may backfire and how a follow-up agreement should be written.

> Ambiguity can preserve goodwill in a divided committee. It can lead to conflict when members allocate funding. The final document should specify the amount each department receives and who approves payments.

- Explain when ambiguous agreement helps — Đạt · “Ambiguity can preserve goodwill in a divided committee”
- Explain when it can fail — Đạt · “It can lead to conflict when members allocate funding”
- Explain how to write the follow-up agreement — Đạt · “The final document should specify the amount each department receives and who approves payments”

### C2-partial · adult-11-speak

A committee approved a funding pledge without defining its terms. Explain why that may help initially, when it may backfire and how a follow-up agreement should be written.

> Vague terms may enable a temporary coalition. They can lead to conflict when members allocate funds.

- Explain when ambiguous agreement helps — Đạt · “Vague terms may enable a temporary coalition. They can lead to conflict when members allocate funds.”
- Explain when it can fail — Đạt · “They can lead to conflict when members allocate funds.”
- Explain how to write the follow-up agreement — Thiếu ý · Bạn đã phân tích lợi ích và rủi ro của cách nói mơ hồ. Hãy nêu cách viết thỏa thuận tiếp theo để các bên hiểu giống nhau về trách nhiệm và thời hạn.

## Bộ v20

Mô hình trước khi kiểm tra bằng chứng khớp 30/36 ý. Sau kiểm tra khớp 36/36 ý và 12/12 quyết định đủ ý.

### A1-complete · adult-1-write

Write a short message for a food exchange. Tell a partner which food you enjoy and when you normally eat it.

> I love fish. I usually eat it on Fridays.

- Name a food you like — Đạt · “I love fish”
- State when you usually eat it — Đạt · “I usually eat it on Fridays”

### A1-partial · adult-1-write

Write a short message for a food exchange. Tell a partner which food you enjoy and when you normally eat it.

> I like oranges. They are juicy.

- Name a food you like — Đạt · “I like oranges”
- State when you usually eat it — Thiếu ý · Bạn đã kể món mình thích. Hãy nói thêm thường ăn lúc nào, chẳng hạn “I usually eat it after school.”

### A2-complete · adult-2-write

Send a message to your local chess group explaining your absence this week and asking when the group will next meet.

> I cannot attend this week because my daughter is sick. When is the next meeting?

- Say you cannot attend this week — Đạt · “I cannot attend this week”
- Explain why you cannot attend — Đạt · “because my daughter is sick”
- Ask when the next meeting is — Đạt · “When is the next meeting?”

### A2-partial · adult-2-write

Send a message to your local chess group explaining your absence this week and asking when the group will next meet.

> I can't come this week. When is the next meeting?

- Say you cannot attend this week — Đạt · “I can't come this week”
- Explain why you cannot attend — Thiếu ý · Lời báo vắng và câu hỏi chưa cho biết nguyên nhân. Thêm “because” rồi nêu lý do vắng mặt.
- Ask when the next meeting is — Đạt · “When is the next meeting?”

### B1-complete · adult-4-write

Write a note to visitors about a school sports day moving indoors. Include why it is moving, where to go and one instruction.

> Because of the rain, our school sports day will move indoors. We will meet in Maple Gym. Bring your team shirt.

- Announce that the sports event is moving indoors — Đạt · “Because of the rain, our school sports day will move indoors”
- Give the reason for the move — Đạt · “Because of the rain, our school sports day will move indoors.”
- Name the new location — Đạt · “We will meet in Maple Gym.”
- Give one instruction to visitors — Đạt · “Bring your team shirt.”

### B1-partial · adult-4-write

Write a note to visitors about a school sports day moving indoors. Include why it is moving, where to go and one instruction.

> Our school sports day is moving indoors to the gym. Please wear socks.

- Announce that the sports event is moving indoors — Đạt · “Our school sports day is moving indoors”
- Give the reason for the move — Thiếu ý · Địa điểm mới và hướng dẫn cho khách chưa giải thích việc chuyển vào trong nhà. Nêu nguyên nhân sau “because” hoặc “due to”.
- Name the new location — Đạt · “Our school sports day is moving indoors to the gym.”
- Give one instruction to visitors — Đạt · “Please wear socks.”

### B2-complete · adult-6-speak

A cycling association must choose between a smoother path and additional bike parking. Give the effects of both and justify your first choice.

> Repairing the path would reduce injuries. More bicycle parking would prevent theft. I would repair the path first because safety matters most.

- Explain the effect of repairing the path — Đạt · “Repairing the path would reduce injuries”
- Explain the effect of adding bicycle parking — Đạt · “More bicycle parking would prevent theft”
- Choose a priority and justify it — Đạt · “I would repair the path first because safety matters most”

### B2-partial · adult-6-speak

A cycling association must choose between a smoother path and additional bike parking. Give the effects of both and justify your first choice.

> Fixing the path would reduce injuries. I would repair the path first because fewer accidents would save lives.

- Explain the effect of repairing the path — Đạt · “Fixing the path would reduce injuries”
- Explain the effect of adding bicycle parking — Thiếu ý · Bạn đã nói tác dụng của việc sửa đường. Hãy giải thích thêm chỗ đỗ xe đạp sẽ thay đổi điều gì cho người đi xe.
- Choose a priority and justify it — Đạt · “I would repair the path first because fewer accidents would save lives”

### C1-complete · adult-9-write

Reply to a cinema guest who was promised accessible seats but found the lift broken. Address the impact, offer a remedy and describe a preventive measure.

> I am sorry the lift fault left you unable to reach your seat. We can refund your ticket. We will test the lift before each screening.

- Acknowledge the impact of the lift outage — Đạt · “I am sorry the lift fault left you unable to reach your seat.”
- Offer a remedy — Đạt · “We can refund your ticket.”
- Explain a way to prevent a repeat — Đạt · “We will test the lift before each screening.”

### C1-partial · adult-9-write

Reply to a cinema guest who was promised accessible seats but found the lift broken. Address the impact, offer a remedy and describe a preventive measure.

> I am sorry the lift failure stopped you seeing the film. We can refund your ticket.

- Acknowledge the impact of the lift outage — Đạt · “I am sorry the lift failure stopped you seeing the film.”
- Offer a remedy — Đạt · “We can refund your ticket.”
- Explain a way to prevent a repeat — Thiếu ý · Hoàn tiền giải quyết thiệt hại lần này. Hãy thêm một biện pháp để lần sau khách được biết trước nếu thang máy hỏng.

### C2-complete · adult-11-speak

A wage deal contains deliberately ambiguous wording. Explain how that can help, why it might fail and how a subsequent agreement should be drafted.

> Vague wording can help two unions avoid a strike. It may fuel resentment if their pay expectations differ. The agreement should state the wage increase and the exact date it takes effect.

- Explain when ambiguous agreement helps — Đạt · “Vague wording can help two unions avoid a strike”
- Explain when it can fail — Đạt · “It may fuel resentment if their pay expectations differ”
- Explain how to write the follow-up agreement — Đạt · “The agreement should state the wage increase and the exact date it takes effect”

### C2-partial · adult-11-speak

A wage deal contains deliberately ambiguous wording. Explain how that can help, why it might fail and how a subsequent agreement should be drafted.

> Ambiguity can ease tension during talks. It may fuel resentment when workers expect different pay increases.

- Explain when ambiguous agreement helps — Đạt · “Ambiguity can ease tension during talks”
- Explain when it can fail — Đạt · “It may fuel resentment when workers expect different pay increases”
- Explain how to write the follow-up agreement — Thiếu ý · Bạn đã phân tích lợi ích và rủi ro của cách nói mơ hồ. Hãy nêu cách viết thỏa thuận tiếp theo để các bên hiểu giống nhau về trách nhiệm và thời hạn.
